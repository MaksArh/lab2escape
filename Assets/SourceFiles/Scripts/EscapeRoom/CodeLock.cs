using UnityEngine;
using UnityEngine.Events;

namespace EscapeRoom
{
    // The safe lock: reads its DigitWheels and opens when they match the target
    // code. With autoCheck off, call Submit() from a physical "enter" button.
    public class CodeLock : MonoBehaviour
    {
        [SerializeField] private DigitWheel[] wheels;
        [SerializeField] private string targetCode = "428";
        [SerializeField] private bool autoCheck = true;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioClip openClip;
        [SerializeField] private AudioClip wrongClip;
        [SerializeField] private UnityEvent onOpened;
        [SerializeField] private UnityEvent onWrong;

        private bool _opened;

        private void Awake()
        {
            if (targetCode.Length != wheels.Length)
                Debug.LogWarning(
                    $"[CodeLock] targetCode '{targetCode}' length != wheels count {wheels.Length} on {name}");

            foreach (var wheel in wheels)
                if (wheel != null) wheel.Changed += OnWheelChanged;
        }

        private void OnDestroy()
        {
            foreach (var wheel in wheels)
                if (wheel != null) wheel.Changed -= OnWheelChanged;
        }

        private void OnWheelChanged()
        {
            if (_opened || !autoCheck) return;
            if (CurrentCode() == targetCode) Open();
        }

        public void Submit()
        {
            if (_opened) return;
            if (CurrentCode() == targetCode) Open();
            else
            {
                onWrong?.Invoke();
                PlayClip(wrongClip);
            }
        }

        private string CurrentCode()
        {
            var chars = new char[wheels.Length];
            for (int i = 0; i < wheels.Length; i++)
                chars[i] = wheels[i] != null ? (char)('0' + wheels[i].Value) : '0';
            return new string(chars);
        }

        private void Open()
        {
            _opened = true;
            foreach (var wheel in wheels)
                if (wheel != null) wheel.IsInteractable = false;
            PlayClip(openClip);
            onOpened?.Invoke();
        }

        private void PlayClip(AudioClip clip)
        {
            if (sfxSource != null && clip != null) sfxSource.PlayOneShot(clip);
        }
    }
}
