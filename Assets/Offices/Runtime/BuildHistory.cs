using System;
using System.Collections.Generic;

namespace MyMangaPublisher.Offices
{
    // One pair of inverse operations per committed gesture. Replays call the
    // same low-level mutations as the original edit, never the input handlers.
    public sealed class BuildHistory
    {
        readonly Stack<(Action undo, Action redo)> undo = new Stack<(Action, Action)>();
        readonly Stack<(Action undo, Action redo)> redo = new Stack<(Action, Action)>();

        internal BuildHistory() { }

        public int UndoCount => undo.Count;
        public int RedoCount => redo.Count;

        internal void Record(Action reverse, Action repeat)
        {
            undo.Push((reverse, repeat));
            redo.Clear();
        }

        public bool Undo()
        {
            if (undo.Count == 0) return false;
            var edit = undo.Peek();
            edit.undo();
            redo.Push(undo.Pop());
            return true;
        }

        public bool Redo()
        {
            if (redo.Count == 0) return false;
            var edit = redo.Peek();
            edit.redo();
            undo.Push(redo.Pop());
            return true;
        }
    }
}
