using UnityEngine;

namespace CloudHop
{
    // All walls in a course share these two emitters. The particles stay at the broken wall.
    public sealed class WallShatterEffects : MonoBehaviour
    {
        private const int WallGrains = 220;
        private const int ImpactGrains = 96;
        private const int DustCount = 36;
        private ParticleSystem grit, dust;
        private readonly System.Random random = new System.Random();

        private void Awake()
        {
            grit = CreateLayer("Stone grit", WallGrains + ImpactGrains, false);
            dust = CreateLayer("Stone powder", DustCount, true);
        }

        private ParticleSystem CreateLayer(string label, int count, bool soft)
        {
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
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, soft
                ? AnimationCurve.EaseInOut(0, .5f, 1, 1.65f)
                : AnimationCurve.EaseInOut(0, 1, 1, .25f));
            var fade = particles.colorOverLifetime;
            fade.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
                new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, soft ? .12f : .48f),
                    new GradientAlphaKey(0, 1) });
            fade.color = gradient;

            var renderer = layer.GetComponent<ParticleSystemRenderer>();
            renderer.sortingOrder = soft ? 1 : 8;
            renderer.sharedMaterial = new Material(Shader.Find("Sprites/Default")) { mainTexture = Mask(soft) };
            return particles;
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

        public void Burst(Bounds wall, float impactY, Color stone, Color joint, Color highlight)
        {
            impactY = Mathf.Clamp(impactY, wall.min.y, wall.max.y);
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
                float size = i % 8 == 0 ? Range(.09f, .15f) : Range(.035f, .085f);
                var grain = new ParticleSystem.EmitParams
                {
                    position = new Vector3(Range(wall.min.x, wall.max.x), y, wall.center.z),
                    velocity = new Vector3(speed * (Range(0, 1) < .25f ? -.48f : 1f),
                        Range(-2.2f, 3.1f) + distance * force * 4, 0),
                    startSize = fine ? Range(.026f, .056f) : size,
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
            grit.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            dust.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }

        private void OnDisable() => Clear();

        private void OnDestroy()
        {
            foreach (var layer in new[] { grit, dust })
            {
                if (!layer) continue;
                var material = layer.GetComponent<ParticleSystemRenderer>().sharedMaterial;
                Destroy(material.mainTexture);
                Destroy(material);
            }
        }
    }
}

