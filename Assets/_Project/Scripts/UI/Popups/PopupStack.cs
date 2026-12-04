using System;
using System.Collections.Generic;

namespace BMX.UI.Popups
{
    /// <summary>
    /// D27: one popup visible at a time. Opening a popup hides the current one (it comes back when the new one closes);
    /// device back closes the top one. Raises <see cref="Opened"/> / <see cref="Closed"/>. Plain C#, unit-tested.
    /// </summary>
    public sealed class PopupStack
    {
        private readonly List<IPopup> _stack = new List<IPopup>();

        public int Count => _stack.Count;
        public bool IsOpen => _stack.Count > 0;
        /// <summary>The visible popup; null when none.</summary>
        public IPopup Top => _stack.Count > 0 ? _stack[_stack.Count - 1] : null;

        public event Action<IPopup> Opened;
        public event Action<IPopup> Closed;

        /// <summary>Shows <paramref name="popup"/> on top. Already on top = ignored; lower in the stack = moved to the top.</summary>
        public void Open(IPopup popup)
        {
            if (popup == null) throw new ArgumentNullException(nameof(popup));
            if (Top == popup) return;

            Top?.Hide();
            _stack.Remove(popup);
            _stack.Add(popup);
            popup.Show();
            Opened?.Invoke(popup);
        }

        /// <summary>Closes the top popup and shows the one below. False when nothing is open.</summary>
        public bool CloseTop() => IsOpen && Close(Top);

        /// <summary>Closes <paramref name="popup"/> wherever it is; the popup below is shown again only if it was on top.</summary>
        public bool Close(IPopup popup)
        {
            int index = popup != null ? _stack.IndexOf(popup) : -1;
            if (index < 0) return false;

            bool wasTop = index == _stack.Count - 1;
            _stack.RemoveAt(index);
            popup.Hide();
            Closed?.Invoke(popup);
            if (wasTop) Top?.Show();
            return true;
        }

        /// <summary>Device back (Android back / Escape): closes the top popup. False when nothing was open (the screen handles back).</summary>
        public bool HandleBack() => CloseTop();

        /// <summary>Closes everything, top first.</summary>
        public void CloseAll()
        {
            while (_stack.Count > 0)
            {
                IPopup popup = _stack[_stack.Count - 1];
                _stack.RemoveAt(_stack.Count - 1);
                popup.Hide();
                Closed?.Invoke(popup);
            }
        }
    }
}
