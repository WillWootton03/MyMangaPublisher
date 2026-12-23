using System.Collections.Generic;
using MyMangaPublisher.Simulation;
using MyMangaPublisher.Gameplay;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace MyMangaPublisher.Offices
{
    // Test scene only. A preview never changes the committed grid until the mouse is released.
    [RequireComponent(typeof(Camera))]
    public sealed partial class OfficeGridPreview : MonoBehaviour
    {
        [SerializeField] MeshRenderer floor;
        [SerializeField] GameObject deskModel;
        [SerializeField] GameObject chairModel;
        [SerializeField] GameObject computerModel;
        [SerializeField] GameObject doorModel;
        [SerializeField] GameObject windowModel;
        [SerializeField] Material furnitureMaterial;
        [Tooltip("Hide the preview away from compatible surfaces instead of showing it in red.")]
        [SerializeField] bool hideUnsupportedSurfacePreview;

        // Only the current catalogue choice needs a preview.
        sealed class Furniture
        {
            public readonly FurnitureKind Kind;
            public readonly string AssetId;
            public readonly Vector2Int Size;
            public readonly decimal Price;
            public readonly GameObject Preview;
            public readonly SurfaceType AllowedSurfaces;

            public Furniture(FurnitureKind kind, GameObject model, Vector2Int size, decimal price, GameObject preview, SurfaceType? allowed = null)
            {
                Kind = kind;
                AllowedSurfaces = kind == FurnitureKind.SurfaceItem ? allowed ?? kind.AllowedSurfaces() : kind.AllowedSurfaces();
                AssetId = model.name;
                Size = size;
                Price = price;
                Preview = preview;
                Preview.name = model.name + " (preview)";
                Preview.SetActive(false);
            }
        }

        static readonly Vector2Int None = new Vector2Int(-1, -1);
        static readonly int ChairFacing = Shader.PropertyToID("_ChairFacing");
        static readonly int Desktop = Shader.PropertyToID("_Desktop");
        static readonly int ShowGrid = Shader.PropertyToID("_ShowGrid");
        static readonly int Hover = Shader.PropertyToID("_Hover");
        static readonly int Selection = Shader.PropertyToID("_Selection");
        static readonly int HoverSeats = Shader.PropertyToID("_HoverSeats");
        static readonly int SelectionSeats = Shader.PropertyToID("_SelectionSeats");
        static readonly int Blocked = Shader.PropertyToID("_Blocked");
        static readonly int OutlineColor = Shader.PropertyToID("_OfficeOutlineColor");
        static readonly int OutlineOffset = Shader.PropertyToID("_OfficeOutlineOffset");
        static readonly Vector4[] OutlineDirections =
        {
            Vector3.left, Vector3.right, Vector3.up, Vector3.down
        };

        Dictionary<PlacedItem, GameObject> models;
        readonly Dictionary<GameObject, MeshRenderer[]> surfaces = new Dictionary<GameObject, MeshRenderer[]>();
        MaterialPropertyBlock colors, modelColors;
        Camera view;
        OfficeCamera navigation;
        Vector2? orbitPointer;
        WallView wallView;
        WallTool wallTool;
        bool wallMode, doorMode, windowMode;
        WallFace? movingOpening, selectedOpening;
        Vector3 wallGrabPoint;
        bool openingDragged;
        WallMode wallHeight;
        FloorView floorView;
        FloorPicker floorPicker, wallPicker;
        bool wallPaintMode;
        bool floorMode;
        CommandBuffer outline;
        PlacedItem outlined;
        bool outliningDoor;
        Furniture pending;
        bool IsPlacing => pending != null;
        float maxHeight, grabHeight;
        Vector2Int hovered = None, selected = None, pivot, screenSize;
        FloorPlacement candidate;
        PlacedItem active, hoveredMount;
        WallItem targetShelf;
        int targetSlot = -1;
        bool dragging;
        internal bool DraggingItem => dragging || movingWallItem != null || movingOpening.HasValue || draggingNewShelf;
        bool SurfaceToolActive => PlacingWallItem || wallMode || doorMode || windowMode || floorMode || wallPaintMode;
        bool hasPointer, attachmentLifted;
        Vector2Int? blockedPreviewCell;
        bool HoldingAttachment => dragging && active?.AttachedTo != null && !attachmentLifted;
        bool MovingChair => pending?.Kind == FurnitureKind.Chair || dragging && active?.Kind == FurnitureKind.Chair;
        bool MovingDiningChair => pending?.Kind == FurnitureKind.DiningChair ||
            dragging && active?.Kind == FurnitureKind.DiningChair;
        SurfaceType MovingSurfaces => pending?.AllowedSurfaces ?? (dragging ? active?.AllowedSurfaces : null) ?? SurfaceType.None;
        bool MovingAccessory => pending?.Kind == FurnitureKind.SurfaceItem || (dragging && active is SurfaceItem);
        bool MovingTV => pending?.Kind == FurnitureKind.Television || (dragging && active?.Kind == FurnitureKind.Television);
        bool MovingToilet => pending?.Kind == FurnitureKind.Toilet || (dragging && active?.Kind == FurnitureKind.Toilet);
        bool MovingSurfaceItem => MovingSurfaces != SurfaceType.None;
        float blockedUntil;
        [SerializeField] VillageSeasons seasons = new();
        [Header("Game clock")]
        [Tooltip("Working time at 1×. All twelve simulation ticks run during this interval.")]
        [SerializeField, Min(1), InspectorName("Work Seconds Per Week")] float secondsPerWeek = SimulationManager.DefaultSecondsPerWeek;
        [Tooltip("Time at 1× for each of the arrival and departure periods. Neither runs work ticks.")]
        [SerializeField, Min(.1f)] float secondsPerCommute = SimulationManager.DefaultCommuteSeconds;
        [Tooltip("End in December 1989 instead of December 2029. Set before entering Play mode.")]
        [SerializeField] bool demoCalendar;
        public bool DebugMode { get; private set; }

        internal void ToggleDebugMode()
        {
            DebugMode = !DebugMode;
            if (!DebugMode) PreviewTier = 0;
            SyncDiagnostics();
            Sound?.PlayEffect("ui_key");
        }

        [Header("Diagnostics")]
        [Tooltip("Show tick and week, month and year timing reports while Debug Mode is on.")]
        [SerializeField] bool showTimingPopups = true;
        internal bool ShowTimingPopups => DebugMode && showTimingPopups;
        bool timingAttached;

        void SyncDiagnostics()
        {
            bool enabled = ShowTimingPopups;
            if (enabled == timingAttached) return;
            timingAttached = enabled;
            if (enabled)
            {
                Clock.StepMeasured += menu.RecordTiming;
                Clock.WeekMeasured += menu.RecordWeekTiming;
            }
            else
            {
                Clock.StepMeasured -= menu.RecordTiming;
                Clock.WeekMeasured -= menu.RecordWeekTiming;
                menu.ClearTimings();
            }
        }

        public SimulationManager Clock { get; private set; }

        [Tooltip("Preview the controls for a decade. The next decade change updates this automatically.")]
        [SerializeField] BuildDecade menuDecade = BuildDecade.Eighties;
        public BuildDecade MenuDecade { get => menuDecade; set => menuDecade = value; }
        [Header("Prototype")]
        [SerializeField] GameSettings rosterSettings = new() { mode = RosterMode.TutorialDemo };
        internal GameSettings RosterDefaults => rosterSettings.Copy();
        public GameState World { get; private set; }

        internal void GenerateRoster(GameSettings settings)
        {
            if (settings.IsStart && !settings.playableYear)
            {
                settings=settings.Copy();
                settings.SetWorldSize(Mathf.Clamp(settings.rivals,10,200));
            }
            World = WorldGenerator.Generate(settings);
            ClearEmployees();
            PreviewTier = 0;
            if (World.Year!=null)
            {
                Clock.RestorePosition(1,0,0,OfficePhase.Arrival);
                studioId = System.Guid.NewGuid().ToString("N");
                AutosaveStatus = null;
                World.Year.Data.checkStations=true;
                SyncStations();
            }
            menu?.ForgetPublishingRoster();
        }

        [Header("Local sounds")]
        [Tooltip("Camera half-height in world units. Full office sound up to this zoom, then crossfade into nature.")]
        [SerializeField, Min(0)] float fullOfficeZoom = 10;
        [Tooltip("Nature fully replaces office sounds here. Traffic fades over the wider views.")]
        [SerializeField, Min(.1f)] float fullNatureZoom = 18;
        [SerializeField, Range(0, 1)] float officeAmbienceLevel = 1f;
        internal CameraWeather Weather { get; private set; }
        VillageTraffic traffic;
        bool officeRunning;
        BuildMenu menu;
        string readout, hint;

        public TileGrid Grid { get; private set; }
        public OfficeAudio Sound { get; private set; }
        public Vector2Int Selected => selected;
        public bool BuildMenuOpen { get; private set; }
        BuildHistory history;
        Vector3? pausedBrush;

        bool returningToTitle;
        OfficeLoading loading;
        internal void WithLoadingScreen(System.Action change) => loading.Show(change);

        internal void ReturnToTitle()
        {
            if (returningToTitle) return;
            int index=gameObject.scene.buildIndex;
            if (index<0 && string.IsNullOrEmpty(gameObject.scene.path))
            {
                Debug.LogError("Save the office scene before returning to the title.");
                return;
            }
            returningToTitle=true;
            Clock.Pause();
            Sound?.PlayEffect("ui_key");
            loading.Show(() => ReloadTitle(index));
        }

        void ReloadTitle(int index)
        {
            // Reload the office scene so placed objects, history, roster and subscriptions all
            // have exactly the same lifetime. Carry the sound preferences across.
            var sound=Sound;
            int total=sound?.GetVolume(AudioChannel.Total) ?? 100;
            int effects=sound?.GetVolume(AudioChannel.Effects) ?? 100;
            int ui=sound?.GetVolume(AudioChannel.UI) ?? 100;
            int music=sound?.GetVolume(AudioChannel.Music) ?? 100;
            int ambiance=sound?.GetVolume(AudioChannel.Ambiance) ?? OfficeAudio.DefaultAmbiance;
            AsyncOperation load;
#if UNITY_EDITOR
            // An editor scene opened directly in Play Mode may have no build index.
            if (index<0)
                load=UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(
                    gameObject.scene.path,new LoadSceneParameters(LoadSceneMode.Single));
            else
#endif
                load=SceneManager.LoadSceneAsync(index,LoadSceneMode.Single);
            load.completed += _ =>
            {
                var next=FindAnyObjectByType<OfficeGridPreview>();
                if (next==null || next.Sound==null) return;
                next.Sound.SetVolume(AudioChannel.Total,total);
                next.Sound.SetVolume(AudioChannel.Effects,effects);
                next.Sound.SetVolume(AudioChannel.UI,ui);
                next.Sound.SetVolume(AudioChannel.Music,music);
                next.Sound.SetVolume(AudioChannel.Ambiance,ambiance);
            };
        }

        void Awake()
        {
            Clock = new SimulationManager(demoCalendar ? CalendarDate.DemoEnd : CalendarDate.CampaignEnd);
            Clock.Pause();
            view = GetComponent<Camera>();
            Weather = new CameraWeather(view);
            traffic = villageTraffic = FindAnyObjectByType<VillageTraffic>();
            starterPosition = floor.transform.position;
            starterScale = floor.transform.localScale;
            normalFarClip = view.farClipPlane;
            outline = new CommandBuffer { name = "Office furniture hover" };
            view.AddCommandBuffer(CameraEvent.AfterForwardOpaque, outline);
            InitCarry();
            modelColors = new MaterialPropertyBlock();
            Vector3 size = floor.bounds.size;
            var catalogue = Resources.Load<BuildCatalogue>("BuildCatalogue");
            loading = OfficeLoading.Attach(this, catalogue.symbols);
            Building = new OfficeBuilding(Mathf.RoundToInt(size.x), Mathf.RoundToInt(size.z), catalogue.surfaceSlots, count: 1);
            // Older scenes may lack a serialized default. Use the catalogue in player builds too.
            foreach (var row in catalogue.structure)
            {
                if (doorModel == null && row.tool == BuildTool.Door) doorModel = row.ModelAt(0);
                if (windowModel == null && row.tool == BuildTool.Window) windowModel = row.ModelAt(0);
            }
            Building.BuildCharge += PostBuildEdit;
            menu = new BuildMenu(this);
            Clock.Weekly.StepCompleted += ProcessProductionTick;
            Clock.Weekly.WeekEnded += ProcessPublishing;
            Clock.Monthly.MonthEnded += menu.OpenMonthRecap;
            Clock.MonthSettled += Autosave;
            SyncDiagnostics();
            CreateLevels();
            var library = Resources.Load<GameAudioLibrary>("GameAudioLibrary");
            if (library != null)
            {
                Sound = new OfficeAudio(gameObject, Grid, library) { TryAnimateDrop = StartDrop };
                if (traffic != null) traffic.DrivingClip = library.Effect("Car Driving");
            }
            else Debug.LogError("Missing GameAudioLibrary. Run Tools / My Manga Publisher / Refresh Audio Library.");
            menu.SetDefault(doorModel);
            menu.SetDefault(windowModel);
            menu.SetDefault(deskModel);
            menu.SetDefault(chairModel);
            menu.SetDefault(computerModel);
            navigation = new OfficeCamera(view, floor.bounds);
            screenSize = new Vector2Int(view.pixelWidth, view.pixelHeight);
        }

        void OnEnable() => Refresh();

        void OnDisable()
        {
            StopCarry();
            sunlight?.Disable();
            menu?.ReleaseTitle();
            Sound?.MixAmbiance(false, 0, 0);
            if (traffic != null) traffic.MixAudio(default, default, 0);
            EndFloorSlide();
            orbitPointer = null;
            wallTool?.Cancel();
            Grid?.Flooring.Cancel();
            Grid?.WallFinishes.Cancel();
            wallView?.Finishes?.Hide();
            movingOpening = null;
            wallView?.CancelDoorPreview();
            wallView?.Windows?.Hide();
            Outline(null);
        }

        void OnDestroy()
        {
            ClearEmployees();
            sunlight?.Dispose();
            DisposeLevels();
            DisposeLocations();
            foreach (var material in decorMaterials.Values) Destroy(material);
            foreach (var mesh in curtainPanels.Values) Destroy(mesh);
            furnitureMeshes.Dispose();
            Weather?.Dispose();
            Sound?.Dispose();
            if (Clock != null)
            {
                Clock.Weekly.StepCompleted -= ProcessProductionTick;
                Clock.Weekly.WeekEnded -= ProcessPublishing;
                Clock.MonthSettled -= Autosave;
                if (menu != null) Clock.Monthly.MonthEnded -= menu.OpenMonthRecap;
            }
            if (Clock != null && menu != null)
            {
                Clock.StepMeasured -= menu.RecordTiming;
                Clock.WeekMeasured -= menu.RecordWeekTiming;
            }
            menu?.Dispose();
            if (outline == null) return;
            if (view != null) view.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque, outline);
            outline.Release();
            if (view != null && carryBuffer != null) view.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque, carryBuffer);
            carryBuffer?.Release();
        }

        // Only rebuild the draw commands when the item changes. The floor still highlights
        // the whole connected group, but only the piece that would be picked up gets a rim.
        void Outline(PlacedItem item, bool blockedDoor = false)
        {
            if (outlined == item && outliningDoor == blockedDoor) return;
            outlined = item;
            outliningDoor = blockedDoor;
            outline.Clear();
            if (item == null && !blockedDoor) return;

            var parts = blockedDoor ? wallView.Doors.PreviewParts : surfaces[models[item]];
            void DrawParts(int pass)
            {
                foreach (var part in parts)
                {
                    int count = part.GetComponent<MeshFilter>().sharedMesh.subMeshCount;
                    for (int i = 0; i < count; i++) outline.DrawRenderer(part, furnitureMaterial, i, pass);
                }
            }
            int maskPass = furnitureMaterial.FindPass("HoverMask");
            int rimPass = furnitureMaterial.FindPass("HoverRim");
            if (maskPass < 0 || rimPass < 0) return;
            DrawParts(maskPass);
            outline.SetGlobalColor(OutlineColor, blockedDoor ? new Color(.98f, .04f, .02f) : floor.sharedMaterial.GetColor("_Cursor"));
            foreach (var direction in OutlineDirections)
            {
                outline.SetGlobalVector(OutlineOffset, direction);
                DrawParts(rimPass);
            }
        }

        // History keeps only grid data. Recreate a deleted model from its
        // registered asset and retain the original PlacedItem and ID.
        void SyncItem(PlacedItem item)
        {
            bool decorItem = menu.TryGetDecor(item.AssetId, out var decor);
            if (item.Owner != Grid || (decorItem && models.TryGetValue(item, out var old) && old.name != item.AssetId))
            {
                if (outlined == item) Outline(null);
                if (models.Remove(item, out var removed))
                    DiscardModel(removed);
                if (item.Owner != Grid) return;
            }
            if (!models.ContainsKey(item))
            {
                if (decorItem)
                    models.Add(item, item == active && replacementModel != null
                        ? replacementModel : CreateDecorModel(decor.entry, decor.choice));
                else return;
                models[item].transform.SetParent(current.Root.transform, true);
            }
            ShowCommitted(item);
            if (item.Kind == FurnitureKind.Computer && item.AttachedTo?.ConnectedChair is PlacedItem chair &&
                models.ContainsKey(chair)) ShowCommitted(chair);
        }

        void FrameFloor()
        {
            orbitPointer = null;
            navigation.FrameFloor();
        }

        static int Axis(KeyCode minus, KeyCode plus) =>
            (Input.GetKey(plus) ? 1 : 0) - (Input.GetKey(minus) ? 1 : 0);

        void Navigate(Vector2 mouse, bool allowPointerInput, Vector2 pan)
        {
            if (screenSize.x != view.pixelWidth || screenSize.y != view.pixelHeight)
            {
                screenSize = new Vector2Int(view.pixelWidth, view.pixelHeight);
                orbitPointer = null;
                if (navigation.InOverview) FrameFloor();
                else navigation.StopZoom();
            }

            if (Input.GetKeyDown(KeyCode.Home)) { FrameFloor(); return; }
            if (Input.GetMouseButtonDown(2) && allowPointerInput) orbitPointer = mouse;
            if (!Input.GetMouseButton(2)) orbitPointer = null;
            if (orbitPointer.HasValue)
            {
                navigation.Orbit(mouse - orbitPointer.Value);
                orbitPointer = mouse;
            }

            if (allowPointerInput) navigation.Zoom(Input.mouseScrollDelta.y, mouse);
            navigation.Move(pan, Axis(KeyCode.E, KeyCode.Q), Mathf.Min(Time.unscaledDeltaTime, .05f));
        }

        // Keep the raw cell for validation. Presentation handles the exterior walls.
        Vector2Int? ProjectCell(Ray ray, float height = 0)
        {
            var point = ProjectPoint(ray, height);
            return point.HasValue ? Vector2Int.FloorToInt(point.Value) : null;
        }

        Vector2? ProjectPoint(Ray ray, float height = 0)
        {
            Bounds bounds = floor.bounds;
            Plane surface = new Plane(Vector3.up, bounds.max + Vector3.up * height);
            if (!surface.Raycast(ray, out float distance)) return null;
            Vector3 local = ray.GetPoint(distance) - bounds.min;
            return new Vector2(local.x, local.z);
        }

        bool OnFloor(Vector2Int tile) =>
            tile.x >= 0 && tile.y >= 0 && tile.x < Grid.Width && tile.y < Grid.Depth;

        public bool TryPick(Ray ray, out Vector2Int tile)
        {
            var projected = ProjectCell(ray);
            tile = projected ?? None;
            return OnFloor(tile);
        }

        internal bool ShowCloseWalls { get; private set; }
        internal string CloseWallsLabel => ShowCloseWalls ? "Hide close walls" : "Show close walls";

        internal void ToggleCloseWalls()
        {
            ShowCloseWalls = !ShowCloseWalls;
            UpdateWallVisibility();
        }

        internal void ToggleWallHeight()
        {
            wallHeight = wallHeight switch
            {
                WallMode.All => WallMode.Exterior,
                WallMode.Exterior => WallMode.Down,
                _ => WallMode.All
            };
            UpdateWallVisibility();
        }

        void UpdateWallVisibility()
        {
            var delta = view.transform.position - floor.bounds.center;
            var offset = new Vector2(delta.x, delta.z);
            var visibility = new WallVisibility(wallHeight, offset, Grid.Width, Grid.Depth, ShowCloseWalls);
            if (visibility.Matches(wallView.Visibility)) return;
            wallView.SetVisibility(visibility);
            if (Grid.HasWallItems)
                foreach (var pair in models)
                    if (pair.Key is WallItem item && item != movingWallItem)
                    {
                        bool visible = FaceVisible(item.Face);
                        pair.Value.SetActive(visible);
                        SetShelfContentsVisible(item, visible);
                    }
        }

        // These public, parameterless entry points can also be bound to Unity buttons.
        public void ToggleBuildMenu()
        {
            if (World == null || World.AwaitingEditor || menu.StartMenuOpen) return;
            CloseRoomDetails();
            BuildMenuOpen = !BuildMenuOpen;
            Clock.TimeLocked = BuildMenuOpen;
            menu.Reset();
            navigation.SetBuildMenu(BuildMenuOpen);
            if (BuildMenuOpen)
            {
                PrepareBuild();
                Building.StartBuildHistory();
                history = Grid.History;
            }
            else
            {
                Building.EndBuildHistory();
                history = null;
            }
            Cancel();
            if (!BuildMenuOpen) SyncStations();
            PointAt(null);
        }

        public void UndoBuild() => ReplayBuild(false);
        public void RedoBuild() => ReplayBuild(true);

        void ReplayBuild(bool redo)
        {
            if (!BuildMenuOpen || !(redo ? CanRedo : CanUndo)) return;
            EndFloorSlide();

            // Stop any uncommitted gesture before changing the grid. Keep the
            // selected brush, but reveal the restored finish under the cursor.
            if (SurfaceToolActive && !PlacingWallItem)
            {
                wallTool.Cancel();
                Grid.Flooring.Cancel();
                Grid.WallFinishes.Cancel();
                wallView.Finishes?.Hide();
                wallView.CancelDoorPreview();
                wallView.Windows?.Hide();
                pausedBrush = Input.mousePosition;
            }
            else
            {
                Cancel();
                PointAt(null);
            }
            if (redo) history.Redo();
            else history.Undo();
            Refresh();
        }

        internal void FinishPublishingTick()
        {
            if (BuildMenuOpen || menu.MonthRecapOpen) return;
            int decade=Clock.Year/10;
            Clock.FinishStep();
            SyncDecade(decade);
        }

        void ProcessProductionTick(int week, int step)
        {
            if (World != null && World.Settings.mode != RosterMode.WorldPreview && !World.AwaitingEditor)
            {
                if (step==1) SyncStations();
                World.Publishing.AdvanceTick(week,step);
            }
        }

        void ProcessPublishing(int week)
        {
            if (World==null) return;
            if (World.Year!=null)
            {
                int before=World.Year.UnreadPitches;
                World.Year.CloseWeek(week);
                if (World.Year.UnreadPitches>before) Sound?.PlayInboxChime();
                if (World.Publishing.Pending!=null || World.Year.DecisionRequired ||
                    World.Year.Player.negative==1 || !string.IsNullOrEmpty(World.Year.Data.notice) || week==48) Clock.Pause();
                return;
            }
            if (World.Settings.mode!=RosterMode.WorldPreview && !World.AwaitingEditor)
            {
                World.Publishing.CloseWeek(week);
                if (World.Publishing.Pending!=null) Clock.Pause();
            }
            World.Rivals.CloseWeek(week);
        }

        internal void FinishPublishingWeek()
        {
            if (BuildMenuOpen || menu.MonthRecapOpen) return;
            int decade = Clock.Year / 10;
            Clock.FinishWeek();
            SyncDecade(decade);
        }

        void SyncDecade(int previous)
        {
            if (Clock.Year / 10 != previous) menuDecade = (BuildDecade)(Clock.Year / 10 * 10);
        }

        void LateUpdate()
        {
            AnimateCarry(Input.mousePosition, Time.unscaledDeltaTime);
            // Read the final calendar position after normal play, a debug jump or a restored save.
            seasons.Sync(Clock.Month, Weather, district);
            UpdateEmployees();
            if (traffic != null) traffic.UpdateDetail(view);
            if (Sound == null) return;
            // Use the current, smoothed camera size after this frame's pan, zoom and orbit.
            // Keep the mix live in Sound settings so the slider can be heard while dragging.
            bool inOffice = !returningToTitle && World != null && !World.AwaitingEditor && !menu.StartMenuOpen;
            float size = view.orthographicSize;
            Sound.MixAmbiance(inOffice, ProximityLoop.Falloff(size, fullOfficeZoom, fullNatureZoom), officeAmbienceLevel);
            MixWorkstations(inOffice && officeRunning && !BuildMenuOpen);
            if (traffic != null)
            {
                float road = inOffice && officeRunning
                    ? ProximityLoop.Falloff(size, fullNatureZoom, fullNatureZoom * 2f) : 0;
                traffic.MixAudio(navigation.Focus, view.transform.right, road * Sound.AmbianceLevel);
            }
        }

        // One panned typing loop follows the closest active typist on this floor.
        // A busy office must not start one identical recording per employee.
        void MixWorkstations(bool working)
        {
            float nearest = 8f;
            float pan = 0;
            if (working)
            {
                foreach (var actor in arrivals)
                {
                    if (!actor.Typing) continue;
                    var offset = actor.Model.transform.position - navigation.Focus;
                    offset.y = 0;
                    if (offset.sqrMagnitude >= nearest * nearest) continue;
                    nearest = offset.magnitude;
                    pan = Vector3.Dot(offset, view.transform.right) / 8f;
                }
            }
            Sound.MixTyping(ProximityLoop.Falloff(nearest, 2f, 8f), pan);
        }

        void Update()
        {
            officeRunning = false;
            if (returningToTitle) return;
            SyncOfficeTier();
            Sound?.Tick();
            if (loading.Active)
            {
                if (menu.StartMenuOpen) menu.TickTitle();
                return;
            }
            if (menu.MonthRecapOpen)
            {
                if (Input.GetKeyDown(KeyCode.Escape)) menu.CloseMonthRecap();
                return;
            }
            if (departingFloor != null && (SlideTime >= 1 || !departingFloor.IsCreated() ||
                screenSize.x != view.pixelWidth || screenSize.y != view.pixelHeight))
                EndFloorSlide();
            if (!menu.StartMenuOpen && Debug.isDebugBuild && Input.GetKeyDown(KeyCode.F3))
                ToggleDebugMode();
            SyncDiagnostics();
            if (menu.StartMenuOpen)
            {
                menu.TickTitle();
                if (Input.GetKeyDown(KeyCode.Escape)) menu.BackFromStart();
                return;
            }
            // The first editor is a required choice. Only the three candidate cards own input.
            if (World.AwaitingEditor) return;
            if (menu.PublishingOpen)
            {
                if (Input.GetKeyDown(KeyCode.Escape) && menu.DismissPublishingLayer()) return;
                if (!menu.CanPublish || Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.F4) ||
                    menu.HiringOpen && Input.GetKeyDown(KeyCode.F5))
                    menu.TogglePublishing();
                return;
            }
            if (!BuildMenuOpen && !menu.RosterOpen && !menu.GameMenuOpen && !Input.GetMouseButton(0))
            {
                if (DebugMode && Input.GetKeyDown(KeyCode.F6)) { NextBackground(); return; }
                if (Input.GetKeyDown(KeyCode.R)) { menu.OpenDirectory(RosterPool.Employees); return; }
                if (Input.GetKeyDown(KeyCode.P)) { menu.OpenDirectory(RosterPool.Publishers); return; }
                if (Input.GetKeyDown(KeyCode.M)) { menu.OpenManga(); return; }
                if (Input.GetKeyDown(KeyCode.U)) menu.ToggleWallTools();
            }
            if (menu.CanPublish && !menu.RosterOpen && !menu.GameMenuOpen && !BuildMenuOpen &&
                !Input.GetMouseButton(0) && (Input.GetKeyDown(KeyCode.F4) ||
                    World.Year != null && Input.GetKeyDown(KeyCode.F5)))
            {
                orbitPointer = null;
                menu.TogglePublishing(hiringPage: Input.GetKeyDown(KeyCode.F5));
                return;
            }
            if (menu.RosterOpen && Input.GetKeyDown(KeyCode.Escape) && menu.DismissRosterDropdown()) return;
            if (!BuildMenuOpen && !menu.GameMenuOpen && !Input.GetMouseButton(0) &&
                (Input.GetKeyDown(KeyCode.F2) || menu.RosterOpen && Input.GetKeyDown(KeyCode.Escape)))
            {
                orbitPointer = null;
                menu.ToggleRoster();
                return;
            }
            if (menu.RosterOpen) return;
            // Keep audio live while the menu owns office input. Build mode retains its cancel shortcut.
            if ((!BuildMenuOpen || menu.GameMenuOpen) && Input.GetKeyDown(KeyCode.Escape))
            {
                orbitPointer = null;
                menu.Escape();
                return;
            }
            if (menu.GameMenuOpen) return;
            // Enter Build before this frame can cross a tick or week boundary.
            if (!menu.Typing && Input.GetKeyDown(KeyCode.B)) { ToggleBuildMenu(); return; }
            int decade = Clock.Year / 10;
            Clock.SecondsPerWeek = Mathf.Max(1, secondsPerWeek);
            Clock.CommuteSeconds = Mathf.Max(.1f, secondsPerCommute);
            // Use Unity's bounded game delta so loading stalls cannot spend a week.
            if (World?.Publishing.Pending == null && World?.AwaitingEditor != true && World?.Year?.DecisionRequired!=true) Clock.Tick(Time.deltaTime);
            else Clock.Pause();
            // The end of departure may have raised the recap during this frame.
            if (menu.MonthRecapOpen)
            {
                SyncDecade(decade);
                return;
            }
            officeRunning = !Clock.Paused && !Clock.Finished && Time.deltaTime > 0;
            if (officeRunning && traffic != null)
            {
                traffic.Raining = Weather.Mode == WeatherMode.Rain;
                traffic.Advance(Time.deltaTime);
                if (district != null) district.AdvanceTrain(Time.deltaTime);
            }
            SyncDecade(decade);

            // IMGUI owns text editing while the search field has keyboard focus.
            if (BuildMenuOpen && menu.Typing && !Input.GetMouseButtonDown(0) && !Input.GetMouseButtonDown(1))
                return;
            if (Input.GetKeyDown(KeyCode.H)) ToggleWallHeight();
            if (Input.GetKeyDown(KeyCode.V)) ChangeView();
            bool control = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
            if (!menu.Typing && Input.anyKeyDown && (!BuildMenuOpen || control))
            {
                if (!control && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Alpha0) ||
                    Input.GetKeyDown(KeyCode.Keypad0))) menu.ToggleClock();
                if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) menu.NumberShortcut(1, control);
                if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) menu.NumberShortcut(2, control);
                if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) menu.NumberShortcut(3, control);
            }
            if (BuildMenuOpen)
            {
                if (Input.GetKeyDown(KeyCode.Y) && RoomShortcut(KeyCode.Y, control, false)) return;
                if (control && Input.GetKeyDown(KeyCode.Z) && RoomShortcut(KeyCode.Z, true,
                    Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))) return;
                if (Input.GetKeyDown(KeyCode.Delete) && RoomShortcut(KeyCode.Delete, control, false)) return;
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetMouseButtonDown(1))
                {
                    if (menu.Dismiss()) return;
                    if (wallMode && wallTool.RemoveMode) { Cancel(); return; }
                    if (InspectedRoom != null) { CloseRoomDetails(); return; }
                    if (Input.GetKeyDown(KeyCode.Escape) && !SurfaceToolActive && !IsPlacing && !dragging && movingWallItem == null && !movingOpening.HasValue && !selectedOpening.HasValue && active == null)
                        ToggleBuildMenu();
                    else Cancel();
                    return;
                }
                if (Input.GetKeyDown(KeyCode.LeftArrow)) menu.ChangePage(-1);
                if (Input.GetKeyDown(KeyCode.RightArrow)) menu.ChangePage(1);
                if (Input.GetKeyDown(KeyCode.Alpha4)) menu.Shortcut(BuildTool.Floor);
                if (Input.GetKeyDown(KeyCode.Alpha5)) menu.Shortcut(BuildTool.WallPaint);
                if (Input.GetKeyDown(KeyCode.Alpha6)) menu.Shortcut(BuildTool.Computer);
                if (Input.GetKeyDown(KeyCode.Alpha7)) menu.Shortcut(BuildTool.Door);
                if (Input.GetKeyDown(KeyCode.Alpha8)) menu.Shortcut(BuildTool.Window);
            }

            Vector3 mouse = Input.mousePosition;
            bool overMenu = menu.Covers(mouse);
            bool inView = view.pixelRect.Contains(mouse);
            bool overBoard = !overMenu && inView;
            // All tools must pick against the updated pose, including during wheel zoom.
            var pan = new Vector2(Axis(KeyCode.A, KeyCode.D), Axis(KeyCode.S, KeyCode.W));
            Navigate(mouse, inView && (!overMenu || DraggingItem), pan);
            UpdateWallVisibility();
            if (!BuildMenuOpen) return;
            // A selected item owns Delete even over the menu or a different wall.
            if (Input.GetKeyDown(KeyCode.Delete) && (IsPlacing || dragging || menu.HasSelection))
            {
                DeleteInProgress();
                return;
            }
            if (pausedBrush.HasValue && pausedBrush.Value == mouse && !Input.GetMouseButtonDown(0)) return;
            pausedBrush = null;
            // Mouse rays use the same world-space height as the destination.
            // Settle a quick drop before committing to the final tile.
            if (departing != null && (Input.GetMouseButtonDown(0) && overBoard ||
                DraggingItem && Input.GetMouseButtonUp(0))) EndFloorSlide();
            // Keep the intended footprint below a new item. Preserve the grabbed tile when moving existing furniture.
            var aim = mouse;
            if (IsPlacing && Swinging)
                aim.y -= Mathf.Min(view.pixelHeight * .20f, (view.pixelRect.yMax - mouse.y) * .65f);
            var ray = view.ScreenPointToRay(aim);
            ray.origin -= Vector3.up * DestinationHeight;
            bool shift = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            bool alt = Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt);
            Vector2Int? roomTile = overBoard && TryPick(ray, out var picked) ? picked : null;
            hoveredRoomTile = roomTile;
            // Ctrl-click removes only a designation. Leave active item gestures alone.
            if (control && Input.GetMouseButtonDown(0) && roomTile.HasValue && !DraggingItem &&
                !(wallMode && !wallTool.Manual))
            {
                if (Grid.RemoveRoomAt(roomTile.Value)) RoomRemoved();
                return;
            }
            if (doorMode || windowMode)
            {
                bool erase = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                if (windowMode) PointWindow(ray, overBoard, Input.GetMouseButtonDown(0), erase);
                else PointDoor(ray, overBoard, Input.GetMouseButtonDown(0), erase);
                return;
            }
            if (wallPaintMode)
            {
                PaintWalls(overBoard ? ProjectPoint(ray) : null,
                    overBoard ? ProjectPoint(ray, WallView.Height) : null,
                    Input.GetMouseButtonDown(0), Input.GetMouseButtonUp(0), Input.GetMouseButton(0),
                    alt, shift);
                return;
            }
            if (floorMode)
            {
                var tileUnderMouse = overBoard ? ProjectCell(ray) : null;
                PaintFloor(tileUnderMouse, Input.GetMouseButtonDown(0), Input.GetMouseButtonUp(0),
                    Input.GetMouseButton(0), alt, shift);
                return;
            }
            if (wallMode)
            {
                var before = (wallTool.Preview, wallTool.Removing, wallTool.Blocked, wallTool.FillPreview);
                if (wallTool.Drawing && !Input.GetMouseButton(0) && !Input.GetMouseButtonUp(0))
                    wallTool.Cancel();
                bool down = Input.GetMouseButtonDown(0), up = Input.GetMouseButtonUp(0);
                bool released = up && wallTool.Drawing && !wallTool.Manual;
                bool erasing = wallTool.Removing;
                bool changed = wallTool.PointAt(overBoard ? ProjectPoint(ray) : null, down, up, shift, control);
                if (released && roomTile.HasValue)
                {
                    if (changed && erasing) RoomRemoved();
                    else if (!erasing) inspectedTile = roomTile;
                }
                if (changed || !before.Equals((wallTool.Preview, wallTool.Removing, wallTool.Blocked, wallTool.FillPreview))) Refresh();
                return;
            }
            // A direct Shift-click on an existing piece removes it. Holding
            // Shift on release still repeats placement on clear tiles.
            if (shift && Input.GetMouseButtonDown(0) && roomTile.HasValue && !DraggingItem && !PlacingWallItem)
            {
                var cell = PickFurniture(ray,roomTile.Value,out var attachment);
                var piece = attachment ?? Grid.ItemAt(cell) ?? Grid.RugAt(cell);
                if (piece != null && (!IsPlacing || pending.Kind == piece.Kind && invalidCarry))
                {
                    if (!IsPlacing) Cancel();
                    if (Grid.TryRemove(piece)) Refresh();
                    return;
                }
            }
            if (!IsPlacing && !dragging && !movingOpening.HasValue &&
                (PlacingWallItem || Grid.HasWallItems) &&
                PointWallItem(ray, overBoard, mouse, Input.GetMouseButtonDown(0), Input.GetMouseButton(0),
                    Input.GetMouseButtonUp(0), Input.GetKeyDown(KeyCode.Delete))) return;
            if (!IsPlacing && !dragging && (Grid.DoorCount > 0 || Grid.WindowCount > 0) &&
                MoveOpening(ray, overBoard, mouse, Input.GetMouseButtonDown(0), Input.GetMouseButton(0),
                    Input.GetMouseButtonUp(0), Input.GetKeyDown(KeyCode.Delete))) return;
            if (dragging && overMenu) PointAt(null);
            else PointFurniture(ray, overBoard);

            if (fromMenuDrag && IsPlacing && overBoard && hovered != None && !dragging &&
                (Input.GetMouseButton(0) || Input.GetMouseButtonUp(0))) Press();
            if (Input.GetMouseButtonUp(0) || !Input.GetMouseButton(0)) fromMenuDrag = false;
            if (Input.GetMouseButtonDown(0))
            {
                if (overBoard && !IsPlacing && !dragging && hoveredMount==null &&
                    Grid.ItemAt(hovered)==null && Grid.RugAt(hovered)==null)
                {
                    InspectRoomAt(ray);
                    if (InspectedRoom!=null) { Cancel(); Refresh(); return; }
                }
                if (hovered != None) Press();
                else if (!overMenu && menu.HasSelection) Cancel();
            }
            if (Input.GetKeyDown(KeyCode.R)) Rotate();
            if (dragging && Input.GetMouseButtonUp(0)) Release();
            else if (dragging && !Input.GetMouseButton(0)) Cancel();
            if (blockedUntil > 0 && Time.unscaledTime >= blockedUntil)
            {
                blockedUntil = 0;
                Refresh();
            }
        }

        void PointFurniture(Ray ray, bool overBoard)
        {
            float plane = pending?.Kind == FurnitureKind.CeilingLight ? WallView.Height : 0;
            var tile = overBoard || dragging ? ProjectCell(ray, plane) : null;
            int slotIndex = -1;
            PlacedItem mounted = null;
            WallItem shelf = null;
            Vector2Int? previewOnly = null;
            if (tile.HasValue)
            {
                if (!IsPlacing && !dragging)
                {
                    if ((Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt)) && Grid.RugAt(tile.Value) != null)
                    {
                        grabHeight = 0;
                        mounted = Grid.RugAt(tile.Value);
                    }
                    else tile = PickFurniture(ray, tile.Value, out mounted);
                }
                else if (MovingSurfaceItem)
                {
                    if (!overBoard) tile = null;
                    else if (HoldingAttachment && HitsModel(ray, active))
                    {
                        tile = pivot;
                        shelf = active.AttachedTo as WallItem;
                    }
                    else if ((MovingSurfaces & SurfaceType.WallShelf) != 0 &&
                        PickWallProjection(ray, tile.Value, true, out shelf, out _, out var slot))
                        tile = slot;
                    else
                    {
                        // A floor hit can share a tile with a desk. Keep its preview position
                        // separate from the actual drop target so it can never authorize a drop.
                        var floorCell = tile.Value;
                        tile = SurfaceUnderPointer(ray, floorCell, MovingSurfaces);
                        if (!tile.HasValue && !hideUnsupportedSurfacePreview) previewOnly = floorCell;
                    }
                }
                else if (MovingDiningChair && overBoard)
                {
                    if (HoldingAttachment && HitsModel(ray, active))
                    {
                        tile = pivot;
                        slotIndex = active.AttachmentSlot;
                    }
                    else
                    {
                        // At an angle the visible tabletop can project beyond its floor cells.
                        // Use the precise hit so a diagonal within one cell can switch sides.
                        var top = SurfaceUnderPointer(ray, tile.Value, SurfaceType.DiningTable);
                        float height = top.HasValue ? SurfaceHeight(Grid.ItemAt(top.Value)) :
                            dragging && !IsPlacing ? grabHeight : 0;
                        var point = ProjectPoint(ray, height);
                        if (point.HasValue)
                        {
                            tile = Vector2Int.FloorToInt(point.Value);
                            var table = Grid.ItemAt(tile.Value);
                            if (table?.Kind == FurnitureKind.DiningTable)
                                slotIndex = SeatLayout.NearestSide(table.Placement, point.Value, DiningTopSize(table));
                        }
                    }
                }
                else if (MovingToilet && overBoard)
                {
                    // The stall is open at the top. At an angle, its back panel can project past its tiles.
                    if (HoldingAttachment && HitsModel(ray, active)) tile = pivot;
                    else
                    {
                        if (dragging) tile = ProjectCell(ray, grabHeight) ?? tile;
                        if (Grid.ItemAt(tile.Value)?.Kind != FurnitureKind.ToiletStall)
                            tile = StallUnderPointer(ray, tile.Value) ?? tile;
                    }
                }
                else if (MovingTV && overBoard)
                {
                    // Snap either half of a dragged TV, even if its pivot is on the right.
                    var stand = SurfaceUnderPointer(ray, tile.Value, SurfaceType.TVStand);
                    if (stand.HasValue)
                        tile = Grid.ItemAt(stand.Value).Placement.Area.min + (pivot - candidate.Area.min);
                }
                else
                {
                    if (!IsPlacing) tile = ProjectCell(ray, grabHeight);
                    if (MovingChair && !HoldingAttachment) tile = DeskUnderPointer(ray) ?? tile;
                }
            }
            if (MovingAccessory && tile.HasValue)
            {
                var host = shelf ?? Grid.ItemAt(tile.Value);
                if (HoldingAttachment && host == active.AttachedTo && HitsModel(ray, active))
                    slotIndex = active.MountSlot;
                else if (host != null && (MovingSurfaces & host.Surface) != 0)
                    slotIndex = ClosestSlot(ray, host);
            }
            PointAtTarget(tile, mounted, previewOnly, shelf, slotIndex);
        }

        // Project every editable position onto the pointer ray. This also distinguishes
        // several spots on the same tile and slots at different elevations.
        int ClosestSlot(Ray ray, PlacedItem host)
        {
            int closest = -1;
            float best = float.PositiveInfinity;
            for (int i = host.FirstAccessory; i < host.Mounts.Length; i++)
            {
                var delta = MountPoint(host, i) - ray.origin;
                float distance = Vector3.Cross(delta, ray.direction).sqrMagnitude;
                if (distance >= best) continue;
                best = distance;
                closest = i;
            }
            return closest;
        }

        bool HitsModel(Ray ray, PlacedItem item)
        {
            var model = models[item];
            var parts = surfaces[model];
            for (int i = 0; i < parts.Length;)
            {
                var bounds = NextPickBounds(item, parts, ref i);
                if (!bounds.IntersectRay(ray, out float distance)) continue;
                // The open center belongs to the window or door. Select the fabric,
                // jambs or top rail to edit the trim itself.
                if (item is WallItem { Fixture: WallFixture.Curtains or WallFixture.DoorSurround } trim)
                {
                    var local = model.transform.InverseTransformPoint(ray.GetPoint(distance));
                    bool curtain = trim.Fixture == WallFixture.Curtains;
                    if (Mathf.Abs(local.x) < (curtain ? .235f : .35f) && local.y < (curtain ? .69f : .7f))
                        continue;
                }
                return true;
            }
            return false;
        }

        // Speakers and writing kits are one small target, including the gap between
        // the two pieces. Keep the gaps between computer components selectable.
        static Bounds NextPickBounds(PlacedItem item, MeshRenderer[] parts, ref int index)
        {
            var bounds = parts[index++].bounds;
            if (item is SurfaceItem)
                while (index < parts.Length) bounds.Encapsulate(parts[index++].bounds);
            return bounds;
        }

        RectInt RayCells(Ray ray, Vector2Int floorTile)
        {
            var upper = ProjectCell(ray, maxHeight) ?? floorTile;
            var min = Vector2Int.Max(Vector2Int.zero, Vector2Int.Min(floorTile, upper));
            var max = Vector2Int.Min(new Vector2Int(Grid.Width - 1, Grid.Depth - 1), Vector2Int.Max(floorTile, upper));
            return new RectInt(min, Vector2Int.Max(Vector2Int.zero, max - min + Vector2Int.one));
        }

        Vector2Int? StallUnderPointer(Ray ray, Vector2Int floorTile)
        {
            Vector2Int? result = null;
            float nearest = float.PositiveInfinity;
            foreach (var tile in RayCells(ray, floorTile).allPositionsWithin)
            {
                var stall = Grid.ItemAt(tile);
                if (stall?.Kind != FurnitureKind.ToiletStall) continue;
                foreach (var part in surfaces[models[stall]])
                {
                    if (!part.bounds.IntersectRay(ray, out float distance) || distance >= nearest) continue;
                    nearest = distance;
                    result = tile;
                }
            }
            return result;
        }

        float SurfaceHeight(PlacedItem host)
        {
            if (host.Kind is FurnitureKind.Desk or FurnitureKind.ReceptionDesk) return DeskLayout.DesktopHeight;
            float top = 0;
            var model = models[host];
            if (surfaceHeights.TryGetValue(model, out float plane)) return plane;
            foreach (var part in surfaces[model]) top = Mathf.Max(top, part.bounds.max.y - model.transform.position.y);
            return top;
        }

        // A ground hit can be several tiles behind the visible tabletop in angled view.
        // Require the ray to cross the actual top face of a compatible surface.
        Vector2Int? SurfaceUnderPointer(Ray ray, Vector2Int floorTile, SurfaceType allowed)
        {
            Vector2Int? result = null;
            float highest = 0;
            foreach (var tile in RayCells(ray, floorTile).allPositionsWithin)
            {
                var host = Grid.ItemAt(tile);
                if (host == null || (host.Surface & allowed) == 0) continue;
                float height = SurfaceHeight(host);
                if (height <= highest) continue;
                var hit = ProjectPoint(ray, height);
                if (!hit.HasValue || Vector2Int.FloorToInt(hit.Value) != tile) continue;
                var origin = floor.bounds.min;
                float x = origin.x + hit.Value.x, z = origin.z + hit.Value.y;
                foreach (var part in surfaces[models[host]])
                {
                    var bounds = part.bounds;
                    if (bounds.max.y < floor.bounds.max.y + height - .001f ||
                        x < bounds.min.x || x > bounds.max.x || z < bounds.min.z || z > bounds.max.z) continue;
                    highest = height;
                    result = tile;
                    break;
                }
            }
            return result;
        }

        Vector2Int? DeskUnderPointer(Ray ray)
        {
            var tile = ProjectCell(ray);
            return tile.HasValue ? SurfaceUnderPointer(ray, tile.Value, SurfaceType.Desk) : null;
        }

        // A chair back or desktop can project over a neighboring cell. Only look at the
        // cells between the floor hit and the tallest furniture, then keep the grab height.
        Vector2Int PickFurniture(Ray ray, Vector2Int floorTile, out PlacedItem mounted)
        {
            grabHeight = 0;
            float nearest = float.PositiveInfinity;
            var result = floorTile;
            PlacedItem picked = null;

            // A computer and its desk share cells. Test each visible part separately so the
            // exposed desktop is still selectable between the keyboard and monitor.
            void Check(PlacedItem piece, RectInt footprint)
            {
                var parts = surfaces[models[piece]];
                for (int i = 0; i < parts.Length;)
                {
                    var bounds = NextPickBounds(piece, parts, ref i);
                    // Hutch tops, lamps and seat backs share meshes with their hosts.
                    // Don't let their bounding boxes hide objects on the usable plane.
                    if (piece.MountedItem != null && (piece.Kind is FurnitureKind.Desk or FurnitureKind.ReceptionDesk ||
                        surfaceHeights.ContainsKey(models[piece])))
                    {
                        var top = bounds.max;
                        top.y = Mathf.Min(top.y, floor.bounds.max.y + SurfaceHeight(piece));
                        if (top.y <= bounds.min.y) continue;
                        bounds.max = top;
                    }
                    if (!bounds.IntersectRay(ray, out float distance) || distance >= nearest) continue;
                    float height = ray.GetPoint(distance).y - floor.bounds.max.y;
                    var hit = ProjectCell(ray, height);
                    if (!hit.HasValue || !footprint.Contains(hit.Value)) continue;
                    nearest = distance;
                    grabHeight = height;
                    result = hit.Value;
                    picked = piece;
                }
            }

            foreach (var cell in RayCells(ray, floorTile).allPositionsWithin)
            {
                if (Grid.LightAt(cell) is PlacedItem light) Check(light, light.OccupiedArea);
                var item = Grid.ItemAt(cell);
                if (item == null) continue;
                foreach (var child in item.Mounts)
                    if (child != null) Check(child, item.OccupiedArea);
                // Tucked-in seats can be inside the table's grid cells, even when
                // their walk-up space is reserved in the next row.
                if (item.Kind == FurnitureKind.DiningTable)
                    foreach (var chair in item.Seats)
                        if (chair != null) Check(chair, chair.GroupArea);
                // The stall body has one solid bounding box spanning the empty interior.
                // Let the toilet inside win a direct hit, leaving the surrounding panels selectable.
                if (item.Kind != FurnitureKind.ToiletStall || picked?.AttachedTo != item)
                    Check(item, item.OccupiedArea);
            }
            mounted = picked?.IsMounted == true || picked?.Kind == FurnitureKind.CeilingLight || picked is { Kind: FurnitureKind.DiningChair, AttachedTo: not null }
                ? picked : null;
            return result;
        }

        internal void ChangeView()
        {
            // Keep the original pickup height when switching views mid-drag.
            if (!dragging) grabHeight = 0;
            orbitPointer = null;
            navigation.ToggleAngle();
            UpdateWallVisibility();
        }

        void BeginFloors()
        {
            if (floorMode)
            {
                floorPicker.Open = !floorPicker.Open;
                Grid.Flooring.Cancel();
                Refresh();
                return;
            }
            Cancel();
            PointAt(null);
            floorPicker.Open = true;
            floorMode = true;
            Refresh();
        }

        void PaintFloor(Vector2Int? tile, bool down, bool up, bool held, bool erase, bool wholeRoom)
        {
            var paint = Grid.Flooring;
            var previous = paint.Preview;
            var previousRoom = paint.PreviewRoom;
            var brush = paint.Brush;
            if (paint.Drawing && !held && !up) paint.Cancel();
            var finish = erase ? default : floorPicker.Finish;
            paint.PointAt(tile, finish, down, wholeRoom);
            if (up && paint.Drawing)
            {
                paint.Release();
                if (wholeRoom) paint.PointAt(tile, finish, false, true);
            }
            if (previousRoom != paint.PreviewRoom || !previous.Equals(paint.Preview) || brush.Pattern != paint.Brush.Pattern ||
                brush.Color != paint.Brush.Color || down || up) Refresh();
        }

        void BeginWallPaint()
        {
            if (wallPaintMode)
            {
                wallPicker.Open = !wallPicker.Open;
                Grid.WallFinishes.Cancel();
                wallView.Finishes.Hide();
                Refresh();
                return;
            }
            Cancel();
            PointAt(null);
            wallPicker.Open = true;
            wallPaintMode = true;
            Refresh();
        }

        void PaintWalls(Vector2? ground, Vector2? top, bool down, bool up, bool held, bool erase, bool wholeRoom)
        {
            var paint = Grid.WallFinishes;
            var finishes = wallView.Finishes;
            if (paint.Drawing && !held && !up)
            {
                paint.Cancel();
                finishes.Hide();
            }
            var brush = erase ? default : wallPicker.Finish;
            bool changed = paint.PointAt(ground, top, brush, down, wholeRoom, wallView.Visibility);
            if (up && paint.Drawing)
            {
                paint.Release();
                paint.PointAt(ground, top, brush, false, wholeRoom, wallView.Visibility);
                changed = true;
            }
            if (!changed) return;
            finishes.Preview(paint);
            Refresh();
        }

        string OpeningAsset => SelectedDecor?.ModelAt(DecorChoice)?.name;

        void PointWindow(Ray ray, bool overBoard, bool down, bool erase)
        {
            var visibility = wallView.Visibility;
            if (!erase) visibility = visibility.ForOpeningPlacement(perimeterOnly: true);
            var face = OpeningHit(ray, overBoard, out _, visibility);
            bool occupied = face.HasValue && Grid.HasWindow(face.Value.Origin, face.Value.Horizontal);
            bool allowed = erase ? occupied : face.HasValue && Grid.CanPlaceWindow(face.Value);
            if (allowed && down && Grid.TryEditWindow(face.Value, erase, OpeningAsset))
            {
                Refresh();
                return;
            }

            wallView.Windows.Preview(allowed ? face : null, erase, wallView.Visibility, assetId: OpeningAsset);
            hint = erase ? "Click a window to remove it   ·   Release Shift to place" :
                occupied ? "Use Move to drag this window   ·   Shift-click to remove" :
                allowed ? "Click to install on this perimeter wall   ·   Shift-click to remove" :
                "Choose a free perimeter wall   ·   Shift-click to remove a window   ·   Esc to exit";
        }

        WallFace? OpeningHit(Ray ray, bool overBoard, out bool atEnd, WallVisibility visibility, bool allowNear = true)
        {
            atEnd = false;
            var top = overBoard ? ProjectPoint(ray, WallView.Height) : null;
            var ground = overBoard ? ProjectPoint(ray) : null;
            return top.HasValue && ground.HasValue
                ? Grid.WallFinishes.PickEdge(top.Value, ground.Value, visibility, out atEnd, allowNear)
                : null;
        }

        void PointDoor(Ray ray, bool overBoard, bool down, bool erase)
        {
            var visibility = wallView.Visibility;
            if (!erase) visibility = visibility.ForOpeningPlacement();
            var face = OpeningHit(ray, overBoard, out bool atEnd, visibility);
            bool occupied = face.HasValue && Grid.HasDoor(face.Value.Origin, face.Value.Horizontal);
            bool allowed = erase ? occupied : face.HasValue && Grid.CanPlaceDoor(face.Value);
            bool arch = SelectedDecor?.tool == BuildTool.Archway;
            if (allowed && down && Grid.TryEditDoor(face.Value, erase, atEnd, OpeningAsset, arch))
            {
                Refresh();
                return;
            }

            bool blocked = !erase && face.HasValue && !allowed;
            wallView.PreviewDoor(erase && !occupied ? null : face, atEnd, erase, blocked, OpeningAsset, arch);
            Outline(null, blocked);
            if (arch)
            {
                hint = erase ? "Click an opening to remove it" : allowed ? "Click to add an open passage" :
                    "Choose an interior wall with one clear tile on each side";
                return;
            }
            hint = erase ? "Click a door to remove it   ·   Release Shift to place" :
                occupied ? "Use Move to drag the door or change its hinge   ·   Shift-click to remove" :
                allowed ? "Point at the handle side   ·   Click to install   ·   Shift-click to remove" :
                "Choose an interior wall with one clear tile on each side   ·   Esc to exit";
        }

        // Compare against the original grab in world space. Panning with a stationary
        // mouse counts as a drag, while a simple click still has three pixels of leeway.
        void BeginWallGrab(Vector2 mouse)
        {
            float depth = view.WorldToScreenPoint(floor.bounds.center).z;
            wallGrabPoint = view.ScreenToWorldPoint(new Vector3(mouse.x, mouse.y, depth));
        }

        bool WallGrabMoved(Vector2 mouse) =>
            (mouse - (Vector2)view.WorldToScreenPoint(wallGrabPoint)).sqrMagnitude >= 9;

        bool MoveOpening(Ray ray, bool overBoard, Vector2 mouse, bool down, bool held, bool up, bool delete)
        {
            if (!movingOpening.HasValue)
            {
                if (!down) return false;
                // Only the visible wall is selectable until pickup, so we don't grab
                // an invisible opening when the player clicks furniture behind it.
                var hit = OpeningHit(ray, overBoard, out _, wallView.Visibility, allowNear: false);
                if (!hit.HasValue) return false;
                var face = hit.Value;
                if (Grid.IsEntrance(face)) return false;
                var door = Grid.DoorAt(face);
                if (!door.HasValue && !Grid.HasWindow(face.Origin, face.Horizontal)) return false;
                Cancel();
                PointAt(null);
                movingOpening = door?.Face ?? TileGrid.WindowFace(face.Origin, face.Horizontal);
                Sound?.PickUp(!door.HasValue ? BuildTool.Window : door.Value.IsArchway ? BuildTool.Archway : BuildTool.Door);
                BeginWallGrab(mouse);
                openingDragged = false;
                hint = door?.IsArchway == true ? "Drag to another interior wall   ·   Delete to remove" :
                    door.HasValue ? "Drag to an interior wall or the other half of this door   ·   Delete to remove" :
                    "Drag to another perimeter wall   ·   Delete to remove";
                return true;
            }

            var source = movingOpening.Value;
            bool window = Grid.HasWindow(source.Origin, source.Horizontal);
            if (delete || (!held && !up))
            {
                if (delete)
                {
                    if (window) Grid.TryEditWindow(source, true);
                    else Grid.TryEditDoor(source, true);
                }
                Cancel();
                return true;
            }

            // A click alone never moves an opening or changes a hinge.
            openingDragged |= WallGrabMoved(mouse);
            // Keep the actual wall hit for a red preview even when the drop is rejected.
            var hitFace = OpeningHit(ray, overBoard, out bool atEnd,
                wallView.Visibility.ForOpeningPlacement(perimeterOnly: window));
            var target = hitFace;
            if (target.HasValue)
            {
                var face = target.Value;
                if (face.Origin == source.Origin && face.Horizontal == source.Horizontal)
                    target = window || Grid.DoorAccessClear(source) ? source : null;
                else if (window ? !Grid.CanPlaceWindow(face) : !Grid.CanPlaceDoor(face))
                    target = null;
            }

            if (up)
            {
                if (openingDragged && target.HasValue)
                {
                    if (window) Grid.TryMoveWindow(source, target.Value);
                    else Grid.TryMoveDoor(source, target.Value, atEnd);
                }
                Cancel();
                if (!openingDragged)
                {
                    selectedOpening = source;
                    var placed = Grid.DoorAt(source);
                    menu.RevealTool(window ? BuildTool.Window : placed?.IsArchway == true ? BuildTool.Archway : BuildTool.Door,
                        window ? Grid.WindowAssetAt(source) : placed?.AssetId);
                    Refresh();
                }
            }
            else if (openingDragged)
            {
                PreviewTrim(source, target);
                if (window) wallView.Windows.Preview(target, false, wallView.Visibility, source);
                else
                {
                    bool blocked = hitFace.HasValue && !target.HasValue;
                    wallView.PreviewDoorMove(source, target ?? hitFace, atEnd, blocked);
                    Outline(null, blocked);
                }
                hint = !target.HasValue && !window ? "Choose an interior wall with one clear tile on each side   ·   Release to return" :
                    !target.HasValue ? "Invalid edge   ·   Release to return" :
                    window ? "Release to place window   ·   Esc to cancel" :
                    "Release to place the handle on this side   ·   Esc to cancel";
            }
            return true;
        }

        internal BuildRoom SelectedRoomType => wallTool.Type;

        internal void BeginWalls(BuildRoom type = BuildRoom.Office, bool manual = false)
        {
            Cancel();
            PointAt(null);
            wallTool.Manual = manual;
            wallTool.RemoveMode = false;
            wallTool.Type = type;
            wallTool.Cancel();
            wallMode = true;
            Refresh();
            Sound?.PickUp(BuildTool.Room);
        }

        void PointAt(Vector2Int? tile) => PointAtTarget(tile, null);

        void PointAtTarget(Vector2Int? tile, PlacedItem mounted, Vector2Int? previewOnly = null, WallItem shelf = null, int slot = -1)
        {
            var cell = tile ?? None;
            var next = OnFloor(cell) ? cell : None;
            bool shift = (IsPlacing || dragging) && tile.HasValue && cell != pivot;
            bool surfaceChanged = targetShelf != shelf || targetSlot != slot;
            if (!shift && !surfaceChanged && next == hovered && hasPointer == tile.HasValue &&
                hoveredMount == mounted && blockedPreviewCell == previewOnly) return;

            targetShelf = shelf;
            targetSlot = slot;
            blockedPreviewCell = previewOnly;

            hoveredMount = mounted;

            hasPointer = tile.HasValue;
            hovered = next;
            bool switchedSide = MovingDiningChair && slot >= 0 && slot != active?.AttachmentSlot;
            if (dragging && active?.AttachedTo != null &&
                (shift || switchedSide || MovingSurfaceItem && (!hasPointer || surfaceChanged)))
                attachmentLifted = true;
            if (shift)
            {
                candidate = candidate.Shift(cell - pivot);
                pivot = cell;
            }
            Refresh();
        }

        void Press()
        {
            blockedUntil = 0;
            if (!IsPlacing)
            {
                menu.ClearSelection();
                selectedOpening = null;
                selected = hovered;
                active = hoveredMount ?? Grid.ItemAt(selected) ?? Grid.RugAt(selected);
                if (active == null) { Refresh(); return; }
                FinishRelatedDrops(active);
                Sound?.PickUp(active);
                pivot = selected;
                attachmentLifted = false;
                targetShelf = active.AttachedTo as WallItem;
                targetSlot = active.AttachmentSlot;
                // Use the grabbed tile as the pivot. A simple click keeps the attachment connected.
                candidate = active.AttachedTo == null || active.Kind == FurnitureKind.Television ? active.Placement :
                    new FloorPlacement(selected, Vector2Int.one,
                        active is SurfaceItem accessory ? accessory.RotationOffset : active.Placement.Rotation);
            }
            dragging = true;
            Refresh();
        }

        internal void Rotate()
        {
            bool rotated = false;
            if (IsPlacing || dragging)
            {
                if (MovingAccessory) attachmentLifted = true;
                else if (HoldingAttachment || MovingSurfaceItem || MovingChair && Grid.ItemAt(pivot)?.Kind == FurnitureKind.Desk ||
                    MovingDiningChair && Grid.ItemAt(pivot)?.Kind == FurnitureKind.DiningTable) return;
                candidate = candidate.RotateClockwise(pivot);
                rotated = true;
            }
            else if (active is SurfaceItem item)
            {
                var next = new FloorPlacement(item.Placement.Area.min, Vector2Int.one, (item.RotationOffset + 90) % 360);
                rotated = RotatePlaced(item, next, item.AttachedTo as WallItem, item.MountSlot);
            }
            else if (active != null && active is not WallItem && active.AttachedTo == null)
            {
                rotated = RotatePlaced(active, active.Placement.RotateClockwise(selected));
                blockedUntil = rotated ? 0 : Time.unscaledTime + 1.2f;
            }
            if (rotated)
            {
                travel = default;
                Sound?.PlaySwing();
            }
            Refresh();
        }

        bool RotatePlaced(PlacedItem item, FloorPlacement pose, WallItem shelf = null, int slot = -1)
        {
            rotatingSelection = true;
            try { return Grid.TryMove(item, pose, shelf, slot); }
            finally { rotatingSelection = false; }
        }

        void Release() => CommitGesture(Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));

        void CommitGesture(bool repeatPlacement)
        {
            bool existing = !IsPlacing;
            bool keepAttachment = HoldingAttachment;
            dragging = false;
            if (IsPlacing)
            {
                if (hovered != None && Grid.TryPlace(pending.AssetId, pending.Price, candidate, out active,
                    pending.Kind, targetShelf, pending.AllowedSurfaces, targetSlot))
                {
                    if (repeatPlacement)
                    {
                        // Keep the uncommitted preview, variant and rotation. Each click still pays for one item.
                        travel = default;
                        active = null;
                        selected = None;
                        targetShelf = null;
                        targetSlot = -1;
                    }
                    else
                    {
                        ClearPreview();
                        selected = active.AttachedTo == null ? pivot : active.Placement.Area.position;
                    }
                }
            }
            else if (keepAttachment) ShowCommitted(active);
            else if (hovered != None && Grid.TryMove(active, candidate, targetShelf, targetSlot))
                selected = active.AttachedTo == null ? pivot : active.Placement.Area.position;
            else
            {
                blockedUntil = Time.unscaledTime + 1.2f;
                RestoreCarried(active);
                if (active.Owner != Grid)
                {
                    active = null;
                    selected = None;
                }
            }
            if (existing && active != null) menu.Reveal(active);
            Refresh();
        }

        void ClearPreview()
        {
            travel = default;
            menuLift = fromMenuDrag = false;
            ResetHold();
            targetShelf = null;
            targetSlot = -1;
            ClearDecor();
            if (pending == null) return;
            pending.Preview.SetActive(false);
            pending = null;
        }

        void Cancel()
        {
            menu?.ClearSelection();
            selectedOpening = null;
            pausedBrush = null;
            if (doorMode || windowMode || movingOpening.HasValue)
            {
                if (movingOpening is WallFace source && openingDragged) PreviewTrim(source, null);
                movingOpening = null;
                windowMode = doorMode = false;
                wallView.CancelDoorPreview();
                wallView.Windows?.Hide();
            }
            if (wallPaintMode)
            {
                wallPaintMode = false;
                Grid.WallFinishes.Cancel();
                wallView.Finishes.Hide();
            }
            if (floorMode)
            {
                floorMode = false;
                Grid.Flooring.Cancel();
            }
            if (wallMode)
            {
                wallMode = false;
                wallTool.Cancel();
            }
            if (dragging && active != null) RestoreCarried(active);
            ClearPreview();
            dragging = false;
            active = null;
            hoveredMount = null;
            targetShelf = null;
            blockedPreviewCell = null;
            selected = None;
            blockedUntil = 0;
            Refresh();
        }

        void OnApplicationFocus(bool focused)
        {
            if (focused) return;
            orbitPointer = null;
            navigation?.StopZoom();
            if (dragging || movingWallItem != null || movingOpening.HasValue || SurfaceToolActive) Cancel();
            PointAt(null);
        }

        void DeleteInProgress()
        {
            // A new preview owns no tiles. Never delete an item underneath it.
            if (IsPlacing) { Cancel(); return; }
            if (selectedOpening is WallFace face)
            {
                if (Grid.HasWindow(face.Origin, face.Horizontal)) Grid.TryEditWindow(face, true);
                else Grid.TryEditDoor(face, true);
                Cancel();
                return;
            }
            if (active == null || (!dragging && !menu.HasSelection)) return;
            if (active.Owner != Grid)
            {
                var item = active;
                Cancel();
                item.Owner.TryRemove(item);
                Refresh();
                return;
            }
            if (!Grid.TryRemove(active)) return;
            active = null;
            Cancel();
        }

        void ShowCommitted(PlacedItem item)
        {
            if (item is WallItem wallItem)
                ShowWallItem(models[item], wallItem.Face, wallItem.Width, false, false, wallItem.Level, wallItem);
            else if (item.IsMounted)
                ShowAttachment(item, false);
            else if (item.AttachedTo != null)
                ShowSeat(models[item], item.AttachedTo, item.AttachedTo.Placement, item.AttachmentSlot, false);
            else
            {
                if (item.Kind == FurnitureKind.Television) models[item].transform.localScale = Vector3.one;
                ShowAt(models[item], item.Placement, kind: item.Kind);
                ShowAttachments(item, item.Placement, false);
            }
        }

        void ShowAttachments(PlacedItem host, FloorPlacement pose, bool invalid)
        {
            for (int side = 0; side < host.Seats.Length; side++)
                if (host.Seats[side] != null) ShowSeat(models[host.Seats[side]], host, pose, side, invalid);
            foreach (var child in host.Mounts)
                if (child != null) ShowAttachment(child, invalid);
        }

        void ShowAttachment(PlacedItem item, bool invalid)
        {
            var host = item.AttachedTo;
            int rotation = item is SurfaceItem prop ? prop.RotationOffset : 0;
            ShowMounted(models[item], host, item.MountSlot, invalid, rotation);
        }

        Vector3 MountPoint(PlacedItem host, int slot)
        {
            var parent = models[host];
            var t = parent.transform;
            // The toilet rests on the floor against the back of the enclosure.
            if (host.Kind == FurnitureKind.ToiletStall) return t.position + t.forward * .30f;
            var offset = host.Offset(slot);
            var point = t.position + Vector3.up * SurfaceHeight(host);
            if (host is WallItem)
            {
                var along = Mathf.Abs(t.forward.z) > .5f ? Vector3.right : Vector3.forward;
                return point + along * offset.x + t.forward * offset.z + Vector3.up * offset.y;
            }
            if (host.Kind == FurnitureKind.Desk && slot >= host.FirstAccessory && raisedDesks.Contains(parent))
                offset += new Vector3(.045f, 0, .115f);
            if (host.Kind == FurnitureKind.Bookshelf)
            {
                var bounds = surfaces[parent][0].bounds;
                point.x = bounds.center.x;
                point.z = bounds.center.z;
            }
            return point + t.rotation * offset;
        }

        void ShowMounted(GameObject model, PlacedItem host, int slot, bool invalid, int rotation)
        {
            var parent = models[host];
            model.SetActive(parent.activeSelf);
            if (host.Surface == SurfaceType.TVStand && slot == 0)
            {
                var size = accessorySizes[model];
                model.transform.localScale = Vector3.one * Mathf.Min(1, .76f / size.x, .38f / size.z);
            }
            else
            {
                // These floor models face local -Z. Let a new accessory face the
                // reader, while keeping R relative to the surface as it turns.
                if (host.Surface is SurfaceType.Table or SurfaceType.DiningTable or SurfaceType.CoffeeTable or SurfaceType.TVStand or SurfaceType.Counter)
                    rotation += 180;
                ScaleAccessory(model, host.Surface, rotation);
            }
            model.transform.SetPositionAndRotation(MountPoint(host, slot),
                parent.transform.rotation * Quaternion.Euler(0, rotation, 0));
            SetBlocked(model, invalid);
        }

        Vector2 DiningTopSize(PlacedItem table)
        {
            var parts = surfaces[models[table]];
            var bounds = parts[0].bounds;
            for (int i = 1; i < parts.Length; i++) bounds.Encapsulate(parts[i].bounds);
            return new Vector2(bounds.size.x, bounds.size.z);
        }

        void ShowSeat(GameObject model, PlacedItem host, FloorPlacement pose, int side, bool invalid)
        {
            var seat = new SeatLayout(pose, side);
            Vector2 center = seat.Footprint.center;
            // Follow the keyboard, even when the tower or mouse shifts the kit's centre.
            if (host.ConnectedComputer is PlacedItem computer && models.TryGetValue(computer, out var kit) &&
                keyboardOffsets.TryGetValue(kit, out float offset))
                center += new Vector2(pose.Forward.y, -pose.Forward.x) * offset;
            if (host.Kind == FurnitureKind.DiningTable)
            {
                // Round and rectangular tables share a footprint but have different edges.
                var size = DiningTopSize(host);
                var facing = seat.ChairPose.Forward;
                float radius = (facing.x == 0 ? size.y : size.x) * .5f;
                center = pose.Area.center - (Vector2)facing * (radius + .20f);
            }
            ShowAt(model, seat.ChairPose, invalid, center);
        }

        void RefreshKitchenEnds()
        {
            foreach (var item in models.Keys)
                if (item.Kind.FitsKitchenRun() ||
                    item is WallItem { Fixture: WallFixture.Cupboard })
                    ShowCommitted(item);
        }

        // The art is full width. Trim only ends against a perpendicular wall, keeping
        // the opposite seam fixed. No neighbor scan or change to the grid footprint.
        void FitKitchenEnds(GameObject model, Vector2Int start, bool alongX, int width, ref Vector3 center)
        {
            var end = start + (alongX ? Vector2Int.right : Vector2Int.up) * width;
            const float inset = WallView.Thickness * .5f + .01f;
            float low = Grid.HasWall(start, !alongX) ? inset : 0;
            float high = Grid.HasWall(end, !alongX) ? inset : 0;
            model.transform.localScale = new Vector3(1 - (low + high) / width, 1, 1);
            center += (alongX ? Vector3.right : Vector3.forward) * ((low - high) * .5f);
        }

        void ShowAt(GameObject model, FloorPlacement pose, bool invalid = false, Vector2? snapCenter = null,
            float elevation = 0, FurnitureKind kind = FurnitureKind.Other)
        {
            Vector2 center = snapCenter ?? pose.Area.center;
            Bounds b = floor.bounds;
            var position = new Vector3(b.min.x + center.x, b.max.y + elevation, b.min.z + center.y);
            if (kind == FurnitureKind.CeilingLight) position.y += WallView.Height;
            if (kind.FitsKitchenRun())
                FitKitchenEnds(model, pose.Area.min, pose.Rotation % 180 == 0, pose.Size.x, ref position);
            model.transform.SetPositionAndRotation(position, Quaternion.Euler(0, pose.Rotation, 0));
            SetBlocked(model, invalid);
        }

        void SetBlocked(GameObject model, bool invalid)
        {
            foreach (var surface in surfaces[model])
            {
                surface.GetPropertyBlock(modelColors);
                modelColors.SetFloat(Blocked, invalid ? 1 : 0);
                surface.SetPropertyBlock(modelColors);
            }
        }

        static Vector4 BoundsOf(RectInt area) => new Vector4(area.x, area.y, area.width, area.height);

        // The grid shader expects extensions in -X, -Z, +X, +Z order. Each occupied
        // side adds one row, with the same rotation used by the placement preview.
        static Vector4 DiningRows(PlacedItem item, int rotation)
        {
            if (item?.Kind != FurnitureKind.DiningTable) return Vector4.zero;
            int north = (SeatLayout.DiningSides - rotation / 90) % SeatLayout.DiningSides;
            float Row(int clockwise) => item.ChairAt((north + clockwise) % SeatLayout.DiningSides) == null ? 0 : 1;
            return new Vector4(Row(3), Row(2), Row(1), Row(0));
        }

        static string ToiletHint(bool valid) => valid ? "Place inside this stall" : "Blocked   ·   This stall already has a toilet";

        void Refresh()
        {
            wallNormal = default;
            bool editing = (IsPlacing || dragging) && !HoldingAttachment;
            var plan = editing && hasPointer
                ? Grid.Plan(pending?.Kind ?? active.Kind, candidate, active, targetShelf, pending?.AllowedSurfaces, pending?.AssetId, targetSlot)
                : default;
            bool valid = editing && hovered != None && plan.Valid;
            invalidCarry = !valid;
            bool snapping = valid && plan.TargetSurface != null;
            bool diningSeat = MovingDiningChair && plan.TargetSurface != null;
            bool mountedPreview = MovingSurfaceItem || (MovingTV || MovingToilet) && plan.TargetSurface != null;
            if (editing)
            {
                var model = IsPlacing ? pending.Preview : models[active];
                if (mountedPreview)
                {
                    if (plan.TargetSurface != null)
                        ShowMounted(model, plan.TargetSurface, plan.Slot, !valid, MovingAccessory ? candidate.Rotation : 0);
                    else if (!hideUnsupportedSurfacePreview && (blockedPreviewCell.HasValue || hasPointer))
                    {
                        var cell = blockedPreviewCell ?? candidate.Area.position;
                        model.SetActive(true);
                        ScaleAccessory(model, MovingSurfaces == SurfaceType.Counter ? SurfaceType.Counter : SurfaceType.Desk, candidate.Rotation);
                        ShowAt(model, PreviewPose(new FloorPlacement(cell, candidate.Size, candidate.Rotation)), invalid: true);
                    }
                    else model.SetActive(false);
                }
                else
                {
                    if (IsPlacing) model.SetActive(hasPointer);
                    if (hasPointer)
                    {
                        if (MovingTV) model.transform.localScale = Vector3.one;
                        if (snapping || diningSeat)
                            ShowSeat(model, plan.TargetSurface, plan.TargetSurface.Placement, plan.Slot, !valid);
                        else
                        {
                            var preview = PreviewPose(candidate);
                            ShowAt(model, preview, !valid, kind: pending?.Kind ?? active.Kind);
                            if (active != null) ShowAttachments(active, preview, !valid);
                        }
                    }
                }
            }

            var pointedItem = hoveredMount ?? Grid.ItemAt(hovered) ?? Grid.RugAt(hovered);
            Outline(IsPlacing || dragging ? null : pointedItem ?? (menu.HasSelection ? active : null));
            var hoverArea = editing && hasPointer ? plan.Area : hovered == None ? default :
                pointedItem?.GroupArea ?? new RectInt(hovered, Vector2Int.one);
            if (outsideWall) hoverArea = default;
            var selection = editing || selected == None ? default :
                active?.GroupArea ?? new RectInt(selected, Vector2Int.one);
            floorView?.SetBrush(colors, floorMode, wallMode ? wallTool.FillPreview : null,
                wallMode && wallTool.Removing ? wallTool.Preview : default);
            if (wallMode)
            {
                hoverArea = wallTool.Removing ? default : wallTool.Preview;
                selection = default;
            }
            colors.SetFloat(ShowGrid, BuildMenuOpen ? 1 : 0);
            colors.SetVector(Hover, BoundsOf(floorMode ? Grid.Flooring.Preview : hoverArea));
            colors.SetVector(Selection, BoundsOf(selection));
            var hoverItem = editing ? active : pointedItem;
            colors.SetVector(HoverSeats, floorMode || wallMode || hoverArea.width == 0 ? Vector4.zero :
                DiningRows(hoverItem, editing ? candidate.Rotation : hoverItem?.Placement.Rotation ?? 0));
            colors.SetVector(SelectionSeats, selection.width == 0 ? Vector4.zero :
                DiningRows(active, active?.Placement.Rotation ?? 0));
            colors.SetFloat(Blocked, (editing && !valid) || (wallMode && wallTool.Blocked) ? 1 : 0);
            var pose = snapping ? (mountedPreview ? plan.TargetSurface.Placement :
                    new SeatLayout(plan.TargetSurface.Placement, plan.Slot).ChairPose) :
                editing ? candidate : active?.Placement ?? default;
            bool showFacing = editing ? MovingChair && !snapping || MovingDiningChair && !diningSeat :
                active is ChairItem && active.AttachedTo == null;
            bool cooler = (pending?.Kind ?? active?.Kind) == FurnitureKind.WaterCooler;
            bool toilet = editing ? MovingToilet && plan.TargetSurface == null :
                active is { Kind: FurnitureKind.Toilet, IsMounted: false };
            var facing = Vector4.zero;
            if ((showFacing || cooler || toilet) && (!editing || hasPointer))
            {
                // The arrow points toward the required standing tile.
                var forward = cooler || toilet ? -pose.Forward : pose.Forward;
                facing = new Vector4(pose.Area.center.x, pose.Area.center.y, forward.x, forward.y);
            }
            colors.SetVector(ChairFacing, facing);
            floor.SetPropertyBlock(colors);

            if (!BuildMenuOpen || !DebugMode) return;
            if (wallMode)
            {
                readout = wallTool.Manual ? "Wall   ·   $" + TileGrid.WallPrice + " per edge" : null;
                return;
            }
            if (editing && hasPointer && !Grid.FitsRoom(candidate.Area.min, pending?.AssetId ?? active?.AssetId))
            {
                readout = current.Inspect(candidate.Area.min)?.Name;
                hint = "This item belongs in a different room";
                return;
            }
            bool covered = editing && (plan.TargetSurface?.Surface == SurfaceType.Counter
                ? Grid.CoveredCounter(plan.TargetSurface.Placement.Area)
                : dragging && active?.Surface == SurfaceType.Counter && active.MountedItem != null &&
                  Grid.CoveredCounter(candidate.Area));

            if (SelectedDecor != null && !SelectedDecor.IsStation && !SelectedDecor.IsOpening)
            {
                readout = $"{SelectedDecor.DisplayName}    /    {SelectedDecor.PlacementAt(DecorChoice)}    /    ${SelectedDecor.price}    /    Assets   ${Building.AssetCost:0}";
                if (SelectedDecor.tool == BuildTool.Prop)
                {
                    hint = SelectedDecor.propKind == FurnitureKind.Stairs ?
                        FloorNumber == Building.Count ? "Blocked   ·   No floor above" :
                        hasPointer && !valid ? "Blocked   ·   Clear both landings and the 2 × 4 area upstairs" :
                        "Stairs   ·   Reserve the opening above and one tile at each end   ·   R to rotate" :
                        SelectedDecor.propKind == FurnitureKind.Elevator ?
                        "Placement preview   ·   Single floor only   ·   R to rotate" :
                        SelectedDecor.propKind == FurnitureKind.CeilingLight ? "One light per ceiling tile   ·   Floor stays usable" :
                        covered ? "Blocked   ·   Clear the wall above the entire worktop" :
                        MovingToilet && plan.TargetSurface != null ? ToiletHint(valid) :
                        MovingToilet ? ToiletFloorHint(hasPointer && !valid) :
                        MovingDiningChair ? DiningChairHint(plan) :
                        (MovingSurfaceItem || MovingTV) && plan.TargetSurface != null && !valid ?
                        "Blocked   ·   Check the slot and clearance" :
                        targetShelf != null ? "Click to place in this shelf slot   ·   R to rotate" :
                        MovingTV ? "Place on the floor or snap to a TV stand" :
                        cooler ? CoolerHint(hasPointer && !valid) :
                        MovingSurfaceItem ? "Place on a " + SelectedDecor.placement + "   ·   R to rotate" :
                        hasPointer && !valid ? "Blocked   ·   Keep the whole item on free tiles" :
                        "Click to place   ·   R to rotate   ·   Esc to cancel";
                    return;
                }
                hint = SelectedDecor.fixture == WallFixture.Curtains ? "Choose a perimeter window" :
                    SelectedDecor.fixture == WallFixture.DoorSurround ? "Choose an interior door" :
                    SelectedDecor.fixture == WallFixture.ToiletRoll ? "Choose a free wall or the side of a toilet" :
                    SelectedDecor.fixture == WallFixture.RangeHood ? "Choose the wall directly above an oven" :
                    SelectedDecor.fixture == WallFixture.Cupboard ? "Choose a wall   ·   Blocks the counter below" :
                    SelectedDecor.IsWallShelf ? "Aim high or midway up the wall   ·   Short items fit below a middle shelf" :
                    PlacingWallItem ? "Click a free wall face   ·   Esc to cancel" :
                    editing && hasPointer && !valid ? "Keep the rug inside one room, clear of other rugs" :
                    "Click to place   ·   R to rotate   ·   Alt-drag to grab a rug under furniture";
                return;
            }
            if (windowMode)
            {
                readout = $"Window    /    ${TileGrid.WindowPrice:0} each    /    Installed   {Grid.WindowCount}    /    Assets   ${Building.AssetCost:0}";
                hint = "Choose a free perimeter wall   ·   Shift-click to remove a window   ·   Esc to exit";
                return;
            }
            if (doorMode)
            {
                readout = $"{SelectedDecor?.DisplayName ?? "Door"}    /    ${TileGrid.DoorPrice:0} each    /    Installed   {Grid.DoorCount}    /    Assets   ${Building.AssetCost:0}";
                hint = "Choose an interior wall with one clear tile on each side   ·   Shift-click to remove a door";
                return;
            }
            if (wallPaintMode)
            {
                var paint = Grid.WallFinishes;
                int count = paint.Preview.Count;
                string finish = paint.Brush.Pattern == 0 && count > 0 ? "Restore plain wall" :
                    $"{wallPicker.PatternName}    /    {wallPicker.ColorName}";
                string scope = paint.PreviewRoom == null ? "" : "Connected   ";
                readout = count == 0 ? finish : $"{finish}    /    {scope}{count} wall {(count == 1 ? "face" : "faces")}";
                hint = paint.PreviewRoom != null ? "Click to paint connected walls   ·   Alt to restore   ·   Esc to exit" :
                    "Drag along a wall   ·   Shift for connected walls   ·   Alt to restore   ·   5 toggles menu";
                return;
            }

            if (floorMode)
            {
                var area = Grid.Flooring.Preview;
                var room = Grid.Flooring.PreviewRoom;
                string size = room != null ? $"    /    Room   {room.Tiles.Count} tiles" :
                    area.width > 0 ? $"    /    {area.width} × {area.height}" : "";
                readout = Grid.Flooring.Brush.Pattern == 0 && area.width > 0 ? "Restore plain floor" + size :
                    $"{floorPicker.PatternName}    /    {floorPicker.ColorName}{size}";
                hint = room != null ? "Click to fill this room   ·   Alt to restore   ·   Esc to exit" :
                    "Drag to paint   ·   Shift for room   ·   Alt to restore   ·   4 toggles menu";
                return;
            }

            string position = hovered == None ? "—" : $"{hovered.x}, {hovered.y}";
            string angle = editing || active != null ? $"   {pose.Rotation}°" : "";
            readout = $"{Grid.Width} × {Grid.Depth}    /    X, Z   {position}    /    Items   {models.Count}    /    Walls   {Grid.WallCount}    /    Doors   {Grid.DoorCount}    /    Windows   {Grid.WindowCount}    /    ${Building.AssetCost:0}{angle}";
            hint = blockedUntil > 0 ? "Blocked   ·   Item unchanged" :
                outsideWall ? "Outside the building   ·   Move back inside to place" :
                covered ? "Blocked   ·   Clear the wall above the entire worktop" :
                Grid.HasHood(active) ? "Move or remove the range hood before moving or deleting this oven" :
                menu.HasSelection ? menu.SelectionHint :
                MovingDiningChair ? DiningChairHint(plan) :
                cooler && editing ? CoolerHint(hasPointer && !valid) :
                MovingSurfaceItem && !hasPointer && dragging ? "Release to return   ·   Delete to remove this item" :
                MovingAccessory && snapping ? "Release to place   ·   R to rotate" :
                MovingSurfaceItem && snapping ? "Release to place on this surface" :
                MovingSurfaceItem && hasPointer && plan.TargetSurface != null ? "Blocked   ·   Check the slot and clearance" :
                MovingSurfaceItem && IsPlacing ? "Choose a compatible surface   ·   Esc or Delete to cancel" :
                MovingSurfaceItem ? "Drag to a free surface   ·   Release elsewhere to return   ·   Delete to remove" :
                MovingToilet && plan.TargetSurface != null ? ToiletHint(valid) :
                MovingToilet ? ToiletFloorHint(hasPointer && !valid) :
                MovingTV && snapping ? "Release to attach to the TV stand" :
                snapping ? "Release on desk to connect   ·   Reserves 2×2 tiles" :
                plan.TargetDesk?.ConnectedChair != null ? "Blocked   ·   This desk already has a chair" :
                plan.TargetDesk != null ? "Blocked   ·   Clear both tiles in front of the desk" :
                SelectedDecor?.tool == BuildTool.ReceptionDesk ? "Reception desk   ·   Optional phone   ·   R to rotate" :
                SelectedDecor?.tool == BuildTool.MeetingTable ? "Table with six chairs   ·   3 × 4 tiles   ·   R to rotate" :
                editing && hasPointer && !valid ? "Blocked   ·   Keep the whole item on free tiles" :
                !editing && active?.Kind == FurnitureKind.Computer ? "Drag to another desk   ·   Click to select" :
                !editing && active is { Kind: FurnitureKind.Toilet, IsMounted: true } ? "Drag to the floor or an empty stall" :
                !editing && active?.IsMounted == true ? "Drag to another surface   ·   R to rotate   ·   Click to select" :
                !editing && active?.AttachedTo != null ? "Connected   ·   Drag chair to detach   ·   Click to select" :
                active?.HasChairs == true || active?.MountedItem != null ? "Move or rotate together   ·   Delete removes all attached items" :
                MovingChair ? "Drop on a desk to connect   ·   Drop on the floor for a single chair" :
                IsPlacing ? "Click to place   ·   R to rotate   ·   Esc or Delete to cancel" :
                dragging ? "Release to drop   ·   R to rotate   ·   Delete to remove" :
                active != null ? "Drag to move   ·   R to rotate   ·   Click to select" :
                "Wheel zoom   ·   WASD pan   ·   Middle drag orbit   ·   Q/E turn   ·   H walls   ·   Home reset";
        }

        static string DiningChairHint(PlacementPlan plan) =>
            plan.TargetSurface == null ? "Hover a table side to attach   ·   R rotates a loose chair" :
            plan.Valid ? "Release to attach here   ·   One chair per side" :
            plan.TargetSurface.ChairAt(plan.Slot) != null ? "This side already has a chair" :
            "Blocked   ·   Clear both tiles along this side";

        string ToiletFloorHint(bool blocked) => blocked && Grid.RollConflictsWith(candidate)
            ? "Blocked   ·   Rotate the toilet to put the roll on its left or right"
            : blocked
            ? "Blocked   ·   Keep the tile in front clear   ·   R to rotate"
            : "Leave one tile clear in front or place inside an empty stall   ·   R to rotate";

        static string CoolerHint(bool blocked) => blocked
            ? "Blocked   ·   Keep the tile in front of the taps clear   ·   R to rotate"
            : "Arrow marks tap access   ·   Keep one tile clear   ·   R to rotate";

        internal bool CanUndo => history?.CanUndo == true;
        internal bool CanRedo => history?.CanRedo == true;
        internal bool CanRotate => IsPlacing ? MovingAccessory || !MovingSurfaceItem :
            active is SurfaceItem || (active != null && active is not WallItem && active.AttachedTo == null);
        internal string WallLabel => wallHeight switch
        {
            WallMode.All => "H  Walls up",
            WallMode.Exterior => "H  Outer",
            _ => "H  Down"
        };
        internal FloorPicker FinishBrush(bool walls) => walls ? wallPicker : floorPicker;
        internal FloorPicker Picker => floorMode ? floorPicker : wallPaintMode ? wallPicker : null;
        internal void BrushChanged() => Refresh();

        internal BuildTool ActiveTool => SelectedDecor != null ? SelectedDecor.tool :
            wallMode ? (wallTool.Manual ? BuildTool.Wall : wallTool.RemoveMode ? BuildTool.RemoveRoom : BuildTool.Room) : doorMode ? BuildTool.Door :
            windowMode ? BuildTool.Window : wallPaintMode ? BuildTool.WallPaint : floorMode ? BuildTool.Floor :
            BuildTool.Move;

        internal decimal? Price(BuildTool tool) => tool switch
        {
            BuildTool.Door or BuildTool.Archway => TileGrid.DoorPrice,
            BuildTool.Window => TileGrid.WindowPrice,
            _ => null
        };

        internal bool Available(BuildTool tool) => tool switch
        {
            BuildTool.Door or BuildTool.Archway => wallView.Doors != null,
            BuildTool.Window => wallView.Windows != null,
            BuildTool.Preview => false,
            _ => true
        };

        internal void Activate(BuildTool tool)
        {
            if (!BuildMenuOpen || !Available(tool)) return;
            switch (tool)
            {
                case BuildTool.Move: Cancel(); PointAt(null); break;
                case BuildTool.Desk:
                case BuildTool.Chair:
                case BuildTool.Computer:
                case BuildTool.ReceptionDesk:
                case BuildTool.MeetingTable:
                case BuildTool.Door:
                case BuildTool.Archway:
                case BuildTool.Window: menu.BeginCard(tool); break;
                case BuildTool.Room: BeginWalls(InspectedRoom?.Type ?? BuildRoom.Office); break;
                case BuildTool.RemoveRoom: BeginWalls(); wallTool.RemoveMode = true; break;
                case BuildTool.Wall: BeginWalls(manual:true); break;
                case BuildTool.Floor: BeginFloors(); break;
                case BuildTool.WallPaint: BeginWallPaint(); break;
            }
        }

        void OnGUI()
        {
            if (loading.Active && Event.current.type != EventType.Repaint) return;
            DrawDepartingFloor();
            if (BuildMenuOpen && current!=null) DrawRoomLabels();
            menu?.Draw(menuDecade, readout, wallMode ? wallTool.Hint : hint);
            if (loading.Active && Event.current.type == EventType.Repaint)
            {
                bool ready = !returningToTitle && !switchingOffice && activeTier == RequestedTier &&
                    gameObject.scene.isLoaded && view.pixelWidth > 0 && view.pixelHeight > 0 &&
                    (menu.StartMenuOpen ? menu.TitleReady : World != null && World.Player != null &&
                        Grid != null && current.Root.activeInHierarchy && floor.enabled && floor.gameObject.activeInHierarchy &&
                        (activeTier == 1 ? seasons.VillageReady : district != null && district.Ready));
                loading.Presented(this, ready);
            }
        }
    }
}
