using System;
using System.Linq;
using MyMangaPublisher.Gameplay;
using MyMangaPublisher.Contracts;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        const int HiringTab = 2;
        static readonly string[] YearTabs={"Titles","Inbox","Hiring","Staff","Contracts","Sales","Finance","Research","Reports"};
        int yearTab,companyPage,jobPage,minTier=1,maxTier=1,applicants=10;
        Role hiring;
        string confirmation,offerId,amount,term,companyFeedback;
        bool scheduleMenu,agreementMenu,yearly;
        static string AgreementLabel(ContractKind k) => k switch
        {
            ContractKind.PerChapter=>"Per Chapter", ContractKind.PerArc=>"Per Arc",
            ContractKind.WholeTitle=>"Full Manga", ContractKind.OneShot=>"One-Shot", _=>"Salary"
        };

        void PanelCard(int x,int y,int width,int height)
        {
            Box(Dir(x,y,width,height),skin.Edge,5*S);
            Box(Inset(Dir(x,y,width,height),Mathf.Max(1,S)),skin.Card,5*S);
        }
        static string Cash(long cents) => "$"+(cents/100m).ToString("N2");

        void ResetYearPanel()
        {
            ResetInbox();
            yearTab=1;
            seenTitles=office.World?.Publishing.Catalog.Count ?? 0;
            showingAcceptance=false;
            hiring=Role.Editor;
            yearly=scheduleMenu=agreementMenu=false;
            researchChoice=null;
            researchFocus=null;
            companyPage=jobPage=0;
            minTier=maxTier=1;
            applicants=10;
            confirmation=offerId=companyFeedback=null;
        }

        // In a playable year only activated player pitches append to this catalog.
        // This includes deferred signings and salary deals. Bids and renewals add nothing.
        int seenTitles;
        bool showingAcceptance;
        bool HasNewTitle => office.World?.Year!=null && seenTitles<office.World.Publishing.Catalog.Count;

        void OpenSignedTitle()
        {
            GUI.FocusControl(null);
            Typing=false;
            companyFeedback=offerId=confirmation=null;
            scheduleMenu=agreementMenu=false;
            ClosePitch();
            OpenManga(office.World.Publishing.Catalog[seenTitles]);
            seenTitles++;
            showingAcceptance=true;
        }

        void RefreshStaff()
        {
            editors.Clear();
            editors.AddRange(office.World.Market.Staff(office.World.Player).Where(e=>!e.paidLeave));
            editors.Sort((a,b)=>a.RosterOrder.CompareTo(b.RosterOrder));
        }

        bool YearButton(int x,int y,int w,string label,bool enabled=true,bool active=false) =>
            DirButton(Dir(x,y,w,37),label,active,enabled);

        int Page(int count,int rows=1)
        {
            int last=Math.Max(0,(count-1)/rows);
            companyPage=Mathf.Clamp(companyPage,0,last);
            if (last>0)
            {
                if (YearButton(784,22,52,"‹",companyPage>0)) companyPage--;
                Line(847,25,100,$"{companyPage+1} of {last+1}",15,true);
                if (YearButton(958,22,54,"›",companyPage<last)) companyPage++;
            }
            return companyPage*rows;
        }

        void Feedback(bool result,string message)
        {
            companyFeedback=result ? message : "Unavailable. Check staff, research, cash or the selected terms.";
        }

        bool DrawYearPanel()
        {
            if (yearTab==0) return false;
            var year=office.World.Year;
            var data=year.Data;
            if (yearTab==7 && researchChoice!=null)
            {
                DrawResearchDialog(year);
                return true;
            }
            for (int i=0;i<YearTabs.Length;i++)
                if (YearButton(20+i*112,-31,106,YearTabs[i],true,i==yearTab))
                {
                    if (yearTab!=i) ResetInbox();
                    yearTab=i;
                    if(i==HiringTab) OpenHiring();
                    scheduleMenu=agreementMenu=false;
                    companyPage=0;
                    offerId=confirmation=companyFeedback=null;
                    GUI.FocusControl(null);
                    if (i==0 && desk.Catalog.Count>0) SelectTitle(desk.Pending ?? selectedTitle ?? desk.Catalog[^1]);
                    return true;
                }
            if (yearTab!=1 || !string.IsNullOrEmpty(data.notice))
                InboxBadge(Dir(132,-31,106,37),year.UnreadPitches);
            if (!string.IsNullOrEmpty(data.notice))
            {
                Line(32,126,956,data.notice,19,true);
                if (YearButton(32,184,270,data.bankrupt ? "View reports" : "Review company"))
                {
                    data.notice=null;
                    if (data.bankrupt) yearTab=8;
                }
                return true;
            }
            switch (yearTab)
            {
                case 1: Inbox(year); break;
                case HiringTab: Recruitment(year); break;
                case 3: People(year); break;
                case 4: ContractsPanel(year); break;
                case 5: ReleaseSales(year); break;
                case 6: Finance(year); break;
                case 7: ProjectsPanel(year); break;
                case 8: Reports(year); break;
            }
            // Research uses the full left column for the wheel.
            bool research=yearTab==7;
            string feedback=companyFeedback ?? data.history.FirstOrDefault() ?? "Editors with free slots scout at month-end.";
            if (research)
            {
                Box(Dir(606,480,410,1),skin.Edge);
                skin.Text(Dir(610,483,402,36),feedback,14*S,skin.Ink,wrap:true,anchor:TextAnchor.MiddleLeft);
            }
            else
            {
                Box(Dir(20,488,1000,1),skin.Edge);
                Line(24,496,986,feedback,15,true);
            }
            if (year.DecisionRequired || desk.Pending!=null)
            {
                string message=data.bankrupt ? "Company closed" : desk.Pending!=null ? "Select Titles and choose an arc" : "Respond to the renewal in Inbox";
                if (research) Line(610,548,402,message,17,true);
                else Line(24,550,970,message,18,true);
            }
            else
            {
                string costs=$"{office.World.Player.fans:N0} publisher fans     {Cash(year.Expenses)} scheduled per week";
                if (research) Line(610,514,402,costs,15,true);
                else Line(24,550,590,costs,16,true);
                if (office.DebugMode && YearButton(635,547,161,"+ 1 tick",!office.Clock.Finished))
                {
                    office.FinishPublishingTick();
                    RefreshStaff();
                }
                if (YearButton(809,547,201,"+ 1 week",!office.Clock.Finished,true))
                {
                    companyFeedback=confirmation=null;
                    office.FinishPublishingWeek();
                    RefreshStaff();
                }
            }
            return true;
        }

        void EmptyInbox(FirstYear y)
        {
            Line(27,87,960,"A staffed editor with an open slot can bring a pitch at the end of each month.",17);
            Line(27,124,960,"Recruit more staff or assign a complete workstation in a reachable office.",16);
            int i=0;
            foreach (var e in editors.Take(6))
                Line(27,181+39*i++,970,$"{e.name}     {y.Free(e)} of {e.Slots} slots free     "+
                    (y.CanWork(e) ? $"{y.PitchChance(e):P0} monthly chance" : "Workstation needed"),16,true);
            if (YearButton(26,431,180,"Recruit staff")) OpenHiring();
        }

        int Stepper(int x,int y,int width,string label,int value,int min,int max)
        {
            value=Math.Clamp(value,min,max);
            if (YearButton(x,y,36,"−",value>min)) value--;
            Line(x+47,y+3,width-90,label+" "+value,15,true);
            if (YearButton(x+width-36,y,36,"+",value<max)) value++;
            return value;
        }

        bool EditorApplication(int column,Employee editor)
        {
            const int y=224, width=486;
            int x=24+column*500;
            var card=Dir(x,y,width,252);
            Box(card,skin.Edge,6*S);
            Box(Inset(card,Mathf.Max(1,2*S)),skin.Card,5*S);
            CardHeader(x,y,width,editor,false);

            void Detail(int offset,int w,string text)
            {
                var rect=Dir(x+offset,y+39,w,26);
                Box(rect,skin.Edge,3*S);
                Box(Inset(rect,1),Color.Lerp(skin.Card,skin.Edge,.1f),3*S);
                skin.Text(rect,text,14*S,skin.Ink);
            }
            Detail(12,83,$"Level {editor.level}");
            Detail(101,128,$"{editor.mainGenre} {editor.expertise[(int)editor.mainGenre]}");
            Detail(235,108,$"{editor.WeeklyTicks} ticks");
            Detail(349,125,$"Average {editor.Average(Role.Editor):0.0}");

            int best=BestEditorRating(editor);
            for (int i=0; i<EditorSkillCount; i++)
            {
                int rating=editor.skills[i];
                CardStat(x+12+i%2*234,y+72+i/2*33,228,SkillLabels[i],rating,
                    rating==best ? Emphasis.Main : Emphasis.Secondary);
            }
            Line(x+13,y+211,305,$"Salary  {Cash(editor.WeeklyBenchmarkCents(office.World.Settings))} per week",15,true);
            return YearButton(x+332,y+206,142,"Hire",true,true);
        }

        void OpenHiring(Role role = Role.Editor)
        {
            yearTab=HiringTab;
            hiring=role;
            jobPage=companyPage=0;
            minTier=maxTier=office.World.Player.tier;
        }

        void Recruitment(FirstYear y)
        {
            var player=office.World.Player;
            Line(24,25,740,$"Post a vacancy     Tier {player.tier} publisher",19,true);
            for (int i=0;i<3;i++) if (YearButton(24+165*i,70,157,Departments[i],true,(int)hiring==i))
            {
                OpenHiring((Role)i);
            }
            applicants=Stepper(24,120,231,"Candidates",applicants,1,y.HiringLimit);
            minTier=Stepper(272,120,205,"Min tier",minTier,1,player.tier);
            maxTier=Stepper(494,120,205,"Max tier",maxTier,minTier,player.tier);
            long fee=y.PostingFee(applicants,minTier,maxTier);
            if (YearButton(720,120,289,"Post   "+Cash(fee),player.cashCents>=fee,true))
            {
                y.Post(hiring,applicants,minTier,maxTier);
                jobPage=y.Data.jobs.Count(j=>j.role==hiring)-1;
                companyPage=0;
            }
            var jobs=y.Data.jobs.Where(j=>j.role==hiring).ToList();
            if (jobs.Count==0) { Line(25,199,950,"Applications arrive in 1–2 weeks. You only pay the posting fee up front."); return; }
            jobPage=Math.Clamp(jobPage,0,jobs.Count-1);
            if (YearButton(24,175,49,"‹",jobPage>0)) { jobPage--; companyPage=0; }
            if (YearButton(557,175,49,"›",jobPage+1<jobs.Count)) { jobPage++; companyPage=0; }
            var job=jobs[jobPage];
            Line(87,179,462,$"Listing {jobPage+1} of {jobs.Count}     {job.role}     "+(job.delivered ? $"{job.results.Count} replies" : $"Due W{job.due}"),16,true);
            if (YearButton(620,175,160,"Close listing")) { y.Data.jobs.Remove(job); companyPage=0; return; }
            var candidates=job.results.Where(id=>office.World.Employees.TryGetValue(Guid.Parse(id),out var e) &&
                string.IsNullOrEmpty(e.employer)).ToArray();
            int perPage=job.role==Role.Editor ? 2 : 5;
            int start=Page(candidates.Length,perPage);
            for (int i=0;i<perPage && start+i<candidates.Length;i++)
            {
                var e=y.Staff(candidates[start+i]);
                bool hire;
                if (job.role==Role.Editor) hire=EditorApplication(i,e);
                else
                {
                    int pos=229+48*i;
                    Line(27,pos+4,790,$"{e.name}     T{e.tier}   Lv {e.level}     {e.role}   •   {e.Average(e.role):0.0} skill     {Cash(e.WeeklyBenchmarkCents(office.World.Settings))} per week",15,true);
                    hire=YearButton(842,pos,165,"Hire");
                }
                if (hire)
                {
                    Feedback(y.Hire(job,e),"Hired "+e.name);
                    office.SyncStations();
                    RefreshStaff();
                    return;
                }
            }
        }

        static string LeaveDuration(Employee e) => e.LeaveWeeks==1 ? "1 week left" : $"{e.LeaveWeeks} weeks left";

        void People(FirstYear y)
        {
            var game=office.World;
            var employees=game.Employees.Values.Where(e=>e.employer==game.Player.id).OrderBy(e=>e.RosterOrder).ToArray();
            int start=Page(employees.Length,4);
            Line(25,25,722,$"{employees.Length} employees     {Cash(y.WeeklyWages)} next payroll",19,true);
            Line(25,69,980,"Complete a desk with a chair and computer in a reachable room. Marketing also needs a phone and fax.",15);
            for(int i=0;i<4 && start+i<employees.Length;i++)
            {
                int x=25+i%2*498,pos=106+i/2*158;
                var e=employees[start+i];
                PanelCard(x,pos,486,147);
                Initials(Dir(x+11,pos+11,48,48),e.name);
                Line(x+70,pos+10,243,e.name,18,true);
                Chip(Dir(x+320,pos+10,154,28),KindOf(e));
                Line(x+70,pos+40,385,$"Level {e.level}    Tier {e.tier}    {Cash(e.salaryCents)} per week",15,true);
                if (e.paidLeave)
                {
                    Line(x+13,pos+68,453,$"Paid leave    {LeaveDuration(e)}    Stress {e.stress:0.#}",15,true);
                    Line(x+13,pos+102,453,"Work resumes automatically after recovery.",14);
                    continue;
                }
                Line(x+13,pos+68,453,e.raiseRequest>0 ? "Raise requested   "+Cash(e.raiseRequest)+" per week" :
                    e.role==Role.Editor ? $"{e.mainGenre}    {y.Free(e)} slots free" : $"Skill {e.Average(e.role):0.0}",14);
                if (e.raiseRequest>0)
                {
                    if (YearButton(x+12,pos+99,215,"Approve raise")) y.DecideRaise(e,true);
                    if (YearButton(x+238,pos+99,235,"Refuse")) { y.DecideRaise(e,false); RefreshStaff(); }
                    continue;
                }
                if (YearButton(x+12,pos+99,149,y.CanWork(e) ? "Desk "+e.station?.Substring(0,4) : "Find desk"))
                {
                    var seats=office.Seats(e.role).ToList();
                    int index=seats.IndexOf(e.station);
                    for (int k=1;k<=seats.Count;k++) if (y.Seat(e,seats[(index+k)%seats.Count],seats)) break;
                }
                if (e.role==Role.Editor && YearButton(x+167,pos+99,145,e.team ?? "Editorial",y.Data.teams.Count>1))
                    y.Transfer(e,y.Data.teams[(y.Data.teams.IndexOf(e.team)+1)%y.Data.teams.Count]);
                if (YearButton(x+318,pos+99,156,confirmation==e.id ? "Confirm" : "Dismiss"))
                {
                    if (confirmation!=e.id) { confirmation=e.id; return; }
                    Feedback(y.Dismiss(e),"Dismissed "+e.name);
                    confirmation=null;
                    RefreshStaff();
                    return;
                }
            }
            if (game.Settings.mode==RosterMode.CampaignStart && YearButton(26,431,199,"Add manual team"))
                y.AddTeam("Editorial "+(y.Data.teams.Count+1));
        }
    }
}
