using UI;
using UnityEngine;

namespace Speedometer
{
    internal static class VanillaHudAnchor
    {
        internal static Canvas GetItemPanelCanvas(out int insertSiblingIndex)
        {
            insertSiblingIndex = 0;

            try
            {
                if (!InstanceBehavior<UIs>.IsInitialized)
                    return null;

                var itemPanel = InstanceBehavior<UIs>.Instance?.playerHUD?.itemPanelUI;
                if (itemPanel == null)
                    return null;

                var panelTransform = itemPanel.panel != null
                    ? itemPanel.panel.transform
                    : itemPanel.transform;

                var canvas = panelTransform.GetComponentInParent<Canvas>();
                if (canvas == null)
                    return null;

                insertSiblingIndex = panelTransform.GetSiblingIndex();
                return canvas;
            }
            catch
            {
                return null;
            }
        }
    }
}
