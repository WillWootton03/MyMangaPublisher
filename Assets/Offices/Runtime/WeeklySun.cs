using System;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace MyMangaPublisher.Offices
{
    public sealed partial class OfficeGridPreview
    {
        [Header("Weekly daylight")]
        [SerializeField] bool realTimeLighting = true;
        [SerializeField] bool softShadows = true;
        [SerializeField] bool ambientOcclusion = true;
        WeeklySun sunlight;

        void RenderDaylight()
        {
            if (Clock == null || !realTimeLighting || World == null || returningToTitle)
            {
                sunlight?.Disable();
                return;
            }
            sunlight ??= new WeeklySun(view);
            sunlight.Apply((float)Clock.WeekProgress, floor.bounds, softShadows, ambientOcclusion, wallView);
        }
    }

    // A day is a visualisation of one simulation week. This never advances the calendar.
    public readonly struct SunPose
    {
        public readonly Vector3 Direction;
        public readonly Color Sky, Direct, Ambient;
        public readonly float Day, Strength;

        public SunPose(float week)
        {
            float t = Mathf.Clamp01(week);
            float arc = t * Mathf.PI;
            float rise = Mathf.Max(0, Mathf.Sin(arc));
            // Keep the same dawn colour at both ends, with the key fully faded while it swaps sides.
            float glow = Mathf.SmoothStep(0, 1, rise / .24f);
            float noon = Mathf.SmoothStep(0, 1, rise / .87f);
            float evening = Mathf.SmoothStep(0, 1, t) * (1 - noon) * glow;
            Day = noon;
            Direction = new Vector3(-Mathf.Cos(arc), .91f * rise - .043f, .37f * rise).normalized;
            Strength = glow * (.67f + .33f * noon);
            Direct = Color.Lerp(new Color(1.45f,.76f,.37f),new Color(.91f,.825f,.70f),noon);
            Direct.g -= evening * .13f;
            Ambient = Color.Lerp(new Color(.505f,.335f,.382f),new Color(.475f,.51f,.565f),noon);
            Ambient += new Color(.138f,.054f,.004f,0) * (glow * (1 - noon));
            Sky = Color.Lerp(new Color(.99f,.628f,.437f),new Color(.635f,.806f,.871f),noon);
            Sky.g -= evening * .115f;
        }
    }

    // The game's vertex-colour shaders use a shared directional light and an orthographic
    // depth map. Keeping it centred on the building prevents camera pans moving the shadows.
    internal sealed class WeeklySun : IDisposable
    {
        const int Resolution = 2048;
        internal static readonly int SkipSunDepth = Shader.PropertyToID("_SkipSunDepth");
        readonly Camera view;
        readonly Shader caster;
        Material wallDepth;
        CommandBuffer wallCasters;
        readonly Material occlusion;
        Camera sun;
        RenderTexture depth;
        bool aoActive, requestedDepth;
        int maskWidth, maskHeight;
        CommandBuffer ao;
        static readonly int Mask = Shader.PropertyToID("_OfficeContactMask");
        public WeeklySun(Camera owner)
        {
            view = owner;
            caster = Resources.Load<Shader>("OfficeSunDepth");
            var shader = Resources.Load<Shader>("OfficeOcclusion");
            if (shader && shader.isSupported)
                occlusion = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        }

        public void Apply(float progress, Bounds floor, bool shadows, bool contacts, WallView walls)
        {
            SunPose pose = new SunPose(progress);
            Vector3 dir = pose.Direction;
            Shader.SetGlobalVector("_WeekSun",new Vector4(dir.x,dir.y,dir.z,pose.Strength));
            Shader.SetGlobalVector("_WeekSky",new Vector4(pose.Sky.r,pose.Sky.g,pose.Sky.b,pose.Day));
            Shader.SetGlobalVector("_WeekDirect",pose.Direct);
            Shader.SetGlobalVector("_WeekAmbient",pose.Ambient);
            Shader.SetGlobalFloat("_WeekActive",1);
            if (contacts && occlusion)
            {
                var projection = view.projectionMatrix;
                var center = view.worldToCameraMatrix.MultiplyPoint(floor.center);
                occlusion.SetVector("_WeekCenter", new Vector4(center.x,center.y,-center.z,Mathf.Max(28,floor.size.x)));
                occlusion.SetVector("_WeekLens", new Vector4(projection.m00,projection.m11,view.pixelWidth,view.pixelHeight));
            }
            SetOcclusion(contacts);
            bool draw = shadows && pose.Strength > .002f && caster && caster.isSupported
                && SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RFloat);
            Shader.SetGlobalFloat("_WeekShadows",draw ? 1 : 0);
            if (!draw) return;
            if (sun == null)
            {
                sun = new GameObject("Office sunlight",typeof(Camera)) { hideFlags = HideFlags.HideAndDontSave }.GetComponent<Camera>();
                sun.enabled = false;
                sun.orthographic = true;
                sun.aspect = 1;
                sun.allowHDR = sun.allowMSAA = sun.useOcclusionCulling = false;
                sun.renderingPath = RenderingPath.Forward;
                sun.nearClipPlane = .2f;
                sun.farClipPlane = 460;
                sun.clearFlags = CameraClearFlags.SolidColor;
                sun.backgroundColor = Color.white;
                depth = new RenderTexture(Resolution,Resolution,24,RenderTextureFormat.RFloat,RenderTextureReadWrite.Linear)
                {
                    name = "Weekly sun depth", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Point,
                    hideFlags = HideFlags.HideAndDontSave
                };
                sun.targetTexture = depth;
                wallDepth = new Material(caster) { hideFlags = HideFlags.HideAndDontSave };
                wallCasters = new CommandBuffer { name = "Full-height wall shadows" };
                sun.AddCommandBuffer(CameraEvent.AfterForwardOpaque, wallCasters);
            }
            float span = Mathf.Max(76, floor.size.x * 3.5f);
            sun.orthographicSize = .5f * span;
            sun.cullingMask = view.cullingMask;
            sun.transform.SetPositionAndRotation(floor.center + 230 * dir,Quaternion.LookRotation(-dir,Vector3.up));
            Shader.SetGlobalMatrix("_WeekView",sun.worldToCameraMatrix);
            Shader.SetGlobalVector("_WeekMap",new Vector4(1/span,1f/Resolution,span/Resolution,460));
            wallCasters.Clear();
            walls?.DrawHiddenCasters(wallCasters, wallDepth);
            sun.RenderWithShader(caster,"RenderType");
            Shader.SetGlobalTexture("_WeekDepth",depth);
        }

        // Evaluate the contact term before precipitation and the IMGUI HUD.
        void SetOcclusion(bool enabled)
        {
            enabled &= occlusion != null && SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGHalf);
            if (enabled && ao != null && (maskWidth != view.pixelWidth || maskHeight != view.pixelHeight))
            {
                if (aoActive) view.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque,ao);
                ao.Release();
                ao = null;
            }
            if (enabled == aoActive && (!enabled || ao != null)) return;
            bool resize = enabled && aoActive;
            aoActive = enabled;
            if (!enabled)
            {
                if (view)
                {
                    view.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque,ao);
                    if (requestedDepth) view.depthTextureMode &= ~DepthTextureMode.Depth;
                }
                return;
            }
            if (!resize) requestedDepth = (view.depthTextureMode & DepthTextureMode.Depth) == 0;
            view.depthTextureMode |= DepthTextureMode.Depth;
            if (ao == null)
            {
                ao = new CommandBuffer { name = "Office ambient occlusion" };
                maskWidth=view.pixelWidth;
                maskHeight=view.pixelHeight;
                ao.GetTemporaryRT(Mask,Mathf.Max(1,maskWidth/2),Mathf.Max(1,maskHeight/2),0,FilterMode.Bilinear,RenderTextureFormat.RGHalf,RenderTextureReadWrite.Linear);
                ao.Blit(BuiltinRenderTextureType.CameraTarget,Mask,occlusion,0);
                ao.Blit(Mask,BuiltinRenderTextureType.CameraTarget,occlusion,1);
                ao.ReleaseTemporaryRT(Mask);
            }
            view.AddCommandBuffer(CameraEvent.AfterForwardOpaque,ao);
        }

        public void Disable()
        {
            Shader.SetGlobalFloat("_WeekActive",0);
            Shader.SetGlobalFloat("_WeekShadows",0);
            SetOcclusion(false);
        }

        public void Dispose()
        {
            Disable();
            ao?.Release();
            if (occlusion) Object.Destroy(occlusion);
            if (sun)
            {
                sun.RemoveCommandBuffer(CameraEvent.AfterForwardOpaque, wallCasters);
                sun.targetTexture = null;
                Object.Destroy(sun.gameObject);
            }
            wallCasters?.Release();
            if (wallDepth) Object.Destroy(wallDepth);
            if (depth) { Shader.SetGlobalTexture("_WeekDepth",null); depth.Release(); Object.Destroy(depth); }
        }
    }
}
