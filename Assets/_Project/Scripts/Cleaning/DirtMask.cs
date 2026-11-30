using UnityEngine;

namespace AquiNoPasoNada.Cleaning
{
    public sealed class DirtMask
    {
        private readonly float[] density;
        private readonly Color32[] pixels;
        private readonly double initialAmount;
        private double remainingAmount;
        public int Resolution { get; }
        public float Progress => initialAmount > 0d ? Mathf.Clamp01((float)(1d - remainingAmount / initialAmount)) : 1f;
        public Color32[] Pixels => pixels;
        public float[] ExportDensity()=>(float[])density.Clone();
        public float ProgressFor(float[] values)
        {
            double remaining=0d; foreach(float value in values) remaining+=value;
            return initialAmount>0d?Mathf.Clamp01((float)(1d-remaining/initialAmount)):1f;
        }
        public void RestoreDensity(float[] values)
        {
            if(values==null || values.Length!=density.Length) throw new System.ArgumentException("Máscara incompatible.");
            remainingAmount=0d;
            for(int index=0;index<values.Length;index++)
            {
                float value=values[index];
                if(float.IsNaN(value) || float.IsInfinity(value) || value<0f || value>1f) throw new System.ArgumentException("Máscara no válida.");
                density[index]=value; remainingAmount+=value; pixels[index].a=(byte)Mathf.RoundToInt(value*255f);
            }
        }

        public DirtMask(int resolution, int seed)
        {
            Resolution = Mathf.Clamp(resolution, 16, 256);
            density = new float[Resolution * Resolution];
            pixels = new Color32[density.Length];
            for (int y = 0; y < Resolution; y++)
            for (int x = 0; x < Resolution; x++)
            {
                Vector2 uv = new Vector2((x + 0.5f) / Resolution, (y + 0.5f) / Resolution);
                float noise = Mathf.PerlinNoise(uv.x * 6f + seed * 0.71f, uv.y * 6f + seed * 0.37f);
                float radius = 0.72f + noise * 0.22f;
                float value = Mathf.Clamp01((radius - ((uv - Vector2.one * 0.5f) * 2f).magnitude) * 9f);
                value *= 0.65f + noise * 0.35f;
                int index = y * Resolution + x;
                density[index] = value;
                pixels[index] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(value * 255f));
                remainingAmount += value;
            }
            initialAmount = remainingAmount;
        }

        public bool Brush(Vector2 uv, Vector2 worldSize, float radius, float amount)
        {
            if (amount <= 0f || radius <= 0f || float.IsNaN(amount) || float.IsInfinity(amount) ||
                float.IsNaN(uv.x) || float.IsNaN(uv.y) || float.IsInfinity(uv.x) || float.IsInfinity(uv.y))
                return false;
            worldSize.x = Mathf.Max(0.01f, Mathf.Abs(worldSize.x));
            worldSize.y = Mathf.Max(0.01f, Mathf.Abs(worldSize.y));
            int minX = Mathf.Clamp(Mathf.FloorToInt((uv.x - radius / worldSize.x) * Resolution), 0, Resolution - 1);
            int maxX = Mathf.Clamp(Mathf.CeilToInt((uv.x + radius / worldSize.x) * Resolution), 0, Resolution - 1);
            int minY = Mathf.Clamp(Mathf.FloorToInt((uv.y - radius / worldSize.y) * Resolution), 0, Resolution - 1);
            int maxY = Mathf.Clamp(Mathf.CeilToInt((uv.y + radius / worldSize.y) * Resolution), 0, Resolution - 1);
            bool changed = false;
            for (int y = minY; y <= maxY; y++)
            for (int x = minX; x <= maxX; x++)
            {
                int index = y * Resolution + x;
                if (density[index] <= 0f)
                    continue;
                Vector2 pixelUv = new Vector2((x + 0.5f) / Resolution, (y + 0.5f) / Resolution);
                float distance = Vector2.Scale(pixelUv - uv, worldSize).magnitude;
                if (distance >= radius)
                    continue;
                float removed = Mathf.Min(density[index], amount * Mathf.Max(0.2f, 1f - distance / radius));
                density[index] -= removed;
                remainingAmount -= removed;
                pixels[index].a = (byte)Mathf.RoundToInt(density[index] * 255f);
                changed |= removed > 0f;
            }
            return changed;
        }

        public void Clear()
        {
            remainingAmount = 0d;
            for (int index = 0; index < density.Length; index++)
            {
                density[index] = 0f;
                pixels[index].a = 0;
            }
        }
    }
}
