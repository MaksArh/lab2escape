using System;
using UnityEngine;

namespace EscapeRoom
{
    [Serializable]
    public class PuzzleHint
    {
        public string puzzleId;
        [TextArea] public string hint;
    }

    // Bonus: the talking mirror. LMB throws a sarcastic/creepy line; with a
    // chance it hints the first unsolved puzzle instead (skipping solved ones).
    public class MirrorDialogue : Interactable
    {
        [SerializeField] private InteractionHUD hud;
        [SerializeField] private PuzzleTracker tracker;
        [SerializeField, TextArea] private string[] sarcasticLines;
        [SerializeField] private PuzzleHint[] hints;
        [SerializeField, Range(0f, 1f)] private float hintChance = 0.4f;
        [SerializeField] private float lineDuration = 4f;

        private int _lineIndex;

        public override void OnPrimaryDown() => Speak();

        private void Speak()
        {
            string line = PickHint() ?? PickSarcasm();
            if (string.IsNullOrEmpty(line) || hud == null) return;
            hud.ShowDialogue(line, lineDuration);
        }

        private string PickHint()
        {
            if (tracker == null || hints == null || hints.Length == 0) return null;
            if (UnityEngine.Random.value > hintChance) return null;
            if (!tracker.TryGetFirstUnsolved(out string id)) return null;

            foreach (var h in hints)
                if (h.puzzleId == id) return h.hint;
            return null;
        }

        private string PickSarcasm()
        {
            if (sarcasticLines == null || sarcasticLines.Length == 0) return null;
            string line = sarcasticLines[_lineIndex % sarcasticLines.Length];
            _lineIndex++;
            return line;
        }
    }
}
