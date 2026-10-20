using UnityEngine;
using UnityEngine.SceneManagement;
namespace Outpost.UI
{
    public sealed class HomeScreen : MonoBehaviour
    {
        private bool controls;
        private void Start()
        {
            var camera=new GameObject("Home camera").AddComponent<Camera>();camera.transform.SetParent(transform);
            camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=new Color(0.018f,0.035f,0.06f);
        }
        private void OnGUI()
        {
            PreviewGui.Begin();PreviewGui.Panel(new Rect(80,100,1120,520));
            PreviewGui.Text(new Rect(120,135,1000,30),"FRONTIER RESEARCH NETWORK / OUTPOST 01",16,Color.cyan);
            PreviewGui.Text(new Rect(120,190,1000,80),"PROJECT OUTPOST",52);
            PreviewGui.Text(new Rect(123,285,950,90),"RECLAIM THE REACTOR\nTwo weapons. Ten waves. One Core Warden. Survive the infestation.",23);
            if(PreviewGui.Button(new Rect(125,410,390,62),"Start mission"))SceneManager.LoadScene("Arena01");
            if(PreviewGui.Button(new Rect(125,490,390,54),controls?"Hide controls":"Controls"))controls=!controls;
            if(controls)PreviewGui.Text(new Rect(560,395,550,190),"WASD Move / Mouse Aim\nLeft click Fire / R Reload\nSpace Dodge / Q Switch weapon\nE Overdrive / Escape Pause",22);
            PreviewGui.Text(new Rect(120,660,1100,35),"PHASE 1 PC COMBAT / DESKTOP KEYBOARD + MOUSE / ORIGINAL PLACEHOLDER ART",15);
            GUI.matrix=Matrix4x4.identity;
        }
    }
}
