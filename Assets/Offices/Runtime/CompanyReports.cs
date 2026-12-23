using System;
using System.Linq;
using MyMangaPublisher.Gameplay;
using MyMangaPublisher.Contracts;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        void ContractsPanel(FirstYear y)
        {
            var contracts=y.Data.deals.Where(d=>d.publisher==office.World.Player.id).ToArray();
            Line(24,25,736,$"Agreements     {contracts.Length} active     {Cash(y.Scheduled(1))} scheduled",18,true);
            if (contracts.Length==0) { Line(24,91,976,"Signed pitches appear here. Check the Editorial Inbox."); return; }
            int start=Page(contracts.Length,4);
            for (int i=0;i<4 && start+i<contracts.Length;i++)
            {
                var d=contracts[start+i];
                var t=string.IsNullOrEmpty(d.title) ? null : y.Title(d.title);
                int x=25+i%2*498,pos=75+i/2*188;
                PanelCard(x,pos,486,177);
                Line(x+13,pos+10,292,t?.name ?? y.Author(d.artist).name,19,true);
                Chip(Dir(x+312,pos+10,161,32),AgreementLabel(d.kind));
                Line(x+13,pos+47,452,$"{y.Author(d.artist).name}     Paid {Cash(d.totalPaid)}",15);
                Line(x+13,pos+78,452,$"Next {Cash(d.Forecast(1))}     Cancel fee {Cash(y.CancellationCost(d))}",14);
                if (YearButton(x+13,pos+121,459,confirmation==d.artist ? "Confirm cancellation" : "Cancel agreement"))
                {
                    if (confirmation!=d.artist) { confirmation=d.artist; return; }
                    Feedback(y.Cancel(d),"Agreement canceled.");
                    confirmation=null;
                }
            }
        }

        void ReleaseSales(FirstYear y)
        {
            var rows=desk.Catalog.OrderByDescending(t=>t.ledger.copies).ToArray();
            Line(26,25,744,"Catalog by lifetime copies sold",19,true);
            if (rows.Length==0) { Line(26,90,974,"After signing, check sales, series fans, publisher gains and late penalties here."); return; }
            var t=rows[Page(rows.Length)];
            var l=t.ledger;
            Line(26,80,960,t.name+"     "+(string.IsNullOrEmpty(l.ending) ? "Ongoing" : l.ending),19,true);
            Line(26,122,970,$"{t.genre}     {t.cycle}     {t.scores.Count} releases     {(l.direct ? "Self-published" : "Magazine")}");
            Line(26,173,974,$"Lifetime    {l.copies:N0} copies     •     {Cash(l.revenue)}     •     {l.grossFans:N0} new fans",17,true);
            Line(26,209,970,$"Last chapter    {l.lastCopies:N0} copies     •     {ChapterCash(l)}     •     {10*l.lastLate}% delay penalty     •     {l.lastPublisherGain:N0} publisher gains");
            Line(26,247,975,$"{l.seriesFans:N0} series fans     •     +{l.lastGain:N0} gained     •     −{l.lastLoss:N0} lost     •     {l.both.Sum():N0} follow both");
            Line(26,288,977,$"Publisher fans credited to this title    {l.credit.Sum():N0}     "+(l.qualified ? "Eligible one-shot" :
                t.completed ? "Closed" : $"Next release due week {l.expected}"));
            if (YearButton(26,365,220,"View title")) { SelectTitle(t); yearTab=0; }
            if (!t.completed && YearButton(266,365,285,l.direct ? "Switch to magazine" : "Switch to self-publishing",y.Data.selfPublishing)) l.direct=!l.direct;
            if (t.completed && YearButton(266,365,285,"Approach for new work",y.Data.chapterDeals))
                Feedback(y.Approach(t,editors.FirstOrDefault(e=>y.CanWork(e) && y.Free(e)>0)),"Open Inbox to bid.");
        }

        void Finance(FirstYear y)
        {
            var p=office.World.Player;
            var b=y.Player.current;
            Line(25,25,973,$"Cash    {Cash(p.cashCents)}     Monthly operating profit    {Cash(b.Profit)}",18,true);
            Line(25,70,974,$"Next week    Payroll {Cash(y.WeeklyWages)}    •    Contracts {Cash(y.Scheduled(1))}    •    Rent {Cash(y.WeeklyRent(p))}");
            Line(25,95,980,$"Loans    {y.Data.loans.Count} of {office.World.PlayerRules.LoanSlots} slots     {y.Player.negative} of 4 negative weeks",16,true);
            int row=0;
            foreach (var loan in y.Data.loans.ToArray())
            {
                int pos=130+row++*43;
                string label=loan.bailout ? "Bailout" : loan.family ? "Family" : "Bank";
                Line(26,pos+4,600,$"{label}   {Cash(loan.principal)}   •   {loan.rate:P2}   •   {Cash(loan.Payment)} per month   •   {loan.remaining} left",15);
                int j=0;
                foreach (int percent in new[]{5,10,50,100})
                    if (YearButton(622+j++*97,pos,90,"Pay "+percent+"%")) Feedback(y.Repay(loan,percent),"Principal reduced.");
            }
            for(int i=0;i<3;i++)
            {
                int years=i==2 ? 5 : i+1;
                int x=26+i*331;
                int pos=255;
                var loan=new Loan { principal=y.LoanLimit(years),remaining=12*years,rate=y.BankRate };
                bool unlocked=y.LoanUnlocked(years);
                string key="loan"+years;
                PanelCard(x,pos,319,162);
                Line(x+12,pos+7,151,years==1 ? "1 year" : years+" years",18,true);
                Chip(Dir(x+159,pos+8,147,28),$"{loan.rate:P2} APR");
                Line(x+12,pos+41,292,"Limit    "+Cash(loan.principal),15);
                Line(x+12,pos+69,292,$"{loan.remaining} payments    {Cash(loan.Payment)} monthly",14);
                bool free=y.Data.loans.Count<office.World.PlayerRules.LoanSlots;
                string label=!unlocked ? "Research required" : !free ? "No open loan slots" : confirmation==key ? "Confirm loan" : "Choose loan";
                if (!YearButton(x+12,pos+111,295,label,free && unlocked,confirmation==key)) continue;
                if (confirmation!=key) { confirmation=key; return; }
                Feedback(y.Borrow(loan.principal,years),"Bank loan issued.");
                confirmation=null;
                return;
            }
            if (YearButton(26,437,980,confirmation=="bail" ? "Confirm one-time bailout" :
                $"Family bailout    {Cash(y.BailoutReserve)} reserve + bank payoff",!y.Data.bailed))
            {
                if (confirmation!="bail") { confirmation="bail"; return; }
                Feedback(y.Bailout(),"Bailout funded.");
                confirmation=null;
            }
        }

        void Reports(FirstYear y)
        {
            var reports=y.Data.reports;
            Period breakdown=null;
            if(YearButton(26,24,144,"Monthly",true,!yearly)) { yearly=false; companyPage=0; }
            if(YearButton(182,24,144,"Yearly",true,yearly)) { yearly=true; companyPage=0; }
            Line(349,29,419,$"{reports.Count} months closed",16,true);
            if (reports.Count>0)
            {
                int periods=yearly ? (reports.Count+11)/12 : reports.Count;
                int index=periods-1-Page(periods);
                Period m=yearly ? y.YearReport(index) : reports[index];
                if (YearButton(600,22,164,"View Recap")) ShowRecap(y,index,yearly);
                string date=(1980+(m.week-1)/48)+(yearly ? m.week%48==0 ? "   Full Year" : "   Year to Date" : "   Month "+((m.week-1)%48/4+1));
                Line(26,76,959,$"{date}    •    {m.copies:N0} copies    •    {m.fans:N0} publisher fans",17,true);
                Line(26,120,310,m.hasDetails ? $"Starting Cash    {RecapCash(m.startCash)}" : "Starting Cash    —",16,true);
                Line(347,120,310,$"Ending Cash    {RecapCash(m.cash)}",16,true);
                var change=Dir(666,111,338,46);
                PanelCard(666,111,338,46);
                Line(677,120,124,"Total Change",16,true);
                skin.Text(Dir(801,120,157,28),m.hasDetails ? RecapCash(m.CashChange,true) : "—",
                    17*S,RecapTone(m.hasDetails ? m.CashChange : 0),false,TextAnchor.MiddleRight);
                skin.Symbol(Dir(972,127,17,14),BuildMenuSkin.Icon.View,skin.Ink);
                hover.Begin(m);
                if (hover.Show(change,BreakdownBounds(m,Dir(650,162,354,0),S))) breakdown=m;
            }
            else Line(26,95,960,"Your first report will appear when January closes.");
            int i=0;
            foreach (var entry in y.Data.history.Take(5)) Line(26,207+29*i++,965,entry,15);
            Line(26,369,970,"Save the studio and office from the game menu. The latest monthly autosave is kept separately.",15);
            if (YearButton(26,416,222,"Save game")) { TogglePublishing(); OpenSaves(true); }
            if (YearButton(266,416,222,"Load game")) { TogglePublishing(); OpenSaves(false); }
            if (breakdown!=null) CashBreakdown(breakdown,hover.Panel,S);
        }
    }
}
