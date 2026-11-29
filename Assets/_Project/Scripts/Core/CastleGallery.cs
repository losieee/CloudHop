using UnityEngine;

namespace CloudHop
{
    [DefaultExecutionOrder(210)]
    public sealed class CastleGallery : MonoBehaviour
    {
        private Camera view;
        private Sprite panel;
        private Sprite ledge;
        private Mesh lightMesh;
        private Material lightMaterial;
        private readonly SpriteRenderer[] walls = new SpriteRenderer[3];

        public void Configure(Camera camera)
        {
            view = camera;
            var stone = Resources.Load<Texture2D>("GalleryLedge");
            // Trim transparent margins and anchor the marble lip to the landing surface.
            var cut = new Rect(stone.width * .009f, stone.height * .22f,
                stone.width * .982f, stone.height * .48f);
            ledge = Sprite.Create(stone, cut, new Vector2(.5f, 1f), 100f, 0, SpriteMeshType.FullRect);
            var course = GetComponent<StageCourse>();
            foreach (var platform in GetComponentsInChildren<Platform>(true))
            {
                float depth = ConfigureSurface(course, platform);
                var gimmick = platform.GetComponent<GimmickArtwork>();
                if (gimmick != null && gimmick.enabled)
                {
                    gimmick.SetGalleryLedge(ledge, depth);
                    continue;
                }
                var art = platform.GetComponent<PlatformArtwork>();
                if (art == null)
                {
                    art = platform.gameObject.AddComponent<PlatformArtwork>();
                    var renderer = new GameObject("Gallery Ledge").AddComponent<SpriteRenderer>();
                    renderer.transform.SetParent(platform.transform, false);
                    art.Configure(renderer, ledge.bounds.size.x);
                }
                art.SetGalleryLedge(ledge, depth);
            }
            foreach (var bolt in GetComponentsInChildren<LightningZone>(true))
                MagicSealZone.Replace(bolt);
            var texture = Resources.Load<Texture2D>("CastleGallery");
            panel = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                Vector2.one * .5f, 100f, 0, SpriteMeshType.FullRect);
            for (int i = 0; i < walls.Length; i++)
            {
                var wall = new GameObject("Gallery Wall").AddComponent<SpriteRenderer>();
                wall.transform.SetParent(transform, false);
                wall.sprite = panel;
                wall.color = new Color(.56f, .60f, .72f, 1f);
                wall.sortingOrder = -40;
                walls[i] = wall;
            }
            CreateLightShafts(course);
            LateUpdate();
        }

        private void CreateLightShafts(StageCourse course)
        {
            var layer = new GameObject("Gallery Skylight Layer");
            layer.transform.SetParent(transform, false);
            var vertices = new System.Collections.Generic.List<Vector3>();
            var colors = new System.Collections.Generic.List<Color>();
            var triangles = new System.Collections.Generic.List<int>();
            const int columns = 12;
            const int rows = 8;
            // Positions belong to the course; camera movement never moves these light sources.
            for (int platformIndex = 3; platformIndex < course.Platforms.Length; platformIndex += 6)
            {
                Vector3 anchor = transform.InverseTransformPoint(course.Platforms[platformIndex].transform.position);
                int firstVertex = vertices.Count;
                float direction = (platformIndex / 6 % 2 == 0) ? -1f : 1f;
                float length = 12f + (platformIndex / 6 % 3);
                for (int row = 0; row <= rows; row++)
                {
                    float down = (float)row / rows;
                    float halfWidth = Mathf.Lerp(.45f, 2.9f, down);
                    float verticalFade = Mathf.SmoothStep(0, 1, down * 5f)
                        * (1f - Mathf.SmoothStep(.55f, 1f, down));
                    for (int column = 0; column <= columns; column++)
                    {
                        float across = (float)column / columns * 2f - 1f;
                        float edgeFade = Mathf.Pow(1f - Mathf.Abs(across), 1.6f);
                        vertices.Add(anchor + new Vector3(direction * down * 2.2f + across * halfWidth,
                            10f - down * length, 0));
                        colors.Add(new Color(1f, .92f, .71f, .19f * edgeFade * verticalFade));
                        if (row == rows || column == columns) continue;
                        int a = firstVertex + row * (columns + 1) + column;
                        triangles.Add(a); triangles.Add(a + columns + 1); triangles.Add(a + 1);
                        triangles.Add(a + 1); triangles.Add(a + columns + 1); triangles.Add(a + columns + 2);
                    }
                }
            }
            lightMesh = new Mesh { name = "Gallery Soft Light Shafts" };
            lightMesh.SetVertices(vertices);
            lightMesh.SetColors(colors);
            lightMesh.SetTriangles(triangles, 0);
            lightMesh.RecalculateBounds();
            layer.AddComponent<MeshFilter>().sharedMesh = lightMesh;
            lightMaterial = new Material(Shader.Find("Sprites/Default"));
            lightMaterial.mainTexture = Texture2D.whiteTexture;
            var renderer = layer.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = lightMaterial;
            renderer.sortingOrder = -30;
        }
        public static float ConfigureSurface(StageCourse course, Platform platform)
        {
            int index = course.IndexOf(platform);
            var surface = platform.GetComponent<BoxCollider2D>();
            float width = surface.size.x * Mathf.Abs(platform.transform.lossyScale.x);
            bool thick = index == 0 || index == course.JumpCount || width >= 2.4f || index % 3 == 0;
            float depth = thick ? .8f : .28f;
            // Resize downwards only: landing height, coins and route trajectories stay aligned.
            float top = surface.offset.y + surface.size.y * .5f;
            float height = depth / Mathf.Abs(platform.transform.lossyScale.y);
            surface.size = new Vector2(surface.size.x, height);
            surface.offset = new Vector2(surface.offset.x, top - height * .5f);
            return depth;
        }

        private void LateUpdate()
        {
            if (view == null) return;
            var cameraPosition = view.transform.position;
            float height = view.orthographicSize * 2.02f;
            float scale = Mathf.Max(height / panel.bounds.size.y,
                height * view.aspect / panel.bounds.size.x);
            float width = panel.bounds.size.x * scale;
            float travel = cameraPosition.x * .32f;
            int middle = Mathf.RoundToInt(travel / width);
            for (int i = 0; i < walls.Length; i++)
            {
                int bay = middle + i - 1;
                var wall = walls[i];
                wall.flipX = (bay & 1) != 0;
                wall.transform.localScale = Vector3.one * scale;
                wall.transform.position = new Vector3(cameraPosition.x - travel + bay * width,
                    cameraPosition.y, 0);
            }
        }

        private void OnDestroy()
        {
            if (lightMesh != null) Destroy(lightMesh);
            if (lightMaterial != null) Destroy(lightMaterial);
            if (ledge != null) Destroy(ledge);
            if (panel != null) Destroy(panel);
        }
    }
}
