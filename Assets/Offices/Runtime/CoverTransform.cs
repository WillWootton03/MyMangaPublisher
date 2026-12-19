using MyMangaPublisher.Gameplay;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Capture one gesture in the layer's original axes. Mirroring changes the art, not its box.
    public sealed class CoverTransform
    {
        public enum Tool { None, Move, Width, Height, Scale, Rotate }
        public Tool Active { get; private set; }
        CoverLayer target;
        Vector2 start, center, size, side;
        float angle;

        public static Vector2 Center(CoverLayer item) => new(item.x+item.w/2,item.y+item.h/2);

        static Vector2 Rotate(Vector2 delta, float degrees) =>
            Quaternion.Euler(0,0,degrees)*delta;

        public static Vector2 Handle(CoverLayer item, int x, int y) =>
            Center(item)+Rotate(new Vector2(x*item.w,y*item.h)*.5f,item.rot);

        static Vector2 Local(CoverLayer item, Vector2 point) =>
            Rotate(point-Center(item),-item.rot);

        public static bool Contains(CoverLayer item, Vector2 point)
        {
            Vector2 p = Local(item,point);
            return Mathf.Abs(p.x)<=item.w/2 && Mathf.Abs(p.y)<=item.h/2;
        }

        // Distances are measured in screen pixels so the handles stay usable as the UI scales.
        public static Tool Hit(CoverLayer item, Vector2 point, float pixelsPerUnit)
        {
            Vector2 p = Local(item,point);
            float dx = (Mathf.Abs(p.x)-item.w/2)*pixelsPerUnit;
            float dy = (Mathf.Abs(p.y)-item.h/2)*pixelsPerUnit;
            float edgeX = Mathf.Min(6,item.w*pixelsPerUnit*.25f);
            float edgeY = Mathf.Min(6,item.h*pixelsPerUnit*.25f);
            bool nearX = dx>=-edgeX && dx<=4, nearY = dy>=-edgeY && dy<=4;
            if (nearX && nearY) return Tool.Scale;
            if ((dx>0 || dy>0) && dx>=-edgeX && dy>=-edgeY && dx*dx+dy*dy<=22*22)
                return Tool.Rotate;
            if (nearX && dy<=0) return Tool.Width;
            if (nearY && dx<=0) return Tool.Height;
            return dx<=0 && dy<=0 ? Tool.Move : Tool.None;
        }

        public void Begin(CoverLayer item, Vector2 point, Tool tool)
        {
            target = item;
            Active = tool;
            start = point;
            center = Center(item);
            size = new Vector2(item.w,item.h);
            angle = item.rot;
            Vector2 local = Local(item,point);
            side = new Vector2(Mathf.Sign(local.x),Mathf.Sign(local.y));
        }

        public void End()
        {
            Active = Tool.None;
            target = null;
        }

        public void Drag(Vector2 point)
        {
            if (Active==Tool.None) return;
            if (Active==Tool.Rotate)
            {
                target.rot = angle+Vector2.SignedAngle(start-center,point-center);
                return;
            }
            if (Active==Tool.Move)
            {
                Vector2 position = center-size/2+(point-start);
                target.x = Mathf.Clamp(position.x,24-size.x,576);
                target.y = Mathf.Clamp(position.y,24-size.y,876);
                return;
            }

            Vector2 delta = Vector2.Scale(Rotate(point-start,-angle),side);
            Vector2 next = size;
            if (Active==Tool.Scale)
            {
                // Project the drag onto the original diagonal. Keep the opposite corner fixed.
                float ratio = 1+Vector2.Dot(delta,size)/size.sqrMagnitude;
                float largest = Mathf.Max(size.x,size.y);
                next = size*Mathf.Clamp(ratio,Mathf.Min(1,30/largest),1400/largest);
            }
            else if (Active==Tool.Width) next.x = Mathf.Clamp(size.x+delta.x,Mathf.Min(20,size.x),1400);
            else next.y = Mathf.Clamp(size.y+delta.y,Mathf.Min(20,size.y),1400);
            Vector2 shifted = center+Rotate(Vector2.Scale(next-size,side)*.5f,angle);
            target.w = next.x;
            target.h = next.y;
            target.x = shifted.x-next.x/2;
            target.y = shifted.y-next.y/2;
        }
    }
}
