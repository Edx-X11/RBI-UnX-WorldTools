// RBI UnX OS: Sticky Notes, by Maddie/Matta (E_DX). MIT licence: see LICENSE.md in the package.
// Players stick notes on a board: on the computer, the fridge, a pinboard. Each player's notes are saved in their
// own VRChat PlayerData for this world, so they go back up whenever that player visits, in any instance, and
// everyone there sees them. A note shows while its writer is in the instance.
// The instance owner (or, in a group or public instance, the master) can hide a note for the instance; that
// leaves the writer's own copy alone. Notes are plain text: no links or formatting, 140 characters at most.
using UdonSharp;
using UnityEngine;
using UnityEngine.UI;
using VRC.SDKBase;
using VRC.SDK3.Persistence;

namespace RBI.UnXOS
{
    [UdonBehaviourSyncMode(BehaviourSyncMode.Manual)]
    public class RBIOSStickyNotes : UdonSharpBehaviour
    {
        [Tooltip("The PlayerData key the notes are saved under. Use the same key in another world to share notes with it.")]
        public string saveKey = "unxos_notes";
        [Range(1, 6)] public int notesPerPlayer = 3;
        public InputField input;
        [Header("Board slots: one set per view, slotsPerView each (filled in by the builder)")]
        public int slotsPerView = 12;
        public GameObject[] slots;
        public Text[] slotTexts;
        public Text[] slotAuthors;
        public Graphic[] slotPapers;
        public Text[] statusViews;
        [Tooltip("Rose, Haze, Lamp and Neon note paper.")]
        public Color[] paper = { new Color(0.906f, 0.639f, 0.678f), new Color(0.49f, 0.8f, 0.78f), new Color(0.949f, 0.769f, 0.416f), new Color(0.93f, 0.5f, 0.72f) };

        [UdonSynced] private string _hidden = "";
        private int _colour;
        private bool _restored;
        private string[] _slotIds;
        private VRCPlayerApi[] _players = new VRCPlayerApi[90];

        private void Start() { _slotIds = new string[slotsPerView]; Rebuild(); }

        public void _Rose() { _colour = 0; Status("Rose paper."); }
        public void _Haze() { _colour = 1; Status("Haze paper."); }
        public void _Lamp() { _colour = 2; Status("Lamp paper."); }
        public void _Neon() { _colour = 3; Status("Neon paper."); }

        public void _Post()
        {
            if (!_restored) { Status("Still loading your saved notes. Try again in a moment."); return; }
            if (input == null) return;
            string text = OSRules.CleanNote(input.text);
            if (text.Length == 0) { Status("Write something first."); return; }
            string mine = Mine();
            string next = OSRules.AddNote(mine, _colour, text, notesPerPlayer);
            PlayerData.SetString(saveKey, next);
            input.text = "";
            Status(OSRules.CountNotes(mine) >= notesPerPlayer ? "Stuck up. Your oldest note came down to make room." : "Stuck up!");
            Rebuild();
        }

        public void _RemoveMine()
        {
            if (!_restored) return;
            string mine = Mine();
            int n = OSRules.CountNotes(mine);
            if (n == 0) { Status("You haven't got any notes up."); return; }
            PlayerData.SetString(saveKey, OSRules.RemoveNote(mine, n - 1));
            Status("Took your newest note down.");
            Rebuild();
        }

        // Hide buttons on each slot: only the instance owner or master can use them.
        public void _Hide0() { Hide(0); } public void _Hide1() { Hide(1); } public void _Hide2() { Hide(2); } public void _Hide3() { Hide(3); }
        public void _Hide4() { Hide(4); } public void _Hide5() { Hide(5); } public void _Hide6() { Hide(6); } public void _Hide7() { Hide(7); }
        public void _Hide8() { Hide(8); } public void _Hide9() { Hide(9); } public void _Hide10() { Hide(10); } public void _Hide11() { Hide(11); }

