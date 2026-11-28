using UnityEngine;

namespace PrisonMobile
{
    internal enum PrisonSurface { Concrete, Tile, Metal, Fabric }

    internal static class PrisonMaterials
    {
        private const int TextureSize = 128;

        internal static Texture2D Create(PrisonSurface surface)
        {
            var texture = new Texture2D(TextureSize, TextureSize, TextureFormat.RGBA32, true);
            texture.name = "Prison – " + surface;
            texture.wrapMode = TextureWrapMode.Repeat;
            texture.filterMode = FilterMode.Trilinear;
            texture.anisoLevel = 4;
            var pixels = new Color32[TextureSize * TextureSize];

            for (int y = 0; y < TextureSize; y++)
            for (int x = 0; x < TextureSize; x++)
            {
                float stone = Noise(x, y, 4);
                float grain = Noise(x, y, 32);
                float value;
                switch (surface)
                {
                    case PrisonSurface.Tile:
                        int edge = Mathf.Min(x % 64, 63 - x % 64, y % 64, 63 - y % 64);
                        value = edge == 0 ? 0.40f : edge < 3 ? 0.66f : 0.81f + grain * 0.12f;
                        break;
                    case PrisonSurface.Metal:
                        value = 0.62f + stone * 0.11f + Noise(x, y / 5, 32) * 0.15f;
                        if (grain > 0.82f) value += 0.12f;
                        break;
                    case PrisonSurface.Fabric:
                        value = 0.78f + stone * 0.08f + ((x + y) % 4 < 2 ? 0.11f : 0f);
                        break;
                    default:
                        value = 0.67f + stone * 0.20f + grain * 0.10f;
                        if (grain < 0.12f) value -= 0.15f;
                        break;
                }
                pixels[y * TextureSize + x] = new Color(value, value, value, 1);
            }

            texture.SetPixels32(pixels);
            texture.Apply(true, true);
            return texture;
        }

        private static float Noise(int x, int y, int cells)
        {
            float u = x * cells / (float)TextureSize;
            float v = y * cells / (float)TextureSize;
            int ix = (int)u;
            int iy = (int)v;
            float a = Mathf.SmoothStep(0, 1, u - ix);
            float b = Mathf.SmoothStep(0, 1, v - iy);
            return Mathf.Lerp(
                Mathf.Lerp(Hash(ix, iy, cells), Hash(ix + 1, iy, cells), a),
                Mathf.Lerp(Hash(ix, iy + 1, cells), Hash(ix + 1, iy + 1, cells), a), b);
        }

        private static float Hash(int x, int y, int cells)
        {
            unchecked
            {
                uint h = (uint)((x % cells) * 374761393 + (y % cells) * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 1023u) / 1023f;
            }
        }
    }
}
