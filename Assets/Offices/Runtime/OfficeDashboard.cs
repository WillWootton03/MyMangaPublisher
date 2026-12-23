using System;
using System.Linq;
using MyMangaPublisher.Simulation;
using MyMangaPublisher.Gameplay;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        bool showWalls, folded;
        MangaTitle expanded;
        Vector2 trackerScroll;
        static readonly string[] DashboardActionNames={"Available roster","Manga and mangaka","Employees","Rival publishers","Build"};
        enum DashboardAction { Pool, Books, Team, Rivals, Build, Expand, Walls, CloseWalls }

        const float WheelScale = .75f;
        static Rect WheelButton(BuildMenuLayout b,DashboardAction key)
        {
            float s=b.Scale*WheelScale;
            float x=b.Width-91*s, y=b.Height-91*s;
            if (key==DashboardAction.Build) return new Rect(x-75*s,y-75*s,150*s,150*s);
            if (key>=DashboardAction.Expand) return new Rect(b.Width-62*s,b.Height-(key==DashboardAction.CloseWalls ? 326 : key==DashboardAction.Walls ? 271 : 216)*s,46*s,42*s);
            float angle=(203-34*(int)key)*Mathf.Deg2Rad;
            return new Rect(x+(110*Mathf.Cos(angle)-28)*s,y-(110*Mathf.Sin(angle)+28)*s,56*s,56*s);
        }

        static bool HitsDashboardAction(Rect r,DashboardAction key,Vector2 position) => key>=DashboardAction.Expand ?
            r.Contains(position) : (r.center-position).sqrMagnitude<=r.width*r.width*.25f;

        Rect BannerBounds(BuildMenuLayout b)
        {
            float w=Math.Min(408*b.Scale,b.Clock.x-303*b.Scale);
            return new Rect(Math.Min((b.Width-w)*.5f,b.Clock.x-w-10*b.Scale),10*b.Scale,w,72*b.Scale);
        }

        const float TrackerRow = 55;
        string expandedName;
        float expandedHeight;
        bool revealExpanded;

        float TrackerHeight(int count) => count==0 ? 49 : count*TrackerRow+(expanded==null ? 0 : expandedHeight);

        Rect TrackerBounds(BuildMenuLayout b)
        {
            float top=14*b.Scale;
            float height=(folded ? 48 : 58+TrackerHeight(office.World.Publishing.Active.Count))*b.Scale;
            return new Rect(14*b.Scale,top,267*b.Scale,Mathf.Min(height,b.Height*.75f-top));
        }

        bool CoversDashboard(BuildMenuLayout b,Vector2 point)
        {
            if (TrackerBounds(b).Contains(point) || BannerBounds(b).Contains(point) || hover.OverPanel(point)) return true;
            for (var k=DashboardAction.Pool;k<=(showWalls ? DashboardAction.CloseWalls : DashboardAction.Expand);k++)
                if (HitsDashboardAction(WheelButton(b,k),k,point)) return true;
            return false;
        }

        void DrawClosed()
        {
            hover.Begin(office.World);
            DrawCompanyBanner();
            DrawTracker();
            var year=office.World.Year;
            int unread=year?.UnreadPitches ?? 0;
            bool decision=office.World.Publishing.Pending!=null || !string.IsNullOrEmpty(year?.Data.notice);
            string hint=null;
            float unit=S*WheelScale;
            for (var key=DashboardAction.Pool;key<=(showWalls ? DashboardAction.CloseWalls : DashboardAction.Expand);key++)
            {
                Rect r=WheelButton(layout,key);
                bool hot=HitsDashboardAction(r,key,Event.current.mousePosition);
                bool big=key==DashboardAction.Build;
                bool highlighted=big || (key==DashboardAction.CloseWalls && office.ShowCloseWalls);
                float radius=key>=DashboardAction.Expand ? skin.Radius*S : r.width/2;
                Color fill=highlighted ? skin.Accent : key==DashboardAction.Expand ? skin.Tab : skin.Card;
                FramedBox(r,skin.Trim,hot ? skin.Hover : fill,2*S,radius);
                Color ink=hot ? skin.Ink : highlighted ? skin.AccentText : key==DashboardAction.Expand ? skin.Head : skin.Ink;
                var picture=Inset(r,(big ? 39 : key>=DashboardAction.Expand ? 10 : 13)*unit);
                if (key==DashboardAction.Build) skin.Symbol(picture,Icon.Hammer,ink);
                else if (key==DashboardAction.Expand) Chevron(picture,showWalls,ink);
                else if (key==DashboardAction.CloseWalls) skin.Symbol(picture,Icon.View,ink);
                else if (key==DashboardAction.Walls) skin.Symbol(picture,Icon.Walls,ink);
                else DrawBadge(picture,key,ink);
                if (key==DashboardAction.Books)
                {
                    InboxBadge(r,unread);
                    if (decision)
                    {
                        var marker=new Rect(r.xMax-12*S,r.yMax-14*S,15*S,15*S);
                        Box(marker,skin.Trim,8*S);
                        skin.BuildText(marker,"!",12*S,skin.Tab);
                    }
                }
                var label=new Rect(layout.Width-174*S-231*unit,r.center.y-17*S,174*S,34*S);
                if (hover.Show(r,label,hot)) hint=key==DashboardAction.CloseWalls ? office.CloseWallsLabel :
                    key==DashboardAction.Walls ? office.WallLabel : key==DashboardAction.Expand ? "Wall controls" : DashboardActionNames[(int)key];
                if (!RosterClick(r) || !hot) continue;
                hover.Reset();
                switch (key)
                {
                    case DashboardAction.Pool: OpenDirectory(RosterPool.Employees); break;
                    case DashboardAction.Books: OpenManga(); break;
                    case DashboardAction.Team: OpenDirectory(RosterPool.MyStaff); break;
                    case DashboardAction.Rivals: OpenDirectory(RosterPool.Publishers); break;
                    case DashboardAction.Build: office.ToggleBuildMenu(); break;
                    case DashboardAction.Expand: ToggleWallTools(); break;
                    case DashboardAction.Walls: office.ToggleWallHeight(); break;
                    case DashboardAction.CloseWalls: office.ToggleCloseWalls(); break;
                }
                return;
            }
            if (hint==null) return;
            var tooltip=hover.Panel;
            Box(tooltip,skin.Tab,4*S);
            skin.Text(Inset(tooltip,3*S),hint,15*S,skin.Head);
        }

        internal static string UnreadLabel(int n) => n<=1 ? "" : n>99 ? "99+" : n.ToString();

        void InboxBadge(Rect button,int count)
        {
            if (count<=0 || Event.current.type!=EventType.Repaint) return;
            float height=(count==1 ? 12 : 21)*S;
            float width=count>99 ? 34*S : count>=10 ? 26*S : height;
            var badge=new Rect(button.x-width*.35f,button.y-height*.15f,width,height);
            FramedBox(badge,skin.Paper,new Color32(190,39,36,255),S,height*.5f);
            if (count>1) skin.BuildText(badge,UnreadLabel(count),13*S,Color.white);
        }

        public void ToggleWallTools() => showWalls=!showWalls;

        void Chevron(Rect rect,bool down,Color ink)
        {
            var saved=GUI.matrix;
            if (down) GUIUtility.RotateAroundPivot(180,rect.center);
            skin.Symbol(rect,Icon.Up,ink);
            GUI.matrix=saved;
        }

        static void DrawBadge(Rect r,DashboardAction key,Color ink)
        {
            if (Event.current.type!=EventType.Repaint) return;
            float u=r.width/32;
            void Mark(float x,float y,float w,float h,float radius=0) =>
                Box(new Rect(r.x+x*u,r.y+y*u,w*u,h*u),ink,radius*u);
            void Person(float x,float y)
            {
                Mark(x+3,y,10,10,5);
                Mark(x,y+12,16,10,4);
            }
            switch (key)
            {
                case DashboardAction.Team: Person(0,7); Person(16,3); break;
                case DashboardAction.Pool: Person(2,5); Mark(19,13,12,3); Mark(23.5f,8.5f,3,12); break;
                case DashboardAction.Rivals:
                    Mark(1,28,30,2); Mark(4,2,2,27); Mark(4,2,14,2); Mark(17,2,2,27);
                    Mark(18,10,10,2); Mark(27,10,2,19);
                    for(int i=0;i<3;i++){ Mark(9,7+i*7,5,3); if(i>0) Mark(21,7+i*7,4,3); }
                    break;
                default:
                    Mark(1,5,2,22); Mark(29,5,2,22); Mark(15,7,2,22);
                    Mark(1,5,13,2); Mark(18,5,13,2); Mark(1,25,13,2); Mark(18,25,13,2);
                    Mark(6,11,6,2); Mark(20,11,6,2); Mark(6,16,6,2); Mark(20,16,6,2);
                    break;
            }
        }

        FirstYear displayedYear;
        int bannerWeek;
        float changedAt;
        long lastFunds;
        int lastFans;

        void DrawCompanyBanner()
        {
            if (Event.current.type!=EventType.Repaint) return;
            var game=office.World;
            var year=game.Year;
            var player=game.Player;
            var r=BannerBounds(layout);
            float sx=r.width/408;
            Rect At(int x,int y,int w,int h)=>new(r.x+x*sx,r.y+y*S,w*sx,h*S);
            Box(r,skin.Trim,skin.Radius*S);
            Box(Inset(r,S),skin.Paper,skin.Radius*S);
            skin.Banner(At(1,1,406,30));
            DrawBadge(At(15,3,24,24),DashboardAction.Books,skin.Trim);
            skin.Text(At(45,1,318,29),player.name,19*S,skin.Head);
            if (displayedYear!=year)
            {
                displayedYear=year;
                bannerWeek=year?.Week ?? 0;
                changedAt=float.NegativeInfinity;
            }
            if (year!=null && bannerWeek!=year.Week)
            {
                bannerWeek=year.Week;
                changedAt=Time.unscaledTime;
            }
            float elapsed=Time.unscaledTime-changedAt;
            var funds=At(3,32,200,38);
            var fans=At(205,32,200,38);
            skin.Text(At(5,31,196,17),"Funds",13*S,skin.Ink);
            skin.Text(At(207,31,196,17),"Fans",13*S,skin.Ink);
            var last=year?.Data.recent.LastOrDefault() ?? default;
            RollingValue(At(5,48,196,21),Cash(lastFunds),Cash(player.cashCents),last.funds,elapsed);
            RollingValue(At(207,48,196,21),lastFans.ToString("N0"),player.fans.ToString("N0"),last.fans,elapsed);
            if (elapsed>1)
            {
                lastFunds=player.cashCents;
                lastFans=player.fans;
            }
            if (year==null) return;
            var history=year.Data.recent;
            int n=Math.Min(3,history.Count);
            if (n==0) return;
            Rect History(Rect item) => new(item.center.x-138*S,item.yMax+3*S,276*S,(12+30*n)*S);
            bool money=hover.Show(funds,History(funds));
            if (!money && !hover.Show(fans,History(fans))) return;
            var panel=hover.Panel;
            Box(panel,skin.Trim,skin.Radius*S);
            Box(Inset(panel,S),skin.Paper,skin.Radius*S);
            for(int i=0;i<n;i++)
            {
                var change=history[history.Count-n+i];
                long value=money ? change.funds : change.fans;
                var rect=new Rect(panel.x+6*S,panel.y+(6+i*30)*S,264*S,30*S);
                string date=MonthNames[CalendarDate.MonthOfYear(change.week)-1]+"  W"+CalendarDate.WeekOfMonth(change.week);
                string formatted=(value>0 ? "+" : value<0 ? "−" : "")+(money ? Cash(Math.Abs(value)) : Math.Abs(value).ToString("N0"));
                Color ink=skin.Ink;
                if (value!=0)
                {
                    bool dark=skin.Paper.grayscale<.5f;
                    ink=value>0 ? (dark ? new Color32(106,229,146,255) : new Color32(24,114,59,255))
                                : (dark ? new Color32(255,142,130,255) : new Color32(174,50,41,255));
                    Box(Inset(rect,S),Color.Lerp(skin.Paper,ink,.13f),skin.Radius*S);
                }
                skin.Text(new Rect(rect.x+7*S,rect.y,116*S,rect.height),date,14*S,skin.Ink,false,TextAnchor.MiddleLeft);
                skin.Text(new Rect(rect.x+126*S,rect.y,131*S,rect.height),formatted,14*S,ink,true,TextAnchor.MiddleRight);
            }
        }

        void RollingValue(Rect area,string before,string after,long change,float elapsed)
        {
            if (change==0 || elapsed>=1)
            {
                skin.Text(area,after,17*S,skin.Ink,true);
                return;
            }
            var ink=Color.Lerp(change>0 ? new Color32(31,162,85,255) : new Color32(222,70,57,255),
                skin.Ink,Mathf.SmoothStep(0,1,elapsed));
            int count=Math.Max(before.Length,after.Length);
            float step=Math.Min(10*S,area.width/count);
            GUI.BeginGroup(area);
            try
            {
                for(int i=0;i<count;i++)
                {
                    string from=i<before.Length ? before[before.Length-i-1].ToString() : "";
                    string to=i<after.Length ? after[after.Length-i-1].ToString() : "";
                    float amount=Mathf.SmoothStep(0,1,(elapsed-.58f*i/count)/.35f);
                    float direction=change>0 ? -area.height : area.height;
                    var spot=new Rect(area.width/2+(after.Length*.5f-i-1)*step,0,step+S,area.height);
                    if(from!=to)
                    {
                        spot.y=amount*direction;
                        skin.Text(spot,from,17*S,ink,true);
                        spot.y-=direction;
                    }
                    skin.Text(spot,to,17*S,ink,true);
                }
            }
            finally { GUI.EndGroup(); }
        }

        void DrawTracker()
        {
            var titles=office.World.Publishing.Active;
            if (expanded!=null && (expanded.completed || !titles.Contains(expanded))) expanded=null;
            if (expanded!=null)
            {
                // Reserve room for a vertical scrollbar when measuring a long name.
                expandedName=skin.FitTitle(expanded.name,239*S-GUI.skin.verticalScrollbar.fixedWidth-4,16*S,true);
                expandedHeight=148+22*(1+expandedName.Count(c=>c=='\n'))+(expanded.secondTopic<0 ? 54 : 78);
            }
            var r=TrackerBounds(layout);
            var header=new Rect(r.x,r.y,r.width,48*S);
            Box(r,skin.Trim,skin.Radius*S);
            Box(Inset(r,S),Color.Lerp(skin.Paper,new Color(.3f,.72f,.35f),.16f),skin.Radius*S);
            Box(Inset(header,S),skin.Tab,skin.Radius*S);
            DrawBadge(new Rect(r.x+11*S,r.y+12*S,23*S,23*S),DashboardAction.Books,skin.Trim);
            skin.Text(new Rect(r.x+40*S,r.y,166*S,48*S),"Current Manga",18*S,skin.Head,false,TextAnchor.MiddleLeft);
            skin.Text(new Rect(r.xMax-60*S,r.y,29*S,48*S),titles.Count.ToString(),15*S,skin.Trim,true);
            Chevron(new Rect(r.xMax-26*S,r.y+16*S,16*S,16*S),folded,skin.Trim);
            if (RosterClick(header)) { folded=!folded; return; }
            if (folded) return;
            if (titles.Count==0)
            {
                if (DirButton(new Rect(r.x+8*S,header.yMax+8*S,r.width-16*S,40*S),"Open publishing",false,CanPublish)) TogglePublishing();
                return;
            }
            covers ??= Resources.Load<CoverLibrary>("CoverLibrary");
            var view=new Rect(r.x+6*S,header.yMax+5*S,r.width-12*S,r.height-header.height-10*S);
            float total=TrackerHeight(titles.Count)*S;
            bool scroll=total>view.height+.01f;
            float width=view.width;
            if (scroll)
            {
                var bar=GUI.skin.verticalScrollbar;
                width-=Mathf.Ceil(bar.fixedWidth+bar.margin.left)+2;
                trackerScroll.x=0;
                if (revealExpanded && expanded!=null)
                {
                    float top=0;
                    foreach(var title in titles)
                    {
                        if (title==expanded) break;
                        top+=TrackerRow*S;
                    }
                    float bottom=top+(TrackerRow+expandedHeight)*S;
                    trackerScroll.y=Mathf.Min(top,Mathf.Max(trackerScroll.y,bottom-view.height));
                }
                trackerScroll.y=Mathf.Clamp(trackerScroll.y,0,total-view.height);
                trackerScroll=GUI.BeginScrollView(view,trackerScroll,new Rect(0,0,width,total),false,true,GUIStyle.none,bar);
            }
            else
            {
                trackerScroll=Vector2.zero;
                GUI.BeginGroup(view);
            }
            revealExpanded=false;
            try
            {
                float y=0;
                foreach(var t in titles)
                {
                    bool open=expanded==t;
                    float h=(TrackerRow+(open ? expandedHeight : 0))*S;
                    if (y+h<trackerScroll.y || y>trackerScroll.y+view.height) { y+=h; continue; }
                    Rect At(float x,float top,float w,float height)=>new(x*S,y+top*S,w*S,height*S);
                    float w=width/S;
                    var row=At(0,0,w,49);
                    Box(At(0,0,w,h/S-5),skin.Card,skin.Radius*S);
                    if (open || Hot(row)) Box(row,skin.Hover,skin.Radius*S);
                    PrepareCover(t);
                    DrawCover(At(6,5,26,39),t.cover,t.name,false);
                    if (Event.current.type==EventType.Repaint)
                    {
                        var name=At(39,0,w-116,49);
                        skin.Text(name,skin.FitTitle(t.name,name.width,16*S,false),16*S,skin.Ink,false,TextAnchor.MiddleLeft);
                    }
                    Box(At(w-71,10,1,29),skin.Edge);
                    skin.Text(At(w-66,0,43,49),t.scores.Count==0 ? "—" : t.scores[^1]+"%",15*S,skin.Ink,true);
                    Chevron(At(w-20,19,12,12),!open,skin.Ink);
                    Box(At(40,43,w-51,3),skin.Edge);
                    if (office.World.Publishing.CurrentTick>0 && t.ticksUsed>0 && t.budget>0)
                        Box(At(40,43,(w-51)*Mathf.Clamp01((float)t.ticksUsed/t.budget),3),new Color32(37,165,97,255));
                    if(RosterClick(row))
                    {
                        expanded=open ? null : t;
                        revealExpanded=!open;
                        return;
                    }
                    if(open)
                    {
                        var l=t.ledger;
                        float extra=expandedHeight-148;
                        float nameH=extra-(t.secondTopic<0 ? 54 : 78);
                        skin.Text(At(8,52,w-16,nameH),expandedName,16*S,skin.Ink,false,TextAnchor.MiddleLeft);
                        void Detail(float top,string label,string value)
                        {
                            skin.Text(At(8,top,54,23),label,13*S,skin.Ink,false,TextAnchor.MiddleLeft,false);
                            skin.Text(At(65,top,w-73,23),value,14*S,skin.Ink,false,TextAnchor.MiddleRight);
                        }
                        Detail(52+nameH,"Genre",t.genre.ToString());
                        Detail(76+nameH,"Topic",StoryRules.Topics[t.topic]);
                        if (t.secondTopic>=0) Detail(100+nameH,"Topic 2",StoryRules.Topics[t.secondTopic]);
                        Box(At(8,48+extra,w-16,1),skin.Edge);
                        void Count(int i,string label,long value)
                        {
                            skin.Text(At(8,52+extra+i*24,w-89,23),label,13*S,skin.Ink,false,TextAnchor.MiddleLeft,false);
                            skin.Text(At(w-81,52+extra+i*24,73,23),value.ToString("N0"),14*S,skin.Ink,true,TextAnchor.MiddleRight);
                        }
                        Count(0,"Series fans",l?.seriesFans ?? 0);
                        Count(1,"Total fans gained",l?.grossFans ?? 0);
                        Count(2,"Last chapter gained",l?.lastGain ?? 0);
                        Count(3,"Publisher fans credited",l==null ? 0 : System.Linq.Enumerable.Sum(l.credit));
                        if (DirButton(At(7,153+extra,w-14,37),"View manga")) { OpenManga(t); return; }
                    }
                    y+=h;
                }
            }
            finally
            {
                if (scroll) GUI.EndScrollView();
                else GUI.EndGroup();
            }
        }

        public void OpenManga(MangaTitle title=null)
        {
            if (!CanPublish) { OpenDirectory(RosterPool.Mangaka); return; }
            if (RosterOpen) ToggleRoster(false);
            if (!PublishingOpen) TogglePublishing();
            yearTab=0;
            var target=title ?? desk.Pending ?? selectedTitle;
            if (target==null && desk.Catalog.Count>0) target=desk.Catalog[0];
            if (target!=null) SelectTitle(target);
        }
    }
}

