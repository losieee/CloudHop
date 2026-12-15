using System.Collections.Generic;
using UnityEngine;
namespace CloudHop
{
    public static class HudArt
    {
        private static readonly Dictionary<string, Sprite> sprites = new Dictionary<string, Sprite>();
        // Crop transparent margins at runtime without modifying the original generated PNGs.
        public static Sprite Get(string key)
        {
            if (sprites.TryGetValue(key, out var sprite) && sprite != null) return sprite;
            var texture = Resources.Load<Texture2D>("HudArt/" + key);
            if (texture == null) return null;
            Rect rect;
            Vector2 original = new Vector2(2172, 724);
            switch (key)
            {
                case "LobbyGround": original = new Vector2(1254, 1254); rect = new Rect(120, 245, 1020, 710); break;
                case "LobbyCloudButton": rect = new Rect(12, 120, 2148, 510); break;
                case "LobbyPlainButton": rect = new Rect(110, 138, 1950, 450); break;
                case "CloudMeter": rect = new Rect(24, 217, 2124, 276); break;
                case "LandingTarget": rect = new Rect(30, 195, 2110, 328); break;
                case "InfoPanel": rect = new Rect(19, 196, 2134, 367); break;
                default: original = new Vector2(1278, 1230); rect = new Rect(38, 24, 1204, 1179); break;
            }
            rect = new Rect(rect.x * texture.width / original.x, rect.y * texture.height / original.y,
                rect.width * texture.width / original.x, rect.height * texture.height / original.y);
            var border = key == "InfoPanel" ? new Vector4(360 * texture.width / original.x, 0, 360 * texture.width / original.x, 0) : Vector4.zero;
            sprite = Sprite.Create(texture, rect, new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect, border);
            sprite.name = key; sprite.hideFlags = HideFlags.DontSave;
            sprites[key] = sprite; return sprite;
        }
        public static Sprite PortraitGlow
        {
            get
            {
                if (sprites.TryGetValue("PortraitGlow", out var sprite) && sprite != null) return sprite;
                const int size = 96;
                var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
                {
                    name = "Character halo", hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp
                };
                var pixels = new Color32[size * size];
                for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float radius = new Vector2(x + .5f - size / 2, y + .5f - size / 2).magnitude / (size / 2);
                    var tint = Color.Lerp(Color.white, new Color(.16f, .84f, 1f), radius * 1.4f);
                    tint.a = 1f - Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.24f, 1f, radius));
                    pixels[y * size + x] = tint;
                }
                texture.SetPixels32(pixels);
                texture.Apply(false, true);
                sprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect);
                sprite.hideFlags = HideFlags.DontSave;
                sprites["PortraitGlow"] = sprite;
                return sprite;
            }
        }
        public static Sprite Fill
        {
            get
            {
                if (sprites.TryGetValue("Fill", out var sprite) && sprite != null) return sprite;
                var texture = new Texture2D(402, 32, TextureFormat.RGBA32, false);
                texture.name = "HUD glossy capsule"; texture.hideFlags = HideFlags.DontSave;
                texture.wrapMode = TextureWrapMode.Clamp;
                var pixels = new Color[402 * 32];
                for (int y = 0; y < 32; y++) for (int x = 0; x < 402; x++)
                {
                    float dx = x < 16 ? 15.5f - x : x > 385 ? x - 385.5f : 0;
                    float dy = y - 15.5f;
                    float alpha = Mathf.Clamp01(16 - Mathf.Sqrt(dx * dx + dy * dy));
                    float light = y > 17 ? 1 : .72f + y / 64f;
                    pixels[y * 402 + x] = new Color(light, light, light, alpha);
                }
                texture.SetPixels(pixels); texture.Apply(false, true);
                sprite = Sprite.Create(texture, new Rect(0, 0, 402, 32), new Vector2(.5f, .5f));
                sprite.name = "Glossy fill"; sprite.hideFlags = HideFlags.DontSave;
                sprites["Fill"] = sprite; return sprite;
            }
        }
    }
}
