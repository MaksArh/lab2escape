using UnityEngine;
using UnityEngine.Events;

namespace EscapeRoom
{
    public class TapePlayer : Interactable
    {
        [SerializeField] private Hotbar hotbar;
        [SerializeField] private string requiredItemId = "disc";
        [SerializeField] private AudioSource song;
        [SerializeField] private UnityEvent onPlayed;

        private bool _played;

        public override void OnPrimaryDown()
        {
            if (_played || hotbar == null) return;

            Carryable active = hotbar.ActiveItem;
            if (active == null || active.ItemId != requiredItemId) return;

            hotbar.Consume(active);
            _played = true;
            IsInteractable = false;
            if (song != null) song.Play();
            onPlayed?.Invoke();
        }
    }
}
