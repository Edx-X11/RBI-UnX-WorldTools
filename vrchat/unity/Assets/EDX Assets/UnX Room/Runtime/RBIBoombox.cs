// RBI UnX Room: boombox, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
//
// A tape deck everyone hears in step: your own audio clips as a playlist, play / pause / next / back for everyone,
// and the track number and time on its segment display. It works from server time, so late joiners land in the
// same song at the same moment, and it nudges itself back in step if it drifts. Volume is each player's own.
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

namespace RBI.UnX
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
    public class RBIBoombox : UdonSharpBehaviour
    {
        public AudioSource speaker;
        public AudioClip[] tracks;
        public Renderer display;
        [Range(0, 1)] public float volume = 0.6f;
        public bool startPlaying = false;

        [UdonSynced] [HideInInspector] public bool playing;
        [UdonSynced] [HideInInspector] public long startedMs;
        [UdonSynced] [HideInInspector] public int pausedTrack;
        [UdonSynced] [HideInInspector] public float pausedAt;
        [UdonSynced] [HideInInspector] public bool set;

        private float[] _lengths;
        private int _shown = -1;
        private float _check;
        private MaterialPropertyBlock _block;
        private int _id0, _idColon;

        private void Start()
        {
            _block = new MaterialPropertyBlock();
            _id0 = VRCShader.PropertyToID("_Digits0");
            _idColon = VRCShader.PropertyToID("_Colon");
            int n = tracks == null ? 0 : tracks.Length;
            _lengths = new float[n];
            for (int i = 0; i < n; i++) _lengths[i] = tracks[i] != null ? tracks[i].length : 0f;
            if (speaker != null) speaker.volume = volume;
            if (!set && startPlaying && Networking.IsOwner(gameObject))
            {
                playing = true; startedMs = Networking.GetServerTimeInMilliseconds(); set = true;
                RequestSerialization();
            }
        }

        private long Now() { return Networking.GetServerTimeInMilliseconds(); }

        private void Take() { if (!Networking.IsOwner(gameObject)) Networking.SetOwner(Networking.LocalPlayer, gameObject); set = true; }

        public void _PlayPause()
        {
            Take();
            if (playing)
            {
                float into;
                pausedTrack = RoomRules.Track(Now(), startedMs, _lengths, out into);
                pausedAt = into;
                playing = false;
            }
            else
            {
                startedMs = RoomRules.StartFor(Now(), _lengths, Mathf.Max(pausedTrack, 0)) - (long)(pausedAt * 1000f);
                playing = true;
            }
            RequestSerialization();
            _shown = -1;
        }

        public void _Next() { Skip(1); }
        public void _Back() { Skip(-1); }

        private void Skip(int by)
        {
            if (_lengths.Length == 0) return;
            Take();
            float into;
            int now = playing ? RoomRules.Track(Now(), startedMs, _lengths, out into) : pausedTrack;
            int next = ((now + by) % _lengths.Length + _lengths.Length) % _lengths.Length;
            startedMs = RoomRules.StartFor(Now(), _lengths, next);
            pausedTrack = next; pausedAt = 0f;
            playing = true;
            RequestSerialization();
            _shown = -1;
        }

        public void _Louder() { volume = Mathf.Clamp01(volume + 0.1f); if (speaker != null) speaker.volume = volume; }
        public void _Quieter() { volume = Mathf.Clamp01(volume - 0.1f); if (speaker != null) speaker.volume = volume; }

        public override void OnDeserialization() { _shown = -1; }

        private void Update()
        {
            if (speaker == null || _lengths == null) return;
            float into = 0f;
            int track = playing ? RoomRules.Track(Now(), startedMs, _lengths, out into) : -1;
            if (!playing || track < 0)
            {
                if (speaker.isPlaying) speaker.Stop();
                Show(pausedTrack, pausedAt);
                return;
            }
            if (track != _shown || !speaker.isPlaying)
            {
                speaker.clip = tracks[track];
                speaker.time = Mathf.Min(into, Mathf.Max(0f, _lengths[track] - 0.05f));
                speaker.Play();
                _shown = track;
            }
            else if (Time.time > _check)
            {
                _check = Time.time + 3f;
                if (Mathf.Abs(speaker.time - into) > 0.4f) speaker.time = into;   // drifted: back in step
            }
            Show(track, into);
        }

        // "1 2:05" style: track number then minutes and seconds.
        private void Show(int track, float seconds)
        {
            if (display == null) return;
            int m = Mathf.FloorToInt(seconds / 60f) % 10, s = Mathf.FloorToInt(seconds) % 60;
            string text = ((track + 1) % 10).ToString() + m + (s < 10 ? "0" : "") + s;
            display.GetPropertyBlock(_block);
            _block.SetVector(_id0, new Vector4(RoomRules.Segments(text[0]), RoomRules.Segments(text[1]), RoomRules.Segments(text[2]), RoomRules.Segments(text[3])));
            _block.SetFloat(_idColon, 2f);
            display.SetPropertyBlock(_block);
        }
    }
}
