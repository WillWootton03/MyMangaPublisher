using UnityEngine;

namespace MyMangaPublisher.Traffic
{
    // Drive in local +Z. A path controller can move the root instead of using CruiseSpeed.
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(300)]
    public sealed class VehicleDriveMotion : MonoBehaviour
    {
        [Tooltip("Metres per second along local +Z. Set to zero when another component drives the root.")]
        public float CruiseSpeed;
        [Range(0f, 1.5f)] public float Suspension = 1f;
        [SerializeField] AnimationClip drive;
        [SerializeField] Transform chassis;
        [SerializeField] float cycleMetres;
        Vector3 previous;
        float phase;
        float amount;
        static readonly Vector3 Rest = new Vector3(0, .504f, 0);

        void OnEnable()
        {
            previous = transform.position;
            Settle();
        }

        void OnDisable() => Settle();

        void Settle()
        {
            amount = 0;
            if (chassis) chassis.SetLocalPositionAndRotation(Rest, Quaternion.identity);
        }

        void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0) return;
            if (CruiseSpeed != 0)
                transform.position += transform.forward * (CruiseSpeed * dt);
            float metresPerUnit = Mathf.Max(.0001f, Mathf.Abs(transform.lossyScale.z));
            var delta = (transform.position - previous) / metresPerUnit;
            previous = transform.position;
            if (delta.sqrMagnitude > Mathf.Pow(Mathf.Max(2f, dt * 55f), 2))
            {
                Settle();
                return;
            }
            float forward = Vector3.Dot(delta, transform.forward);
            float distance = Mathf.Abs(forward) < .00001f ? 0 : Mathf.Sign(forward) * delta.magnitude;
            Advance(distance, dt);
        }

        // Also permits offline sampling and deterministic testing with signed travel in metres.
        public void Advance(float distance, float seconds)
        {
            if (!drive || !chassis || cycleMetres <= 0 || seconds <= 0) return;
            if (distance == 0 && amount == 0) return;
            phase = Mathf.Repeat(phase + distance / cycleMetres, 1f);
            float target = Mathf.SmoothStep(0f, 1f, Mathf.Abs(distance) / (seconds * 2.3f));
            amount = Mathf.MoveTowards(amount, target, seconds * 4.5f);
            drive.SampleAnimation(gameObject, phase * drive.length);
            float strength = amount * Suspension;
            chassis.SetLocalPositionAndRotation(
                Vector3.LerpUnclamped(Rest, chassis.localPosition, strength),
                Quaternion.SlerpUnclamped(Quaternion.identity, chassis.localRotation, strength));
        }
    }
}
