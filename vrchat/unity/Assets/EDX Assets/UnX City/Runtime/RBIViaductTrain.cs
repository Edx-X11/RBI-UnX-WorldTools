// RBI UnX City: viaduct train, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// A train that crosses the viaduct every so often, there and back, with a blue spark from the overhead wire and its
// rumble. It runs on the server's clock, so everyone in the instance sees the same train in the same place, late
// joiners included, and nothing needs syncing.
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace RBI.UnXCity
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class RBIViaductTrain : UdonSharpBehaviour
    {
        [Tooltip("Points along the track in order, from one end of the run to the other.")]
        public Transform[] track;
        [Tooltip("The carriages, front first. Each follows the one ahead along the track.")]
        public Transform[] cars;
        [Tooltip("Distance between carriage centres, in metres.")]
        public float carSpacing = 20.5f;
        [Tooltip("A train every this many seconds (each run alternates direction).")]
        public float period = 75f;
        [Tooltip("Seconds the train takes to cross the whole track.")]
        public float runSeconds = 18f;
        [Tooltip("Shifts this train's timetable, so two lines don't run together.")]
        public float offsetSeconds = 0f;

        [Header("Spark and sound")]
        public Light spark;
        public float sparkIntensity = 4f;
        [Tooltip("Where the spark flashes, on the lead carriage: the top of its pantograph.")]
        public Vector3 sparkOffset = new Vector3(0f, 5f, 3f);
        [Tooltip("Joints in the overhead wire along the track; some of them spark as the train passes.")]
        public int wireJoints = 14;
        public AudioSource rumble;
        public float rumbleVolume = 0.8f;
        public int seed = 7;

        private float[] _at;
        private float _length;
        private bool _ready;

        private void Start()
        {
            if (track == null || track.Length < 2) return;
            _at = new float[track.Length];
            for (int i = 1; i < track.Length; i++) _at[i] = _at[i - 1] + Vector3.Distance(track[i - 1].position, track[i].position);
            _length = _at[track.Length - 1];
            _ready = _length > 0.01f;
        }

        private void Update()
        {
            if (!_ready) return;
            int now = Networking.GetServerTimeInMilliseconds();
            float run = CityRules.TrainRun(now, period, runSeconds, offsetSeconds);
            bool back = CityRules.TrainReversed(now, period, offsetSeconds);
            // The whole train has to clear the track, so the run covers the track plus the train's own length.
            float trainLength = cars != null && cars.Length > 0 ? carSpacing * (cars.Length - 1) : 0f;
            float lead = run * (_length + trainLength);
            bool visible = run >= 0f && run <= 1f;

            if (cars != null)
            {
                for (int i = 0; i < cars.Length; i++)
                {
                    Transform car = cars[i];
                    if (car == null) continue;
                    float d = lead - i * carSpacing;
                    bool on = visible && d >= 0f && d <= _length;
                    if (car.gameObject.activeSelf != on) car.gameObject.SetActive(on);
                    if (!on) continue;
                    float along = back ? _length - d : d;
                    Vector3 p, dir;
                    Sample(along, out p, out dir);
                    car.position = p;
                    if (dir.sqrMagnitude > 0.0001f) car.rotation = Quaternion.LookRotation(back ? -dir : dir, Vector3.up);
                }
            }

            if (spark != null)
            {
                float s = visible ? CityRules.Spark(Mathf.Clamp01(lead / _length), wireJoints, seed + (back ? 1 : 0)) : 0f;
                spark.intensity = s * sparkIntensity;
                if (spark.enabled != s > 0.01f) spark.enabled = s > 0.01f;
                if (s > 0.01f && cars != null && cars.Length > 0 && cars[0] != null)
                    spark.transform.position = cars[0].TransformPoint(sparkOffset);
            }

            if (rumble != null)
            {
                // Fade in as it arrives and out as it leaves, so the sound never starts or stops with a click.
                float v = 0f;
                if (run > -0.25f && run < 1.25f) v = Mathf.Clamp01(Mathf.Min(run + 0.25f, 1.25f - run) * 3f);
                rumble.volume = v * rumbleVolume;
                if (cars != null && cars.Length > 0 && cars[0] != null && cars[0].gameObject.activeSelf)
                    rumble.transform.position = cars[0].position;
            }
        }

        private void Sample(float along, out Vector3 p, out Vector3 dir)
        {
            along = Mathf.Clamp(along, 0f, _length);
            int i = 1;
            while (i < _at.Length - 1 && _at[i] < along) i++;
            float seg = _at[i] - _at[i - 1];
            float t = seg > 0.0001f ? (along - _at[i - 1]) / seg : 0f;
            Vector3 a = track[i - 1].position, b = track[i].position;
            p = Vector3.Lerp(a, b, t);
            dir = (b - a).normalized;
        }
    }
}
