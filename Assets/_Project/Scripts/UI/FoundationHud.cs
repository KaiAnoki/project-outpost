using Outpost.Core;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Outpost.UI
{
    public sealed class FoundationHud : MonoBehaviour
    {
        private FoundationSession session;
        private bool confirmExit;
        public void Initialize(FoundationSession owner) => session = owner;

        private void OnGUI()
        {
            PreviewGui.Begin();
            PreviewGui.Panel(new Rect(24, 20, 720, 88));
            PreviewGui.Text(new Rect(44, 34, 680, 34), "OUTPOST 01 / FOUNDATION ARENA", 24);
            PreviewGui.Text(new Rect(44, 72, 680, 24), "Placeholder art. Movement, aim and collision test. No combat yet.", 16);
            if (PreviewGui.Button(new Rect(1070, 24, 180, 48), "Pause / Esc")) session.SetPaused(true);
            PreviewGui.Panel(new Rect(24, 640, 890, 58));
            var remaining = session.Player.DodgeRemaining;
            PreviewGui.Text(new Rect(44, 654, 860, 30), "WASD move    Mouse aim    Space dodge    |    Dodge " +
                (remaining > 0 ? remaining.ToString("0.0") + "s" : "READY"), 19);
            if (session.IsPaused)
            {
                PreviewGui.Panel(new Rect(370, 170, 540, 380));
                PreviewGui.Text(new Rect(410, 200, 470, 55), confirmExit ? "RETURN HOME?" : "PAUSED", 35);
                PreviewGui.Text(new Rect(410, 270, 450, 70), confirmExit
                    ? "Leave this foundation arena?" : "Resume when ready. Focus loss pauses the simulation.", 20);
                if (PreviewGui.Button(new Rect(410, 360, 460, 55), confirmExit ? "Keep testing" : "Resume"))
                {
                    if (confirmExit) confirmExit = false;
                    else session.SetPaused(false);
                }
                if (PreviewGui.Button(new Rect(410, 435, 460, 55), confirmExit ? "Return Home" : "Exit arena"))
                {
                    if (confirmExit) SceneManager.LoadScene("Home");
                    else confirmExit = true;
                }
            }
            else confirmExit = false;
            GUI.matrix = Matrix4x4.identity;
        }
    }
}
