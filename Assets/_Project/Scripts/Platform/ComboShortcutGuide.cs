using System.Collections.Generic;
using UnityEngine;
namespace CloudHop
{
    // Optional routes connect real scene platforms; every middle landing remains available.
    public sealed class ComboShortcutGuide : MonoBehaviour
    {
        private readonly List<LineRenderer> arcs = new List<LineRenderer>();
        private StageCourse course;
        private Material material;
        private Texture2D dashPattern;

        // One rounded dash per tile, with a transparent gap on either side.
        private static Texture2D CreateDashPattern()
        {
            var pattern = new Texture2D(32, 6, TextureFormat.RGBA32, false)
            {
                wrapModeU = TextureWrapMode.Repeat,
                wrapModeV = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            for (int y = 0; y < pattern.height; y++)
            for (int x = 0; x < pattern.width; x++)
            {
                float dx = Mathf.Max(0, Mathf.Abs(x - 15.5f) - 6f);
                float distance = new Vector2(dx, y - 2.5f).magnitude;
                pattern.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(3.5f - distance)));
            }
            pattern.Apply(false, true);
            return pattern;
        }

        public void Configure(StageCourse source)
        {
            if (course != null) return;
            course = source;
            dashPattern = CreateDashPattern();
            material = new Material(Shader.Find("Sprites/Default")) { mainTexture = dashPattern };
            foreach (var route in course.Definition.choiceRoutes)
            {
                var arc = new GameObject("Optional boost route " + route.launchIndex).AddComponent<LineRenderer>();
                arc.transform.SetParent(transform, false);
                arc.sharedMaterial = material;
                arc.useWorldSpace = true; arc.positionCount = 24;
                // Tile by world distance so moving platforms don't stretch the dashes.
                arc.textureMode = LineTextureMode.Tile;
                arc.textureScale = new Vector2(1f / .36f, 1f);
                arc.startWidth = arc.endWidth = .06f;
                arc.startColor = arc.endColor = new Color(1, .87f, .25f, .7f);
                arc.sortingOrder = 2;
                arcs.Add(arc);
            }
        }
        private void LateUpdate()
        {
            if (course == null) return;
            for (int n = 0; n < arcs.Count; n++)
            {
                var route = course.Definition.choiceRoutes[n];
                var from = course.Platforms[route.launchIndex].transform.position;
                var to = course.Platforms[route.rejoinIndex].transform.position;
                for (int i = 0; i < arcs[n].positionCount; i++)
                {
                    float t = (float)i / (arcs[n].positionCount - 1);
                    var point = Vector3.Lerp(from, to, t);
                    point.y += .7f + Mathf.Sin(Mathf.PI * t) * route.arcHeight;
                    arcs[n].SetPosition(i, point);
                }
            }
        }
        private void OnDestroy()
        {
            if (material != null) Destroy(material);
            if (dashPattern != null) Destroy(dashPattern);
        }
    }
}
