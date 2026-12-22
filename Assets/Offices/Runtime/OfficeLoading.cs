using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MyMangaPublisher.Offices
{
    // Only count a frame after the destination camera AND its interface have drawn.
    // A skipped frame or a new destination breaks the sequence, including during the fade.
    public sealed class LoadingFrames
    {
        int camera = -1, last = -1;
        public bool Ready { get; private set; }
        const double MinimumSeconds = 2;
        public bool CanReveal(int frame, double visibleSeconds) =>
            visibleSeconds >= MinimumSeconds && Ready && last == frame - 1;

        public void Reset()
        {
            camera = last = -1;
            Ready = false;
        }

        public void CameraRendered(int frame) => camera = frame;

        public void Presented(int frame, bool complete)
        {
            if (!complete || camera != frame) { Reset(); return; }
            if (last == frame) return;
            Ready = last >= 0 && last == frame - 1;
            last = frame;
        }
    }

    // One opaque surface stays alive across LoadSceneMode.Single. Also used when entering
    // OfficeGrid directly in the editor, where the player bootstrap scene is skipped.
    [DefaultExecutionOrder(900)]
    public sealed class OfficeLoading : MonoBehaviour
    {
        [SerializeField] Texture2D symbols;
        static OfficeLoading instance;
        readonly LoadingFrames frames = new();
        OfficeGridPreview office;
        Action pending;
        static readonly string[] DeskNames = { "LoadingDesk", "LoadingDeskNight", "LoadingDeskEdition" };
        readonly System.Random artwork = new();
        int deskIndex = -1;
        Texture2D desk;
        Font titleFont, captionFont;
        GUIStyle title, caption;
        double shownAt;
        float opacity;
        int painted = -1;
        bool failed;
        internal bool Active => enabled;
        internal bool Queued => pending != null;
        internal void Fail() { failed = true; opacity = 1; }

        void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;
            DontDestroyOnLoad(gameObject);
            titleFont = Font.CreateDynamicFontFromOSFont(new[] { "Georgia", "Times New Roman", "Liberation Serif" }, 56);
            captionFont = Font.CreateDynamicFontFromOSFont(new[] { "Consolas", "Courier New", "Liberation Mono" }, 17);
            Show();
        }

        void Start()
        {
            if (office != null) return;
            // The small launch scene needs a camera only until the first Single load.
            var clear = new GameObject("Loading background").AddComponent<Camera>();
            clear.cullingMask = 0;
            clear.clearFlags = CameraClearFlags.SolidColor;
            clear.backgroundColor = Green;
            pending = LoadTitle;
        }

        static void LoadTitle()
        {
            if (SceneManager.LoadSceneAsync("OfficeGrid", LoadSceneMode.Single) == null)
                throw new InvalidOperationException("OfficeGrid is missing from the build.");
        }

        internal static OfficeLoading Attach(OfficeGridPreview target, Texture2D icons)
        {
            if (instance == null) new GameObject("Office loading").AddComponent<OfficeLoading>();
            instance.office = target;
            instance.symbols = icons;
            instance.Show();
            return instance;
        }

        internal void Show(Action afterPaint = null)
        {
            pending = afterPaint;
            frames.Reset();
            // The next scene attaches to the same visible screen. Keep time already
            // spent loading, but require fresh camera and UI frames from that scene.
            if (!enabled || failed || opacity < 1)
            {
                painted = -1;
                // Pick once per transition, independent of the simulation and its seed.
                // Choose a random first desk and skip the previous one on subsequent loads.
                int skip = deskIndex >= 0 && DeskNames.Length > 1 ? 1 : 0;
                int pick = artwork.Next(DeskNames.Length - skip);
                deskIndex = skip == 1 && pick >= deskIndex ? pick + 1 : pick;
                desk = Resources.Load<Texture2D>(DeskNames[deskIndex]);
                if (desk == null) desk = Resources.Load<Texture2D>(DeskNames[0]);
            }
            opacity = 1;
            failed = false;
            enabled = true;
        }

        internal void Rendered(OfficeGridPreview source)
        {
            if (source == office && enabled) frames.CameraRendered(Time.frameCount);
        }

        internal void Presented(OfficeGridPreview source, bool ready)
        {
            if (source == office && enabled)
                frames.Presented(Time.frameCount, pending == null && ready);
        }

        void Update()
        {
            if (painted < 0 || Time.frameCount == painted || failed) return;
            if (pending != null)
            {
                var start = pending;
                pending = null;
                try { start(); }
                catch (Exception error)
                {
                    Debug.LogException(error);
                    Fail();
                }
                return;
            }
            if (!frames.CanReveal(Time.frameCount, Time.realtimeSinceStartupAsDouble - shownAt))
            {
                opacity = 1;
                return;
            }
            opacity = Mathf.MoveTowards(opacity, 0, Mathf.Min(Time.unscaledDeltaTime, .05f) / .18f);
            if (opacity == 0) enabled = false;
        }

        static readonly Color Green = new Color32(26, 56, 50, 255);
        static readonly Color Cream = new Color32(255, 241, 201, 255);
        static readonly Color Gold = new Color32(234, 188, 115, 255);

        void OnGUI()
        {
            GUI.depth = -10000;
            if (Event.current.type == EventType.Repaint)
            {
                Draw();
                if (painted < 0)
                {
                    painted = Time.frameCount;
                    shownAt = Time.realtimeSinceStartupAsDouble;
                }
            }
            if (failed && GUI.Button(new Rect(Screen.width*.5f-95,Screen.height*.66f,190,40),"Reload main menu"))
                Show(LoadTitle);
        }

        void Draw()
        {
            float w = Screen.width, h = Screen.height;
            float s = Mathf.Min(w/1180f, h/720f);
            var center = new Vector2(w*.5f,h*.5f);
            var oldColor = GUI.color;
            var oldMatrix = GUI.matrix;
            var screen = new Rect(0,0,w,h);
            Color Ink(Color color) { color.a *= opacity; return color; }
            void Bar(Rect rect, Color color, float radius = 0)
            {
                GUI.DrawTexture(rect,Texture2D.whiteTexture,ScaleMode.StretchToFill,true,0,Ink(color),0,radius);
            }

            try
            {
                GUI.color = Color.white;
                if (desk != null)
                {
                    GUI.color = Ink(Color.white);
                    GUI.DrawTexture(screen,desk,ScaleMode.ScaleAndCrop,true);
                    GUI.color = Color.white;
                }
                else Bar(screen,Green);

                title ??= Label(titleFont);
                caption ??= Label(captionFont);
                title.fontSize = Mathf.Max(10,Mathf.RoundToInt(56*s));
                caption.fontSize = Mathf.Max(9,Mathf.RoundToInt(17*s));
                float y = center.y - 144*s;
                GUI.color = Ink(Cream);
                GUI.Label(new Rect(0,y-42*s,w,84*s),"My Manga Publisher",title);
                GUI.Label(new Rect(0,center.y+60*s,w,32*s),failed ? "Could not open the studio" : "L O A D I N G",caption);
                GUI.color = Color.white;

                var diamond = new Vector2(center.x,y+50*s);
                Bar(new Rect(center.x-206*s,diamond.y,190*s,1.5f*s),Gold);
                Bar(new Rect(center.x+16*s,diamond.y,190*s,1.5f*s),Gold);
                GUIUtility.RotateAroundPivot(45,diamond);
                Bar(new Rect(diamond.x-3*s,diamond.y-3*s,6*s,6*s),Gold);
                GUI.matrix = oldMatrix;

                Bar(new Rect(center.x-26*s,center.y-26*s,52*s,52*s),Gold,26*s);
                Bar(new Rect(center.x-24*s,center.y-24*s,48*s,48*s),new Color32(177,50,35,255),24*s);
                if (symbols != null)
                {
                    GUI.color = Ink(Cream);
                    GUI.DrawTextureWithTexCoords(new Rect(center.x-16*s,center.y-16*s,32*s,32*s),
                        symbols,new Rect(0,.875f,1f/32,.125f));
                    GUI.color = Color.white;
                }
                int head = Mathf.FloorToInt(Time.realtimeSinceStartup*14) % 12;
                for (int i=0; i<12; i++)
                {
                    GUI.matrix = oldMatrix;
                    GUIUtility.RotateAroundPivot((head-i)*30,center);
                    var color = i==0 ? Cream : Gold;
                    color.a = 1 - i*.075f;
                    Bar(new Rect(center.x-2.5f*s,center.y-46*s,5*s,12*s),color,2.5f*s);
                }
            }
            finally { GUI.color = oldColor; GUI.matrix = oldMatrix; }
        }

        static GUIStyle Label(Font font) => new GUIStyle(GUI.skin.label)
        {
            font = font, alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold,
            normal = { textColor = Color.white }, wordWrap = false
        };

        void OnDestroy()
        {
            if (instance != this) return;
            instance = null;
            if (titleFont != null) Destroy(titleFont);
            if (captionFont != null) Destroy(captionFont);
        }
    }
}
