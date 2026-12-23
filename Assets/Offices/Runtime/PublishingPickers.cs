using System;
using System.Collections.Generic;
using MyMangaPublisher.Gameplay;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        enum PublishPick { Closed, Editor, Mangaka, Genre, Topic, Secondary }
        PublishPick picking;
        readonly List<int> pickRows = new();
        int pickPage;
        bool allChoices;

        Genre OpeningGenre => office.World.Settings.IsStart ? office.World.Settings.mainGenre : Genre.Shonen;
        bool OpeningKnowledge(Genre genre) => genre == OpeningGenre ||
            genre == (office.World.Settings.IsStart ? office.World.Settings.secondaryGenre : Genre.Kodomo);

        // Opening knowledge until the publisher's research ledger is live.
        bool Known(int index)
        {
            if ((allChoices && office.DebugMode) || index<0) return true;
            if (office.World.Year is FirstYear year)
                return picking==PublishPick.Genre ? year.Known((Genre)index) : year.Known(index);
            if (picking==PublishPick.Genre) return OpeningKnowledge((Genre)index);
            return DemoTopic(index);
        }

        static bool DemoTopic(int index)
        {
            return index>=0 && StoryRules.Topics[index] is "Fantasy" or "Mecha" or "Monster / Kaiju";
        }

        public bool DismissPublishingLayer()
        {
            if (researchChoice!=null) researchChoice=null;
            else if(agreementMenu || scheduleMenu) agreementMenu=scheduleMenu=false;
            else if (openPitch!=null) ClosePitch();
            else if (filterDraft!=null) filterDraft = null;
            else if (choosingOrder) choosingOrder = false;
            else if (picking!=PublishPick.Closed) picking = PublishPick.Closed;
            else if (editingCover!=null) CloseStudio(false);
            else return false;
            office.Sound?.PlayEffect("ui_key");
            return true;
        }

        bool SecondaryAvailable => office.World.Year?.Data.secondTopics==true || office.DebugMode && allChoices;

        void ShowChoices(PublishPick field)
        {
            if (field==PublishPick.Secondary && !SecondaryAvailable) return;
            picking = field;
            pickPage = 0;
            pickRows.Clear();
            choosingOrder = false;
            if (field is PublishPick.Editor or PublishPick.Mangaka)
            {
                FilterCards(true);
                return;
            }
            if (field==PublishPick.Secondary) pickRows.Add(-1);
            int count = field==PublishPick.Genre ? covers.palettes.Length : StoryRules.Topics.Count;
            for (int group=0; group<2; group++)
                for (int i=0; i<count; i++)
                    if (Known(i)==(group==0)) pickRows.Add(i);
        }

        void PickField(int y, PublishPick field, string label, string value, int width=285, bool enabled=true)
        {
            Line(348,y+4,162,label,16,true);
            var rect = Dir(524,y,width,38);
            Box(rect,skin.Edge,skin.Radius*S);
            Box(Inset(rect,1),enabled && Hot(rect) ? skin.Hover : skin.Card,skin.Radius*S);
            if (!enabled)
            {
                Box(Inset(rect,1),Color.Lerp(skin.Paper,skin.Edge,.2f),skin.Radius*S);
                skin.Text(Dir(536,y+5,width-50,28),value,14*S,Color.Lerp(skin.Ink,skin.Card,.32f),false,TextAnchor.MiddleLeft);
                skin.Symbol(Dir(524+width-25,y+11,14,15),Icon.Lock,skin.Ink);
                return;
            }
            Line(536,y+5,width-50,value,15);
            var arrow = Dir(524+width-25,y+12,12,13);
            var transform = GUI.matrix;
            GUIUtility.RotateAroundPivot(90,arrow.center);
            skin.PlaySymbol(arrow,false,skin.Ink);
            GUI.matrix = transform;
            if (RosterClick(rect)) ShowChoices(field);
        }

        void SelectChoice(int index)
        {
            switch (picking)
            {
                case PublishPick.Editor:
                    if (selectedTitle==null) editorIndex = index;
                    else desk.Assign(selectedTitle,editors[index]);
                    break;
                case PublishPick.Mangaka: artistIndex = index; break;
                case PublishPick.Genre:
                    draftGenre = (Genre)index;
                    if (!StoryRules.Allows(draftGenre,primary)) primary = fantasy;
                    if (!StoryRules.Allows(draftGenre,secondary)) secondary = -1;
                    RefreshArtwork();
                    break;
                case PublishPick.Topic:
                    primary = index;
                    if (primary==secondary) secondary = -1;
                    RefreshArtwork();
                    break;
                case PublishPick.Secondary:
                    secondary = index;
                    RefreshArtwork();
                    break;
            }
            picking = PublishPick.Closed;
        }

        void DrawChoices()
        {
            bool staff = picking is PublishPick.Editor or PublishPick.Mangaka;
            bool genres = picking==PublishPick.Genre;
            bool secondaryTopic = picking==PublishPick.Secondary;
            string label = secondaryTopic ? "Second topic" : picking.ToString();
            int selected = picking switch
            {
                PublishPick.Editor => selectedTitle==null ? editorIndex : selectedTitle.vacant ? -1 : editors.IndexOf(desk.Editor(selectedTitle)),
                PublishPick.Mangaka => artistIndex,
                PublishPick.Genre => (int)draftGenre,
                PublishPick.Topic => primary,
                _ => secondary
            };
            var area = Dir(30,-25,980,610);
            if (ClickedOutside(area))
            {
                DismissPublishingLayer();
                return;
            }
            Box(area,skin.Edge,skin.Radius*S);
            Box(Inset(area,2),skin.Paper,skin.Radius*S);
            Line(55,-3,700,staff ? picking==PublishPick.Editor ? "Assign an editor" : "Available mangaka" : label,22,true);
            if (DirButton(Dir(884,-6,100,37),"Back"))
            {
                if (filterDraft!=null) filterDraft=null;
                else if (choosingOrder) choosingOrder=false;
                else picking=PublishPick.Closed;
                return;
            }
            if (staff) { DrawStaff(selected); return; }
            string info = allChoices ? "All research available for testing. Incompatible choices stay disabled." :
                "Known choices appear first. Gray choices require research or a different combination.";
            Line(55,43,924,info,16);
            const int columns = 4, size = columns*7;
            int width = 936/columns;
            for (int slot=0;slot<size && slot+pickPage*size<pickRows.Count;slot++)
            {
                int i = pickRows[slot+pickPage*size];
                string name = genres ? ((Genre)i).ToString() : i<0 ? "None" : StoryRules.Topics[i];
                bool valid = Known(i) && (genres || i<0 || (StoryRules.Allows(draftGenre,i) && (!secondaryTopic || i!=primary)));
                var rect = Dir(54+slot%columns*width,91+slot/columns*59,width-10,49);
                if (DirButton(rect,name,valid && selected==i,valid)) { SelectChoice(i); return; }
            }
            if (office.DebugMode && DirButton(Dir(55,523,250,38),allChoices ? "Use demo research" : "Test all research"))
            {
                allChoices = !allChoices;
                if (!allChoices)
                {
                    if (!OpeningKnowledge(draftGenre)) draftGenre = OpeningGenre;
                    if (!DemoTopic(primary)) primary = fantasy;
                    if (!SecondaryAvailable || !DemoTopic(secondary) || secondary==primary) secondary=-1;
                    RefreshArtwork();
                }
                ShowChoices(picking);
            }
            if (pickRows.Count>size) Pager(691,523,290,ref pickPage,pickRows.Count,size);
        }
    }
}
