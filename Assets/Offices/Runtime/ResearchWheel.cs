using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using MyMangaPublisher.Gameplay;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        const float HubRadius=32, NodeRadius=16, TierSpacing=44;
        const float WheelWidth=569, WheelHeight=572;
        static float ResearchFit => Mathf.Min(1,(Mathf.Min(WheelWidth,WheelHeight)-4)/(2*Wheel.Extent));
        static float MaxWheelZoom => Mathf.Max(2.5f,Mathf.Ceil(4/ResearchFit)/4);

        // Project keys are shared with FirstYear.
        internal sealed class ResearchNode
        {
            public readonly string track;
            public readonly int tier;
            public readonly Icon glyph;
            public readonly Vector2 position;
            readonly int first;

            public ResearchNode(string name,int level,Icon icon,Vector2 position=default,int firstTier=0)
            {
                track=name;
                tier=level;
                glyph=icon;
                this.position=position;
                first=firstTier==0 ? level : firstTier;
            }

            public int Options => track switch { "Topics"=>StoryRules.Topics.Count, "Genres" or "Analysis"=>6, _=>1 };
            public string Option(int i) => track switch
            {
                "Topics"=>StoryRules.Topics[i], "Genres"=>((Genre)i).ToString(), "Analysis"=>((ArcKind)i).ToString(),
                "Whole title"=>"Full manga", "Second topic"=>"Secondary topic", _=>track
            };
            public string Key(int i) => track switch
            {
                "Topics"=>"Topic "+Option(i), "Genres"=>"Genre "+Option(i), "Analysis"=>"Analysis "+Option(i), _=>track
            };

            public int Level(FirstYear y,int option)
            {
                var d=y.Data;
                bool done=track switch
                {
                    "Genres"=>y.Known((Genre)option), "Topics"=>y.Known(option),
                    "Second topic"=>d.secondTopics, "Chapter deals"=>d.chapterDeals, "Per arc"=>d.arcs,
                    "Salary"=>d.salary,"Whole title"=>d.whole,"Self-publish"=>d.selfPublishing,
                    "Two-year bank loans"=>d.twoYearLoans,"Five-year bank loans"=>d.fiveYearLoans,
                    _=>false
                };
                if (done) return tier;
                if (track=="Analysis") return y.Analysis((ArcKind)option);
                return Math.Max(first-1,y.ResearchLevel(track));
            }

            public bool Available(FirstYear y,int i) => Level(y,i)==tier-1 && y.ProjectCost(Key(i)).rp>0;
            public string Description => track switch
            {
                "Topics"=>"Unlock another topic for future titles.",
                "Genres"=>"Unlock another genre for future titles.",
                "Analysis"=>"Improve chapter length guidance for one arc type.",
                "Office equipment"=>"Upgrade office equipment for "+(1980+10*(tier-1))+".",
                "Contract costs"=>$"Reduce contract costs by {tier*2}% (total).",
                "Loan interest"=>$"Reduce the locked bank rate by {tier*5}% (total).",
                "Talent network"=>$"{tier*10}% chance to compare two mangaka for the same pitch.",
                "Assistants"=>$"Increase manga production points by {tier*3}% (total).",
                "Second topic"=>"Allow a second topic for new titles.",
                "Chapter deals"=>"Unlock chapter contracts after publishing a one-shot.",
                "Recruitment"=>"Increase the number of applicants per listing.",
                "Self-publish"=>"Sell standalone chapters.",
                "Two-year bank loans" or "Five-year bank loans"=>"Unlock a longer repayment term in Finance.",
                "Per arc" or "Salary" or "Whole title"=>"Unlock this contract type for future agreements.",
                _=>"Research "+track+"."
            };
        }

        // A branch can repeat an upgrade over a range, or have a different project per tier.
        // Keep each category together. The tier labels sit between the first two branches.
        internal sealed class ResearchBranch
        {
            public readonly string section;
            public readonly Icon glyph;
            public readonly int first;
            public readonly string[] projects;
            public int Last => first+projects.Length-1;

            public ResearchBranch(string section,Icon glyph,int first,params string[] projects)
            {
                if(first<1 || projects.Length==0) throw new ArgumentException("A branch needs a positive tier and at least one project.");
                this.section=section;
                this.glyph=glyph;
                this.first=first;
                this.projects=projects;
            }
            public ResearchBranch(string section,Icon glyph,int first,int last,string project)
                : this(section,glyph,first,Enumerable.Repeat(project,last-first+1).ToArray()) {}
        }

        internal static readonly ResearchBranch[] ResearchBranches={
            new("Genres & topics",Icon.Nib,1,"Topics","Second topic"),
            new("Genres & topics",Icon.View,1,"Genres"),
            new("Story arcs",Icon.Roller,1,3,"Analysis"),
            new("Office",Icon.Hammer,2,5,"Office equipment"),
            new("Business",Icon.Box,1,5,"Contract costs"),
            new("Business",Icon.Room,1,5,"Loan interest"),
            new("Staff",Icon.Chair,1,5,"Talent network"),
            new("Staff",Icon.Up,2,4,"Recruitment"),
            new("Production",Icon.Move,1,5,"Assistants")
        };

        // Calculate once from the catalog, never per GUI event. Angles are in radians.
        internal sealed class ResearchLayout
        {
            public readonly ResearchNode[] nodes;
            public readonly Vector2[] ends;
            public readonly (string label,Vector2 divider,Vector2 caption,float halfWidth)[] sectors;
            public readonly int tiers;
            readonly float inner;
            public float TierRadius(int tier) => inner+(tier-1)*TierSpacing;
            public float RingRadius(int tier) => TierRadius(tier)+TierSpacing/2;
            public float Outer => RingRadius(tiers);
            public float Extent => Outer+20;
            public static Vector2 Direction(float angle) => new(Mathf.Cos(angle),Mathf.Sin(angle));

            public ResearchLayout(IEnumerable<ResearchBranch> catalog)
            {
                var branches=catalog.GroupBy(b=>b.section).SelectMany(group=>group).ToArray();
                tiers=branches.Max(b=>b.Last);
                var widths=new float[branches.Length];
                const float turn=2*Mathf.PI;
                float gutter,spare;
                // Reserve the tier text and an arc wide enough for each branch at its
                // smallest radius. Grow the inner ring until everything fits in a turn.
                inner=64;
                while(true)
                {
                    gutter=Mathf.Asin(26/inner);
                    spare=turn-2*gutter;
                    for(int i=0;i<branches.Length;i++)
                    {
                        widths[i]=2*Mathf.Asin((NodeRadius+4)/TierRadius(branches[i].first));
                        spare-=widths[i];
                    }
                    if(spare>=0) break;
                    inner++;
                }
                spare/=branches.Length;
                float edge=-Mathf.PI/2-gutter-widths[0]-spare;
                var items=new List<ResearchNode>();
                var sections=new List<(string label,float start)>();
                ends=new Vector2[branches.Length];
                float start=edge;
                for(int i=0;i<branches.Length;i++)
                {
                    var b=branches[i];
                    if(i==1) edge+=2*gutter;
                    float width=widths[i]+spare;
                    var direction=Direction(edge+width/2);
                    ends[i]=direction*TierRadius(b.Last);
                    int first=b.first;
                    for(int tier=b.first;tier<=b.Last;tier++)
                    {
                        var project=b.projects[tier-b.first];
                        if(tier>b.first && project!=b.projects[tier-b.first-1]) first=tier;
                        items.Add(new ResearchNode(project,tier,b.glyph,direction*TierRadius(tier),first));
                    }
                    edge+=width;
                    if(i==branches.Length-1 || b.section!=branches[i+1].section)
                    {
                        sections.Add((b.section,start));
                        start=edge;
                    }
                }
                nodes=items.ToArray();
                // Spread captions around the rim in section order. Push each text box
                // outside the circle while keeping it horizontal and inside the card.
                sectors=new (string,Vector2,Vector2,float)[sections.Count];
                for(int i=0;i<sections.Count;i++)
                {
                    var section=sections[i];
                    var d=Direction(i*turn/sections.Count-Mathf.PI/2);
                    float half=Mathf.Min(62,section.label.Length*4.6f,Outer*turn/sections.Count*.45f);
                    float x=Mathf.Min(Mathf.Abs(d.x)*(Outer+11),Extent-half);
                    float near=Mathf.Clamp(x-half,0,Outer);
                    float y=Mathf.Sqrt(Outer*Outer-near*near)+11;
                    var caption=new Vector2(Mathf.Sign(d.x)*x,Mathf.Sign(d.y)*y);
                    sectors[i]=(section.label,Direction(section.start),caption,half);
                }
            }
        }

        static readonly ResearchLayout Wheel=new(ResearchBranches);
        static readonly ResearchNode[] WheelNodes=Wheel.nodes;
        static readonly string[] BusinessProjects={"Chapter deals","Per arc","Salary","Whole title",
            "Self-publish","Two-year bank loans","Five-year bank loans"};
        float researchZoom=1;
        Vector2 researchPan;
        bool panning;
        ResearchNode researchChoice,researchFocus;
        int researchIndex;
        float ResearchFraction(FirstYear year) => year.Data.researchTotal<=0 ? 0 :
            Mathf.Clamp01(1-(float)year.Data.researchLeft/year.Data.researchTotal);

        static void Spoke(Vector2 a,Vector2 b,Color color,float thickness)
        {
            if(Event.current.type!=EventType.Repaint) return;
            var old=GUI.matrix;
            Vector2 v=b-a;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(v.y,v.x)*Mathf.Rad2Deg,a);
            Box(new Rect(a.x,a.y-thickness/2,v.magnitude,thickness),color);
            GUI.matrix=old;
        }

        void PickResearch(FirstYear year,ResearchNode node)
        {
            researchFocus=researchChoice=node;
            researchIndex=0;
            for(int i=0;i<node.Options;i++)
                if(node.Available(year,i)) { researchIndex=i; break; }
        }

        void Bubble(Rect r,Icon icon,Color border,float fraction,bool locked)
        {
            if (Event.current.type!=EventType.Repaint) return;
            // Snap both circles together so fractional UI scales keep an even outline.
            float diameter=Mathf.Round(r.width);
            r=new Rect(Mathf.Round(r.x),Mathf.Round(r.y),diameter,diameter);
            var center=Inset(r,Mathf.Max(1,Mathf.Round(2*S)));
            Box(r,border,diameter/2);
            Box(center,locked ? Color.Lerp(skin.Card,skin.Edge,.22f) : skin.Paper,center.width/2);
            if(fraction>0)
            {
                // Clip a full circle from below so that the fill follows the round edge.
                float top=center.height*(1-fraction);
                GUI.BeginGroup(new Rect(center.x,center.y+top,center.width,center.height-top));
                Box(new Rect(0,-top,center.width,center.height),new Color32(104,187,134,255),center.width/2);
                GUI.EndGroup();
            }
            skin.Symbol(Inset(r,r.width*.25f),fraction>=1 ? Icon.Check : locked ? Icon.Lock : icon,skin.Ink);
        }

        void DrawWheel(FirstYear year)
        {
            var area=Dir(24,24,WheelWidth,WheelHeight);
            var viewport=Inset(area,2*S);
            Box(area,skin.Edge,skin.Radius*S);
            Box(Inset(area,S),skin.Card,skin.Radius*S);
            var ev=Event.current;
            if (Hot(area) && ev.type==EventType.ScrollWheel)
            {
                researchZoom=Mathf.Clamp(researchZoom-ev.delta.y*.08f,1,MaxWheelZoom);
                ev.Use();
            }
            if (ev.type==EventType.MouseUp) panning=false;
            if (panning && ev.type==EventType.MouseDrag) { researchPan+=ev.delta/S; ev.Use(); }
            var limit=viewport.size*((researchZoom-1)/(2*S));
            researchPan.x=Mathf.Clamp(researchPan.x,-limit.x,limit.x);
            researchPan.y=Mathf.Clamp(researchPan.y,-limit.y,limit.y);
            GUI.BeginGroup(viewport);
            try
            {
                float u=S*researchZoom*ResearchFit;
                var center=viewport.size*.5f+researchPan*S;
                bool inside=new Rect(Vector2.zero,viewport.size).Contains(ev.mousePosition);
                Rect Circle(Vector2 c,float radius) => new(c.x-radius,c.y-radius,2*radius,2*radius);
                Color divider=Color.Lerp(skin.Ink,skin.Paper,.73f);
                for(int i=Wheel.tiers;i>=1;i--)
                {
                    float radius=Wheel.RingRadius(i)*u;
                    var ring=Circle(center,radius);
                    FramedBox(ring,divider,i%2==1 ? skin.Paper : skin.Card,S,radius);
                }
                foreach(var sector in Wheel.sectors)
                {
                    var side=sector.divider*u;
                    Spoke(center+side*HubRadius,center+side*Wheel.Outer,divider,Mathf.Max(1,S));
                    var c=center+sector.caption*u;
                    float half=sector.halfWidth*u;
                    skin.Text(new Rect(c.x-half,c.y-9*u,2*half,18*u),sector.label,13*u,skin.Ink);
                }
                for(int i=1;i<=Wheel.tiers;i++)
                    skin.Text(new Rect(center.x-24*u,center.y-(Wheel.TierRadius(i)+9)*u,48*u,18*u),"Tier "+i,12*u,skin.Ink);
                foreach(var end in Wheel.ends)
                    Spoke(center,center+end*u,Color.Lerp(skin.Trim,skin.Edge,.45f),2*S);
                Box(Circle(center,HubRadius*u),skin.Tab,HubRadius*u);
                DrawBadge(Circle(center,16*u),DashboardAction.Books,skin.Trim);
                foreach(var node in WheelNodes)
                {
                    var rect=Circle(center+node.position*u,NodeRadius*u);
                    int incomplete=0;
                    bool enabled=false,active=false;
                    for(int i=0;i<node.Options;i++)
                    {
                        int level=node.Level(year,i);
                        if (level>=node.tier) continue;
                        incomplete++;
                        if (level!=node.tier-1) continue;
                        if (year.Data.project==node.Key(i)) active=true;
                        if (!enabled && node.Available(year,i)) enabled=true;
                    }
                    // Adjacent square corners can meet on a dense tier. Only the disc is clickable.
                    bool over=inside && (ev.mousePosition-rect.center).sqrMagnitude<=rect.width*rect.width*.25f;
                    if(over) researchFocus=node;
                    Bubble(rect,node.glyph,active || researchFocus==node ? skin.Accent : skin.Edge,
                        active ? ResearchFraction(year) : incomplete==0 ? 1 : 0,!enabled && !active && incomplete>0);
                    if (RosterClick(over ? rect : default)) { PickResearch(year,node); return; }
                }
                if (inside && ev.type==EventType.MouseDown && ev.button==0)
                {
                    panning=true; ev.Use();
                }
            }
            finally { GUI.EndGroup(); }
        }

        void ProjectsPanel(FirstYear year)
        {
            DrawWheel(year);
            PanelCard(606,24,410,115);
            string current=year.Data.project;
            float pct=ResearchFraction(year);
            Bubble(Dir(621,42,72,72),Icon.Nib,skin.Trim,pct,false);
            Line(710,37,291,string.IsNullOrEmpty(current) ? "Research" : current,19,true);
            Line(710,70,290,string.IsNullOrEmpty(current) ? "Choose a research project." : $"{pct:P0}    {year.Data.researchLeft:N1} RP remaining",15);
            Line(710,99,290,"Staff a research desk to earn RP.",14);
            if (YearButton(606,149,68,"−",researchZoom>1)) researchZoom=Mathf.Max(1,researchZoom-.25f);
            if (YearButton(681,149,253,$"Reset view    {researchZoom:P0}")) { researchZoom=1; researchPan=Vector2.zero; }
            if (YearButton(941,149,75,"+",researchZoom<MaxWheelZoom)) researchZoom=Mathf.Min(MaxWheelZoom,researchZoom+.25f);
            var focusNode=researchFocus ?? WheelNodes[0];
            Line(610,196,401,(focusNode.Options>1 ? focusNode.track : focusNode.Option(0))+"    Tier "+focusNode.tier,17,true);
            Line(610,225,401,focusNode.Description,14);
            Line(610,265,401,"Agreements and financing",17,true);
            for(int i=0;i<BusinessProjects.Length;i++)
            {
                string project=BusinessProjects[i];
                var label=project=="Whole title" ? "Full manga" : project;
                if(YearButton(607+i%2*207,300+i/2*44,200,label))
                {
                    int tier=i switch { 0=>1,2=>3,3 or 6=>4,_=>2 };
                    PickResearch(year,new ResearchNode(project,tier,Icon.Nib));
                    return;
                }
            }
        }

        void DrawResearchDialog(FirstYear year)
        {
            if (ClickedOutside(Dir(98,22,844,529))) { DismissPublishingLayer(); return; }
            var node=researchChoice;
            if (Event.current.type==EventType.Repaint)
            {
                var oldFocus=researchFocus;
                bool wasEnabled=GUI.enabled;
                GUI.enabled=false;
                try { ProjectsPanel(year); }
                finally { GUI.enabled=wasEnabled; researchFocus=oldFocus; }
                Box(Dir(2,-43,1036,654),new Color(.025f,.04f,.06f,.55f));
            }
            PanelCard(98,22,844,529);
            string header=node.Options>1 ? node.track : node.Option(0);
            Line(121,40,762,header+"    Tier "+node.tier,22,true);
            Line(121,79,753,node.Description,16);
            if (node.Options>1)
                for (int i=0;i<node.Options;i++)
                {
                    bool done=node.Level(year,i)>=node.tier;
                    string text=node.Option(i)+(done ? "    ✓" : "");
                    if(YearButton(121+i%4*201,126+i/4*46,193,text,!done,researchIndex==i)) researchIndex=i;
                }
            string key=node.Key(researchIndex);
            var cost=year.ProjectCost(key);
            int level=node.Level(year,researchIndex);
            bool eligible=node.Available(year,researchIndex);
            bool affordable=office.World.Player.cashCents>=100L*cost.cost;
            string reason=!string.IsNullOrEmpty(year.Data.project) ? "Already researching    "+year.Data.project :
                level>=node.tier ? "Already researched" :
                level<node.tier-1 ? "Complete the preceding research tier first." :
                office.World.Player.tier<node.tier ? "Requires prestige tier "+node.tier :
                !eligible ? node.track=="Chapter deals" ? "Publish your first one-shot to unlock this project." : "Unavailable in this decade." :
                $"{key}     {cost.rp:N0} RP    {Cash(100L*cost.cost)}"+(affordable ? "" : "    Insufficient funds");
            Line(121,422,795,reason,16,true);
            if(YearButton(121,480,201,"Cancel")) researchChoice=null;
            if(YearButton(629,480,289,"Confirm research",eligible && affordable && string.IsNullOrEmpty(year.Data.project),true))
            {
                if (year.Research(key)) { companyFeedback="Research started    "+key; researchChoice=null; }
                else companyFeedback="Research unavailable.";
            }
        }
    }
}
