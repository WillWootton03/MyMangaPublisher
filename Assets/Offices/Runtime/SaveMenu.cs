using System;
using System.Collections.Generic;
using MyMangaPublisher.Simulation;
using UnityEngine;
using static MyMangaPublisher.Offices.BuildMenuSkin;

namespace MyMangaPublisher.Offices
{
    internal sealed partial class BuildMenu
    {
        const int SlotsPerPage = 4;
        List<StudioSlot> saveSlots;
        StudioSlot confirmSlot;
        string saveName, saveMessage;
        int savePage;

        void RefreshSlots()
        {
            savePage = 0;
            confirmSlot = null;
            saveMessage = null;
            try
            {
                saveSlots = office.Saves.List(out var unreadable);
                if (menuPage == MenuPage.Save)
                    saveSlots.RemoveAll(slot => slot.automatic || slot.studio != office.StudioId);
                if (unreadable > 0) saveMessage = "Some saves could not be read.";
            }
            catch (Exception error)
            {
                saveSlots = new List<StudioSlot>();
                saveMessage = "Unable to read the saves folder.";
                Debug.LogWarning(saveMessage + " " + error.Message);
            }
        }

        void OpenSaves(bool writing)
        {
            if (StartMenuOpen) startPage = StartPage.Load;
            else ShowPage(writing ? MenuPage.Save : MenuPage.Load);
            saveName = "";
            RefreshSlots();
        }

        internal void StudioLoaded()
        {
            startPage = StartPage.Closed;
            menuPage = MenuPage.Closed;
            ReleaseTitle();
            ClearTimings();
            Reset();
            ForgetPublishingRoster();
            expanded = null;
            trackerScroll = Vector2.zero;
            saveSlots = null;
            confirmSlot = null;
            recapWeek = 0;
            recapPeriod = null;
            resumeAfterRecap = false;
            if (office.World?.Year?.PendingBreak!=null) OpenMonthRecap(office.World.Year.Week);
        }

        // Continue tries the most recent readable game, including manual saves.
        // Choosing a specific slot never silently loads a different one.
        void RequestLoad(StudioSlot selected)
        {
            office.WithLoadingScreen(() =>
            {
                if (selected == null)
                {
                    foreach (var slot in saveSlots)
                        if (office.LoadStudio(slot)) return;
                }
                else if (office.LoadStudio(selected)) return;

                if (StartMenuOpen) startPage = StartPage.Load;
                RefreshSlots();
                saveMessage = selected == null ? "No valid saves found." : "This save cannot be loaded. Try another one.";
            });
        }

        void WriteSlot(StudioSlot replace)
        {
            string name = replace?.name ?? saveName.Trim();
            if (replace == null)
            {
                confirmSlot = saveSlots.Find(slot => string.Equals(name, slot.name, StringComparison.OrdinalIgnoreCase));
                if (confirmSlot != null) return;
            }
            try
            {
                office.SaveStudio(name, replace);
                RefreshSlots();
                saveName = "";
                saveMessage = "Game saved.";
            }
            catch (Exception error)
            {
                confirmSlot = null;
                saveMessage = "Save failed. Check disk space and folder permissions.";
                Debug.LogWarning("Unable to save game. " + error.Message);
            }
        }

        static string SlotDate(int week) =>
            $"{MonthNames[CalendarDate.MonthOfYear(week)-1]} {CalendarDate.Year(week)}   ·   Week {CalendarDate.WeekOfMonth(week)}";