        public void _ShowAll()
        {
            if (!Moderator()) return;
            if (!Networking.IsOwner(gameObject)) Networking.SetOwner(Networking.LocalPlayer, gameObject);
            _hidden = "";
            RequestSerialization();
            Rebuild();
        }

        private bool Moderator()
        {
            VRCPlayerApi me = Networking.LocalPlayer;
            return me != null && (me.isInstanceOwner || me.isMaster);
        }

        private void Hide(int slot)
        {
            if (!Moderator() || _slotIds == null || slot >= _slotIds.Length || string.IsNullOrEmpty(_slotIds[slot])) return;
            if (!Networking.IsOwner(gameObject)) Networking.SetOwner(Networking.LocalPlayer, gameObject);
            _hidden = string.IsNullOrEmpty(_hidden) ? _slotIds[slot] : _hidden + "," + _slotIds[slot];
            if (_hidden.Length > 4000) _hidden = _hidden.Substring(_hidden.Length - 4000);
            RequestSerialization();
            Rebuild();
        }

        private string Mine()
        {
            string s;
            return PlayerData.TryGetString(Networking.LocalPlayer, saveKey, out s) ? s : "";
        }

        public override void OnPlayerRestored(VRCPlayerApi player)
        {
            if (player.isLocal) _restored = true;
            Rebuild();
        }

        public override void OnPlayerDataUpdated(VRCPlayerApi player, PlayerData.Info[] infos) { Rebuild(); }
        public override void OnPlayerLeft(VRCPlayerApi player) { SendCustomEventDelayedFrames(nameof(_Rebuild), 2); }
        public override void OnDeserialization() { Rebuild(); }
        public void _Rebuild() { Rebuild(); }

        private void Rebuild()
        {
            if (_slotIds == null) _slotIds = new string[slotsPerView];
            int count = VRCPlayerApi.GetPlayerCount();
            if (_players.Length < count) _players = new VRCPlayerApi[count];
            VRCPlayerApi.GetPlayers(_players);
            int slot = 0;
            for (int p = 0; p < count && slot < slotsPerView; p++)
            {
                VRCPlayerApi player = _players[p];
                if (player == null || !player.IsValid()) continue;
                string saved;
                if (!PlayerData.TryGetString(player, saveKey, out saved) || string.IsNullOrEmpty(saved)) continue;
                int n = Mathf.Min(OSRules.CountNotes(saved), notesPerPlayer);
                for (int i = 0; i < n && slot < slotsPerView; i++)
                {
                    string text = OSRules.NoteText(saved, i);
                    if (text.Length == 0) continue;
                    string id = OSRules.NoteId(player.playerId, text);
                    if (OSRules.Hidden(_hidden, id)) continue;
                    _slotIds[slot] = id;
                    Fill(slot, text, player.displayName, OSRules.NoteColour(saved, i));
                    slot++;
                }
            }
            for (; slot < slotsPerView; slot++) { _slotIds[slot] = ""; Fill(slot, null, null, 0); }
        }

        private void Fill(int slot, string text, string author, int colour)
        {
            int views = slots == null ? 0 : slots.Length / Mathf.Max(1, slotsPerView);
            for (int v = 0; v < views; v++)
            {
                int k = v * slotsPerView + slot;
                bool on = text != null;
                if (slots[k] != null && slots[k].activeSelf != on) slots[k].SetActive(on);
                if (!on) continue;
                if (slotTexts != null && k < slotTexts.Length && slotTexts[k] != null) slotTexts[k].text = text;
                if (slotAuthors != null && k < slotAuthors.Length && slotAuthors[k] != null) slotAuthors[k].text = "- " + author;
                if (slotPapers != null && k < slotPapers.Length && slotPapers[k] != null && paper != null && colour < paper.Length) slotPapers[k].color = paper[colour];
            }
        }

        private void Status(string s)
        {
            if (statusViews != null) for (int v = 0; v < statusViews.Length; v++) if (statusViews[v] != null) statusViews[v].text = s;
        }
    }
}
