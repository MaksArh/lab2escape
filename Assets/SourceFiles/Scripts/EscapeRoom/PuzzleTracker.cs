using System.Collections.Generic;
using UnityEngine;

namespace EscapeRoom
{
    // Bonus: central record of which puzzles are solved. Puzzles report in via
    // MarkSolved(id) (wire it on their onSolved event); the mirror reads it.
    public class PuzzleTracker : MonoBehaviour
    {
        [SerializeField] private List<string> puzzleIds = new();

        private readonly HashSet<string> _solved = new();

        public void MarkSolved(string id)
        {
            if (!string.IsNullOrEmpty(id)) _solved.Add(id);
        }

        public bool IsSolved(string id) => _solved.Contains(id);

        public bool TryGetFirstUnsolved(out string id)
        {
            foreach (var p in puzzleIds)
            {
                if (!_solved.Contains(p))
                {
                    id = p;
                    return true;
                }
            }
            id = null;
            return false;
        }
    }
}
