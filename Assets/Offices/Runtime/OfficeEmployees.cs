using System.Collections.Generic;
using MyMangaPublisher.Gameplay;
using MyMangaPublisher.Simulation;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public sealed partial class OfficeGridPreview
    {
        readonly Dictionary<string, EmployeeActor> staffModels = new();
        readonly List<EmployeeActor> arrivals = new();
        readonly List<Vector3> walkers = new();
        EmployeeModelLibrary employeeModels;
        int staffVersion, drawnWeek;
        double drawnTime = -1;
        float transitionTime, scheduledCommute;
        bool doorsOpen;
        static readonly int LiftOpening = Shader.PropertyToID("_StaffLiftOpening");
        static readonly int LobbyOpening = Shader.PropertyToID("_StaffLobbyOpening");

        void ClearEmployees()
        {
            foreach (var actor in staffModels.Values) actor.Dispose();
            staffModels.Clear();
            arrivals.Clear();
            staffVersion = 0;
            drawnWeek = 0;
            CloseDoors();
        }

        void CloseDoors()
        {
            doorsOpen = false;
            walkers.Clear();
            current?.Walls.Doors?.OpenFor(walkers);
            Shader.SetGlobalVector(LiftOpening, Vector4.zero);
            Shader.SetGlobalVector(LobbyOpening, Vector4.zero);
        }

        void PrepareBuild()
        {
            // Give Build its original unoccupied chair transforms, including on undo.
            foreach (var actor in arrivals)
            {
                actor.Hide();
                actor.Route = null;
            }
            CloseDoors();
        }

        void SyncEmployees(List<Employee> employees)
        {
            // Keep the desk reservation in SyncStations, but skip the commute and model during leave.
            employees.RemoveAll(e => e.paidLeave);
            staffVersion = World.PlayerStaffVersion;
            if (employees.Count == 0 && staffModels.Count == 0) return;
            if (employeeModels == null) employeeModels = Resources.Load<EmployeeModelLibrary>("EmployeeModels");
            if (employeeModels == null || !Grid.Entrance.HasValue) return;
            var removed = new HashSet<string>(staffModels.Keys);
            foreach (var employee in employees) removed.Remove(employee.id);
            foreach (var id in removed)
            {
                staffModels[id].Dispose();
                staffModels.Remove(id);
            }
            // Repeated station checks must never accumulate chair displacement.
            foreach (var actor in staffModels.Values) actor.Route?.ResetChair();
            arrivals.Clear();
            var chairs = new Dictionary<string, PlacedItem>();
            foreach (var desk in desks) chairs.Add(desk.Id.ToString("N"), desk.ConnectedChair);
            var bounds = floor.bounds;
            var origin = new Vector3(bounds.min.x, bounds.max.y, bounds.min.z);
            var routes = current.Routes;
            // Leave the shared walkway clear even when no suitable desk is available.
            var aisles = new HashSet<Vector2Int>();
            var unseated = new List<EmployeeActor>();
            float now = (float)(Clock.DaySeconds * Clock.WeekProgress);

            foreach (var employee in employees)
            {
                if (!staffModels.TryGetValue(employee.id, out var actor))
                {
                    actor = new EmployeeActor(employeeModels, current.Root.transform, employee.id, employee.name);
                    staffModels.Add(employee.id, actor);
                    // A hire during work joins at the entrance. A loaded game or
                    // office change reconstructs the current pose of existing staff.
                    if (drawnWeek == Clock.AbsoluteWeek && now > 0)
                    {
                        actor.HiredWeek = Clock.AbsoluteWeek;
                        actor.FirstArrival = now;
                    }
                }
                actor.Route = null;
                if (employee.station != null && chairs.TryGetValue(employee.station, out var chair) &&
                    routes.Approach(chair, out var approach, out var seat))
                {
                    var path = routes.Steps(approach);
                    aisles.UnionWith(path);
                    path.Add(seat);
                    actor.Route = new EmployeeRoute(activeTier, origin, routes, path, models[chair].transform);
                }
                if (actor.Route != null) arrivals.Add(actor);
                else unseated.Add(actor);
            }
            int waiting = 0;
            foreach (var actor in unseated)
            {
                if (routes.WaitingSpot(waiting++, out var spot, aisles))
                {
                    actor.Route = new EmployeeRoute(activeTier, origin, routes, routes.Steps(spot));
                    arrivals.Add(actor);
                }
                else actor.Hide();
            }
            ScheduleArrivals();
            // A hire can be made while the morning queue is still at the door.
            // Keep everyone already walking in motion and line up new hires last.
            float nextEntry = now;
            foreach (var actor in arrivals)
            {
                bool hired = actor.HiredWeek == Clock.AbsoluteWeek;
                if (hired && actor.FirstArrival >= now) continue;
                float entry = hired ? actor.FirstArrival : actor.StartTime;
                nextEntry = Mathf.Max(nextEntry, entry + .5f);
            }
            foreach (var actor in arrivals)
            {
                if (actor.HiredWeek != Clock.AbsoluteWeek || actor.FirstArrival < now) continue;
                actor.FirstArrival = Mathf.Max(nextEntry, arrivals[0].StartTime);
                nextEntry = actor.FirstArrival + .5f;
            }
            drawnTime = -1;
            if (arrivals.Count == 0) CloseDoors();
        }

        // Longest journeys leave first. Everyone on the shared part of the route
        // walks at the same speed, so shorter trips don't overtake longer ones.
        void ScheduleArrivals()
        {
            arrivals.Sort((a, b) => b.Route.Length.CompareTo(a.Route.Length));
            float window = scheduledCommute = (float)Clock.CommuteSeconds;
            transitionTime = Mathf.Min(1.05f, window * .22f);
            // Leave a short empty doorway on either side of the calendar rollover.
            // The quiet time is inside the commute, so it never delays a work tick.
            float quietTime = Mathf.Min(.375f, window * .05f);
            float walkingTime = window - transitionTime - quietTime;
            const float separation = .96f;
            float speed = 1.65f;
            for (int i = 0; i < arrivals.Count; i++)
            {
                // Budget the actual route plus enough distance for everyone ahead.
                // Short walks needn't speed up the entire queue.
                speed = Mathf.Max(speed, (arrivals[i].Route.Length + i * separation) / walkingTime);
            }
            float gap = .6f;
            for (int i = 1; i < arrivals.Count; i++)
                gap = Mathf.Min(gap, (walkingTime - arrivals[i].Route.Length / speed) / i);
            for (int i = 0; i < arrivals.Count; i++)
            {
                arrivals[i].StartTime = quietTime + i * gap;
                arrivals[i].Speed = speed;
            }
        }

        void UpdateEmployees()
        {
            if (World?.Year == null || BuildMenuOpen || switchingOffice || returningToTitle) return;
            if (staffVersion != World.PlayerStaffVersion) SyncStations();
            if (scheduledCommute != (float)Clock.CommuteSeconds && arrivals.Count > 0) ScheduleArrivals();
            double time = Clock.WeekProgress * Clock.DaySeconds;
            if (drawnWeek == Clock.AbsoluteWeek && time == drawnTime) return;
            drawnTime = time;
            drawnWeek = Clock.AbsoluteWeek;
            if (arrivals.Count == 0) return;
            bool leaving = Clock.Phase == OfficePhase.Departure;
            float commute = (float)Clock.CommuteSeconds;
            float remaining = (float)(Clock.DaySeconds - time);
            walkers.Clear();
            foreach (var actor in arrivals)
            {
                bool hired = actor.HiredWeek == drawnWeek;
                float start = hired ? actor.FirstArrival : actor.StartTime;
                float elapsed = (float)time - start;
                if (leaving)
                {
                    // If hired just before closing, turn back from the current
                    // distance instead of teleporting to the chair at sunset.
                    float atClose = commute + (float)Clock.SecondsPerWeek - start;
                    float exit = remaining - actor.StartTime;
                    float exitWindow = commute - actor.StartTime;
                    if (hired && atClose < exitWindow) exit *= atClose / exitWindow;
                    elapsed = atClose <= 0 || exit <= 0 ? -1 : exit;
                }
                actor.Sample(elapsed, transitionTime, leaving, (float)time);
                if (actor.Walking) walkers.Add(actor.Model.transform.position);
            }
            if (walkers.Count == 0)
            {
                if (doorsOpen) CloseDoors();
                return;
            }
            doorsOpen = true;
            current.Walls.Doors?.OpenFor(walkers);
            if (activeTier >= 3) OpenLift();
        }

        // These doors are part of each district's combined building mesh.
        // Expose just the moving opening, leaving the frames and walls intact.
        void OpenLift()
        {
            Vector2 lift = activeTier switch
            {
                3 => new Vector2(8.62f, 21.37f),
                4 => new Vector2(8.55f, 26.87f),
                _ => new Vector2(11.99f, -7.54f)
            };
            Vector2 lobby = new(current.Routes.Entry.x + .5f, current.Routes.Entry.y == 0 ? -.25f : Grid.Depth + .2f);
            float entry = 0, hall = 0;
            foreach (var person in walkers)
            {
                var point = new Vector2(person.x, person.z);
                entry = Mathf.Max(entry, Mathf.Clamp01((1.45f - Vector2.Distance(lift, point)) / .86f));
                hall = Mathf.Max(hall, Mathf.Clamp01((1.4f - Vector2.Distance(lobby, point)) / .72f));
            }
            Shader.SetGlobalVector(LiftOpening, new Vector4(lift.x, lift.y, .74f * entry, activeTier == 5 ? 1 : 0));
            Shader.SetGlobalVector(LobbyOpening, new Vector4(lobby.x, lobby.y, .57f * hall, 0));
        }
    }
}
