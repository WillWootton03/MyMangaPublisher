using MyMangaPublisher.Gameplay;
using MyMangaPublisher.Simulation;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        int recapWeek;
        float recapScroll;
        Period recapPeriod;
        bool resumeAfterRecap, recapAnnual;
        public bool MonthRecapOpen => recapWeek != 0;

        // Called after the closing ledger has been posted. The previous month is immutable on replay.
        internal void OpenMonthRecap(int week)
        {
            if (MonthRecapOpen || StartMenuOpen || office.World == null || office.World.AwaitingEditor) return;
            var y=office.World.Year;
            bool december=week%48==0;
            if (y!=null && y.Data.reports.Count>0) ShowRecap(y,(week-1)/(december ? 48 : 4),december);
        }

        void ShowRecap(FirstYear y,int index,bool annual)
        {
            recapScroll=0;
            hover.Reset();
            recapAnnual=annual;
            recapPeriod=annual ? y.YearReport(index) : y.Data.reports[index];
            recapWeek=recapPeriod.week;
            resumeAfterRecap=!office.Clock.Paused;
            office.Clock.Pause();
            office.Sound?.PlayMonthRecap(opening:true);
        }

        internal void CloseMonthRecap()
        {
            if (!MonthRecapOpen || office.World?.Year?.PendingBreak!=null) return;
            hover.Reset();
            recapWeek=0;
            recapPeriod=null;
            office.Sound?.PlayMonthRecap(opening:false);
            if (resumeAfterRecap) office.Clock.Resume();
            resumeAfterRecap=false;
        }

        Color RecapTone(long amount)
        {
            if (amount==0) return skin.Ink;
            bool dark=skin.Card.grayscale<.45f;
            if (amount>0) return dark ? new Color32(113,226,154,255) : new Color32(21,116,65,255);
            return dark ? new Color32(255,144,133,255) : new Color32(179,50,44,255);
        }

        static string RecapCash(long amount,bool sign=false) =>
            amount<0 ? "−"+Cash(-amount) : (sign && amount>0 ? "+" : "")+Cash(amount);

        // Reconcile the exact closed balances. Borrowing and gifts change cash outside operations.
        static long OtherCashFlow(Period p) => p.CashChange-p.Profit+p.other+p.payments;

        static Rect BreakdownBounds(Period p,Rect panel,float scale)
        {
            int rows=6+(p.hasDetails ? 1 : 0)+(p.payments!=0 ? 1 : 0)+(p.other!=0 ? 1 : 0)
                +(p.hasDetails && OtherCashFlow(p)!=0 ? 1 : 0);
            panel.height=(rows*25+20)*scale;
            return panel;
        }

        void CashBreakdown(Period p,Rect panel,float scale)
        {
            long inflows=OtherCashFlow(p);
            Box(new Rect(panel.x,panel.y+4*scale,panel.width,panel.height),Shade,skin.Radius*scale);
            FramedBox(panel,skin.Edge,skin.Card,scale,skin.Radius*scale);
            float top=panel.y+10*scale;
            void Row(string label,long value,bool small=false,bool signed=false,bool colored=true)
            {
                float inset=(small ? 27 : 13)*scale;
                float size=(small ? 13 : 15)*scale;
                skin.Text(new Rect(panel.x+inset,top,175*scale,25*scale),label,size,skin.Ink,false,TextAnchor.MiddleLeft,!small);
                skin.Text(new Rect(panel.xMax-158*scale,top,145*scale,25*scale),RecapCash(value,signed),size,
                    colored ? RecapTone(value) : skin.Ink,false,TextAnchor.MiddleRight,!small);
                top+=25*scale;
            }
            Row("Revenue",p.sales,colored:false);
            Row("Operating Expenses",-p.Expenses);
            Row("Staff Pay",p.wages,true,colored:false);
            Row("Contracts",p.installments,true,colored:false);
            Row("Rent",p.rent,true,colored:false);
            Box(new Rect(panel.x+13*scale,top,panel.width-26*scale,scale),skin.Edge);
            Row("Operating Profit",p.Profit);
            if (p.payments!=0) Row("Loan Payments",-p.payments);
            if (p.other!=0) Row("Other Spending",-p.other);
            if (p.hasDetails && inflows!=0) Row("Other Cash Flow",inflows,signed:true);
            if (p.hasDetails)
            {
                Box(new Rect(panel.x+13*scale,top,panel.width-26*scale,scale),skin.Edge);
                Row("Total Change",p.CashChange,signed:true);
            }
        }

        void DrawMonthRecap()
        {
            var y=office.World.Year;
            var request=y.PendingBreak;
            float width=request==null ? 928 : 648, height=request==null ? 586 : 344;
            float s=Mathf.Min(Mathf.Max(.84f,S),Mathf.Min(layout.Width/(width+32),layout.Height/(height+32)));
            float left=(layout.Width-width*s)/2, top=(layout.Height-height*s)/2;
            Rect Part(float x,float v,float w,float h) => new(left+x*s,top+v*s,w*s,h*s);
            void Text(float x,float v,float w,string text,int size=16,bool bold=false,bool right=false) =>
                skin.Text(Part(x,v,w,26),text,size*s,skin.Ink,false,right ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft,bold);
            void Card(float x,float v,float w,float h) =>
                FramedBox(Part(x,v,w,h),skin.Edge,skin.Card,s,skin.Radius*s);

            hover.Begin(recapPeriod);
            var cashPanel=BreakdownBounds(recapPeriod,Part(554,146,354,0),s);
            bool overCash=request==null && hover.Show(Part(618,67,290,74),cashPanel);
            bool overFans=request==null && hover.Show(Part(618,151,290,62),Part(582,218,326,74));
            float radius=skin.Radius*s;
            Box(new Rect(0,0,layout.Width,layout.Height),new Color(.025f,.04f,.06f,.53f));
            Box(Part(0,6,width,height),Shade,radius);
            FramedBox(Part(0,0,width,height),skin.PaperStyle ? skin.Trim : skin.Edge,skin.Paper,2*s,radius);
            skin.Banner(Part(2,2,width-4,52));
            string month=MonthNames[CalendarDate.MonthOfYear(recapWeek)-1];
            int year=CalendarDate.Year(recapWeek);
            string heading=request!=null ? $"Break Request    •    {month} {year}" :
                recapAnnual ? (recapWeek%48==0 ? $"Year in Review    •    {year}" : $"Year to Date    •    {year}") :
                $"Month Recap    •    {month} {year}";
            skin.Text(Part(52,2,width-104,50),heading,23*s,skin.Head);

            Color gain=RecapTone(1), loss=RecapTone(-1);
            if (request!=null)
            {
                var artist=office.World.Publishing.Artist(request);
                Text(24,68,600,$"{artist.name}    •    {request.name}",20,true);
                Text(24,103,600,$"Stress {artist.stress:0.#}     •     1 week off     •     {y.Data.breakRequests.Count} pending");
                Card(22,147,295,114);
                Card(331,147,295,114);
                Text(36,157,268,"Delay 1 Week",17,true);
                void Effect(int x,int v,string value,Color color) =>
                    skin.Text(Part(x,v,267,26),value,15*s,color,false,TextAnchor.MiddleLeft,true);
                Effect(36,188,"−10 stress    +5 relationship",gain);
                int lost=FirstYear.BreakFanLoss(request);
                Effect(36,216,$"{(-lost):+#,0;−#,0;0} series {(lost==1 ? "fan" : "fans")}    (2%)",lost>0 ? loss : skin.Ink);
                Text(345,157,267,artist.stress>=95 ? "Mandatory Burnout" : "Continue Work",17,true);
                Effect(345,188,"+5 stress    −10 relationship",loss);
                Effect(345,216,"Illness risk ↑    4 weeks",loss);
                bool grant=DirButton(Part(22,278,295,44),"Approve break",true);
                if (grant || DirButton(Part(331,278,295,44),"Refuse"))
                {
                    if (y.DecideBreak(request,grant) && recapAnnual && y.PendingBreak==null)
                        recapPeriod=y.YearReport((recapWeek-1)/48);
                }
                return;
            }

            var close=Part(width-47,8,38,38);
            if (Hot(close)) Box(close,Color.Lerp(skin.Tab,skin.Trim,.2f),radius);
            skin.Symbol(Inset(close,9*s),Icon.Close,skin.Head);
            if (GUI.Button(close,GUIContent.none,GUIStyle.none)) { CloseMonthRecap(); return; }
            if (recapWeek%48==0 && DirButton(Part(16,10,135,34),recapAnnual ? "December" : "Full Year"))
            {
                recapScroll=0;
                hover.Reset();
                recapAnnual=!recapAnnual;
                recapPeriod=recapAnnual ? y.YearReport(recapWeek/48-1) : y.Data.reports[recapWeek/4-1];
            }

            var p=recapPeriod;
            // Only the main balances and fan movement stay on the page.
            void Stat(int column,string caption,string value,bool smaller=false,long delta=0,bool detail=false)
            {
                int x=20+299*column, v=smaller ? 151 : 67;
                Card(x,v,290,smaller ? 62 : 74);
                Text(x+12,v+4,254,caption,14);
                if (detail) skin.Symbol(Part(x+259,v+10,17,14),Icon.View,skin.Ink);
                skin.Text(Part(x+12,v+(smaller ? 26 : 30),266,smaller ? 29 : 36),
                    value,(smaller ? 18 : 22)*s,RecapTone(delta),false,TextAnchor.MiddleLeft,true);
            }
            Stat(0,"Starting Cash",p.hasDetails ? RecapCash(p.startCash) : "—");
            Stat(1,"Ending Cash",RecapCash(p.cash));
            Stat(2,"Total Change",p.hasDetails ? RecapCash(p.CashChange,true) : "—",delta:p.hasDetails ? p.CashChange : 0,detail:true);
            Stat(0,"Outstanding Debt",p.hasDetails ? Cash(p.debt) : "—",true);
            Stat(1,"Publisher Fans",p.fans.ToString("N0"),true);
            Stat(2,"Fan Change",p.hasDetails ? $"{p.publisherChange:+#,0;−#,0;0}" : "—",true,p.publisherChange,p.hasDetails);

            string fullName=null;
            void Name(float x,float v,float w,string name)
            {
                var display=skin.FitTitle(name,w*s,15*s,false);
                Text(x,v,w,display,15,true);
                if (display!=name && hover.Show(Part(x,v,w,26),Part(34,v+29,860,42))) fullName=name;
            }
            Card(20,224,522,220);
            Text(34,231,240,"Bestsellers",17,true);
            Text(278,231,104,"Copies",14,false,true);
            Text(388,231,140,"Revenue",14,false,true);
            Box(Part(34,261,494,1),skin.Edge);
            if (!p.hasDetails || (p.byTitle?.Count ?? 0)==0)
                Text(34,280,480,p.hasDetails ? "No releases" : "Partial history",15);
            for (int i=0;p.hasDetails && i<Mathf.Min(5,p.byTitle?.Count ?? 0);i++)
            {
                var item=p.byTitle[i];
                int v=266+i*27;
                Text(34,v,23,(i+1).ToString(),14);
                Name(59,v,213,y.Title(item.title).name);
                Text(278,v,104,item.copies.ToString("N0"),15,false,true);
                Text(388,v,140,Cash(item.revenue),15,true,true);
            }
            Box(Part(34,405,494,1),skin.Edge);
            Text(34,411,235,"All Titles",15,true);
            Text(278,411,104,p.copies.ToString("N0"),15,true,true);
            Text(388,411,140,Cash(p.sales),15,true,true);

            Card(552,224,356,220);
            void Highlight(int v,string caption,string name,string value)
            {
                Text(566,v,182,caption,14);
                Text(748,v,146,value,16,true,true);
                Name(566,v+25,328,name);
            }
            bool chapter=!string.IsNullOrEmpty(p.chapterTitle), arc=!string.IsNullOrEmpty(p.arcTitle);
            Highlight(231,"Top Chapter",chapter ? $"{y.Title(p.chapterTitle).name}    •    Ch. {p.chapterNumber}" : "—",
                chapter ? $"{p.chapterQuality}%" : "");
            Box(Part(566,292,328,1),skin.Edge);
            Highlight(297,"Top Completed Arc",arc ? $"{y.Title(p.arcTitle).name}    •    {y.Title(p.arcTitle).arcs[p.arcNumber-1].kind}" : "—",
                arc ? $"{p.arcQuality:0.#}%" : "");
            Box(Part(566,358,328,1),skin.Edge);
            if (recapAnnual)
            {
                TitleSales best=null;
                if (p.hasDetails && p.byTitle!=null)
                    foreach (var row in p.byTitle) if (best==null || row.revenue>best.revenue) best=row;
                Highlight(369,"Top Revenue",best==null ? "—" : y.Title(best.title).name,best==null ? "" : Cash(best.revenue));
            }
            else
            {
                Text(566,369,220,"Market Share    •    4 weeks",14);
                Text(786,369,108,p.hasDetails ? $"{p.MarketPercent:0.00}%" : "—",16,true,true);
                Box(Part(566,407,328,9),skin.Edge,3*s);
                if (p.hasDetails && p.MarketPercent>0)
                    Box(Part(566,407,328*Mathf.Clamp01((float)p.MarketPercent/100),9),skin.Accent,3*s);
            }

            Card(20,455,888,92);
            int count=p.notes?.Count ?? 0;
            Text(34,459,400,count>0 ? $"Inbox    •    {count}" : "Inbox",16,true);
            if (count==0) Text(34,489,850,"No notices",15);
            else if (count<=2)
            {
                for (int i=0;i<count;i++) Text(34,486+i*26,858,p.notes[i],15);
            }
            else
            {
                var view=Part(34,486,860,52);
                const float row=26;
                recapScroll=skin.ScrollRows(view,recapScroll,count,2,s);
                GUI.BeginGroup(view);
                int first=Mathf.FloorToInt(recapScroll);
                for (int i=first;i<Mathf.Min(count,first+3);i++)
                    skin.Text(new Rect(0,(i-recapScroll)*row*s,view.width-22*s,row*s),
                        p.notes[i],15*s,skin.Ink,false,TextAnchor.MiddleLeft,false);
                GUI.EndGroup();
            }
            if (office.AutosaveStatus!=null && recapWeek==y.Week)
                skin.Text(Part(20,550,888,30),office.AutosaveStatus,15*s,skin.Ink);

            // Keep detail overlays above the report without changing its layout.
            if (overCash) CashBreakdown(p,cashPanel,s);
            else if (p.hasDetails && overFans)
            {
                Card(582,218,326,74);
                Text(595,226,154,"Publisher Fans",15);
                Text(595,255,154,"Series Fans",15);
                skin.Text(Part(752,226,142,26),$"{p.publisherChange:+#,0;−#,0;0}",15*s,
                    RecapTone(p.publisherChange),false,TextAnchor.MiddleRight);
                skin.Text(Part(752,255,142,26),$"{p.seriesChange:+#,0;−#,0;0}",15*s,
                    RecapTone(p.seriesChange),false,TextAnchor.MiddleRight);
            }
            else if (fullName!=null)
            {
                FramedBox(hover.Panel,skin.Edge,skin.Card,s,skin.Radius*s);
                skin.Text(Inset(hover.Panel,6*s),fullName,16*s,skin.Ink,false,TextAnchor.MiddleLeft);
            }
        }
    }
}
