using System;
using TMPro;
using UnityEngine;

namespace EscapeRoom
{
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
