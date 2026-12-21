using System;
using System.Collections.Generic;
using System.Linq;
using MyMangaPublisher.Gameplay;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    public sealed partial class OfficeGridPreview
    {
        decimal trackedCost;
        readonly List<PlacedItem> desks=new();
        internal IEnumerable<string> Seats(Role role)
        {
            foreach (var d in desks)
            {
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
            var total=Building.AssetCost;
            World.Year.BuildingCost((long)((total-trackedCost)*100),(long)(total*60));
            trackedCost=total;
            desks.Clear();
            foreach (var level in levels)
                foreach (var d in level.Models.Keys)
                    if (d.Kind==FurnitureKind.Desk && d.ConnectedChair!=null && d.ConnectedComputer!=null &&
                        level.Grid.RoomAt(d.Placement.Area.min).DoorCount>0) desks.Add(d);
            var employees=World.Employees.Values.Where(e=>e.employer==World.Player.id).OrderBy(e=>e.RosterOrder).ToList();
            var occupied=new HashSet<string>();
            foreach (var e in employees)
                if (string.IsNullOrEmpty(e.station) || !Seats(e.role).Contains(e.station) || !occupied.Add(e.station)) e.station=null;
            foreach (var e in employees)
                if (string.IsNullOrEmpty(e.station))
                    e.station=Seats(e.role).FirstOrDefault(id=>occupied.Add(id));
        }

        internal void StarterOffice(BuildCatalogue catalogue)
        {
            var grid=Building[0];
            if (grid.Width<10 || grid.Depth<10 || grid.AssetCost!=0) return;
            var origin=new Vector2Int(grid.Width/2-2,grid.Depth/2-2);
            if (!grid.TryEditRoom(new RectInt(origin,new Vector2Int(6,6)))) return;
            grid.TryEditDoor(new WallFace(origin+Vector2Int.right,true,true));
            var tile=origin+new Vector2Int(2,3);
            foreach (var kind in new[]{FurnitureKind.Desk,FurnitureKind.Chair,FurnitureKind.Computer})
            {
                var tool=kind==FurnitureKind.Desk ? BuildTool.Desk : kind==FurnitureKind.Chair ? BuildTool.Chair : BuildTool.Computer;
                var entry=Array.Find(catalogue.items,x=>x.tool==tool && x.ModelAt(0)!=null);
                if (entry==null || !grid.TryPlace(entry.ModelAt(0).name,entry.price,
                    new FloorPlacement(tile,entry.SizeAt(0)),out _,kind))
                    Debug.LogWarning("Could not place starter "+kind+". Complete the workstation in Build.");
            }
            trackedCost=Building.AssetCost;
            SyncStations();
        }

        string checkpoint;
        int checkpointWeek,checkpointStep;
        double checkpointFraction;
        internal bool HasCheckpoint => !string.IsNullOrEmpty(checkpoint);
        internal void SaveCompany()
        {
            checkpoint=JsonUtility.ToJson(World.Capture());
            checkpointWeek=Clock.AbsoluteWeek;
            checkpointStep=Clock.WorkStep;
            checkpointFraction=Clock.ElapsedStepFraction;
        }

        internal void LoadCompany()
        {
            if (!HasCheckpoint) return;
            var restored=GameState.Restore(JsonUtility.FromJson<RosterSnapshot>(checkpoint));
            Clock.RestorePosition(checkpointWeek,checkpointStep,checkpointFraction);
            World=restored;
            menu.ForgetPublishingRoster();
            SyncStations();
            menu.TogglePublishing();
        }
    }
}
