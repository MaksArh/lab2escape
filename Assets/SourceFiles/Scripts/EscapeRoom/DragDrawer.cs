using UnityEngine;
using UnityEngine.Events;

namespace EscapeRoom
{
    public enum DragAxis { Horizontal, Vertical }

    // Mechanic C/D: hold LMB and drag the mouse along the chosen axis to slide a
    // drawer / curtain / cover open. Progress runs 0..1; the end opens it once.
    public class DragDrawer : Interactable
    {
        [SerializeField] private DragAxis axis = DragAxis.Vertical;
        [SerializeField] private bool invert;
        [SerializeField] private Transform mover;
        [SerializeField] private Vector3 closedLocalPos;
        [SerializeField] private Vector3 openLocalPos;
        [SerializeField] private float sensitivity = 0.004f;
        [SerializeField, Range(0f, 1f)] private float progress;
        [SerializeField] private AudioClip openClip;
        [SerializeField] private UnityEvent onOpened;

        private bool _opened;

        public override bool UsesDrag => true;

        private void Awake()
        {
            if (mover != null && closedLocalPos == Vector3.zero)
                closedLocalPos = mover.localPosition;
        }

        private void Start() => ApplyPosition();

        public override void OnDrag(Vector2 delta)
        {
            float move = axis == DragAxis.Horizontal ? delta.x : delta.y;
            if (invert) move = -move;
            progress = Mathf.Clamp01(progress + move * sensitivity);
            ApplyPosition();
            if (!_opened && progress >= 0.99f) Open();
        }

        private void ApplyPosition()
        {
            if (mover != null)
                mover.localPosition = Vector3.Lerp(closedLocalPos, openLocalPos, progress);
        }

        private void Open()
        {
            _opened = true;
            PlaySfx(openClip);
            onOpened?.Invoke();
        }
    }
}
