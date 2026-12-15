// RBI UnX OS: Music app, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// A remote for the RBI UnX Room boombox: play, pause, skip, and the song that's on. The boombox keeps everyone in
// step, so this just presses its buttons. Volume stays each player's own, as on the boombox.
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;
using RBI.UnX;

namespace RBI.UnXOS
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.None)]
    public class RBIOSMusic : UdonSharpBehaviour
    {
        public RBIBoombox boombox;
        [Header("Views (filled in by the builder; add more panels from the RBI Hub)")]
        public Text[] trackViews;
        public Text[] stateViews;
        private float[] _lengths;
        private float _check;

        private void Start()
        {
            if (boombox == null || boombox.tracks == null) return;
            _lengths = new float[boombox.tracks.Length];
            for (int i = 0; i < _lengths.Length; i++) _lengths[i] = boombox.tracks[i] != null ? boombox.tracks[i].length : 0f;
        }

        public void _PlayPause() { if (boombox != null) boombox._PlayPause(); _check = 0f; }
        public void _Next() { if (boombox != null) boombox._Next(); _check = 0f; }
        public void _Back() { if (boombox != null) boombox._Back(); _check = 0f; }
        public void _Louder() { if (boombox != null) boombox._Louder(); _check = 0f; }
        public void _Quieter() { if (boombox != null) boombox._Quieter(); _check = 0f; }

        private void Update()
        {
            _check -= Time.deltaTime;
            if (_check > 0f) return;
            _check = 0.5f;
            string track, state;
            if (boombox == null || _lengths == null || _lengths.Length == 0)
            {
                track = "No boombox";
                state = "Add an RBI UnX Room boombox and set it here";
            }
            else
            {
                int i;
                if (boombox.playing)
                {
                    float into;
                    i = RoomRules.Track(Networking.GetServerTimeInMilliseconds(), boombox.startedMs, _lengths, out into);
                    state = "Playing  " + Mmss(into) + " / " + Mmss(_lengths[i]);
                }
                else
                {
                    i = Mathf.Clamp(boombox.pausedTrack, 0, _lengths.Length - 1);
                    state = "Paused  " + Mmss(boombox.pausedAt);
                }
                AudioClip clip = boombox.tracks[i];
                track = (i + 1) + ". " + (clip != null ? clip.name : "");
                state += "    Volume " + Mathf.RoundToInt(boombox.volume * 10f);
            }
            if (trackViews != null) for (int v = 0; v < trackViews.Length; v++) if (trackViews[v] != null) trackViews[v].text = track;
            if (stateViews != null) for (int v = 0; v < stateViews.Length; v++) if (stateViews[v] != null) stateViews[v].text = state;
        }

        private string Mmss(float s)
        {
            int t = Mathf.Max(0, Mathf.FloorToInt(s));
            int sec = t % 60;
            return (t / 60) + ":" + (sec < 10 ? "0" : "") + sec;
        }
    }
}