        void DrawSaves()
        {
            bool writing = menuPage == MenuPage.Save;
            float s = Mathf.Min(S, layout.Width/710f, layout.Height/560f);
            Rect Part(float x, float y, float w, float h) =>
                new(layout.Width/2f+(x-336)*s, layout.Height/2f+(y-266)*s, w*s, h*s);
            void Back()
            {
                if (confirmSlot != null) { confirmSlot = null; return; }
                if (StartMenuOpen) BackFromStart();
                else Escape();
            }
            if (!StartMenuOpen && ClickedOutside(Part(0,0,672,532))) { Back(); return; }
            Box(new Rect(0,0,layout.Width,layout.Height),new Color(.02f,.04f,.05f,.54f));
            Box(Part(0,6,672,532),Shade,skin.Radius*s);
            FramedBox(Part(0,0,672,532),skin.PaperStyle ? skin.Trim : skin.Edge,skin.Paper,2*s,skin.Radius*s);
            skin.Banner(Part(2,2,668,54));
            skin.Text(Part(54,2,564,54), writing ? "Save Game" : "Load Game",24*s,skin.Head);
            var back = Part(10,9,40,40);
            skin.Symbol(Inset(back,9*s),Icon.Left,skin.Head);
            if (RosterClick(back)) { Back(); return; }

            if (confirmSlot != null)
            {
                skin.Text(Part(24,132,624,42),writing ? "Replace this save?" : "Load this game?",23*s,skin.Ink);
                skin.Text(Part(24,188,624,38),confirmSlot.name,20*s,skin.Ink);
                skin.Text(Part(24,225,624,30),confirmSlot.company + "    ·    " + SlotDate(confirmSlot.week),16*s,skin.Ink);
                skin.Text(Part(24,276,624,34),writing ? "The previous version will be overwritten." :
                    "Unsaved progress in your current game will be lost.",16*s,skin.Ink);
                if (DirButton(Part(119,356,206,44),"Cancel")) { confirmSlot = null; return; }
                if (DirButton(Part(347,356,206,44),writing ? "Replace save" : "Load game",true))
                {
                    if (writing) WriteSlot(confirmSlot);
                    else RequestLoad(confirmSlot);
                }
                return;
            }

            if (writing)
            {
                saveName = DirInput(Part(24,76,454,42), saveName, 36, "Name your save");
                if (DirButton(Part(492,76,156,42),"Save",!string.IsNullOrWhiteSpace(saveName),
                    !string.IsNullOrWhiteSpace(saveName))) { WriteSlot(null); return; }
            }
            else skin.Text(Part(24,72,624,44),"All studios    ·    Newest saves first",17*s,skin.Ink,false,TextAnchor.MiddleLeft);

            if (saveSlots.Count == 0)
                skin.Text(Part(20,231,632,48),writing ? "No manual saves for this studio yet." : "No saved games yet.",18*s,skin.Ink);
            for (int i = 0; i < SlotsPerPage; i++)
            {
                int index = savePage * SlotsPerPage + i;
                if (index >= saveSlots.Count) break;
                var slot = saveSlots[index];
                float top = 135 + 78*i;
                var row = Part(24,top,624,70);
                skin.CardFace(row,Hot(row),false,true);
                skin.Text(Part(40,top+5,398,30),slot.name,17*s,skin.Ink,false,TextAnchor.MiddleLeft,true);
                skin.Text(Part(40,top+34,420,27),slot.company+"    ·    "+SlotDate(slot.week),14*s,skin.Ink,false,TextAnchor.MiddleLeft);
                var date = new DateTime(slot.savedUtc, DateTimeKind.Utc).ToLocalTime();
                skin.Text(Part(438,top+6,192,28),writing ? "Replace" : slot.automatic ? "Automatic" : "Manual",
                    15*s,skin.Ink,false,TextAnchor.MiddleRight,true);
                skin.Text(Part(452,top+34,178,27),date.ToString("dd MMM yyyy   HH:mm"),14*s,skin.Ink,false,TextAnchor.MiddleRight);
                if (!RosterClick(row)) continue;
                if (StartMenuOpen) RequestLoad(slot);
                else confirmSlot = slot;
                return;
            }
            skin.Text(Part(24,452,624,25),saveMessage ?? "",15*s,skin.Ink);
            int pages = Mathf.Max(1,(saveSlots.Count + SlotsPerPage - 1) / SlotsPerPage);
            if (DirButton(Part(24,479,122,34),"Previous",false,savePage > 0)) savePage--;
            skin.Text(Part(156,479,360,34),$"Page {savePage+1} of {pages}",15*s,skin.Ink);
            if (DirButton(Part(526,479,122,34),"Next",false,savePage+1 < pages)) savePage++;
        }
    }
}
