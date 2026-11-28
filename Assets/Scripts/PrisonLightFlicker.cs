using UnityEngine;

namespace PrisonMobile
{
    internal sealed class PrisonLightFlicker : MonoBehaviour
    {
        private Light lamp;
        private Material tubeMaterial;
        private Color glow;
        private float normalIntensity;
        private float nextDrop;
        private float dropStarted;
        private float dropDuration;
        private float minimum;
        private float phase;
        private System.Random random;

        internal void Configure(Light source, Material tube, Color color, int seed)
        {
            lamp = source;
            tubeMaterial = tube;
            glow = color;
            normalIntensity = source.intensity;
            random = new System.Random(seed);
            phase = Next(0, 10);
            nextDrop = Time.time + Next(2.5f, 7f);
        }

        private void Update()
        {
            if (lamp == null) return;
            float now = Time.time;
            if (now >= nextDrop)
            {
                dropStarted = now;
                dropDuration = Next(0.38f, 0.82f);
                minimum = Next(0.46f, 0.76f);
                nextDrop = now + dropDuration + Next(3.8f, 9f);
            }

            float factor = 0.96f + 0.06f * Mathf.PerlinNoise(phase, now * 1.7f);
            if (dropDuration > 0 && now < dropStarted + dropDuration)
            {
                float progress = (now - dropStarted) / dropDuration;
                float envelope = Mathf.Sin(progress * Mathf.PI);
                factor *= Mathf.Lerp(1f, minimum, envelope);
            }

            lamp.intensity = normalIntensity * factor;
            tubeMaterial.SetColor("_EmissionColor", glow * (0.9f * factor));
        }

        private float Next(float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());
    }
}
