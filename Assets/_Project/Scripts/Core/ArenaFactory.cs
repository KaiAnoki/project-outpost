using System.Collections.Generic;
using Outpost.Player;
using UnityEngine;
using UnityEngine.Rendering;

namespace Outpost.Core
{
    // Original primitive geometry for the foundation. Not production art.
    public sealed class ArenaFactory : MonoBehaviour
    {
        private readonly List<Material> materials = new List<Material>();

        public PlayerController Create(PlayerConfig config)
        {
            var steel = Material(new Color(0.14f, 0.23f, 0.31f));
            var dark = Material(new Color(0.04f, 0.08f, 0.12f));
            var cyan = Material(new Color(0.15f, 0.86f, 0.95f), true);
            var orange = Material(new Color(1f, 0.39f, 0.13f), true);
            var edge = config.ArenaHalfExtent;
            Box("Foundation floor", new Vector3(0, -0.3f, 0), new Vector3(edge * 2 + 2, 0.6f, edge * 2 + 2), dark);
            for (var i = -16; i <= 16; i += 4)
            {
                Box("Floor seam", new Vector3(i, 0.006f, 0), new Vector3(0.025f, 0.01f, edge * 2), steel, false);
                Box("Floor seam", new Vector3(0, 0.006f, i), new Vector3(edge * 2, 0.01f, 0.025f), steel, false);
            }
            Box("North wall", new Vector3(0, 1, edge + 0.5f), new Vector3(edge * 2 + 2, 2, 1), steel);
            Box("South wall", new Vector3(0, 1, -edge - 0.5f), new Vector3(edge * 2 + 2, 2, 1), steel);
            Box("East wall", new Vector3(edge + 0.5f, 1, 0), new Vector3(1, 2, edge * 2), steel);
            Box("West wall", new Vector3(-edge - 0.5f, 1, 0), new Vector3(1, 2, edge * 2), steel);
            foreach (var point in new[] { new Vector3(-7, 0.8f, 6), new Vector3(7, 0.8f, -6), new Vector3(-8, 0.8f, -7), new Vector3(8, 0.8f, 7) })
            {
                Box("Collision test cover", point, new Vector3(3, 1.6f, 2), steel);
                Box("Cover light", point + Vector3.up * 0.82f, new Vector3(2.8f, 0.04f, 0.08f), orange, false);
            }
            Box("Landing pad", new Vector3(0, 0.03f, 0), new Vector3(3, 0.04f, 3), steel, false);
            var root = new GameObject("Pilot - placeholder capsule");
            root.transform.SetParent(transform);
            var collider = root.AddComponent<CharacterController>();
            collider.center = Vector3.up;
            collider.height = 2;
            collider.radius = 0.4f;
            collider.stepOffset = 0.15f;
            var model = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            model.name = "Placeholder pilot body";
            model.transform.SetParent(root.transform, false);
            model.transform.localPosition = Vector3.up;
            model.transform.localScale = new Vector3(0.75f, 1, 0.75f);
            model.GetComponent<Renderer>().sharedMaterial = cyan;
            RemoveCollision(model);
            var direction = Box("Aim pointer - no weapon in Phase 0", new Vector3(0, 1, 0.8f), new Vector3(0.2f, 0.2f, 0.8f), cyan, false);
            direction.transform.SetParent(root.transform, false);
            direction.transform.localPosition = new Vector3(0, 1, 0.8f);
            var player = root.AddComponent<PlayerController>();
            player.Initialize(config);
            var light = new GameObject("Outpost key light").AddComponent<Light>();
            light.transform.SetParent(transform);
            light.type = LightType.Directional;
            light.transform.rotation = Quaternion.Euler(48, -30, 0);
            light.intensity = 1.4f;
            light.shadows = LightShadows.Soft;
            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.35f, 0.43f, 0.53f);
            // Primitive transforms are authored at runtime. Make collider poses current before
            // the first CharacterController sweep, including when starting from a paused scene.
            Physics.SyncTransforms();
            return player;
        }

        private Material Material(Color color, bool emissive = false)
        {
            var palette = Resources.Load<Material>("PlaceholderPalette");
            if (palette == null) throw new System.InvalidOperationException("Palette missing. Run Outpost > Prepare Foundation.");
            var material = new Material(palette) { color = color };
            material.DisableKeyword("_EMISSION");
            if (emissive)
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", color * 0.7f);
            }
            materials.Add(material);
            return material;
        }

        private GameObject Box(string label, Vector3 position, Vector3 scale, Material material, bool collision = true)
        {
            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = label;
            box.transform.SetParent(transform);
            box.transform.position = position;
            box.transform.localScale = scale;
            box.GetComponent<Renderer>().sharedMaterial = material;
            if (!collision) RemoveCollision(box);
            return box;
        }

        private static void RemoveCollision(GameObject item)
        {
            var collider = item.GetComponent<Collider>();
            collider.enabled = false;
            Destroy(collider);
        }

        private void OnDestroy()
        {
            foreach (var material in materials) Destroy(material);
        }
    }
}
