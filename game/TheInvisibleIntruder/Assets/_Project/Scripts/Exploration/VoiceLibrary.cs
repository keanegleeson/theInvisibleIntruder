using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheInvisibleIntruder.Exploration
{
    [Serializable]
    public sealed class MouthCue
    {
        public float t;
        public string v;
    }

    [Serializable]
    public sealed class SpokenLine
    {
        public string id;
        public string speaker;
        public string mood;
        public string text;
        public float duration;
        public MouthCue[] cues;
    }

    /// <summary>Spoken lines produced by tools/voice/speak.py, keyed by id.</summary>
    public static class VoiceLibrary
    {
        [Serializable]
        private sealed class LineFile
        {
            public SpokenLine[] lines;
        }

        private static readonly Dictionary<string, SpokenLine> Lines = new Dictionary<string, SpokenLine>(StringComparer.Ordinal);

        public static void Load(string script)
        {
            TextAsset asset = Resources.Load<TextAsset>("Voice/" + script + "_lines");
            if (asset == null)
            {
                throw new InvalidOperationException("Missing voice script: " + script);
            }

            foreach (SpokenLine line in JsonUtility.FromJson<LineFile>(asset.text).lines)
            {
                Lines[line.id] = line;
            }
        }

        public static SpokenLine Get(string id)
        {
            SpokenLine line;
            return Lines.TryGetValue(id, out line) ? line : null;
        }

        public static AudioClip Clip(string id)
        {
            return Resources.Load<AudioClip>("Voice/" + id);
        }
    }
}
