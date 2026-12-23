using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // One active trigger per menu. Sample before any IMGUI clipping or coordinate changes.
    internal sealed class HoverDropdown
    {
        internal const double DelaySeconds=.3;
        public bool IsOpen { get; private set; }
        public Rect Panel { get; private set; }
        Rect source;
        object owner;
        Vector2 pointer;
        double now, entered;
        int lastFrame;
        bool tracking;

        public void Begin(object context) =>
            Begin(context,Event.current.mousePosition,Time.unscaledTimeAsDouble,Time.frameCount);

        internal void Begin(object context,Vector2 position,double seconds,int frame)
        {
            pointer=position;
            now=seconds;
            if (!ReferenceEquals(context,owner) || frame>lastFrame+1 ||
                (tracking && !source.Contains(pointer) && !OverPanel(pointer))) Reset();
            owner=context;
            lastFrame=frame;
        }

        public void Reset()
        {
            IsOpen=tracking=false;
            owner=null;
            Panel=source=default;
        }

        // Include the narrow seam between the control and its pop-out, only while open.
        public bool OverPanel(Vector2 p)
        {
            if (!IsOpen) return false;
            if (Panel.Contains(p)) return true;
            if (p.y>=source.yMax && p.y<Panel.yMin)
                return p.x>=Mathf.Max(source.xMin,Panel.xMin) && p.x<Mathf.Min(source.xMax,Panel.xMax);
            if (p.x>=Panel.xMax && p.x<source.xMin)
                return p.y>=Mathf.Max(source.yMin,Panel.yMin) && p.y<Mathf.Min(source.yMax,Panel.yMax);
            return false;
        }

        public bool Show(Rect trigger,Rect panel,bool? hit=null,bool clicked=false)
        {
            if (tracking && trigger!=source && !clicked) return false;
            if (!clicked && !(hit ?? trigger.Contains(pointer)) && !OverPanel(pointer))
            {
                tracking=IsOpen=false;
                return false;
            }
            if (!tracking || trigger!=source)
            {
                source=trigger;
                entered=now;
                tracking=true;
            }
            Panel=panel;
            IsOpen=clicked || now>entered+DelaySeconds || IsOpen;
            return IsOpen;
        }
    }
}
