using UnityEngine;
using UnityEngine.Events;

namespace EscapeRoom
{
    // Mechanic B: LMB flips an on/off state. Used for the UV-lamp puzzle
    // (turn on -> reveal a hidden digit via onTurnedOn).
    public class ToggleInteractable : Interactable
    {
        [SerializeField] private bool state;
        [SerializeField] private AudioClip toggleClip;
        [SerializeField] private UnityEvent onTurnedOn;
        [SerializeField] private UnityEvent onTurnedOff;
        [SerializeField] private UnityEvent<bool> onChanged;

        public bool State => state;

        private void Start() => Apply();

        public override void OnPrimaryDown()
        {
            state = !state;
            Apply();
            PlaySfx(toggleClip);
        }

        private void Apply()
        {
            onChanged?.Invoke(state);
            if (state) onTurnedOn?.Invoke();
            else onTurnedOff?.Invoke();
        }
    }
}
