using System;
using TMPro;
using UnityEngine;

namespace EscapeRoom
{
    // Mechanic A: one rotating digit (0-9) of a CodeLock. LMB +1, RMB -1.
    public class DigitWheel : Interactable
    {
        [SerializeField] private TMP_Text display;
        [SerializeField, Range(0, 9)] private int value;
        [SerializeField] private AudioClip stepClip;

        public int Value => value;
        public event Action Changed;

        private void Start() => Refresh();

        public override void OnPrimaryDown() => Step(+1);
        public override void OnSecondaryDown() => Step(-1);

        private void Step(int dir)
        {
            value = (value + dir + 10) % 10;
            Refresh();
            PlaySfx(stepClip);
            Changed?.Invoke();
        }

        private void Refresh()
        {
            if (display != null) display.text = value.ToString();
        }
    }
}
