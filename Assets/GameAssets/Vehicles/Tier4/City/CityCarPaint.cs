using UnityEngine;

namespace MyMangaPublisher.Traffic
{
    [DisallowMultipleComponent]
    public sealed class CityCarPaint : MonoBehaviour
    {
        public enum Finish { Vermilion, HarborBlue, Pearl, Graphite, Saffron }
        [SerializeField] Finish finish;
        [Tooltip("Choose a new shared finish each time the car is enabled in play mode.")]
        public bool RandomizeOnEnable;
        [SerializeField, HideInInspector] Material[] paints;
        [SerializeField, HideInInspector] Renderer[] bodies;
        public Finish Current => finish;

        public void Apply(Finish next)
        {
            int i = (int)next;
            if (paints == null || bodies == null || (uint)i >= (uint)paints.Length || !paints[i]) return;
            finish = next;
            foreach (var body in bodies)
                if (body && body.sharedMaterial != paints[i]) body.sharedMaterial = paints[i];
        }
        public void Randomize() => Apply((Finish)Random.Range(0, 5));
        void OnEnable()
        {
            if (RandomizeOnEnable && Application.isPlaying) Randomize();
            else Apply(finish);
        }
#if UNITY_EDITOR
        void OnValidate()
        {
            UnityEditor.EditorApplication.delayCall -= Preview;
            UnityEditor.EditorApplication.delayCall += Preview;
        }
        void Preview()
        {
            if (this && !UnityEditor.EditorUtility.IsPersistent(this) && gameObject.scene.IsValid())
                Apply(finish);
        }
#endif
    }
}
