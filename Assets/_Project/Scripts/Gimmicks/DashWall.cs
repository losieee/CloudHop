using UnityEngine;

namespace CloudHop
{
    // The wall spans the low route. A charged arc can clear its flat crest.
    public sealed class DashWall : MonoBehaviour
    {
        private readonly Transform[] pieces = new Transform[3];
        private readonly Vector3[] homes = new Vector3[3];
        private BoxCollider2D barrier, solid;
        private float height;
        private Platform landingPlatform;
        private Sprite shard;
        private Texture2D texture;
        private float elapsed;
        private bool broken;

        public static void Place(StageCourse course, int start)
        {
            if (start + 1 >= course.Platforms.Length) return;
            var from = course.Platforms[start].GetComponent<Collider2D>().bounds;
            var to = course.Platforms[start + 1].GetComponent<Collider2D>().bounds;
            var wall = new GameObject("Breakable Stone Wall").AddComponent<DashWall>();
            wall.transform.SetParent(course.transform, true);
            wall.transform.position = new Vector3((from.max.x + to.min.x) * .5f,
                Mathf.Min(from.max.y, to.max.y) - 1.6f, 0);
            wall.height = from.max.y + 1.7f - wall.transform.position.y;
            wall.landingPlatform = course.Platforms[start + 1];
            wall.Build(course.Definition.difficulty == "HARD");
        }

        private void Build(bool palace)
        {
            const int size = 64;
            texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Bilinear;
            texture.wrapMode = TextureWrapMode.Clamp;
            var pixels = new Color[size * size];
            Color stone = palace ? new Color(.79f,.82f,.91f) : new Color(.49f,.57f,.65f);
            Color joint = palace ? new Color(.25f,.25f,.40f) : new Color(.18f,.25f,.32f);
            Color highlight = palace ? new Color(.98f,.96f,.91f) : new Color(.77f,.84f,.88f);
            for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                int blockY = y % 32;
                int blockX = (x + (y < 32 ? 0 : 32)) % 64;
                float grain = Mathf.PerlinNoise(x * .31f, y * .27f) - .5f;
                Color color = stone * (1f + grain * (palace ? .10f : .28f));
                if (palace)
                {
                    float vein = Mathf.Abs(Mathf.Sin(x * .16f + y * .23f + Mathf.Sin(y * .21f)));
                    color = Color.Lerp(color, new Color(.56f,.60f,.75f), Mathf.Clamp01((.13f-vein)*3f));
                }
                // Bevels and recessed mortar make the face read as stacked stone.
                if (blockY > 27 || blockX < 5) color = Color.Lerp(color, highlight, .65f);
                if (blockY < 5 || blockX > 58) color = Color.Lerp(color, joint, .45f);
                if (blockY < 2 || blockX < 2 || x < 2 || x > 61) color = joint;
                if (palace && (x == 6 || x == 57))
                    color = new Color(.85f,.66f,.30f);
                float crackX = 31f + Mathf.Sin(y * .19f) * 6f + Mathf.Sin(y * .49f) * 2f;
                float crackDistance = Mathf.Abs(x - crackX);
                if (crackDistance < 2.3f) color = highlight;
                if (crackDistance < 1.2f) color = joint;
                color.a = 1;
                pixels[y * size + x] = color;
            }
            texture.SetPixels(pixels);
            texture.Apply();
            shard = Sprite.Create(texture, new Rect(0,0,size,size), new Vector2(.5f,0), size);
            for (int i = 0; i < pieces.Length; i++)
            {
                var art = new GameObject("Cracked masonry").AddComponent<SpriteRenderer>();
                art.sprite = shard;
                art.sortingOrder = 8;
                pieces[i] = art.transform;
                pieces[i].SetParent(transform, false);
                homes[i] = new Vector3(0, i * height / 3f, 0);
                pieces[i].localScale = new Vector3(.5f, height / 3f, 1);
            }
            barrier = gameObject.AddComponent<BoxCollider2D>();
            barrier.isTrigger = true;
            barrier.size = new Vector2(.85f, height);
            barrier.offset = Vector2.up * height * .5f;
            solid = gameObject.AddComponent<BoxCollider2D>();
            solid.size = new Vector2(.5f, height);
            solid.offset = barrier.offset;
            Restore();
        }

        public void Restore()
        {
            broken = false;
            elapsed = 0;
            barrier.enabled = true;
            solid.enabled = true;
            for (int i = 0; i < pieces.Length; i++)
            {
                pieces[i].gameObject.SetActive(true);
                pieces[i].localPosition = homes[i];
                pieces[i].localRotation = Quaternion.identity;
            }
        }

        private void OnTriggerEnter2D(Collider2D other) => Contact(other);
        private void OnTriggerStay2D(Collider2D other) => Contact(other);

        private void Contact(Collider2D other)
        {
            var player = other.GetComponentInParent<PlayerController>();
            if (!player || broken) return;
            if (!player.IsBoosting)
            {
                player.TryKnockback(new Vector2(-3,4));
                return;
            }
            broken = true;
            barrier.enabled = false;
            solid.enabled = false;
            player.ReboundFromWall(landingPlatform);
            CloudAudio.Cue("chop", .65f);
        }

        private void Update()
        {
            if (!broken || elapsed >= .32f) return;
            elapsed += Time.deltaTime;
            for (int i = 0; i < pieces.Length; i++)
            {
                pieces[i].localPosition = homes[i] + new Vector3((i-1)*3f+1, 4f-12f*elapsed, 0)*elapsed;
                pieces[i].Rotate(0,0,(i-1)*240f*Time.deltaTime);
                if (elapsed >= .32f) pieces[i].gameObject.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (shard) Destroy(shard);
            if (texture) Destroy(texture);
        }
    }
}
