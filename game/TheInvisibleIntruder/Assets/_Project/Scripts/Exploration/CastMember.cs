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
            public string normal;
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
            { "neutral", new Dictionary<string, float> { { "mouthSmileLeft", .14f }, { "mouthSmileRight", .12f }, { "browInnerUp", .28f } } },
            { "warm", new Dictionary<string, float> { { "mouthSmileLeft", .42f }, { "mouthSmileRight", .40f }, { "cheekSquintLeft", .25f }, { "cheekSquintRight", .25f }, { "browInnerUp", .15f } } },
            { "wry", new Dictionary<string, float> { { "mouthSmileLeft", .42f }, { "mouthSmileRight", .12f }, { "browOuterUpRight", .4f } } },
            { "worried", new Dictionary<string, float> { { "browInnerUp", .8f }, { "mouthFrownLeft", .18f }, { "mouthFrownRight", .18f } } },
            { "stern", new Dictionary<string, float> { { "browDownLeft", .45f }, { "browDownRight", .45f }, { "eyeSquintLeft", .25f }, { "eyeSquintRight", .25f } } },
            { "surprised", new Dictionary<string, float> { { "browOuterUpLeft", .6f }, { "browOuterUpRight", .6f }, { "browInnerUp", .4f }, { "eyeWideLeft", .5f }, { "eyeWideRight", .5f } } },
            { "afraid", new Dictionary<string, float> { { "browInnerUp", .85f }, { "eyeWideLeft", .55f }, { "eyeWideRight", .55f }, { "mouthStretchLeft", .22f }, { "mouthStretchRight", .22f } } }
        };

        /// <summary>How much further out a broad character's hands hang, in metres.</summary>
        private static readonly Dictionary<string, float> Builds = new Dictionary<string, float> { { "burt", .075f }, { "ned", .055f }, { "jim", .02f }, { "dave", .02f } };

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
        private float _gesture;
        private float _fright;
        private bool _gesturing;
        private float _seed;
        private Posture _posture;
        private float _girth;

        public Vector3 FacePosition { get { return _bones["head"].position + Vector3.up * .07f; } }

        public static CastMember Create(string key, Vector3 feet, Vector3 lookAt, Posture posture)
        {
            GameObject prefab = Resources.Load<GameObject>("Cast/" + key + "/" + key);
            if (prefab == null)
            {
                throw new InvalidOperationException("Missing cast member: " + key);
            }

            GameObject go = Instantiate(prefab);
            go.name = key;
            CastMember member = go.AddComponent<CastMember>();
            member._posture = posture;
            Builds.TryGetValue(key, out member._girth);
            member.Dress(key);
            member.Stand(feet, lookAt);
            member.Settle();
            if (posture == Posture.Standing)
            {
                member.CastShadow();
            }

            return member;
        }

        public void Stand(Vector3 feet, Vector3 lookAt)
        {
            Vector3 facing = lookAt - feet;
            facing.y = 0;
            transform.SetPositionAndRotation(feet, Quaternion.LookRotation(facing));
        }

        /// <summary>A soft pool of shade that ties the feet to the painted ground.</summary>
        private void CastShadow()
        {
            GameObject shade = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(shade.GetComponent<Collider>());
            shade.name = "Shade";
            shade.transform.SetParent(transform, false);
            shade.transform.localPosition = Vector3.up * .012f;
            shade.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            shade.transform.localScale = new Vector3(.95f, .72f, 1f);
            shade.GetComponent<MeshRenderer>().sharedMaterial = new Material(Resources.Load<Shader>("Shaders/Shade"));
        }

        public void Speak(SpokenLine line, AudioSource voice)
        {
            _line = line;
            _voice = voice;
            _mood = string.IsNullOrEmpty(line.mood) ? "neutral" : line.mood;
            _gesturing = _mood != "afraid" && line.duration > 3.4f;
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

                if (part != null && !string.IsNullOrEmpty(part.normal))
                {
                    material.SetTexture("_Relief", Resources.Load<Texture2D>("Cast/" + key + "/" + part.normal));
                    material.SetFloat("_ReliefStrength", part.transparent ? 1f : .8f);
                }

                bool brows = renderer.name.StartsWith("eye", StringComparison.Ordinal) || renderer.name.StartsWith("mindfront_eyebrow", StringComparison.Ordinal);
                material.SetFloat("_Cutoff", part != null && part.transparent ? (brows ? .42f : .3f) : 0f);
                material.SetFloat("_Skin", renderer.name == "body" ? 1f : 0f);
                material.SetFloat("_Gloss", renderer.name == "low-poly" ? .95f : renderer.name == "body" ? .22f : part != null && part.transparent ? .35f : .04f);
                if (renderer.name.StartsWith("teeth", StringComparison.Ordinal) || renderer.name.StartsWith("tongue", StringComparison.Ordinal))
                {
                    material.SetColor("_Tint", new Color(.62f, .55f, .5f));
                }

                if (renderer.name.StartsWith("mindfront_eyebrow", StringComparison.Ordinal))
                {
                    material.SetColor("_Tint", new Color(.42f, .29f, .16f));
                }

                if (renderer.name == "elvs_50s_updo")
                {
                    material.SetColor("_Tint", new Color(.50f, .42f, .42f));
                }

                if (renderer.name == "earrings")
                {
                    material.SetColor("_Tint", new Color(.80f, .56f, .20f));
                    material.SetFloat("_Gloss", 1f);
                }

                if (renderer.name == "low-poly" && key == "lena")
                {
                    material.SetColor("_Tint", new Color(.86f, 1f, .92f));
                }

                if (renderer.name == "barrette")
                {
                    material.SetColor("_Tint", new Color(.62f, .60f, .56f));
                    material.SetFloat("_Gloss", 1f);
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
            _bones["spine_01"].rotation = Quaternion.AngleAxis(-7f, Vector3.up) * Quaternion.AngleAxis(2.5f, transform.forward) * _bones["spine_01"].rotation;
            _bones["neck_01"].rotation = Quaternion.AngleAxis(5f, Vector3.up) * Quaternion.AngleAxis(-3f, transform.forward) * _bones["neck_01"].rotation;
            foreach (string side in new[] { "l", "r" })
            {
                foreach (string finger in new[] { "index", "middle", "ring", "pinky" })
                {
                    Curl(finger, side, side == "l" ? 7f : 17f);
                }
            }

            foreach (Transform bone in _bones.Values)
            {
                _rest[bone] = bone.localRotation;
            }

            PoseArms();
        }

        private Vector3 Outward(string side)
        {
            return Vector3.Project(_bones["upperarm_" + side].position - _bones["spine_03"].position, transform.right).normalized;
        }

        /// <summary>One hand rests on the counter. The other sits on the hip, gestures in speech, or goes to the chest in fright.</summary>
        private void PoseArms()
        {
            Vector3 forward = transform.forward;
            Vector3 feet = transform.position;
            Vector3 left = Outward("l");
            float board = _posture == Posture.Seated ? .80f - feet.y : 1.092f;
            if (_posture == Posture.Standing)
            {
                Reach("l", feet + left * (.285f + _girth) + forward * (.05f + Drift(_seed + 51f, .2f) * .02f) + Vector3.up * .83f, left * .5f - forward, Vector3.down + forward * .22f, -left);
            }
            else
            {
                Reach("l", feet + forward * .37f + left * (_posture == Posture.Seated ? .17f : .25f) + Vector3.up * board, left * .8f - forward * .5f + Vector3.down * .3f, forward - left * .45f + Vector3.down * .06f, Vector3.down);
            }

            Vector3 right = Outward("r");
            bool seated = _posture == Posture.Seated;
            Vector3 hip = seated ? feet + forward * .36f + right * .17f + Vector3.up * board : feet + right * (.185f + _girth) + Vector3.up * (1.045f + _girth * .8f) + forward * .015f;
            Vector3 open = feet + forward * (.27f + Drift(_seed + 61f, .8f) * .035f) + right * (.21f + Drift(_seed + 67f, .7f) * .05f) + Vector3.up * (1.17f + Drift(_seed + 71f, 1.1f) * .045f);
            Vector3 chest = _bones["spine_03"].position + forward * .17f + right * .04f + Vector3.up * .15f;
            if (seated)
            {
                open += Vector3.up * .13f + forward * .06f;
            }

            Vector3 restFingers = seated ? forward - right * .45f + Vector3.down * .06f : forward * .6f - right * .35f + Vector3.down * .5f;
            Vector3 restPalm = seated ? Vector3.down : -right - forward * .1f;
            float gesture = Mathf.SmoothStep(0f, 1f, _gesture);
            float fright = Mathf.SmoothStep(0f, 1f, _fright);
            Vector3 hand = Vector3.Lerp(Vector3.Lerp(hip, open, gesture), chest, fright) + forward * .07f * Mathf.Sin(fright * Mathf.PI);
            Vector3 fingers = Vector3.Slerp(Vector3.Slerp(restFingers, forward + right * .25f + Vector3.up * .15f, gesture), -right + Vector3.up * .35f + forward * .1f, fright);
            Vector3 palm = Vector3.Slerp(Vector3.Slerp(restPalm, -right * .8f + Vector3.up * .55f, gesture), -forward, fright);
            Reach("r", hand, right * Mathf.Lerp(1f, .45f, Mathf.Max(gesture, fright)) - forward * Mathf.Lerp(.55f, .3f, Mathf.Max(gesture, fright)) + Vector3.down * .9f * Mathf.Max(gesture, fright), fingers, palm);
        }

        /// <summary>Two-bone reach: places the wrist, bends the elbow toward a hint and turns the palm.</summary>
        private void Reach(string side, Vector3 wrist, Vector3 elbowHint, Vector3 fingers, Vector3 palm)
        {
            Transform upper = _bones["upperarm_" + side];
            Transform lower = _bones["lowerarm_" + side];
            Transform hand = _bones["hand_" + side];
            upper.localRotation = _rest[upper];
            lower.localRotation = _rest[lower];
            hand.localRotation = _rest[hand];
            float a = Vector3.Distance(upper.position, lower.position);
            float b = Vector3.Distance(lower.position, hand.position);
            Vector3 line = wrist - upper.position;
            float reach = Mathf.Min(line.magnitude, (a + b) * .985f);
            line.Normalize();
            float along = (a * a - b * b + reach * reach) / (2f * reach);
            Vector3 bend = Vector3.ProjectOnPlane(elbowHint, line).normalized;
            Vector3 elbow = upper.position + line * along + bend * Mathf.Sqrt(Mathf.Max(0f, a * a - along * along));
            Aim("upperarm_" + side, "lowerarm_" + side, elbow - upper.position);
            Aim("lowerarm_" + side, "hand_" + side, upper.position + line * reach - lower.position);

            Vector3 currentFingers = _bones["middle_01_" + side].position - hand.position;
            Quaternion turn = Quaternion.LookRotation(fingers, palm) * Quaternion.Inverse(Quaternion.LookRotation(currentFingers, Palm(side)));
            float angle;
            Vector3 axis;
            Vector3 forearm = (hand.position - lower.position).normalized;
            Quaternion twist = new Quaternion(forearm.x * Vector3.Dot(new Vector3(turn.x, turn.y, turn.z), forearm), forearm.y * Vector3.Dot(new Vector3(turn.x, turn.y, turn.z), forearm), forearm.z * Vector3.Dot(new Vector3(turn.x, turn.y, turn.z), forearm), turn.w).normalized;
            twist.ToAngleAxis(out angle, out axis);
            Quaternion wanted = turn * hand.rotation;
            lower.rotation = Quaternion.AngleAxis(Mathf.DeltaAngle(0f, angle) * .5f, axis) * lower.rotation;
            hand.rotation = wanted;
        }

        private Vector3 Palm(string side)
        {
            Vector3 wrist = _bones["hand_" + side].position;
            Vector3 normal = Vector3.Cross(_bones["middle_01_" + side].position - wrist, _bones["pinky_01_" + side].position - _bones["index_01_" + side].position);
            return Vector3.Dot(normal, _bones["thumb_03_" + side].position - wrist) < 0f ? -normal : normal;
        }

        private void Curl(string finger, string side, float degrees)
        {
            Vector3 along = _bones["middle_01_" + side].position - _bones["hand_" + side].position;
            Vector3 axis = Vector3.Cross(along, Palm(side));
            for (int joint = 1; joint <= 3; joint++)
            {
                Transform bone = _bones[finger + "_0" + joint + "_" + side];
                bone.rotation = Quaternion.AngleAxis(degrees, axis) * bone.rotation;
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
            _gesture = Mathf.MoveTowards(_gesture, talking && _gesturing && _voice.time < _line.duration - .9f ? 1f : 0f, Time.deltaTime * 1.5f);
            _fright = Mathf.MoveTowards(_fright, _mood == "afraid" ? 1f : 0f, Time.deltaTime * 1.3f);
            PoseArms();
            Turn("neck_01", breath * .3f, Drift(_seed + 13f, .2f) * 2f, 0f);
            Turn("head", Drift(_seed + 21f, .7f) * (1f + _emphasis * 3.2f), Drift(_seed + 27f, .33f) * (2f + _emphasis * 3f), Drift(_seed + 33f, .4f) * (1.2f + _emphasis * 2.2f));
        }
    }
}
