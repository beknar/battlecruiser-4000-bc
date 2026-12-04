using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace CarrierGame.Demo
{
    /// <summary>
    /// The ORDERS list (OrdersPanel), in the HUD's test (-hudtest) and the co-op test (-cooptest,
    /// on Windows and in the browser): F1 opens it, Page Down and End scroll it, F1 closes it; "?"
    /// (Shift+/) opens it and Esc closes it without the pause menu coming up; and, given a mouse,
    /// the pause menu's Orders opens it and Esc goes back to the menu.
    /// </summary>
    public partial class SystemTest
    {
        IEnumerator OrdersTest(Keyboard kb, Mouse mouse, List<(string, bool)> results)
        {
            float scale0 = Time.timeScale;
            // F1 opens it; it scrolls; F1 closes it
            yield return Key(kb, UnityEngine.InputSystem.Key.F1);
            yield return new WaitForSecondsRealtime(0.3f);
            var panel = OrdersPanel.Instance;
            bool opened = OrdersPanel.IsOpen;
            bool paused = Time.timeScale == 0f;
            Shot("o1_orders");
            float room = panel != null ? panel.ScrollRoom : 0f;
            yield return Key(kb, UnityEngine.InputSystem.Key.PageDown);
            float paged = panel != null ? panel.Scrolled : 0f;
            yield return Key(kb, UnityEngine.InputSystem.Key.End);
            yield return new WaitForSecondsRealtime(0.2f);
            float end = panel != null ? panel.Scrolled : 0f;
            Shot("o2_orders_end");
            yield return Key(kb, UnityEngine.InputSystem.Key.F1);
            yield return new WaitForSecondsRealtime(0.2f);
            bool closedF1 = !OrdersPanel.IsOpen && Mathf.Abs(Time.timeScale - scale0) < 0.01f;
            string wingman = OrdersPanel.WingmanName;
            int rows = OrdersPanel.Sections(wingman).Sum(x => x.rows.Count);
            Log($"  orders: F1 opened {opened} (game paused {paused}, co-op {CoopClient.Active}); {rows} orders, the wingman's called '{wingman}'; " +
                $"scroll room {room:F0} px, Page Down {paged:F0}, End {end:F0}; F1 closed {closedF1}");
            results.Add(("the ORDERS list opens with F1, scrolls and closes with F1",
                         opened && paused == !CoopClient.Active && room > 0f && paged > 0f && Mathf.Abs(end - room) < 1f && closedF1));

            // "?" opens it (Shift+/, SystemTest.Modes' Keys), Esc closes it (and the pause menu doesn't come up with it)
            yield return Keys(kb, UnityEngine.InputSystem.Key.LeftShift, UnityEngine.InputSystem.Key.Slash);
            yield return new WaitForSecondsRealtime(0.2f);
            bool asked = OrdersPanel.IsOpen;
            yield return Key(kb, UnityEngine.InputSystem.Key.Escape);
            yield return new WaitForSecondsRealtime(0.3f);
            bool escClosed = !OrdersPanel.IsOpen && !GameMenu.IsOpen;
            Log($"  orders: ? opened {asked}; Esc closed it {escClosed}");
            results.Add(("\"?\" opens the ORDERS list and Esc closes it", asked && escClosed));

            // the pause menu's Orders, and back to the menu
            var menu = FindAnyObjectByType<GameMenu>();
            if (mouse == null || menu == null) yield break;
            yield return Key(kb, UnityEngine.InputSystem.Key.Escape);
            yield return new WaitForSecondsRealtime(0.3f);
            int row = menu.IndexOfLabel("Orders");
            Vector2 at = row >= 0 ? menu.ItemScreenPos(row) : Vector2.zero;
            if (row >= 0) yield return Click(mouse, new Vector2(at.x, Screen.height - at.y));
            yield return new WaitForSecondsRealtime(0.3f);
            bool fromMenu = OrdersPanel.IsOpen;
            Shot("o3_orders_from_menu");
            yield return Key(kb, UnityEngine.InputSystem.Key.Escape);
            yield return new WaitForSecondsRealtime(0.3f);
            bool backToMenu = !OrdersPanel.IsOpen && GameMenu.IsOpen;
            yield return Key(kb, UnityEngine.InputSystem.Key.Escape);
            yield return new WaitForSecondsRealtime(0.3f);
            bool resumed = !GameMenu.IsOpen && Mathf.Abs(Time.timeScale - scale0) < 0.01f;
            Log($"  orders: the pause menu's row {row}, clicked: open {fromMenu}; Esc: back to the menu {backToMenu}; Esc again: playing {resumed}");
            results.Add(("the pause menu's Orders opens the list, and Esc goes back to the menu", row >= 0 && fromMenu && backToMenu && resumed));
        }
    }
}
