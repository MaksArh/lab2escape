using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.InputSystem;

namespace EscapeRoom
{
    // Numbered hotbar. Picked-up items take a slot; press the slot number to
    // toggle it active (only one active at a time). The active item's model is
    // shown at holdPoint, others are hidden. Items are consumed on use.
    public class Hotbar : MonoBehaviour
    {
        private static readonly Key[] SlotKeys =
        {
            Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5,
            Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9
        };

        [SerializeField] private Transform holdPoint;
        [SerializeField] private InteractionHUD hud;

        private readonly List<Carryable> _items = new();
        private int _activeIndex = -1;

        public Carryable ActiveItem =>
            _activeIndex >= 0 && _activeIndex < _items.Count ? _items[_activeIndex] : null;

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            int count = Mathf.Min(_items.Count, SlotKeys.Length);
            for (int i = 0; i < count; i++)
                if (kb[SlotKeys[i]].wasPressedThisFrame) Toggle(i);
        }

        public void Add(Carryable item)
        {
            if (item == null || _items.Contains(item)) return;
            _items.Add(item);
            item.AttachTo(holdPoint);
            item.SetModelVisible(false);
            RefreshUI();
        }

        public void Consume(Carryable item)
        {
            int idx = _items.IndexOf(item);
            if (idx < 0) return;

            _items.RemoveAt(idx);
            if (_activeIndex == idx) _activeIndex = -1;
            else if (_activeIndex > idx) _activeIndex--;

            Destroy(item.gameObject);
            RefreshUI();
        }

        private void Toggle(int index)
        {
            _activeIndex = _activeIndex == index ? -1 : index;
            for (int i = 0; i < _items.Count; i++)
                _items[i].SetModelVisible(i == _activeIndex);
            RefreshUI();
        }

        private void RefreshUI()
        {
            if (hud == null) return;

            var sb = new StringBuilder();
            for (int i = 0; i < _items.Count; i++)
            {
                string mark = i == _activeIndex ? " [*]" : string.Empty;
                sb.Append($"{i + 1}: {_items[i].DisplayName}{mark}   ");
            }
            hud.SetHotbar(sb.ToString());
        }
    }
}
