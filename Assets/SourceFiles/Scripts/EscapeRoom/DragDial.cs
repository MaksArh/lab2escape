using UnityEngine;
using UnityEngine.Events;

namespace EscapeRoom
{
    // Mechanic C: hold LMB and move the mouse horizontally to rotate a dial.
    // Value runs -1..1; landing within tolerance of the target solves it once.
    public class DragDial : Interactable
    {
        [SerializeField] private Transform dial;
        [SerializeField] private float sensitivity = 0.005f;
        [SerializeField] private float minAngle = -90f;
        [SerializeField] private float maxAngle = 90f;
        [SerializeField] private Vector3 rotationAxis = Vector3.forward;
        [SerializeField, Range(-1f, 1f)] private float value;
        [SerializeField, Range(-1f, 1f)] private float target = 0.5f;
        [SerializeField] private float tolerance = 0.05f;
        [SerializeField] private AudioClip solveClip;
        [SerializeField] private UnityEvent onSolved;

        private bool _solved;

        public override bool UsesDrag => true;

        private void Start() => ApplyRotation();

        public override void OnDrag(Vector2 delta)
        {
            value = Mathf.Clamp(value + delta.x * sensitivity, -1f, 1f);
            ApplyRotation();
            if (!_solved && Mathf.Abs(value - target) <= tolerance) Solve();
        }

        private void ApplyRotation()
        {
            if (dial == null) return;
            float t = Mathf.InverseLerp(-1f, 1f, value);
            float angle = Mathf.Lerp(minAngle, maxAngle, t);
            dial.localRotation = Quaternion.AngleAxis(angle, rotationAxis);
        }

        private void Solve()
        {
            _solved = true;
            IsInteractable = false;
            PlaySfx(solveClip);
            onSolved?.Invoke();
        }
    }
}
