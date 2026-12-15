using UnityEngine;

namespace CloudHop
{
    // All walls in a course share these emitters. The particles stay at the broken wall.
    public sealed class WallShatterEffects : MonoBehaviour
    {
        private enum Debris { Chunks, Grit, Dust }
        private const int WallGrains = 148;
        private const int ImpactGrains = 64;
        private const int DustCount = 24;
        private ParticleSystem chunks, grit, dust;
        private readonly System.Random random = new System.Random();

        private void Awake()
        {
            chunks = CreateLayer("Stone chunks", 2, Debris.Chunks);
            grit = CreateLayer("Stone grit", WallGrains + ImpactGrains, Debris.Grit);
            dust = CreateLayer("Stone powder", DustCount, Debris.Dust);
        }

        private ParticleSystem CreateLayer(string label, int count, Debris kind)
        {
            bool soft = kind == Debris.Dust;
            bool chunky = kind == Debris.Chunks;
            var layer = new GameObject(label);
            layer.transform.SetParent(transform, false);
            var particles = layer.AddComponent<ParticleSystem>();
            particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = particles.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = .7f;
            main.maxParticles = count;
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.gravityModifier = soft ? .08f : 1.55f;
            var emission = particles.emission;
            emission.enabled = false;
            var shape = particles.shape;
            shape.enabled = false;

            var size = particles.sizeOverLifetime;
            size.enabled = !chunky;
            size.size = new ParticleSystem.MinMaxCurve(1f, soft
                ? AnimationCurve.EaseInOut(0, .5f, 1, 1.65f)
                : AnimationCurve.EaseInOut(0, 1, 1, .25f));
            var fade = particles.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, chunky ? .70f : soft ? .12f : .48f),
                    new GradientAlphaKey(0, 1) });
            fade.color = gradient;

            var renderer = layer.GetComponent<ParticleSystemRenderer>();
            // Keep the large silhouettes behind the player during the rebound.
            renderer.sortingOrder = chunky ? 0 : soft ? 1 : 8;
            renderer.sharedMaterial = new Material(Shader.Find("Sprites/Default")) { mainTexture = chunky ? StoneChip() : Mask(soft) };
            return particles;
        }

        // A broken edge, a light bevel and dark side faces, tinted with the current wall's stone.
        private static Texture2D StoneChip()
        {
            const int side = 64;
            var texture = new Texture2D(side, side, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
            {
                float u = (x + .5f) * 2 / side - 1;
                float v = (y + .5f) * 2 / side - 1;
                float top = Mathf.Min(.78f - v + .19f * u, 1.19f - v - .94f * u);
                float left = Mathf.Min(.84f + u - .12f * v, 1.08f + u - .94f * v);
                float baseEdge = Mathf.Min(.83f + v + .13f * u, 1.08f + v + .85f * u);
                float right = Mathf.Min(.88f - u - .18f * v, 1.15f - u + v);
                float edge = Mathf.Min(Mathf.Min(top, left), Mathf.Min(baseEdge, right));
                float tone = .85f + .14f * (Mathf.PerlinNoise(x * .24f, y * .24f) - .5f);
                if (top < .22f || left < .15f) tone = 1f;
                if (right < .31f) tone = .62f;
                if (baseEdge < .29f + .14f * u) tone = .49f;
                if (edge < .06f) tone = .32f;
                texture.SetPixel(x, y, new Color(tone, tone, tone, Mathf.Clamp01(edge * side * .5f)));
            }
            texture.Apply(false, true);
            return texture;
        }

        private static Texture2D Mask(bool soft)
        {
            const int side = 32;
            var texture = new Texture2D(side, side, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < side; y++)
            for (int x = 0; x < side; x++)
            {
                float u = (x + .5f) * 2 / side - 1;
                float v = (y + .5f) * 2 / side - 1;
                float alpha = Mathf.Clamp01(1 - u * u - v * v);
                if (soft) alpha *= alpha;
                else
                {
                    // A chipped silhouette, rotated independently for each speck.
                    alpha = Mathf.Abs(u + .22f * v) < .67f && Mathf.Abs(v) < .84f
                        && u + v < .83f && u - v < 1.12f ? 1 : 0;
                }
                texture.SetPixel(x, y, new Color(1, 1, 1, alpha));
            }
            texture.Apply(false, true);
            return texture;
        }

        private float Range(float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());

        private void ThrowChunk(Vector3 origin, float size, float vx, float vy, float spin, Color color)
        {
            chunks.Emit(new ParticleSystem.EmitParams
            {
                position = origin,
                velocity = new Vector3(vx, vy, 0),
                startSize = size,
                startLifetime = .68f,
                startColor = color,
                rotation = Range(-25f, 25f),
                angularVelocity = spin
            }, 1);
        }

        public void Burst(Bounds wall, float impactY, Color stone, Color joint, Color highlight)
        {
            impactY = Mathf.Clamp(impactY, wall.min.y, wall.max.y);
            // Keep both pieces within the height of the wall, even for a glancing hit at the crest.
            float splitY = Mathf.Clamp(impactY, wall.min.y + .85f, wall.max.y - .51f);
            var origin = new Vector3(wall.center.x, splitY, wall.center.z);
            var chipTint = Color.Lerp(stone, highlight, .56f);
            chunks.Play();
            ThrowChunk(origin + Vector3.down * .46f, .84f, Range(3.4f, 4.1f), 2.6f, 320f, chipTint);
            ThrowChunk(origin + Vector3.up * .31f, .44f, Range(-4.3f, -3.8f), 7.2f, -550f, chipTint);

            grit.Play();
            dust.Play();
            for (int i = 0; i < WallGrains + ImpactGrains; i++)
            {
                // Slower, finer grit hangs briefly in the gap left by the fast chips.
                bool fine = i >= WallGrains;
                float y = fine
                    ? Mathf.Clamp(impactY + Range(-.44f, .44f), wall.min.y, wall.max.y)
                    : Mathf.Lerp(wall.min.y, wall.max.y, (i + Range(0, 1)) / WallGrains);
                float distance = y - impactY;
                float force = 1f / (1f + distance * distance * 3f);
                float speed = fine ? Range(.2f, 3.5f) : Range(.6f, 3.4f) + force * Range(1f, 4.8f);
                var grain = new ParticleSystem.EmitParams
                {
                    position = new Vector3(Range(wall.min.x, wall.max.x), y, wall.center.z),
                    velocity = new Vector3(speed * (Range(0, 1) < .25f ? -.48f : 1f),
                        Range(-2.2f, 3.1f) + distance * force * 4, 0),
                    startSize = fine ? Range(.026f, .05f) : Range(.035f, .08f),
                    startLifetime = fine ? Range(.2f, .38f) : Range(.28f, .59f),
                    startColor = i % 3 == 0 ? Color.Lerp(joint, stone, Range(0, .6f))
                        : Color.Lerp(stone, highlight, Range(0, 1)),
                    rotation = Range(0, 360),
                    angularVelocity = Range(-600, 600)
                };
                grit.Emit(grain, 1);
            }

            for (int i = 0; i < DustCount; i++)
            {
                float y = i < 6 ? impactY + Range(-.3f, .3f)
                    : Mathf.Lerp(wall.min.y, wall.max.y, (i - 6 + Range(0, 1)) / (DustCount - 6));
                var tint = Color.Lerp(stone, highlight, Range(.35f, 1));
                tint.a = Range(.24f, .44f);
                var puff = new ParticleSystem.EmitParams
                {
                    position = new Vector3(Range(wall.min.x, wall.max.x), y, wall.center.z),
                    velocity = new Vector3(Range(-.7f, 2.1f), Range(-.45f, 1.2f), 0),
                    startSize = Range(.45f, 1.05f),
                    startLifetime = Range(.36f, .66f),
                    startColor = tint
                };
                dust.Emit(puff, 1);
            }
        }

        public void Clear()
        {
            chunks.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            grit.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            dust.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void OnDisable() => Clear();

        private void OnDestroy()
        {
            foreach (var layer in new[] { chunks, grit, dust })
            {
                if (!layer) continue;
                var material = layer.GetComponent<ParticleSystemRenderer>().sharedMaterial;
                Destroy(material.mainTexture);
                Destroy(material);
            }
        }
    }
}
