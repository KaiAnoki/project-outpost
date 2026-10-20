using UnityEngine;
using UnityEngine.SceneManagement;

namespace Outpost.UI
{
    public sealed class HomeScreen : MonoBehaviour
    {
        private bool controls;

        private void Start()
        {
            var camera = new GameObject("Home camera").AddComponent<Camera>();
            camera.transform.SetParent(transform);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.018f, 0.035f, 0.06f);
        }

        private void OnGUI()
        {
            PreviewGui.Begin();
            PreviewGui.Panel(new Rect(80, 100, 1120, 520));
            PreviewGui.Text(new Rect(120, 135, 1000, 30), "FRONTIER RESEARCH NETWORK / OUTPOST 01", 16, Color.cyan);
            PreviewGui.Text(new Rect(120, 190, 1000, 80), "PROJECT OUTPOST", 52);
            PreviewGui.Text(new Rect(123, 285, 950, 80), "PC WEB FOUNDATION\nOriginal primitive art. Combat and waves are not implemented in this slice.", 22);
            if (PreviewGui.Button(new Rect(125, 410, 390, 62), "Enter foundation arena")) SceneManager.LoadScene("Arena01");
            if (PreviewGui.Button(new Rect(125, 490, 390, 54), controls ? "Hide controls" : "Controls")) controls = !controls;
            if (controls) PreviewGui.Text(new Rect(560, 410, 550, 130), "WASD  Move\nMouse  Face aim direction\nSpace  Dodge while moving\nEscape  Pause", 22);
            PreviewGui.Text(new Rect(120, 660, 1000, 35), "PHASE 0 SOURCE / DESKTOP KEYBOARD + MOUSE / PLACEHOLDER ART", 15);
            GUI.matrix = Matrix4x4.identity;
        }
    }
}
