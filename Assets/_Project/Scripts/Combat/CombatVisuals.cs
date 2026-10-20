using System.Collections.Generic;
using UnityEngine;
namespace Outpost.Combat
{
    // One palette and shared materials per arena. Every visual belongs to the scene.
    public sealed class CombatVisuals : MonoBehaviour
    {
        private readonly Dictionary<Color,Material> materials=new Dictionary<Color,Material>();
        public Material Material(Color color)
        {
            if(materials.TryGetValue(color,out var value))return value;
            value=new Material(Resources.Load<Material>("PlaceholderPalette")){color=color};
            value.EnableKeyword("_EMISSION");value.SetColor("_EmissionColor",color*0.25f);
            materials.Add(color,value);return value;
        }
        public GameObject Shape(PrimitiveType type,Transform parent,string label,Vector3 position,Vector3 scale,Color color)
        {
            var item=GameObject.CreatePrimitive(type); item.name=label;item.layer=2;
            item.transform.SetParent(parent,false);item.transform.localPosition=position;item.transform.localScale=scale;
            item.GetComponent<Renderer>().sharedMaterial=Material(color);
            var collider=item.GetComponent<Collider>();collider.enabled=false;Destroy(collider);
            return item;
        }
        private void OnDestroy(){foreach(var material in materials.Values)Destroy(material);}
    }
}
