using System;
using System.Collections.Generic;
using MyMangaPublisher.Gameplay;
using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // Layouts, topic groups, masks and title vocabulary from Backdrop Studio.
    // Preserve the existing texture imports. Resolve only the masks that are drawn.
    public sealed class CoverLibrary : ScriptableObject
    {
        [Serializable]
        public sealed class Element
        {
            public string id, label;
            public float aspect;
            public int[] slots;
            public LazyLoadReference<Texture2D>[] masks;

            public CoverLayer Place(float x, float y, float size)
            {
                float w = size*Mathf.Min(1,aspect), h = size/Mathf.Max(1,aspect);
                return new CoverLayer { id=id, x=x-w/2, y=y-h/2, w=w, h=h, slots=(int[])slots.Clone() };
            }
        }

        [Serializable] public class Palette { public Color[] colors; }
        [Serializable] public class Layout { public string name; public CoverLayer[] layers; }
        [Serializable] public class Theme
        {
            public string topic;
            public string[] motifs, modifiers, nouns, titles;
        }
        public Element[] elements;
        public Palette[] palettes;
        public Layout[] layouts;
        public Theme[] themes;
        readonly Dictionary<string,Element> lookup = new();

        public Element Art(string id)
        {
            if (lookup.Count==0)
                foreach (var item in elements) lookup.Add(item.id,item);
            return lookup[id];
        }

        public MangaCover Arrange(int layout, Genre genre)
        {
            var cover = new MangaCover { palette=genre };
            if (layout>=0)
                foreach (var piece in layouts[layout].layers) cover.layers.Add(piece.Copy());
            return cover;
        }

        public MangaCover Generate(GameRandom roll, Genre genre, int topic, int second)
        {
            var cover = Arrange(roll.Next(layouts.Length),genre);
            // Preserve the scenery. Replace the stock figure with this title's subjects.
            cover.layers.RemoveAll(l=>l.id=="hero" || l.id=="detective" || l.id=="gate" || l.id=="train");
            var main = Art(themes[topic].motifs[roll.Next(3)]);
            var subject = main.Place(second<0 ? 300 : 235,470,roll.Range(340,405));
            subject.rot = roll.Range(-13,13);
            cover.layers.Add(subject);
            if (second>=0)
            {
                var detail = Art(themes[second].motifs[roll.Next(3)]).Place(450,610,220);
                detail.rot = roll.Range(-10,15);
                cover.layers.Add(detail);
            }
            return cover;
        }

        public string Title(GameRandom roll, Genre genre, int topic, int second, bool first)
        {
            var a = themes[topic];
            if (first && second<0) return a.titles[(int)genre];
            var b = second<0 ? a : themes[second];
            return a.modifiers[roll.Next(a.modifiers.Length)]+" "+b.nouns[roll.Next(b.nouns.Length)];
        }
    }
}
