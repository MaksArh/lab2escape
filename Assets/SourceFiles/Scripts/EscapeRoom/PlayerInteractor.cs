using UnityEngine;
using UnityEngine.InputSystem;

namespace EscapeRoom
{
    // Raycasts from the screen centre (the crosshair) each frame, tracks the
    // focused Interactable, and routes mouse input to it. While dragging it
    // freezes camera look so the dial/drawer does not also swing the view.
    public class PlayerInteractor : MonoBehaviour
    {
        [SerializeField] private Camera cam;
        [SerializeField] private float maxDistance = 3f;
        [SerializeField] private LayerMask interactableMask = ~0;
        [SerializeField] private InteractionHUD hud;
        [SerializeField] private FirstPersonController player;

        private Interactable _focus;
        private Interactable _dragging;

        private void Awake()
        {
            if (cam == null) cam = Camera.main;
        }

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                if (_dragging != null) EndDrag();
                return;
            }
            if (cam == null) return;

            if (_dragging != null)
            {
                UpdateDrag(mouse);
                return;
            }

            UpdateFocus();
            HandleClicks(mouse);
        }

        private void OnDisable()
        {
            if (_dragging != null) EndDrag();
            if (_focus != null)
            {
                _focus.OnFocusExit();
                _focus = null;
            }
        }

        private void UpdateFocus()
        {
            Interactable hit = Raycast();
            if (hit == _focus) return;

            if (_focus != null) _focus.OnFocusExit();
            _focus = hit;
            if (_focus != null) _focus.OnFocusEnter();
            if (hud != null) hud.SetPrompt(_focus != null ? _focus.Prompt : null);
        }

        private Interactable Raycast()
        {
            Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            if (Physics.Raycast(ray, out RaycastHit hit, maxDistance, interactableMask,
                    QueryTriggerInteraction.Collide))
            {
                var it = hit.collider.GetComponentInParent<Interactable>();
                if (it != null && it.IsInteractable) return it;
            }
            return null;
        }

        private void HandleClicks(Mouse mouse)
        {
            if (_focus == null) return;

            if (mouse.leftButton.wasPressedThisFrame)
            {
                _focus.OnPrimaryDown();
                if (_focus.UsesDrag) BeginDrag(_focus);
            }
            else if (mouse.rightButton.wasPressedThisFrame)
            {
                _focus.OnSecondaryDown();
            }
        }

        private void BeginDrag(Interactable target)
        {
            _dragging = target;
            SetLookEnabled(false);
        }

        private void UpdateDrag(Mouse mouse)
        {
            if (mouse.leftButton.isPressed)
            {
                _dragging.OnDrag(mouse.delta.ReadValue());
                return;
            }
            EndDrag();
        }

        private void EndDrag()
        {
            if (_dragging == null) return;
            _dragging.OnPrimaryUp();
            _dragging = null;
            SetLookEnabled(true);
            UpdateFocus();
        }

        private void SetLookEnabled(bool enabled)
        {
            if (player != null) player.LookEnabled = enabled;
        }
    }
}
