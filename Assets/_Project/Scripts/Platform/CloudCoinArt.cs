using UnityEngine;

namespace CloudHop
{
    // Shared PNG sprite resources for world collectibles and the HUD.
    public static class CloudCoinArt
    {
        private static Sprite gold, silver, crystal, glint;

        // One shared, soft-edged four-point glint for every gold coin.
        public static Sprite Glint
        {
            get
            {
                if (glint != null) return glint;
                const int n = 64;
                var texture = new Texture2D(n,n,TextureFormat.RGBA32,false) {
                    name = "Gold glint", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave
                };
                for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float u = Mathf.Abs((x+.5f)*2/n-1);
                    float v = Mathf.Abs((y+.5f)*2/n-1);
                    float ray = Mathf.Max(u,v) + 6*u*v + .45f*Mathf.Min(u,v);
                    float core = 1 - Mathf.SmoothStep(0,1,Mathf.InverseLerp(.58f,.86f,ray));
                    float glow = .6f*Mathf.Pow(Mathf.Clamp01(1-u*u-v*v),4);
                    var color = Color.Lerp(new Color(1,.69f,.08f),Color.white,core);
                    color.a = Mathf.Max(glow,1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.86f,1.15f,ray)));
                    texture.SetPixel(x,y,color);
                }
                texture.Apply(false,true);
                glint = Sprite.Create(texture,new Rect(0,0,n,n),Vector2.one*.5f,n,0,SpriteMeshType.FullRect);
                glint.hideFlags = HideFlags.DontSave;
                return glint;
            }
        }
        public static Sprite Sprite => Load(ref gold, "GoldCoin");
        public static Sprite Silver => Load(ref silver, "SilverCoin");
        public static Sprite Crystal => Load(ref crystal, "Crystal");

        private static Sprite Load(ref Sprite cached, string name)
        {
            if (cached != null) return cached;
            cached = Resources.Load<Sprite>("Collectibles/" + name);
            if (cached == null)
                Debug.LogError("Missing collectible sprite resource: Collectibles/" + name);
            return cached;
        }
    }
}
