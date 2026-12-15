// RBI UnX OS: Noughts and Crosses, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Two players, synced for the whole instance. The first to play is X, the next person to play is O; play both sides
// on your own if nobody else joins in. If a player leaves, anyone can take their seat.
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;

namespace RBI.UnXOS
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
    public class RBIOSNoughts : UdonSharpBehaviour
    {
        [Header("Views: 9 cell texts per board, then the next board's 9 (filled in by the builder)")]
        public Text[] cellViews;
        public Text[] statusViews;

        [UdonSynced] private int _board;
        [UdonSynced] private int _x = -1;
        [UdonSynced] private int _o = -1;
        private int[] _cells = new int[9];

        private void Start() { Show(); }

        public void _Cell0() { Play(0); } public void _Cell1() { Play(1); } public void _Cell2() { Play(2); }
        public void _Cell3() { Play(3); } public void _Cell4() { Play(4); } public void _Cell5() { Play(5); }
        public void _Cell6() { Play(6); } public void _Cell7() { Play(7); } public void _Cell8() { Play(8); }

        public void _NewGame()
        {
            Take();
            _board = 0; _x = -1; _o = -1;
            RequestSerialization();
            Show();
        }

        private void Take() { if (!Networking.IsOwner(gameObject)) Networking.SetOwner(Networking.LocalPlayer, gameObject); }

        private bool Here(int id) { return id >= 0 && VRCPlayerApi.GetPlayerById(id) != null; }

        private void Play(int cell)
        {
            OSRules.UnpackBoard(_board, _cells);
            if (OSRules.Winner(_cells) != 0 || _cells[cell] != 0) return;
            int me = Networking.LocalPlayer.playerId;
            int turn = OSRules.Turn(_cells);
            int seat = turn == 1 ? _x : _o;
            // Take a free seat (or one whose player has left); playing both sides is fine if the other seat is you.
            if (Here(seat) && seat != me) return;
            Take();
            if (turn == 1) _x = me; else _o = me;
            _cells[cell] = turn;
            _board = OSRules.PackBoard(_cells);
            RequestSerialization();
            Show();
        }

        public override void OnDeserialization() { Show(); }
        public override void OnPlayerLeft(VRCPlayerApi player) { Show(); }

        private string Name(int id)
        {
            VRCPlayerApi p = id >= 0 ? VRCPlayerApi.GetPlayerById(id) : null;
            return p != null ? p.displayName : "anyone";
        }

        private void Show()
        {
            OSRules.UnpackBoard(_board, _cells);
            int win = OSRules.Winner(_cells);
            string status;
            if (win == 1) status = Name(_x) + " wins as X";
            else if (win == 2) status = Name(_o) + " wins as O";
            else if (win == 3) status = "A draw. New game?";
            else status = (OSRules.Turn(_cells) == 1 ? "X to play: " + Name(_x) : "O to play: " + Name(_o));
            if (cellViews != null)
                for (int v = 0; v < cellViews.Length; v++)
                {
                    if (cellViews[v] == null) continue;
                    int c = _cells[v % 9];
                    cellViews[v].text = c == 1 ? "X" : c == 2 ? "O" : "";
                    cellViews[v].color = c == 1 ? new Color(0.878f, 0.251f, 0.561f) : new Color(0.247f, 0.651f, 0.627f);
                }
            if (statusViews != null) for (int v = 0; v < statusViews.Length; v++) if (statusViews[v] != null) statusViews[v].text = status;
        }
    }
}
