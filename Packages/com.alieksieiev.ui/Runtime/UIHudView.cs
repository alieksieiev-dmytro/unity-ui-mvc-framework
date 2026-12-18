using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public abstract class UIHudView : UIScreenView
    {
        [SerializeField] private bool _isInteractive;

        internal bool IsInteractive => _isInteractive;

        public override void Validate()
        {
            base.Validate();
            SetInteraction(false);
            if (_isInteractive)
            {
                if (GetComponent<GraphicRaycaster>() == null)
                {
                    throw new InvalidOperationException($"Interactive HUD {name} requires a GraphicRaycaster.");
                }

                return;
            }

            foreach (Graphic graphic in GetComponentsInChildren<Graphic>(true))
            {
                graphic.raycastTarget = false;
            }

            foreach (GraphicRaycaster raycaster in GetComponentsInChildren<GraphicRaycaster>(true))
            {
                raycaster.enabled = false;
            }
        }
    }
}
