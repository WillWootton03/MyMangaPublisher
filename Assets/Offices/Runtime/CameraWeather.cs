using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace MyMangaPublisher.Offices
{
    public enum WeatherMode { Clear, Rain, Snow }

    // One camera-local draw behind the HUD, with no emitters over off-screen terrain.
    internal sealed class CameraWeather : IDisposable
    {
        const CameraEvent Stage = CameraEvent.AfterForwardAlpha;
        readonly Camera camera;
        Material material;
        CommandBuffer draw;
        public WeatherMode Mode { get; private set; }
        public VillageSeason Season { get; private set; }
        public bool Automatic { get; private set; } = true;

        public CameraWeather(Camera camera) => this.camera = camera;

        int currentMonth;

        public void SyncMonth(int month, VillageSeason season)
        {
            if (month == currentMonth) return;
            bool reset = season != Season;
            currentMonth = month;
            Season = season;
            if (Automatic || reset) Select(null);
        }

        public void Select(WeatherMode? manual)
        {
            Automatic = !manual.HasValue;
            Set(manual ?? VillageSeasons.WeatherForMonth(currentMonth));
        }

        void Set(WeatherMode mode)
        {
            if (mode == Mode) return;
            if (draw != null) camera.RemoveCommandBuffer(Stage, draw);
            Mode = mode;
            if (mode == WeatherMode.Clear) return;

            if (material == null)
                material = new Material(Resources.Load<Shader>("CameraWeather"));
            draw ??= new CommandBuffer { name = "Village precipitation" };
            draw.Clear();
            bool snow = mode == WeatherMode.Snow;
            material.SetFloat("_Snow", snow ? 1 : 0);
            int count = snow ? 330 : 480;
            draw.DrawProcedural(Matrix4x4.identity, material, 0, MeshTopology.Triangles, count * 6);
            camera.AddCommandBuffer(Stage, draw);
        }

        public void Dispose()
        {
            if (camera != null && draw != null) camera.RemoveCommandBuffer(Stage, draw);
            draw?.Release();
            if (material != null) UnityEngine.Object.Destroy(material);
        }
    }
}
