using System.Collections.Generic;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // The authored lift cabins are outside the buildable grid. Join their
    // landings to the real front door before following the floor's tile path.
    internal sealed class EmployeeRoute
    {
        readonly List<Vector3> points = new();
        readonly List<float> distances = new();
        readonly Vector3 origin;
        internal readonly Transform Chair;
        internal readonly Vector3 ChairRest;
        internal readonly Quaternion Facing;
        internal float Length => distances[^1];
        internal Vector3 Start => points[0];
        internal Vector3 End => points[^1];

        internal EmployeeRoute(int tier, Vector3 origin, OfficeRoutes routes, List<Vector2Int> steps,
            Transform chair = null)
        {
            this.origin = origin;
            float x = routes.Entry.x + .5f;
            switch (tier)
            {
                case 3: // Canal lift opens south onto the narrow balcony.
                    Add(8.62f, 22.25f);
                    Add(8.62f, 20.64f);
                    Add(x, 20.64f);
                    break;
                case 4: // Aobashi's lift is west of the office threshold.
                    Add(8.55f, 27.8f);
                    Add(8.55f, 25.35f);
                    Add(x, 25.35f);
                    break;
                case 5: // Tokyo car 32 opens east into the main corridor.
                    Add(10.8f, -7.54f);
                    Add(13.5f, -7.54f);
                    Add(x, -1.05f);
                    break;
                default:
                    Add(x, -.72f);
                    break;
            }
            foreach (var tile in steps) Add(tile.x + .5f, tile.y + .5f);
            Chair = chair;
            if (chair == null)
            {
                Facing = Quaternion.LookRotation(End - points[^2]);
                return;
            }

            // The stored chair is tucked under the desk, already lined up
            // with this computer's keyboard. Leave space for the seated torso.
            ChairRest = chair.position;
            Facing = chair.rotation;
            var seat = ChairRest - chair.forward * .25f;
            Add(seat.x - origin.x, seat.z - origin.z);
        }

        void Add(float x, float z)
        {
            Vector3 point = origin + new Vector3(x, 0, z);
            float span = points.Count == 0 ? 0 : Vector3.Distance(End, point);
            if (points.Count > 0 && span < .001f) return;
            distances.Add((points.Count == 0 ? 0 : Length) + span);
            points.Add(point);
        }

        Vector3 At(float distance)
        {
            if (distance <= 0) return Start;
            if (distance >= Length) return End;
            int i = distances.BinarySearch(distance);
            if (i >= 0) return points[i];
            i = ~i;
            float t = (distance - distances[i - 1]) / (distances[i] - distances[i - 1]);
            return Vector3.Lerp(points[i - 1], points[i], t);
        }

        internal void Walk(Transform model, float distance, bool leaving)
        {
            // Smooth right-angle turns inside the current tile, preserving the
            // exact spawn and chair positions and the centre of each doorway.
            float radius = Mathf.Min(.34f, Mathf.Min(distance, Length - distance));
            Vector3 before = At(distance - radius);
            Vector3 after = At(distance + radius);
            Vector3 position = (before + 2 * At(distance) + after) * .25f;
            Vector3 tangent = radius > .001f ? after - before : At(distance + .26f) - At(distance - .26f);
            Quaternion travel = Quaternion.LookRotation(leaving ? -tangent : tangent);
            var turn = Mathf.SmoothStep(0, 1, (Length - distance) / .42f);
            model.SetPositionAndRotation(position, Quaternion.Slerp(Facing, travel, turn));
        }

        internal void PullOut(float fraction)
        {
            if (Chair != null)
                Chair.position = Vector3.Lerp(ChairRest, End - Chair.forward * .36f, fraction);
        }

        internal void PlaceChair(float pull)
        {
            if (Chair != null) Chair.position = End - Chair.forward * pull;
        }

        internal void ResetChair()
        {
            if (Chair != null) Chair.position = ChairRest;
        }
    }
}
