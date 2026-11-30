using System.IO;
using UnityEditor;
using UnityEngine;

namespace AquiNoPasoNada.Editor
{
    internal static class PrototypeCleaningAudio
    {
        internal static AudioClip Create(string path, bool confirmation, float pitch)
        {
            AudioClip existing = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (existing != null)
                return existing;
            const int sampleRate = 22050;
            int count = confirmation ? sampleRate / 3 : sampleRate;
            var random = new System.Random(7919);
            using (var writer = new BinaryWriter(File.Create(path)))
            {
                writer.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));
                writer.Write(36 + count * 2);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));
                writer.Write(16);
                writer.Write((short)1);
                writer.Write((short)1);
                writer.Write(sampleRate);
                writer.Write(sampleRate * 2);
                writer.Write((short)2);
                writer.Write((short)16);
                writer.Write(System.Text.Encoding.ASCII.GetBytes("data"));
                writer.Write(count * 2);
                float filtered = 0f;
                for (int index = 0; index < count; index++)
                {
                    float time = (float)index / sampleRate;
                    float normalized = (float)index / count;
                    float fade = Mathf.Min(1f, normalized * 50f) * Mathf.Min(1f, (1f - normalized) * 50f);
                    filtered = filtered * 0.78f + ((float)random.NextDouble() * 2f - 1f) * 0.22f;
                    float value = confirmation ?
                        (Mathf.Sin(time * 880f * Mathf.PI * 2f) + Mathf.Sin(time * 1174f * Mathf.PI * 2f)) * 0.15f * (1f - normalized) :
                        filtered * 0.5f * (0.65f + 0.35f * Mathf.Sin(time * pitch * Mathf.PI * 2f));
                    writer.Write((short)(Mathf.Clamp(value * fade, -1f, 1f) * short.MaxValue));
                }
            }
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
        }
    }
}
