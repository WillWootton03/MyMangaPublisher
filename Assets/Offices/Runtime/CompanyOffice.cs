using System;
using System.Collections.Generic;
using System.Linq;
using MyMangaPublisher.Gameplay;
using MyMangaPublisher.Simulation;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public sealed partial class OfficeGridPreview
    {
        void PostBuildEdit(decimal charge)
        {
            long cents = (long)decimal.Round(charge * 100, 0, MidpointRounding.AwayFromZero);
            World?.Year?.BuildingCost(cents, (long)(Building.AssetCost * 60));
            // One credit covers the entire sale or placement refund, including attachments.
            if (cents < 0) Sound?.PlayEffect("Sell Item_Room");
        }

        readonly List<PlacedItem> desks=new();
        internal IEnumerable<string> Seats(Role role)
        {
            foreach (var d in desks)
            {
                var type = d.Owner.RoomTypeAt(d.Placement.Area.min);
                if (type != (role == Role.Researcher ? BuildRoom.Research : BuildRoom.Office)) continue;
                if (role==Role.Marketer)
                {
                    var room=d.Owner.RoomAt(d.Placement.Area.min);
                    bool phone=false,fax=false;
                    foreach (var piece in levels[d.Owner.FloorIndex].Models.Keys)
                    {
                        if (piece.Owner!=d.Owner || d.Owner.RoomAt(piece.Placement.Area.min)!=room) continue;
                        string name=piece.AssetId?.ToLowerInvariant() ?? "";
                        phone|=name.Contains("phone");
                        fax|=name.Contains("fax");
                    }
                    if (!phone || !fax) continue;
                }
                yield return d.Id.ToString("N");
            }
        }

        internal void SyncStations()
        {
            if (levels==null || World?.Year==null) return;
            World.Year.BuildingCost(0,(long)(Building.AssetCost*60));
            desks.Clear();
            foreach (var level in levels)
                foreach (var d in level.Models.Keys)
                    if (RoomInspection.CompleteDesk(d) && level.Inspect(d.Placement.Area.min)?.Ready == true &&
                        level.Routes.Approach(d.ConnectedChair, out _, out _))
                        desks.Add(d);
            var employees=World.Employees.Values.Where(e=>e.employer==World.Player.id).OrderBy(e=>e.RosterOrder).ToList();
            var occupied=new HashSet<string>();
            foreach (var e in employees)
                if (string.IsNullOrEmpty(e.station) || !Seats(e.role).Contains(e.station) || !occupied.Add(e.station)) e.station=null;
            foreach (var e in employees)
                if (string.IsNullOrEmpty(e.station))
                    e.station=Seats(e.role).FirstOrDefault(id=>occupied.Add(id));
            SyncEmployees(employees);
        }

        internal void StarterOffice(BuildCatalogue catalogue)
        {
            var grid=Building[0];
            if (grid.Width<10 || grid.Depth<10 || grid.AssetCost!=0) return;
            var origin=new Vector2Int(grid.Width-6,grid.Depth-6);
            if (!grid.InstallStarterOffice(new RectInt(origin,new Vector2Int(6,6)), district?.Entrance)) return;
            var tile=origin+new Vector2Int(2,3);
            foreach (var kind in new[]{FurnitureKind.Desk,FurnitureKind.Chair,FurnitureKind.Computer})
            {
                var tool=kind==FurnitureKind.Desk ? BuildTool.Desk : kind==FurnitureKind.Chair ? BuildTool.Chair : BuildTool.Computer;
                var entry=Array.Find(catalogue.items,x=>x.tool==tool && x.ModelAt(0)!=null);
                if (entry==null || !grid.TryPlace(entry.ModelAt(0).name,0,
                    new FloorPlacement(tile,entry.SizeAt(0)),out _,kind))
                    Debug.LogWarning("Could not place starter "+kind+". Complete the workstation in Build.");
            }
            SyncStations();
        }

        string checkpoint;
        int checkpointWeek,checkpointStep;
        double checkpointFraction;
        OfficePhase checkpointPhase;
        internal bool HasCheckpoint => !string.IsNullOrEmpty(checkpoint);
        internal void SaveCompany()
        {
            checkpoint=JsonUtility.ToJson(World.Capture());
            checkpointWeek=Clock.AbsoluteWeek;
            checkpointStep=Clock.WorkStep;
            checkpointFraction=Clock.PositionFraction;
            checkpointPhase=Clock.Phase;
        }

        internal void LoadCompany()
        {
            if (HasCheckpoint) WithLoadingScreen(RestoreCheckpoint);
        }

        void RestoreCheckpoint()
        {
            var restored=GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(checkpoint));
            Clock.RestorePosition(checkpointWeek,checkpointStep,checkpointFraction,checkpointPhase);
            ClearEmployees();
            World=restored;
            menu.ForgetPublishingRoster();
            SyncStations();
            menu.TogglePublishing();
        }
    }
}
