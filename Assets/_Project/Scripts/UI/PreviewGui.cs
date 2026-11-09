using UnityEngine;

namespace Outpost.UI
{
    internal static class PreviewGui
    {
        public static float FontScale = 1f;
        public static void Begin()
        {
            var scale = Mathf.Min(Screen.width / 1280f, Screen.height / 720f);
            var offset = new Vector2((Screen.width - 1280 * scale) / 2, (Screen.height - 720 * scale) / 2);
            GUI.matrix = Matrix4x4.TRS(offset, Quaternion.identity, new Vector3(scale, scale, 1));
            GUI.color = Color.white;
        }

        public static void Text(Rect rect, string text, int size = 20, Color? color = null)
        {
            var style = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(size * FontScale), wordWrap = true };
            style.normal.textColor = color ?? new Color(0.84f, 0.92f, 0.96f);
            GUI.Label(rect, text, style);
        }

        public static bool Button(Rect rect, string text)
        {
            var style = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(20 * FontScale) };
            return GUI.Button(rect, text, style);
        }

        public static void Panel(Rect rect)
        {
            var previous = GUI.color;
            GUI.color = new Color(0.025f, 0.055f, 0.085f, 0.96f);
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }
    }
}
