using System;
using System.Collections.Generic;

namespace MyMangaPublisher.Offices
{
    // Local edits stay independent. A transfer or a stair occupies one entry on
    // both floors and can only replay when it is next on both stacks.
    public sealed class BuildHistory
    {
        readonly struct Edit
        {
            public readonly Action Undo, Redo;
            public readonly BuildHistory Peer;
            public readonly decimal Charge;
            public Edit(Action undo, Action redo, BuildHistory peer, decimal charge)
            {
                Undo = undo;
                Redo = redo;
                Peer = peer;
                Charge = charge;
            }
        }

        readonly Stack<Edit> undo = new();
        readonly Stack<Edit> redo = new();
        int linkedRedos;

        readonly OfficeBuilding building;
        internal BuildHistory(OfficeBuilding building) => this.building = building;

        internal void Clear()
        {
            undo.Clear();
            redo.Clear();
            linkedRedos = 0;
        }
        public int UndoCount => undo.Count;
        public int RedoCount => redo.Count;
        public bool CanUndo => Ready(false);
        public bool CanRedo => Ready(true);

        internal void Record(Action reverse, Action repeat, BuildHistory peer = null)
        {
            ClearRedo();
            var charge = building?.AccountForEdit() ?? 0m;
            undo.Push(new Edit(reverse, repeat, peer, charge));
            if (peer == null) return;
            peer.ClearRedo();
            peer.undo.Push(new Edit(reverse, repeat, this, charge));
        }

        void ClearRedo()
        {
            if (linkedRedos == 0) { redo.Clear(); return; }
            // Starting a new branch invalidates subsequent edits that relied on the transfer.
            var discarded = redo.ToArray();
            redo.Clear();
            linkedRedos = 0;
            foreach (var edit in discarded)
                if (edit.Peer != null && edit.Peer.linkedRedos > 0) edit.Peer.ClearRedo();
        }

        bool Ready(bool forward)
        {
            var stack = forward ? redo : undo;
            if (stack.Count == 0) return false;
            var edit = stack.Peek();
            if (edit.Peer == null) return true;
            var other = forward ? edit.Peer.redo : edit.Peer.undo;
            return other.Count > 0 && ReferenceEquals(other.Peek().Undo, edit.Undo);
        }

        void Advance(bool forward)
        {
            var edit = (forward ? redo : undo).Pop();
            (forward ? undo : redo).Push(edit);
            if (edit.Peer != null) linkedRedos += forward ? -1 : 1;
        }

        bool Replay(bool forward)
        {
            if (!Ready(forward)) return false;
            var edit = (forward ? redo : undo).Peek();
            if (forward) edit.Redo();
            else edit.Undo();
            building?.Post(forward ? edit.Charge : -edit.Charge);
            Advance(forward);
            edit.Peer?.Advance(forward);
            return true;
        }

        public bool Undo() => Replay(false);
        public bool Redo() => Replay(true);
    }
}
