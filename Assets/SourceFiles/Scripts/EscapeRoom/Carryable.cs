using UnityEngine;
using UnityEngine.Events;

namespace EscapeRoom
{
    // A pickup that goes into the Hotbar (the disc, the key). LMB picks it up;
    // the Hotbar parents it to the hold point and shows/hides its model.
    public class Carryable : Interactable
    {
        [SerializeField] private string itemId = "key";
        [SerializeField] private string displayName = "Ключ";
        [SerializeField] private Hotbar hotbar;
        [SerializeField] private AudioClip pickupClip;
        [SerializeField] private UnityEvent onPickedUp;

        private Renderer[] _renderers;

        public string ItemId => itemId;
        public string DisplayName => displayName;

        private void Awake() => _renderers = GetComponentsInChildren<Renderer>(true);

        public override void OnPrimaryDown()
        {
            if (hotbar == null) return;
            hotbar.Add(this);
            PlaySfx(pickupClip);
            onPickedUp?.Invoke();
        }

        public void AttachTo(Transform parent)
        {
            IsInteractable = false;

            if (TryGetComponent(out Rigidbody body)) body.isKinematic = true;
            if (TryGetComponent(out Collider col)) col.enabled = false;

            transform.SetParent(parent, false);
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
        }

        public void SetModelVisible(bool visible)
        {
            if (_renderers == null) return;
            foreach (var r in _renderers) r.enabled = visible;
        }
    }
}
