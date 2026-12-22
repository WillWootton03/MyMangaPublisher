using UnityEngine;

namespace MyMangaPublisher.Offices
{
    // One skeleton and one palette for the entire team. Outfits only supply geometry.
    public sealed class EmployeeModelLibrary : ScriptableObject
    {
        public GameObject rig;
        public Mesh[] outfits;
        public Material finish;
        public AnimationClip walk, sitDown, type, mouse, standUp, idle;
    }
}
