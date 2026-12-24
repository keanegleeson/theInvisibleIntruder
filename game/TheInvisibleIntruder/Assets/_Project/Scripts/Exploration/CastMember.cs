using System;
using System.Collections.Generic;
using UnityEngine;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>A real-time character: materials, posture, breathing, blinking, expression and lip-sync.</summary>
    public sealed class CastMember : MonoBehaviour
    {
        [Serializable]
        private sealed class Part
        {
            public string mesh;
            public string albedo;
            public bool transparent;
        }

        [Serializable]
        private sealed class PartFile
        {
            public Part[] parts;
        }

        private struct Shape
        {
            public SkinnedMeshRenderer Renderer;
            public int Index;
        }

        private static readonly Dictionary<string, Dictionary<string, float>> Moods = new Dictionary<string, Dictionary<string, float>>
        {
            { "neutral", new Dictionary<string, float> { { "mouthSmileLeft", .14f }, { "mouthSmileRight", .12f }, { "browInnerUp", .2f } } },
            { "warm", new Dictionary<string, float> { { "mouthSmileLeft", .42f }, { "mouthSmileRight", .40f }, { "cheekSquintLeft", .25f }, { "cheekSquintRight", .25f }, { "browInnerUp", .15f } } },
            { "wry", new Dictionary<string, float> { { "mouthSmileLeft", .42f }, { "mouthSmileRight", .12f }, { "browOuterUpRight", .4f } } },
            { "worried", new Dictionary<string, float> { { "browInnerUp", .8f }, { "mouthFrownLeft", .18f }, { "mouthFrownRight", .18f } } },
            { "stern", new Dictionary<string, float> { { "browDownLeft", .45f }, { "browDownRight", .45f }, { "eyeSquintLeft", .25f }, { "eyeSquintRight", .25f } } },
            { "surprised", new Dictionary<string, float> { { "browOuterUpLeft", .6f }, { "browOuterUpRight", .6f }, { "browInnerUp", .4f }, { "eyeWideLeft", .5f }, { "eyeWideRight", .5f } } },
            { "afraid", new Dictionary<string, float> { { "browInnerUp", .85f }, { "eyeWideLeft", .55f }, { "eyeWideRight", .55f }, { "mouthStretchLeft", .22f }, { "mouthStretchRight", .22f } } }
        };

        private readonly Dictionary<string, List<Shape>> _shapes = new Dictionary<string, List<Shape>>(StringComparer.Ordinal);
        private readonly Dictionary<string, float> _weights = new Dictionary<string, float>(StringComparer.Ordinal);
        private readonly Dictionary<string, Transform> _bones = new Dictionary<string, Transform>(StringComparer.Ordinal);
        private readonly Dictionary<Transform, Quaternion> _rest = new Dictionary<Transform, Quaternion>();
        private readonly List<Material> _materials = new List<Material>();
        private readonly List<string> _names = new List<string>();
        private string _mood = "neutral";
        private SpokenLine _line;
        private AudioSource _voice;
        private float _nextBlink = 2f;
        private float _blinkStart = -10f;
        private float _emphasis;
        private float _seed;

        public Vector3 FacePosition { get { return _bones["head"].position + Vector3.up * .07f; } }

        public static CastMember Create(string key, Vector3 feet, Vector3 lookAt)
        {
            GameObject prefab = Resources.Load<GameObject>("Cast/" + key + "/" + key);
            if (prefab == null)
            {
                throw new InvalidOperationException("Missing cast member: " + key);
            }

            GameObject go = Instantiate(prefab);
            go.name = key;
            CastMember member = go.AddComponent<CastMember>();
            member.Dress(key);
            Vector3 facing = lookAt - feet;
            facing.y = 0;
            go.transform.SetPositionAndRotation(feet, Quaternion.LookRotation(facing));
            member.Settle();
            return member;
        }

        public void Speak(SpokenLine line, AudioSource voice)
        {
            _line = line;
            _voice = voice;
            _mood = string.IsNullOrEmpty(line.mood) ? "neutral" : line.mood;
        }

        public void Listen()
        {
            _line = null;
        }

        public void SetBrightness(float value)
        {
            foreach (Material material in _materials)
            {
                material.SetFloat("_Brightness", value);
            }
        }

        private void Dress(string key)
        {
            PartFile file = JsonUtility.FromJson<PartFile>(Resources.Load<TextAsset>("Cast/" + key + "/parts").text);
            Shader shader = Resources.Load<Shader>("Shaders/Character");
            foreach (SkinnedMeshRenderer renderer in GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                Part part = Array.Find(file.parts, p => p.mesh == renderer.name);
                Material material = new Material(shader);
                if (part != null && !string.IsNullOrEmpty(part.albedo))
                {
                    material.mainTexture = Resources.Load<Texture2D>("Cast/" + key + "/" + part.albedo);
                }

                bool brows = renderer.name.StartsWith("eye", StringComparison.Ordinal);
                material.SetFloat("_Cutoff", part != null && part.transparent ? (brows ? .42f : .45f) : 0f);
                material.SetFloat("_Skin", renderer.name == "body" ? 1f : 0f);
                material.SetFloat("_Gloss", renderer.name == "low-poly" ? .95f : renderer.name == "body" ? .22f : part != null && part.transparent ? .35f : .04f);
                if (renderer.name.StartsWith("teeth", StringComparison.Ordinal) || renderer.name.StartsWith("tongue", StringComparison.Ordinal))
                {
                    material.SetColor("_Tint", new Color(.62f, .55f, .5f));
                }

                Material[] slots = new Material[renderer.sharedMaterials.Length];
                for (int i = 0; i < slots.Length; i++)
                {
                    slots[i] = material;
                }

                renderer.sharedMaterials = slots;
                renderer.updateWhenOffscreen = true;
                _materials.Add(material);
                Mesh mesh = renderer.sharedMesh;
                for (int i = 0; i < mesh.blendShapeCount; i++)
                {
                    string shape = mesh.GetBlendShapeName(i);
                    shape = shape.Substring(shape.LastIndexOf('.') + 1);
                    List<Shape> list;
                    if (!_shapes.TryGetValue(shape, out list))
                    {
                        _shapes[shape] = list = new List<Shape>();
                        _weights[shape] = 0f;
                        _names.Add(shape);
                    }

                    list.Add(new Shape { Renderer = renderer, Index = i });
                }
            }

            foreach (Transform bone in GetComponentsInChildren<Transform>())
            {
                _bones[bone.name] = bone;
            }

            _seed = Mathf.Abs(key.GetHashCode() % 97);
        }

        private void Settle()
        {
            Vector3 forward = transform.forward;
            foreach (string side in new[] { "l", "r" })
            {
                Vector3 outward = _bones["upperarm_" + side].position - _bones["spine_03"].position;
                outward = Vector3.Project(outward, transform.right).normalized;
                Aim("upperarm_" + side, "lowerarm_" + side, Vector3.down + outward * .24f + forward * .16f);
                Aim("lowerarm_" + side, "hand_" + side, forward * .8f - outward * .66f + Vector3.down * .3f);
                Aim("hand_" + side, "middle_01_" + side, forward * .7f - outward * .8f + Vector3.down * .25f);
            }

            foreach (Transform bone in _bones.Values)
            {
                _rest[bone] = bone.localRotation;
            }
        }

        private void Aim(string bone, string child, Vector3 direction)
        {
            Transform joint = _bones[bone];
            joint.rotation = Quaternion.FromToRotation(_bones[child].position - joint.position, direction) * joint.rotation;
        }

        private void Turn(string bone, float pitch, float yaw, float roll)
        {
            Transform joint = _bones[bone];
            joint.localRotation = _rest[joint];
            joint.rotation = Quaternion.AngleAxis(pitch, transform.right) * Quaternion.AngleAxis(yaw, Vector3.up) * Quaternion.AngleAxis(roll, transform.forward) * joint.rotation;
        }

        private static float Drift(float seed, float speed)
        {
            return Mathf.PerlinNoise(seed, Time.time * speed) * 2f - 1f;
        }

        private void LateUpdate()
        {
            bool talking = _line != null && _voice != null && _voice.isPlaying;
            string mouth = "sil";
            string next = "sil";
            float blend = 0f;
            if (talking)
            {
                float clock = _voice.time;
                for (int i = 0; i < _line.cues.Length && _line.cues[i].t <= clock; i++)
                {
                    mouth = _line.cues[i].v;
                    bool last = i + 1 >= _line.cues.Length;
                    next = last ? "sil" : _line.cues[i + 1].v;
                    blend = last ? 0f : Mathf.InverseLerp(_line.cues[i].t, _line.cues[i + 1].t, clock);
                }
            }

            _emphasis = Mathf.Lerp(_emphasis, talking && mouth != "sil" ? 1f : 0f, Time.deltaTime * 4f);
            if (Time.time > _nextBlink)
            {
                _blinkStart = Time.time;
                _nextBlink = Time.time + UnityEngine.Random.Range(2.2f, 5.6f);
            }

            float blink = Mathf.Clamp01(1f - Mathf.Abs(Time.time - _blinkStart - .08f) / .08f);
            float glance = Mathf.Round(Drift(_seed + 40f, .35f) * 2f) * .09f;
            Dictionary<string, float> mood = Moods[Moods.ContainsKey(_mood) ? _mood : "neutral"];
            foreach (string name in _names)
            {
                float target;
                float speed;
                if (name.StartsWith("viseme_", StringComparison.Ordinal))
                {
                    string shape = name.Substring(7);
                    float strength = shape == "aa" || shape == "O" ? .62f : .78f;
                    target = shape == "sil" ? 0f : (shape == mouth ? strength * (1f - blend * .5f) : 0f) + (shape == next ? strength * blend * .5f : 0f);
                    speed = 22f;
                }
                else if (name.StartsWith("eyeBlink", StringComparison.Ordinal))
                {
                    target = blink;
                    speed = 60f;
                }
                else
                {
                    mood.TryGetValue(name, out target);
                    if (talking && name.StartsWith("mouth", StringComparison.Ordinal))
                    {
                        target *= .6f;
                    }

                    if (name == "eyeLookOutLeft" || name == "eyeLookInRight")
                    {
                        target = Mathf.Max(0f, glance);
                    }
                    else if (name == "eyeLookInLeft" || name == "eyeLookOutRight")
                    {
                        target = Mathf.Max(0f, -glance);
                    }

                    speed = 5f;
                }

                float weight = Mathf.Lerp(_weights[name], target, 1f - Mathf.Exp(-speed * Time.deltaTime));
                _weights[name] = weight;
                foreach (Shape shape in _shapes[name])
                {
                    shape.Renderer.SetBlendShapeWeight(shape.Index, weight * 100f);
                }
            }

            float breath = Mathf.Sin(Time.time * 1.45f + _seed);
            Turn("spine_02", Drift(_seed, .12f) * .8f, Drift(_seed + 5f, .10f) * 1.6f, Drift(_seed + 9f, .09f) * 1.1f);
            Turn("spine_03", -breath * .7f, 0f, 0f);
            Turn("neck_01", breath * .3f, Drift(_seed + 13f, .2f) * 2f, 0f);
            Turn("head", Drift(_seed + 21f, .7f) * (1f + _emphasis * 3.2f), Drift(_seed + 27f, .33f) * (2f + _emphasis * 3f), Drift(_seed + 33f, .4f) * (1.2f + _emphasis * 2.2f));
        }
    }
}
