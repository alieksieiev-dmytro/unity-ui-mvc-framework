using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    [RequireComponent(typeof(GraphicRaycaster))]
    public abstract class UIWindowView : UIScreenView
    {
        [SerializeField] private bool _isModal = true;
        [SerializeField] private Image _background;
        [SerializeField] private Selectable _defaultSelectable;

        internal bool IsModal => _isModal;
        internal GameObject DefaultSelection => _defaultSelectable == null ? null : _defaultSelectable.gameObject;

        public override void Validate()
        {
            base.Validate();
            if (GetComponent<GraphicRaycaster>() == null)
            {
                throw new InvalidOperationException($"Window {name} requires a GraphicRaycaster.");
            }

            if (_defaultSelectable != null && !_defaultSelectable.transform.IsChildOf(transform))
            {
                throw new InvalidOperationException($"Window {name} has a default selection outside its hierarchy.");
            }

            if (_isModal)
            {
                ValidateBackground();
            }
        }

        private void ValidateBackground()
        {
            if (_background == null || !_background.transform.IsChildOf(transform))
            {
                throw new InvalidOperationException($"Modal window {name} requires a background.");
            }

            RectTransform background = _background.rectTransform;
            if (background.parent != transform || background.anchorMin != Vector2.zero
                || background.anchorMax != Vector2.one || background.offsetMin != Vector2.zero
                || background.offsetMax != Vector2.zero)
            {
                throw new InvalidOperationException($"Modal window {name} requires a full-screen background.");
            }

            _background.raycastTarget = true;
            _background.transform.SetAsFirstSibling();
        }
    }
}
