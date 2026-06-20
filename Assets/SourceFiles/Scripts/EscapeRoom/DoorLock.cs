using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace EscapeRoom
{
    // The exit door. LMB opens it only while the player carries the required
    // item; the prompt reflects the locked/unlocked state. Opening ends the game.
    public class DoorLock : Interactable
    {
        [SerializeField] private Hotbar hotbar;
        [SerializeField] private string requiredItemId = "key";
        [SerializeField] private Transform hinge;
        [SerializeField] private float openAngle = 90f;
        [SerializeField] private float openDuration = 1.5f;
        [SerializeField] private string lockedPrompt = "Заперто. Нужен ключ.";
        [SerializeField] private string unlockedPrompt = "Открыть дверь";
        [SerializeField] private AudioClip openClip;
        [SerializeField] private UnityEvent onOpened;

        private bool _opening;

        public override string Prompt => HasKey ? unlockedPrompt : lockedPrompt;

        private bool HasKey =>
            hotbar != null && hotbar.ActiveItem != null && hotbar.ActiveItem.ItemId == requiredItemId;

        public override void OnPrimaryDown()
        {
            if (_opening || !HasKey) return;
            StartCoroutine(OpenRoutine());
        }

        private IEnumerator OpenRoutine()
        {
            _opening = true;
            IsInteractable = false;
            PlaySfx(openClip);

            if (hinge != null)
            {
                Quaternion from = hinge.localRotation;
                Quaternion to = from * Quaternion.Euler(0f, openAngle, 0f);
                float t = 0f;
                while (t < openDuration)
                {
                    t += Time.deltaTime;
                    hinge.localRotation = Quaternion.Slerp(from, to, Mathf.Clamp01(t / openDuration));
                    yield return null;
                }
                hinge.localRotation = to;
            }

            onOpened?.Invoke();
        }
    }
}
