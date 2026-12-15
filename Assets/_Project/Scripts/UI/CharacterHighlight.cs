using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace CloudHop
{
    // Keyboard focus and pointer hover are previews. Only a click or submit changes the character.
    public sealed class CharacterHighlight : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
        ISelectHandler, IDeselectHandler
    {
        private Graphic glow;
        private bool hovered, keyboardFocus;

        public void SetGlow(Graphic graphic)
        {
            glow = graphic;
            glow.canvasRenderer.SetAlpha(0);
        }

        public void OnPointerEnter(PointerEventData data)
        {
            keyboardFocus = false;
            hovered = true;
            Refresh();
        }

        public void OnPointerExit(PointerEventData data)
        {
            hovered = false;
            Refresh();
        }

        public void OnSelect(BaseEventData data)
        {
            keyboardFocus = data is AxisEventData;
            Refresh();
        }

        public void OnDeselect(BaseEventData data)
        {
            keyboardFocus = false;
            Refresh();
        }

        private void Refresh() => glow.CrossFadeAlpha(hovered || keyboardFocus ? 1f : 0f, .12f, true);

        private void OnDisable()
        {
            hovered = keyboardFocus = false;
            if (glow != null) glow.canvasRenderer.SetAlpha(0);
        }
    }
}
