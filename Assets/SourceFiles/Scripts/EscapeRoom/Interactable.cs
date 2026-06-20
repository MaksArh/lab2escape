using UnityEngine;

namespace EscapeRoom
{
    // Base for anything the crosshair can target. Subclasses override only the
    // inputs they actually use; the PlayerInteractor drives these callbacks.
    public abstract class Interactable : MonoBehaviour
    {
        [SerializeField] private string prompt = "Взаимодействовать";
        [SerializeField] private bool interactable = true;
        [SerializeField] private AudioSource sfxSource;

        public virtual string Prompt => prompt;
        public bool IsInteractable { get => interactable; set => interactable = value; }

        // True if this object consumes mouse drag while the primary button is held.
        public virtual bool UsesDrag => false;

        public virtual void OnFocusEnter() { }
        public virtual void OnFocusExit() { }
        public virtual void OnPrimaryDown() { }
        public virtual void OnPrimaryUp() { }
        public virtual void OnSecondaryDown() { }
        public virtual void OnDrag(Vector2 delta) { }

        protected void PlaySfx(AudioClip clip)
        {
            if (sfxSource != null && clip != null) sfxSource.PlayOneShot(clip);
        }
    }
}
