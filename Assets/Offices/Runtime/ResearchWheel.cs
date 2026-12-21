using System;
using UnityEngine;
using MyMangaPublisher.Gameplay;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        // Project keys are shared with FirstYear. Tier is the ring, angle is the branch.
        sealed class ResearchNode
        {
            public readonly string track;
            public readonly int tier;
            public readonly Icon glyph;
            public readonly Vector2 position;

            public ResearchNode(string name,int level,float angle,Icon icon)
            {
                track=name;
                tier=level;
                glyph=icon;
                float a=angle*Mathf.Deg2Rad;
                position=new Vector2(Mathf.Cos(a),Mathf.Sin(a))*(12+38*level);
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
                if (track is "Assistants" or "Talent network" or "Contract costs" or "Office equipment" or "Loan interest" or "Recruitment")
                    return y.ResearchLevel(track);
                return tier-1;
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
                _=>"Unlock this contract type for future agreements."
            };
        }

        static readonly ResearchNode[] WheelNodes=CreateWheel();
        static ResearchNode[] CreateWheel()
        {
            var nodes=new System.Collections.Generic.List<ResearchNode>();
            void Branch(string track,int first,int last,float angle,Icon glyph)
            {
                for(int i=first;i<=last;i++) nodes.Add(new ResearchNode(track,i,angle,glyph));
            }
            Branch("Topics",1,1,-126,Icon.Nib);
            Branch("Second topic",2,2,-126,Icon.Nib);
            Branch("Genres",1,1,-54,Icon.View);
            Branch("Analysis",1,3,-23,Icon.Roller);
            Branch("Office equipment",2,5,19,Icon.Hammer);
            Branch("Contract costs",1,5,61,Icon.Box);
            Branch("Loan interest",1,5,106,Icon.Room);
            Branch("Talent network",1,5,150,Icon.Chair);
            Branch("Recruitment",2,4,166,Icon.Up);
            Branch("Assistants",1,5,202,Icon.Move);
            return nodes.ToArray();
        }

        static readonly string[] BusinessProjects={"Chapter deals","Per arc","Salary","Whole title",
            "Self-publish","Two-year bank loans","Five-year bank loans"};
        static readonly string[] SectorNames={"Genres & topics","Story arcs","Office","Business","Staff","Production"};
        static readonly int[] Edges={-137,-44,-2,39,128,181};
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
            Box(r,border,r.width/2);
            var center=Inset(r,2*S);
            Box(center,locked ? Color.Lerp(skin.Card,skin.Edge,.22f) : skin.Paper,r.width/2);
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
            var area=Dir(24,24,569,450);
            Box(area,skin.Edge,skin.Radius*S);
            Box(Inset(area,S),skin.Card,skin.Radius*S);
            var ev=Event.current;
            if (Hot(area) && ev.type==EventType.ScrollWheel)
            {
                researchZoom=Mathf.Clamp(researchZoom-ev.delta.y*.08f,1,2.5f);
                ev.Use();
            }
            if (ev.type==EventType.MouseUp) panning=false;
            if (panning && ev.type==EventType.MouseDrag) { researchPan+=ev.delta/S; ev.Use(); }
            float limit=222*(researchZoom-1);
            researchPan.x=Mathf.Clamp(researchPan.x,-limit,limit);
            researchPan.y=Mathf.Clamp(researchPan.y,-limit,limit);
            GUI.BeginGroup(Inset(area,2*S));
            try
            {
                float u=S*researchZoom;
                var center=new Vector2(282,223)*S+researchPan*S;
                Rect Circle(Vector2 c,float radius) => new(c.x-radius,c.y-radius,2*radius,2*radius);
                Vector2 Polar(float a,float radius) => center+new Vector2(Mathf.Cos(a*Mathf.Deg2Rad),Mathf.Sin(a*Mathf.Deg2Rad))*radius*u;
                Color divider=Color.Lerp(skin.Ink,skin.Paper,.73f);
                for(int i=5;i>=1;i--)
                {
                    float radius=(31+38*i)*u;
                    var ring=Circle(center,radius);
                    Box(ring,divider,radius);
                    Box(Inset(ring,Mathf.Max(1,S)),i%2==1 ? skin.Paper : skin.Card,radius);
                }
                for(int i=0;i<Edges.Length;i++)
                {
                    Spoke(Polar(Edges[i],30),Polar(Edges[i],220),divider,Mathf.Max(1,S));
                    Vector2 offset=i switch
                    {
                        0=>new Vector2(83,-180), 1=>new Vector2(223,-99), 2=>new Vector2(242,41),
                        3=>new Vector2(72,211), 4=>new Vector2(-239,92), _=>new Vector2(-240,-102)
                    };
                    var c=center+offset*u;
                    skin.Text(new Rect(c.x-40*u,c.y-9*u,80*u,18*u),SectorNames[i],12*u,skin.Ink);
                }
                for(int i=1;i<=5;i++)
                    skin.Text(new Rect(center.x-24*u,center.y-(21+38*i)*u,48*u,18*u),"Tier "+i,11*u,skin.Ink);
                foreach(var node in WheelNodes)
                    if(node.tier==1 || node.tier==2 && node.track is "Office equipment" or "Recruitment")
                        Spoke(center,center+node.position.normalized*u*(node.track is "Genres" ? 50 :
                            node.track is "Topics" ? 88 : node.track=="Analysis" ? 126 : node.track=="Recruitment" ? 164 : 202),
                            Color.Lerp(skin.Trim,skin.Edge,.45f),2*S);
                Box(Circle(center,30*u),skin.Tab,30*u);
                DrawBadge(Circle(center,16*u),DashboardAction.Books,skin.Trim);
                foreach(var node in WheelNodes)
                {
                    var rect=Circle(center+node.position*u,16*u);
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
                    if(Hot(rect) && new Rect(0,0,area.width,area.height).Contains(ev.mousePosition)) researchFocus=node;
                    Bubble(rect,node.glyph,active || researchFocus==node ? skin.Accent : skin.Edge,
                        active ? ResearchFraction(year) : incomplete==0 ? 1 : 0,!enabled && !active && incomplete>0);
                    if (RosterClick(rect)) { PickResearch(year,node); return; }
                }
                if (ev.type==EventType.MouseDown && ev.button==0 && new Rect(0,0,area.width,area.height).Contains(ev.mousePosition))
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
            if (YearButton(941,149,75,"+",researchZoom<2.5f)) researchZoom=Mathf.Min(2.5f,researchZoom+.25f);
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
                    PickResearch(year,new ResearchNode(project,tier,0,Icon.Nib));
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
