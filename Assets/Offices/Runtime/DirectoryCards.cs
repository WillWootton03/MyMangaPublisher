using System;
using MyMangaPublisher.Gameplay;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        void Chip(Rect rect,string text)
        {
            if (Event.current.type!=EventType.Repaint) return;
            FramedBox(rect,skin.Edge,Color.Lerp(skin.Card,skin.Trim,.12f),S,3*S);
            skin.Text(Inset(rect,3*S),text,14*S,skin.Ink);
        }

        void Initials(Rect rect,string name,bool round=false)
        {
            if (Event.current.type!=EventType.Repaint || string.IsNullOrWhiteSpace(name)) return;
            Box(rect,skin.Tab,round ? rect.height/2 : skin.Radius*S);
            if (name=="Sekihana") name="Seki Hana";
            int pos=1;
            while(pos<name.Length && !(char.IsWhiteSpace(name[pos-1]) || char.IsLower(name[pos-1]) && char.IsUpper(name[pos]))) pos++;
            while(pos<name.Length && char.IsWhiteSpace(name[pos])) pos++;
            skin.Monogram(rect,char.ToUpperInvariant(name[0]).ToString(),
                pos<name.Length ? char.ToUpperInvariant(name[pos]).ToString() : null);
        }

        void DrawPublisher(Publisher p)
        {
            Chip(Dir(432,234,134,32),"Tier "+p.tier);
            Chip(Dir(573,234,138,32),"Office "+p.officeTier);
            Chip(Dir(718,234,144,32),p.style.ToString());
            Chip(Dir(869,234,147,32),(p.IsPlayer ? office.World.Settings.mainGenre : p.rivalFocus).ToString());
            Line(432,272,585,$"{Cash(p.cashCents)}    Loan {Cash(p.loanCents)}    {p.fans:N0} fans    {p.prestige:0.#} prestige",15,true);
            int count=0;
            for(int i=0;i<4;i++)
            {
                int total=i switch { 0=>firmStaff.Count,1=>currentBooks.Count,2=>firmAuthors.Count,_=>pastBooks.Count };
                string label=i switch { 0=>"Staff",1=>"Publishing",2=>"Mangaka",_=>"Archive" };
                if(DirButton(Dir(432+i*147,308,141,34),$"{label} ({total})",i==firmTab))
                {
                    firmTab=i; firmPage=0;
                    return;
                }
                if(i==firmTab) count=total;
            }
            if (count==0) { Line(444,376,540,"Nothing here yet."); return; }
            for(int i=0;i<4 && firmPage*4+i<count;i++)
            {
                int index=firmPage*4+i,y=350+42*i;
                var rect=Dir(432,y,583,37);
                if (firmTab is 0 or 2)
                {
                    Person person=firmTab==0 ? firmStaff[index] : firmAuthors[index];
                    Box(rect,Hot(rect) ? skin.Hover : skin.Card,3*S);
                    Line(445,y+4,280,person.name,16,true);
                    Chip(Dir(744,y+4,155,29),KindOf(person));
                    Chip(Dir(909,y+4,94,29),"Tier "+person.tier);
                    if (RosterClick(rect)) { InspectParty(person); return; }
                }
                else
                {
                    var t=(firmTab==1 ? currentBooks : pastBooks)[index];
                    Box(rect,skin.Card,3*S);
                    Line(442,y+4,267,t.name,16,true);
                    Chip(Dir(715,y+4,122,29),t.genre.ToString());
                    Chip(Dir(844,y+4,162,29),t.scores.Count+" chapters");
                }
            }
            if (count>4) DirPager(432,583,count,4,ref firmPage);
        }
    }
}
