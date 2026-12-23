using System;
using System.Collections.Generic;
using System.Globalization;
using MyMangaPublisher.Contracts;
using MyMangaPublisher.Gameplay;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        const int InboxColumns=3, PitchHeight=456;
        enum PitchPanel { Author, Editor, Terms }
        PitchPanel pitchPanel;
        Opportunity openPitch;
        readonly List<Opportunity> pitchRows=new();
        readonly Dictionary<Opportunity,(string name,MangaCover cover)> pitchArt=new();
        float pitchScroll;
        string pitchHint;
        Rect pitchView;

        internal static int QualityBand(int quality) => Math.Min(5,Math.Clamp(quality,0,100)*6/100);
        internal static int RelationshipBand(int score) => Math.Min(4,Math.Clamp(score,0,100)/20);
        static readonly Color32[] ScoreColors={
            new(170,48,37,255),new(195,92,15,255),new(180,135,0,255),
            new(38,129,77,255),new(99,162,48,255),new(17,81,51,255)
        };

        // Keep arrival order within each group. Rival-only bidding never appears in the player inbox.
        internal static void GatherPitches(List<Opportunity> inbox,List<Opportunity> visible)
        {
            visible.Clear();
            foreach (var o in inbox) if (o.renewal && o.PlayerBid!=null) visible.Add(o);
            foreach (var o in inbox) if (!o.renewal && o.PlayerBid!=null) visible.Add(o);
        }

        void ResetInbox()
        {
            ClosePitch();
            pitchScroll=0;
            pitchRows.Clear();
            pitchArt.Clear();
        }

        void ClosePitch()
        {
            openPitch=null;
            agreementMenu=scheduleMenu=false;
            pitchHint=null;
            hover.Reset();
        }

        void InspectPitch(Opportunity pitch,PitchPanel panel)
        {
            openPitch=pitch;
            pitchPanel=panel;
            hover.Reset();
            pitchHint=null;
        }

        // Preview and published cover use the same local roll. Browsing cannot consume simulation draws.
        internal static int CoverSeed(string artist,Genre genre,int topic,int second) =>
            unchecked(((Guid.Parse(artist).GetHashCode()*31+(int)genre)*31+topic)*31+second);

        (string name,MangaCover cover) PitchArt(FirstYear year,Opportunity o)
        {
            if (!pitchArt.TryGetValue(o,out var art))
            {
                if (o.renewal)
                {
                    var t=year.Title(o.source);
                    PrepareCover(t);
                    art.cover=t.cover;
                }
                else art.cover=covers.Generate(new GameRandom(CoverSeed(o.artist,o.genre,o.topic,o.second)),o.genre,o.topic,o.second);
                art.name=o.name;
                // Replace the scout's placeholder only when the player starts a discussion.
                if (o.accepted==0 && o.name==StoryRules.Topics[o.topic]+" · "+year.Author(o.artist).name)
                    art.name=covers.Title(new GameRandom(Guid.Parse(o.id).GetHashCode()),o.genre,o.topic,o.second,false);
                pitchArt[o]=art;
            }
            return (o.accepted==0 ? art.name : o.name,art.cover);
        }

        void Inbox(FirstYear year)
        {
            if (openPitch==null && Event.current.type==EventType.Repaint) year.ReadInbox();
            if (pitchRows.Count==0)
            {
                EmptyInbox(year);
                return;
            }
            int rows=(pitchRows.Count+InboxColumns-1)/InboxColumns;
            pitchView=Dir(20,17,1000,PitchHeight+4);
            pitchHint=null;
            bool interactive=openPitch==null;
            if (interactive)
            {
                hover.Begin(pitchRows);
                var ev=Event.current;
                if (hover.OverPanel(ev.mousePosition) && ev.isMouse) ev.Use();
            }
            float previous=pitchScroll;
            pitchScroll=skin.ScrollRows(pitchView,pitchScroll,rows,1,S);
            if (previous!=pitchScroll) hover.Reset();
            int first=Mathf.FloorToInt(pitchScroll);
            int width=rows>1 ? 316 : 324;
            // Keep controls and hover targets in the same coordinates as the rest of the menu.
            // Only painting needs clipping while the scrollbar is between rows.
            bool clip=Event.current.type==EventType.Repaint;
            if (clip) GUI.BeginClip(pitchView,-pitchView.position,Vector2.zero,false);
            try
            {
                for (int i=first*InboxColumns;i<Math.Min(pitchRows.Count,(first+2)*InboxColumns);i++)
                {
                    float y=(i/InboxColumns-pitchScroll)*(PitchHeight+4);
                    if (y>=PitchHeight+4 || y<=-PitchHeight) continue;
                    DrawPitch(year,pitchRows[i],i%InboxColumns*(width+14),y,width);
                }
            }
            finally { if (clip) GUI.EndClip(); }
            if (pitchHint!=null && interactive)
            {
                var box=hover.Panel;
                FramedBox(box,skin.Trim,skin.Tab,S,4*S);
                skin.Text(Inset(box,4*S),pitchHint,14*S,skin.Head);
            }
        }

        void PitchTip(Rect area,string value)
        {
            if (openPitch!=null) return;
            area=VisiblePart(area);
            if (area.height<=0) return;
            float width=Mathf.Clamp(22+value.Length*8,84,480)*S;
            var panel=new Rect(Mathf.Clamp(area.center.x-width/2,pitchView.x,pitchView.xMax-width),
                Mathf.Min(pitchView.yMax,area.yMax)+4*S,width,31*S);
            if (hover.Show(area,panel)) pitchHint=value;
        }

        Rect VisiblePart(Rect area) => Rect.MinMaxRect(area.xMin,
            Mathf.Clamp(area.yMin,pitchView.yMin,pitchView.yMax),area.xMax,
            Mathf.Clamp(area.yMax,pitchView.yMin,pitchView.yMax));

        void PitchBadge(Rect rect,string label,bool? known=null)
        {
            Color face=Color.Lerp(skin.Card,skin.Trim,.22f),ink=skin.Ink,edge=skin.Edge;
            if (known.HasValue)
            {
                face=known.Value ? new Color32(217,239,218,255) : new Color32(255,226,216,255);
                ink=known.Value ? new Color32(33,86,56,255) : new Color32(150,47,36,255);
                edge=Color.Lerp(face,ink,.42f);
                PitchTip(rect,known.Value ? "Known" : "Unknown");
            }
            FramedBox(rect,edge,face,S,4*S);
            skin.BuildText(Inset(rect,3*S),label,12*S,ink);
        }

        void PitchRelationship(Rect area,int score)
        {
            int band=RelationshipBand(score);
            Color tone=ScoreColors[band==4 ? 5 : band];
            Color face=Color.Lerp(Color.white,tone,band==4 ? 1f : .18f);
            Color ink=band==4 ? Color.white : Color.Lerp(tone,Color.black,.28f);
            FramedBox(area,Color.Lerp(tone,face,.24f),face,S,4*S);
            // A pair of silhouettes keeps the badge distinct from genre expertise.
            for (int i=0;i<2;i++)
            {
                float x=area.x+(5+i*7)*S;
                Box(new Rect(x+S,area.y+6*S,5*S,5*S),ink,2.5f*S);
                Box(new Rect(x,area.y+12*S,7*S,6*S),ink,2*S);
            }
            area.xMin+=20*S;
            area.xMax-=2*S;
            skin.BuildText(area,score.ToString(),13*S,ink);
        }

        string TwoLines(string title,float width,float size)
        {
            string fit=skin.FitTitle(title,width,size,true);
            return fit.IndexOf('\n')==fit.LastIndexOf('\n') ? fit : skin.FitTitle(title,width,size,false);
        }

        void DrawPitch(FirstYear year,Opportunity o,float left,float top,int w)
        {
            var b=o.PlayerBid;
            var editor=year.Staff(b.editor);
            var a=year.Author(o.artist);
            var (title,cover)=PitchArt(year,o);
            var rule=Color.Lerp(skin.Card,skin.Edge,.55f);
            var subtle=Color.Lerp(skin.Ink,skin.Edge,.36f);
            const int pad=14;
            int inner=w-pad*2;
            Rect At(float x,float y,float width,float height) => new(pitchView.x+(left+x)*S,pitchView.y+(top+y)*S,width*S,height*S);
            void Rule(float y) => Box(At(pad,y,inner,1),rule);
            Box(At(0,3,w,PitchHeight),rule,6*S);
            FramedBox(At(0,0,w,PitchHeight),skin.Edge,skin.Card,S,6*S);

            var poster=At(pad,14,78,117);
            Box(At(pad+2,16,78,117),skin.Edge,3*S);
            DrawCover(poster,cover,title,false);
            Box(At(pad,101,78,30),new Color(.045f,.085f,.15f,.88f));
            string book=TwoLines(title.ToUpperInvariant(),72*S,10*S);
            skin.Text(At(pad+3,102,72,28),book,10*S,new Color32(255,245,213,255));
            int right=w-120;
            var heading=At(106,14,right,48);
            string fit=TwoLines(title,heading.width,20*S);
            if (fit.Contains('…')) PitchTip(heading,title);
            skin.Text(heading,fit,20*S,skin.Ink,false,TextAnchor.MiddleLeft);
            var author=At(106,64,right,27);
            skin.Symbol(At(106,70,14,14),Icon.Nib,skin.Edge);
            skin.Text(At(125,64,right-74,27),a.name,16*S,Hot(author) ? skin.Accent : skin.Ink,false,TextAnchor.MiddleLeft);
            var relationship=At(w-pad-49,65,49,25);
            int score=Mathf.RoundToInt(office.World.Relations.Score(a,office.World.Player));
            PitchRelationship(relationship,score);
            PitchTip(relationship,"Studio Relationship");
            if (RosterClick(VisiblePart(author))) InspectPitch(o,PitchPanel.Author);
            PitchBadge(At(106,98,73,25),o.genre.ToString(),year.Known(o.genre));
            PitchBadge(At(185,98,w-199,25),"Expertise "+a.expertise[(int)o.genre]);
            Rule(143);
            int best=0;
            for (int i=1;i<a.skills.Length;i++) if (a.skills[i]>a.skills[best]) best=i;
            skin.Text(At(pad,148,110,29),"Highest Skill",14*S,subtle,false,TextAnchor.MiddleLeft,false);
            skin.Text(At(125,148,w-139,29),$"{(ProductionSkill)best}  {a.skills[best]}",15*S,skin.Ink,false,TextAnchor.MiddleRight);
            OrderSkills(o.genre);
            int half=(inner-8)/2;
            for(int i=0;i<2;i++)
            {
                int index=(int)orderedSkills[i];
                var r=At(pad+i*(half+8),180,half,35);
                var ink=new Color32(25,81,52,255);
                var passion=a.passions[index];
                FramedBox(r,new Color32(146,184,157,255),new Color32(215,237,219,255),S,4*S);
                skin.SkillLabel(new Rect(r.x+7*S,r.y,r.width-42*S,r.height),orderedSkills[i].ToString(),14*S,ink,passion,true);
                skin.BuildText(new Rect(r.xMax-35*S,r.y,28*S,r.height),a.skills[index].ToString(),16*S,ink,TextAnchor.MiddleRight);
                PitchTip(r,passion switch { Passion.BurningPassion=>"Burning Passion",Passion.Neutral=>"No Passion",_=>passion.ToString() });
            }
            PitchBadge(At(pad,227,52,25),"Tier "+a.tier);
            int next=pad+58;
            void Topic(int topic,int limit)
            {
                string name=StoryRules.Topics[topic];
                int width=Math.Min(limit,Math.Max(54,16+name.Length*8));
                PitchBadge(At(next,227,width,25),name,year.Known(topic));
                next+=width+6;
            }
            Topic(o.topic,o.second<0 ? inner-58 : (inner-64)/2);
            if (o.second>=0) Topic(o.second,w-pad-next);
            var editorButton=At(pad,264,inner,50);
            FramedBox(editorButton,skin.Edge,Hot(editorButton) ? skin.Hover : Color.Lerp(skin.Card,skin.Trim,.17f),S,4*S);
            Box(At(pad+9,272,34,34),skin.Trim,17*S);
            Box(At(pad+10,273,32,32),skin.Tab,16*S);
            Initials(At(pad+10,273,32,32),editor.name,true);
            int tagX=w-pad-76;
            int nameWidth=tagX-pad-60;
            skin.BuildText(At(pad+52,268,nameWidth,18),"Editor",12*S,subtle,TextAnchor.MiddleLeft);
            skin.Text(At(pad+52,285,nameWidth,23),editor.name,15*S,skin.Ink,false,TextAnchor.MiddleLeft);
            var expertise=At(tagX,271,42,36);
            FramedBox(expertise,skin.Edge,skin.Card,S,4*S);
            skin.BuildText(At(tagX+2,273,38,14),"Genre",10*S,subtle);
            skin.BuildText(At(tagX+2,286,38,18),editor.expertise[(int)o.genre].ToString(),14*S,skin.Ink);
            PitchTip(expertise,"Editor Genre Expertise");
            skin.Symbol(At(w-pad-26,282,14,14),Icon.Right,skin.Ink);
            if (RosterClick(VisiblePart(editorButton))) InspectPitch(o,PitchPanel.Editor);
            Rule(326);
            int divider=pad+(int)(inner*.40f);
            Box(At(divider,336,1,49),rule);
            skin.BuildText(At(pad,333,divider-pad-5,19),"Projected Quality",12*S,subtle);
            int quality=string.IsNullOrEmpty(o.source) ? o.projected : FirstYear.Project(editor,a,o.genre,o.topic,o.second);
            DrawPitchScore(At(pad,354,divider-pad-5,31),quality);
            skin.BuildText(At(divider+6,333,w-pad-divider-6,19),"Preferred Time",12*S,subtle);
            var order=At(divider+10,354,w-pad-divider-16,31);
            skin.Text(order,AgreementLabel(o.primary)+"  →  "+AgreementLabel(o.alternate),12*S,skin.Ink);
            Rule(392);
            DrawPitchActions(year,o,b,editor,title,At(pad,404,inner,38));
        }

        void DrawPitchScore(Rect rect,int score)
        {
            if (Event.current.type!=EventType.Repaint) return;
            Color tone=ScoreColors[QualityBand(score)];
            if (skin.Card.grayscale<.45f) tone=Color.Lerp(tone,Color.white,.38f);
            var center=rect.center-Vector2.right*29*S;
            var ring=new Rect(center.x-8*S,center.y-8*S,16*S,16*S);
            Box(ring,Color.Lerp(skin.Edge,skin.Card,.55f),8*S);
            Box(Inset(ring,2.5f*S),skin.Card,6*S);
            skin.QualityRing(ring,score,tone);
            rect.xMin+=20*S;
            skin.BuildText(rect,score+"%",24*S,tone);
        }
        void DrawPitchActions(FirstYear year,Opportunity o,Offer bid,Employee editor,string title,Rect area)
        {
            if (Event.current.type!=EventType.Repaint) area=VisiblePart(area);
            bool missing=!year.Known(o.topic) || !year.Known(o.second) || !year.Known(o.genre);
            if (o.pending || o.signed)
            {
                string note=o.pending ? "Waiting for Current Agreement" :
                    missing ? $"Research Due   Topics W{o.accepted+1}   Genre W{o.accepted+3}" :
                    editor.paidLeave ? "Editor on Paid Leave" :
                    year.CanWork(editor) ? "Starts at Next Weekly Review" : "Workstation Required";
                skin.Text(new Rect(area.x,area.y,area.width,18*S),"Offer Accepted",14*S,skin.Ink);
                area.yMin+=18*S;
                skin.BuildText(area,note,12*S,skin.Ink);
                return;
            }
            if (o.conclusion || o.renewal)
            {
                if (DirButton(area,o.conclusion ? "Review Conclusion" : "Review Renewal",true))
                    InspectPitch(o,PitchPanel.Terms);
                return;
            }
            bool research=o.invite && !year.Data.chapterDeals;
            string label=editor.paidLeave ? "Editor on Paid Leave" : research ? $"Research by W{o.expires}" :
                o.salaryCovered ? "Review Salary" : bid.submitted ? "Bid Submitted" :
                o.contest ? "Review Bid" : o.invite ? "Serialization" : "Discuss Terms";
            var action=area;
            action.width=area.width*.61f;
            bool canDiscuss=!editor.paidLeave && !bid.submitted;
            if (PitchAction(action,label,canDiscuss))
            {
                if (research) { yearTab=7; return; }
                if (o.accepted==0)
                {
                    o.name=title;
                    if (!o.salaryCovered) year.AcceptPitch(o);
                }
                InspectPitch(o,PitchPanel.Terms);
            }
            area.xMin=action.xMax+9*S;
            if (DirButton(area,o.contest ? "Withdraw" : "Decline"))
            {
                pitchArt.Remove(o);
                year.Decline(o);
                hover.Reset();
                companyFeedback=null;
            }
        }

        bool PitchAction(Rect action,string label,bool enabled)
        {
            if (!enabled || label!="Discuss Terms") return DirButton(action,label,enabled,enabled);
            Box(action,Hot(action) ? Color.Lerp(skin.Accent,Color.white,.1f) : skin.Accent,4*S);
            var icon=new Rect(action.x+15*S,action.center.y-6*S,15*S,11*S);
            FramedBox(icon,skin.AccentText,skin.Accent,1.5f*S,2*S);
            Box(new Rect(icon.x+3*S,icon.yMax-S,2*S,4*S),skin.AccentText);
            Box(new Rect(icon.x+3*S,icon.y+4*S,9*S,1.5f*S),skin.AccentText);
            var caption=action;
            caption.xMin+=34*S;
            caption.xMax-=10*S;
            skin.Text(caption,label,15*S,skin.AccentText);
            return RosterClick(action);
        }

        void DrawPitchDialog(FirstYear year)
        {
            var o=openPitch;
            var b=o.PlayerBid;
            bool terms=pitchPanel==PitchPanel.Terms;
            bool editor=pitchPanel==PitchPanel.Editor;
            int width=terms ? 600 : 470, height=terms ? 436 : editor ? 492 : 330;
            int x=520-width/2, y=256-height/2;
            string label=editor ? "Editor" : !terms ? "Mangaka" : o.conclusion ? "Conclusion" :
                o.renewal ? "Renewal" : o.invite ? "Serialization" : o.contest ? "Weekly Bid" :
                o.salaryCovered ? "Existing Salary" : "Discuss Terms";
            var bounds=Dir(x,y,width,height);
            if (ClickedOutside(bounds)) { DismissPublishingLayer(); return; }
            Box(Dir(0,-102,1040,716),new Color(.025f,.065f,.075f,.62f),skin.Radius*S);
            Box(Dir(x,y+5,width,height),Shade,7*S);
            FramedBox(bounds,skin.Edge,skin.Paper,2*S,6*S);
            Box(Dir(x+2,y+2,width-4,48),skin.Tab,4*S);
            Box(Dir(x+2,y+49,width-4,2),skin.Trim);
            skin.Text(Dir(x+18,y,width-80,50),label,20*S,skin.Head,false,TextAnchor.MiddleLeft);
            if (Utility(Dir(x+width-45,y+10,32,30),Icon.Close,""))
            {
                DismissPublishingLayer();
                return;
            }
            if (terms) DrawPitchTerms(year,o,b,x+20,y+67);
            else DrawPitchPerson(year,o,b,editor,x+18,y+67);
        }

        static readonly Skill[] PitchEditorSkills={
            Skill.Scouting,Skill.Ideation,Skill.Encouragement,Skill.Scheduling,
            Skill.Mentoring,Skill.Morale,Skill.Management
        };
        static readonly string[] SlotLabels={"Total Slots","Assigned","Reserved","Open Slots"};

        void DrawPitchPerson(FirstYear year,Opportunity o,Offer b,bool editor,int x,int y)
        {
            Employee e=year.Staff(b.editor);
            Person person=editor ? e : year.Author(o.artist);
            Initials(Dir(x,y,54,54),person.name,true);
            Line(x+67,y-2,360,person.name,21,true);
            Chip(Dir(x+67,y+30,66,25),"Tier "+person.tier);
            Chip(Dir(x+139,y+30,92,25),editor ? "Level "+e.level : ((Mangaka)person).preferred.ToString());
            Chip(Dir(x+237,y+30,197,25),$"{o.genre} Expertise {person.expertise[(int)o.genre]}");
            if (!editor)
            {
                var a=(Mangaka)person;
                OrderSkills(o.genre);
                Line(x,y+69,426,"Skills",16,true);
                for(int i=0;i<orderedSkills.Length;i++)
                {
                    int skill=(int)orderedSkills[i];
                    CardStat(x+i%2*221,y+103+i/2*36,213,orderedSkills[i].ToString(),a.skills[skill],
                        i<2 ? Emphasis.Main : i<4 ? Emphasis.Secondary : Emphasis.Other,a.passions[skill]);
                }
                Line(x,y+211,434,$"Stress {a.stress:0.#}     Motivation {a.motivation:0.#}     Inspiration {a.inspiration:0.#}",14);
                return;
            }
            var artist=year.Author(o.artist);
            Line(x,y+69,138,"Relationship",15,true);
            Line(x+142,y+69,231,artist.name,15,true,true);
            PitchRelationship(Dir(x+385,y+70,49,25),Mathf.RoundToInt(office.World.Relations.Score(e,artist)));
            y+=40;
            int free=year.Free(e);
            for(int i=0;i<4;i++)
            {
                int n=i switch { 0=>e.Slots,1=>desk.Assigned(e),2=>year.Reserved(e),_=>free };
                int left=x+i*110;
                bool highlight=i==3 && free>0;
                Color ink=highlight ? new Color32(33,88,57,255) : skin.Ink;
                FramedBox(Dir(left,y+73,104,61),skin.Edge,highlight ? new Color32(222,241,222,255) : skin.Card,S,4*S);
                skin.BuildText(Dir(left,y+78,104,20),SlotLabels[i],12*S,ink);
                skin.BuildText(Dir(left,y+98,104,30),n.ToString(),21*S,ink);
            }
            Line(x,y+147,170,e.mainGenre+" Specialist",15,true);
            Chip(Dir(x+177,y+149,118,25),e.paidLeave ? "Paid Leave" : $"Stress {e.stress:0.#}");
            Chip(Dir(x+303,y+149,131,25),e.WeeklyTicks+" Weekly Ticks");
            Box(Dir(x,y+187,434,1),skin.Edge);
            Line(x,y+195,434,"Editor Skills",16,true);
            int best=0;
            foreach (var skill in PitchEditorSkills) best=Math.Max(best,e.Rating(skill));
            for (int i=0;i<PitchEditorSkills.Length;i++)
            {
                var skill=PitchEditorSkills[i];
                int rating=e.Rating(skill);
                CardStat(x+i%2*221,y+229+i/2*35,213,skill.ToString(),rating,
                    rating==best ? Emphasis.Main : Emphasis.Other);
            }
        }

        internal static bool OfferCharacter(char c,bool money) =>
            c>='0' && c<='9' || money && c=='.';

        static bool AllowedOfferText(string value,bool money)
        {
            if (value.Length>(money ? 13 : 6)) return false;
            foreach (char c in value) if (!OfferCharacter(c,money)) return false;
            return true;
        }

        // Leave malformed decimals visible for correction instead of silently changing the offer.
        internal static bool ValidOfferEdit(string value,bool money)
        {
            if (!AllowedOfferText(value,money)) return false;
            int point=value.IndexOf('.');
            return point<0 || point==value.LastIndexOf('.') && value.Length-point-1<=2;
        }

        string OfferInput(Rect area,string value,bool money)
        {
            string label=money ? "Compensation" : "Length";
            var ev=Event.current;
            bool editing=(ev.type is EventType.KeyDown or EventType.ExecuteCommand) && GUI.GetNameOfFocusedControl()==label;
            if (editing)
            {
                // Stop invalid characters before IMGUI replaces a selection or moves the caret.
                bool shortcut=ev.control || ev.command;
                bool paste=ev.type==EventType.ExecuteCommand ? ev.commandName=="Paste" :
                    shortcut && ev.keyCode==KeyCode.V || ev.shift && ev.keyCode==KeyCode.Insert;
                if (paste ? !AllowedOfferText(GUIUtility.systemCopyBuffer,money) :
                    !shortcut && !char.IsControl(ev.character) && !OfferCharacter(ev.character,money))
                    ev.Use();
            }
            // Keep the selection intact if the full edit exceeds the input limit.
            var editor=editing ? GUIUtility.GetStateObject(typeof(TextEditor),GUIUtility.keyboardControl) as TextEditor : null;
            int cursor=editor?.cursorIndex ?? 0, selection=editor?.selectIndex ?? 0;
            string next=DirInput(area,value,-1,label);
            if (next==value || AllowedOfferText(next,money)) return next;
            if (editor!=null && GUI.GetNameOfFocusedControl()==label)
            {
                editor.text=value;
                editor.cursorIndex=cursor;
                editor.selectIndex=selection;
            }
            return value;
        }

        void DrawPitchTerms(FirstYear year,Opportunity o,Offer b,int x,int y)
        {
            bool editable=string.IsNullOrEmpty(o.source) && !b.submitted;
            if (editable) o.name=DirInput(Dir(x,y,560,37),o.name,48,"Title");
            else Line(x,y+5,560,o.name,19,true);
            Line(x,y+44,560,$"{year.Author(o.artist).name}    •    {o.genre}    •    {year.Staff(b.editor).name}",15,true);
            if (o.conclusion)
            {
                Line(x,y+112,554,$"{year.Title(o.source).Arc.length} chapters at the current rate     {Cash(b.price)}",18,true);
                if (YearButton(x,y+300,268,"Continue",true,true)) { year.ReviewConclusion(o,true); ClosePitch(); }
                if (YearButton(x+282,y+300,278,"Discontinue")) { year.ReviewConclusion(o,false); ClosePitch(); }
                return;
            }
            if (o.renewal && year.Title(o.source).NeedsArc)
            {
                if (YearButton(x,y+119,340,"Choose the Next Arc",true,true))
                {
                    ClosePitch();
                    SelectTitle(year.Title(o.source));
                    yearTab=0;
                }
                return;
            }
            bool validName=!string.IsNullOrWhiteSpace(o.name);
            if (o.salaryCovered)
            {
                Line(x,y+112,554,"This pitch is covered by the current salary.");
                if (YearButton(x,y+300,267,"Use Existing Salary",validName,true))
                {
                    year.AcceptPitch(o);
                    ClosePitch();
                }
                return;
            }
            bool hasSchedule=b.kind is not (ContractKind.OneShot or ContractKind.Salary);
            bool menuOpen=agreementMenu || scheduleMenu;
            if (YearButton(x,y+85,271,"Agreement    "+AgreementLabel(b.kind)+"   ▾",!b.submitted,agreementMenu))
            {
                agreementMenu=!agreementMenu; scheduleMenu=false;
            }
            if (hasSchedule && YearButton(x,y+132,271,"Release    "+Cycles[(int)b.cycle]+"   ▾",!o.renewal && !b.submitted,scheduleMenu))
            {
                scheduleMenu=!scheduleMenu; agreementMenu=false;
            }
            if (agreementMenu || scheduleMenu)
            {
                int entries=agreementMenu ? 5 : 3;
                if (!Hot(Dir(x,y+85,271,84)) && ClickedOutside(Dir(x+281,y+81,279,entries*44+12)))
                {
                    DismissPublishingLayer();
                    return;
                }
                PanelCard(x+281,y+81,279,entries*44+12);
                for(int i=0;i<entries;i++)
                {
                    var kind=agreementMenu ? (ContractKind)i : b.kind;
                    var cycle=agreementMenu ? kind==ContractKind.OneShot ? ReleaseCycle.OneShot :
                        b.cycle==ReleaseCycle.OneShot ? ReleaseCycle.Weekly : b.cycle : (ReleaseCycle)i;
                    bool selectable=year.Unlocked(kind) && !b.submitted &&
                        (kind!=ContractKind.OneShot || !(o.invite || o.renewal || o.contest));
                    bool selected=agreementMenu ? b.kind==kind : b.cycle==cycle;
                    if (YearButton(x+291,y+90+44*i,259,agreementMenu ? AgreementLabel(kind) : Cycles[i],selectable,selected))
                    {
                        if (!selected) year.SetTerms(o,kind,cycle);
                        agreementMenu=scheduleMenu=false;
                        return;
                    }
                }
                return;
            }
            if (menuOpen) return;
            string key=o.id+b.kind+b.cycle+b.attempts;
            bool salary=b.kind==ContractKind.Salary;
            if (offerId!=key)
            {
                offerId=key;
                decimal dollars=b.price/100m/(salary ? Math.Max(1,b.length) : 1);
                amount=dollars.ToString("0.##",CultureInfo.InvariantCulture);
                term=b.length.ToString();
            }
            long requested=salary ? b.ask/Math.Max(1,b.request) : b.ask;
            string requestLabel=salary ? "Weekly Request" : "Requested Pay";
            Line(x+292,y+87,267,$"{requestLabel}    ${requested/100m:N0}",16,true);
            Line(x+292,y+133,267,o.contest ? $"Round {o.round+1} of 3   •   {o.bids.Count} bidders" :
                b.attempts==2 ? "Final offer requires 100." : $"{3-b.attempts} offers remaining",15);
            string payLabel=salary ? "Weekly Offer ($)" : b.kind==ContractKind.WholeTitle ? "Per Chapter ($)" : "Total Offer ($)";
            Line(x,y+177,270,payLabel,15,true);
            amount=OfferInput(Dir(x,y+207,271,37),amount,money:true);
            if (salary || b.kind==ContractKind.PerChapter)
            {
                Line(x+292,y+177,260,$"{(salary ? "Weeks" : "Chapters")}   {b.request}",15,true);
                term=OfferInput(Dir(x+292,y+207,268,37),term,money:false);
            }
            else Line(x+292,y+211,268,b.kind==ContractKind.PerArc ? $"Arc   {b.request} Chapters" :
                b.kind==ContractKind.OneShot ? "One Chapter" : "Full Manga",16,true);
            Line(x,y+255,560,o.feedback ?? (AgreementLabel(o.primary)+"  →  "+AgreementLabel(o.alternate)),15);
            bool validTerm=int.TryParse(term,out int length) && length>=1 && length<=100000;
            bool validPay=decimal.TryParse(amount,NumberStyles.AllowDecimalPoint,CultureInfo.InvariantCulture,out decimal price)
                && ValidOfferEdit(amount,true);
            // The agreement stores the full term, while salary is entered per week.
            decimal total=salary && validTerm ? price*length : price;
            if (!validPay || total>1000000000m)
                skin.BuildText(Dir(x+151,y+177,120,28),"Invalid Amount",13*S,new Color32(170,48,37,255),TextAnchor.MiddleRight);
            bool canSubmit=validName && validPay && total<=1000000000m && validTerm && !b.submitted;
            if (YearButton(x,y+300,271,b.submitted ? "Bid Submitted" : "Submit Offer",canSubmit,canSubmit))
            {
                bool result=year.Submit(o,(long)(total*100),length);
                Feedback(result,o.feedback ?? "Offer submitted.");
                if (!result) o.feedback=companyFeedback;
                if (b.submitted || o.signed || o.pending || !year.OpportunitiesById.ContainsKey(o.id)) ClosePitch();
            }
            if (YearButton(x+292,y+300,268,o.contest ? "Withdraw" : o.renewal ? "End Series" : "Decline"))
            {
                year.Decline(o);
                ClosePitch();
            }
        }
    }
}
