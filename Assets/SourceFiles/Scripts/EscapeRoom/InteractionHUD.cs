using System.Collections;
using TMPro;
using UnityEngine;

namespace EscapeRoom
{
    // The whole UI surface: crosshair, interaction prompt, a transient dialogue
    // line (mirror), and the win panel.
    public class InteractionHUD : MonoBehaviour
    {
        [SerializeField] private GameObject crosshair;
        [SerializeField] private TMP_Text promptText;
        [SerializeField] private TMP_Text dialogueText;
        [SerializeField] private TMP_Text hotbarText;
        [SerializeField] private GameObject winPanel;

        private Coroutine _dialogueRoutine;

        private void Awake()
        {
            if (promptText != null) promptText.text = string.Empty;
            if (dialogueText != null) dialogueText.text = string.Empty;
            if (hotbarText != null) hotbarText.text = string.Empty;
            if (winPanel != null) winPanel.SetActive(false);
        }

        public void SetPrompt(string text)
        {
            if (promptText != null) promptText.text = string.IsNullOrEmpty(text) ? string.Empty : text;
        }

        public void SetHotbar(string text)
        {
            if (hotbarText != null) hotbarText.text = text ?? string.Empty;
        }

        public void ShowDialogue(string text, float duration)
        {
            if (dialogueText == null || string.IsNullOrEmpty(text)) return;
            if (_dialogueRoutine != null) StopCoroutine(_dialogueRoutine);
            _dialogueRoutine = StartCoroutine(DialogueRoutine(text, duration));
        }

        private IEnumerator DialogueRoutine(string text, float duration)
        {
            dialogueText.text = text;
            yield return new WaitForSeconds(duration);
            dialogueText.text = string.Empty;
            _dialogueRoutine = null;
        }

        public void ShowWin()
        {
            if (winPanel != null) winPanel.SetActive(true);
            if (crosshair != null) crosshair.SetActive(false);
            if (promptText != null) promptText.text = string.Empty;
        }
    }
}
