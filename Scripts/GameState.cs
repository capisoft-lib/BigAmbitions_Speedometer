using BlueprintsUI;
using Helpers;
using PlayerActivity;
using Scenes.MainMenu;
using UI;
using UI.InteriorDesigner;
using UI.MiniMenu;
using UI.Purchase;
using UI.PurchaseVehicle;
using UI.Smartphone;
using UI.Smartphone.Apps.Feedback;

namespace Speedometer
{
    /// <summary>Gameplay and menu visibility rules for the speedometer HUD.</summary>
    internal static class GameState
    {
        internal static bool IsPlayable() => IsWorldReady();

        internal static bool ShouldRunNavigationSystems()
        {
            if (!IsPlayable())
                return false;

            if (IsInsideInterior())
                return false;

            if (IsMenuOrOverlayOpen())
                return false;

            return true;
        }

        internal static bool ShouldShowSpeedometerHud() => ShouldRunNavigationSystems();

        /// <summary>Options &gt; Mods tab open (in-game ESC options or main menu).</summary>
        internal static bool IsModOptionsTabOpen()
        {
            try
            {
                if (!Options.IsVisible)
                    return false;

                if (!InstanceBehavior<UIs>.IsInitialized)
                    return false;

                var options = InstanceBehavior<UIs>.Instance?.options;
                if (options == null || !options.gameObject.activeInHierarchy)
                    return false;

                var views = options.transform.Find("Views");
                if (views == null)
                    return false;

                var modsView = views.Find("Mods");
                return modsView != null && modsView.gameObject.activeSelf;
            }
            catch
            {
                return false;
            }
        }

        internal static bool IsMenuOrOverlayOpen()
        {
            try
            {
                if (CityMap.IsOpen)
                    return true;

                if (FullMenu.IsOpen)
                    return true;

                if (MiniMenu.IsOpen)
                    return true;

                if (Options.IsVisible || BlueprintsPanel.IsOpen || Feedback.IsOpen)
                    return true;

                if (InteriorDesignerUI.IsOpen || PurchaseUI.IsPanelOpen || PurchaseVehicleUI.IsPanelOpen)
                    return true;

                if (PlayerActivityUI.IsPanelOpen)
                    return true;

                if (BuildingPreview.isPreviewing)
                    return true;

                if (HudConfirm.isOpen)
                    return true;

                if (InstanceBehavior<UIs>.IsInitialized)
                {
                    var uis = InstanceBehavior<UIs>.Instance;
                    var hud = uis?.playerHUD;
                    if (hud != null)
                    {
                        if (hud.dialogUI.isPanelOpen || hud.manageCargoUI.isPanelOpen || hud.jobOfferPanel.isPanelOpen)
                            return true;

                        if (hud.purchaseUI.isDoingPurchase)
                            return true;
                    }

                    if (uis.notificationsListUI != null && uis.notificationsListUI.isVisible)
                        return true;
                }
            }
            catch
            {
                return true;
            }

            return false;
        }

        internal static bool IsInsideInterior()
        {
            try
            {
                if (BuildingManager.IsInsideBuilding)
                    return true;
            }
            catch
            {
                return true;
            }

            return false;
        }

        internal static bool IsWorldReady()
        {
            try
            {
                if (!GameManager.IsInitialized)
                    return false;

                var gm = GameManager.Instance;
                if (gm == null || gm.playerController == null)
                    return false;

                if (IsSceneLoading())
                    return false;

                var save = SaveGameManager.Current;
                if (save == null)
                    return false;

                if (!save.CityInitialized)
                    return false;

                if (save.BuildingRegistrations == null || save.BuildingRegistrations.Count == 0)
                    return false;

                if (!CityManager.IsInitialized)
                    return false;

                if (!BuildingManager.IsInitialized)
                    return false;
            }
            catch
            {
                return false;
            }

            return true;
        }

        private static bool IsSceneLoading()
        {
            try
            {
                var asm = typeof(BuildingManager).Assembly;
                var loadScene = asm.GetType("LoadScene") ?? asm.GetType("UI.Load.LoadScene");
                var field = loadScene?.GetField("isLoading",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
                if (field != null && field.GetValue(null) is bool loading && loading)
                    return true;
            }
            catch
            {
                // ignore
            }

            return false;
        }
    }
}
