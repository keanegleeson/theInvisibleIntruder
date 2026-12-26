using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TheInvisibleIntruder.Core;
using TheInvisibleIntruder.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>First-person exploration of pre-rendered rooms, with real-time characters and spoken dialogue. Chapters supply the story.</summary>
    public sealed class ExplorationRoot : MonoBehaviour
    {
        [Serializable]
        private sealed class Progress
        {
            public string chapter;
            public string place;
            public List<string> known;
            public List<string> asked;
            public List<string> notes;
        }

        private const string PhoneId = "phone";
        private const float WideView = 52f;
        private const float TalkView = 23f;
        public static readonly string[] HintLabels = { "Call Hannah. (A gentle nudge)", "Call Dad. (A straight answer)", "Never mind." };

        private readonly HashSet<string> _asked = new HashSet<string>();
        private readonly List<string> _notes = new List<string>();
        private readonly Dictionary<string, CastMember> _cast = new Dictionary<string, CastMember>();
        private readonly Dictionary<GameObject, string> _blocks = new Dictionary<GameObject, string>();

        private Chapter _chapter;
        private Camera _camera;
        private Material _view;
        private Material _occluder;
        private AudioSource _voice;
        private AudioSource _music;
        private AudioSource _ambience;
        private AudioSource _effects;
        private AudioSource _phone;
        private string _place = "";
        private float _yaw;
        private float _pitch = -3f;
        private float _shake;
        private float _fade = 1f;
        private bool _choosing;
        private bool _scene;
        private bool _skip;
        private bool _touring;
        private Vector2 _pressedAt;
        private bool _dragged;

        public HashSet<string> Known { get; private set; }
        public ExplorationHud Hud { get; private set; }
        public PuzzlePanel Puzzle { get; private set; }
        public float Lamps { get; set; }
        public bool LeaveTalk { get; set; }
        public bool Hush { get; set; }

        /// <summary>Fades out the music and the weather so that a quiet sound can be heard.</summary>
        public bool Listening { get; set; }
        public string Place { get { return _place; } }
        public bool Busy { get; private set; }
        public bool Solving { get { return Puzzle != null; } }
        public bool InMenu { get; private set; }
        public bool Speaking { get { return _voice.isPlaying; } }
        public string SpokenId { get; private set; }

        private static string SavePath
        {
            get { return Path.Combine(SaveService.SaveDirectory, "tour.json"); }
        }

        private void Start()
        {
            Application.targetFrameRate = 60;
            QualitySettings.skinWeights = SkinWeights.FourBones;
            QualitySettings.antiAliasing = 4;
            Cursor.visible = false;
            Known = new HashSet<string>();
            Lamps = 1f;
            Busy = true;
            Ui.Init();
            VoiceLibrary.Load("office");
            VoiceLibrary.Load("tent");
            VoiceLibrary.Load("barn");
            VoiceLibrary.Load("inn");
            VoiceLibrary.Load("finale");
            VoiceLibrary.Load("hints");
            BuildCamera();
            Shader shader = Resources.Load<Shader>("Shaders/Panorama");
            _view = new Material(shader);
            _occluder = new Material(shader) { renderQueue = 2000 };
            _occluder.SetFloat("_ZWrite", 1f);
            Block("View", new Bounds(Vector3.zero, Vector3.one * 100f), BlockShape.Box, _view);
            BuildHud();
            _voice = Source(1f, false);
            _effects = Source(.8f, false);
            _phone = Source(.75f, true);
            _phone.clip = Resources.Load<AudioClip>("Sound/sfx_ring");
            _music = Source(0f, true);
            _ambience = Source(.55f, true);

            string[] arguments = Environment.GetCommandLineArgs();
            int tour = Array.IndexOf(arguments, "-tour");
            if (tour >= 0 && tour + 1 < arguments.Length)
            {
                StartCoroutine(Tour(arguments[tour + 1]));
            }
            else
            {
                ShowMenu();
            }
        }

        private void BuildCamera()
        {
            _camera = Camera.main;
            _camera.orthographic = false;
            _camera.fieldOfView = WideView;
            _camera.nearClipPlane = .05f;
            _camera.farClipPlane = 200f;
            _camera.allowMSAA = true;
            FitWindow();

            Camera backdrop = new GameObject("Backdrop").AddComponent<Camera>();
            backdrop.clearFlags = CameraClearFlags.SolidColor;
            backdrop.backgroundColor = Color.black;
            backdrop.cullingMask = 0;
            backdrop.depth = _camera.depth - 1;
        }

        /// <summary>Fills everything above the bar with the view, in any window shape. The menu uses the whole window.</summary>
        private void FitWindow()
        {
            float scale = Mathf.Min(Screen.width / Ui.DesignWidth, Screen.height / Ui.DesignHeight);
            float bar = InMenu ? 0f : ExplorationHud.BarHeight * scale / Screen.height;
            _camera.rect = new Rect(0, bar, 1, 1 - bar);
        }

        private static GameObject Block(string name, Bounds bounds, BlockShape shape, Material material)
        {
            if (shape != BlockShape.Box)
            {
                GameObject solid = GameObject.CreatePrimitive(shape == BlockShape.Cylinder ? PrimitiveType.Cylinder : PrimitiveType.Sphere);
                solid.name = name;
                Destroy(solid.GetComponent<Collider>());
                solid.transform.position = bounds.center;
                solid.transform.localScale = Vector3.Scale(bounds.size, shape == BlockShape.Cylinder ? new Vector3(1f, .5f, 1f) : Vector3.one);
                solid.GetComponent<MeshRenderer>().sharedMaterial = material;
                return solid;
            }

            GameObject go = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
            Vector3[] corners = new Vector3[8];
            for (int i = 0; i < 8; i++)
            {
                corners[i] = bounds.center + Vector3.Scale(bounds.extents, new Vector3((i & 1) * 2 - 1, (i >> 1 & 1) * 2 - 1, (i >> 2 & 1) * 2 - 1));
            }

            Mesh mesh = new Mesh { vertices = corners, triangles = new[] { 0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6, 0, 1, 4, 1, 5, 4, 2, 6, 3, 3, 6, 7, 0, 4, 2, 2, 4, 6, 1, 3, 5, 3, 7, 5 } };
            mesh.RecalculateBounds();
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            go.GetComponent<MeshRenderer>().sharedMaterial = material;
            return go;
        }

        private void BuildHud()
        {
            GameObject canvas = new GameObject("Hud", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(Ui.DesignWidth, Ui.DesignHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            GameObject events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            Hud = new ExplorationHud(canvas.GetComponent<RectTransform>(), ToggleJournal, CallHome, LeaveToMenu);
        }

        private AudioSource Source(float volume, bool loop)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
            source.volume = volume;
            source.loop = loop;
            return source;
        }

        private static void SwapLoop(AudioSource source, string clip)
        {
            if (source.clip != null && source.clip.name == clip)
            {
                return;
            }

            float time = source.clip != null ? source.time : 0f;
            source.clip = Resources.Load<AudioClip>("Sound/" + clip);
            source.time = time < source.clip.length ? time : 0f;
            source.Play();
        }

        public void Play(string clip)
        {
            _effects.PlayOneShot(Resources.Load<AudioClip>("Sound/" + clip));
        }

        public void PlayLater(string clip, float seconds)
        {
            StartCoroutine(PlayAfter(clip, seconds));
        }

        private IEnumerator PlayAfter(string clip, float seconds)
        {
            yield return new WaitForSeconds(seconds);
            Play(clip);
        }

        public void Ring(bool on)
        {
            if (on && !_phone.isPlaying)
            {
                _phone.Play();
            }
            else if (!on)
            {
                _phone.Stop();
            }
        }

        private void Update()
        {
            FitWindow();
            float loud = Hush || Listening || _phone.isPlaying || Lamps <= 0f || _chapter == null ? 0f : _voice.isPlaying ? .17f : .34f;
            _music.volume = Mathf.MoveTowards(_music.volume, loud, Time.deltaTime * .3f);
            _ambience.volume = Mathf.MoveTowards(_ambience.volume, Listening ? .03f : .55f, Time.deltaTime * .8f);
            _phone.volume = _voice.isPlaying ? .18f : .75f;
            if (_chapter != null)
            {
                LightRoom(_chapter.Light(_place));
            }

            if (InMenu)
            {
                _yaw += Time.deltaTime * 1.1f;
                Hud.SetPointer(PointerKind.Default);
            }
            else
            {
                HandleInput();
            }

            Vector3 jolt = _shake * new Vector3(Mathf.PerlinNoise(Time.time * 17f, 1f) - .5f, Mathf.PerlinNoise(Time.time * 19f, 5f) - .5f, (Mathf.PerlinNoise(Time.time * 11f, 9f) - .5f) * .6f);
            _camera.transform.rotation = Quaternion.Euler(-_pitch + jolt.x, _yaw + jolt.y, jolt.z);
        }

        private void LightRoom(RoomLight light)
        {
            float flicker = .10f + (Mathf.PerlinNoise(Time.time * 5.5f, 3f) - .5f) * .34f + (Mathf.PerlinNoise(Time.time * 13f, 8f) - .5f) * .12f;
            Vector3 fire = light.Fire - _camera.transform.position;
            foreach (Material material in new[] { _view, _occluder })
            {
                material.SetVector("_FireDirection", new Vector4(fire.x, fire.y, fire.z, flicker * light.Flicker));
                material.SetFloat("_Brightness", Lamps);
            }

            foreach (CastMember member in _cast.Values)
            {
                member.SetBrightness(Lamps);
            }

            Shader.SetGlobalVectorArray("_RoomLampPosition", light.Positions);
            Shader.SetGlobalVectorArray("_RoomLampColour", light.Colours);
            Shader.SetGlobalVector("_RoomAmbientTop", light.AmbientTop);
            Shader.SetGlobalVector("_RoomAmbientBottom", light.AmbientBottom + new Vector4(.1f, .04f, 0f) * flicker * light.Flicker);
        }

        // ------------------------------------------------------------------ CHAPTERS

        public void ShowMenu()
        {
            StopAllCoroutines();
            Ring(false);
            _voice.Stop();
            Forget();
            Mount(new TentChapter());
            foreach (CastMember member in _cast.Values)
            {
                member.gameObject.SetActive(false);
            }

            Hush = Listening = _scene = _choosing = false;
            Puzzle = null;
            Busy = true;
            InMenu = true;
            Lamps = .8f;
            _shake = 0f;
            _camera.fieldOfView = WideView;
            Turn(-6f, 7f);
            SetFade(0f);
            Hud.CloseModal();
            Hud.ClearWords();
            Progress saved = Load();
            Hud.ShowMenu(saved != null ? (Action)(() => Resume(saved)) : null, () => Begin(new OfficeChapter()), () => Begin(new TentChapter()), () => Begin(new BarnChapter()), () => Begin(new InnChapter()), () => Begin(new FinaleChapter()), Application.Quit);
        }

        private void LeaveToMenu()
        {
            Play("sfx_click");
            if (!Solving)
            {
                ShowMenu();
            }
        }

        private void Forget()
        {
            Known.Clear();
            _asked.Clear();
            _notes.Clear();
        }

        public void Begin(Chapter chapter)
        {
            StopAllCoroutines();
            List<string> carried = Known.Where(k => k.StartsWith("ned_", StringComparison.Ordinal)).ToList();
            Forget();
            Known.UnionWith(carried);
            StartCoroutine(Open(chapter, chapter.StartPlace, chapter.StartYaw));
        }

        private void Resume(Progress saved)
        {
            StopAllCoroutines();
            Forget();
            Known.UnionWith(saved.known);
            _asked.UnionWith(saved.asked);
            _notes.AddRange(saved.notes);
            Chapter chapter = saved.chapter == "finale" ? new FinaleChapter() : saved.chapter == "inn" ? new InnChapter() : saved.chapter == "barn" ? new BarnChapter() : saved.chapter == "tent" ? (Chapter)new TentChapter() : new OfficeChapter();
            StartCoroutine(Open(chapter, saved.place, 0f));
        }

        private IEnumerator Open(Chapter chapter, string place, float yaw)
        {
            string caption = chapter.Title + "\n<size=26>" + chapter.Subtitle + "</size>";
            Busy = true;
            SetFade(1f, caption);
            yield return null;
            InMenu = false;
            Hud.HideMenu();
            Lamps = 1f;
            Hush = Listening = _scene = _choosing = false;
            Mount(chapter, place);
            Turn(yaw, -3f);
            yield return new WaitForSeconds(_touring ? .5f : 2.6f);
            yield return Fade(0f, _touring ? .3f : 1.6f, caption);
            Save();
            yield return chapter.Arrived(place);
            Busy = false;
        }

        private void Mount(Chapter chapter, string place = null)
        {
            foreach (GameObject block in _blocks.Keys)
            {
                Destroy(block);
            }

            foreach (CastMember member in _cast.Values)
            {
                Destroy(member.gameObject);
            }

            _blocks.Clear();
            _cast.Clear();
            _chapter = chapter;
            chapter.Attach(this);
            foreach (Occluder occluder in chapter.Occluders)
            {
                _blocks[Block("Occluder", occluder.Area, occluder.Shape, _occluder)] = occluder.Set;
            }

            foreach (Performer performer in chapter.Cast)
            {
                _cast[performer.Key] = CastMember.Create(performer.Key, performer.Feet, performer.LooksAt, performer.Posture);
            }

            Arrive(place ?? chapter.StartPlace);
        }

        private void Save()
        {
            if (_touring || Known.Contains("finished"))
            {
                return;
            }

            try
            {
                Directory.CreateDirectory(SaveService.SaveDirectory);
                Progress progress = new Progress { chapter = _chapter.Key, place = _place, known = new List<string>(Known), asked = new List<string>(_asked), notes = _notes };
                File.WriteAllText(SavePath, JsonUtility.ToJson(progress));
            }
            catch (IOException exception)
            {
                Debug.LogWarning("Could not save: " + exception.Message);
            }
        }

        private static Progress Load()
        {
            try
            {
                Progress saved = File.Exists(SavePath) ? JsonUtility.FromJson<Progress>(File.ReadAllText(SavePath)) : null;
                return saved == null || string.IsNullOrEmpty(saved.place) ? null : saved;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("Could not read the save: " + exception.Message);
                return null;
            }
        }

        // ------------------------------------------------------------------ INPUT

        private void HandleInput()
        {
            Mouse mouse = Mouse.current;
            Keyboard keyboard = Keyboard.current;
            if (mouse == null)
            {
                return;
            }

            Vector2 point = mouse.position.ReadValue();
            bool clicked = false;
            if (mouse.leftButton.wasPressedThisFrame)
            {
                _pressedAt = point;
                _dragged = false;
            }
            else if (mouse.leftButton.isPressed && Vector2.Distance(point, _pressedAt) > 9f)
            {
                _dragged = true;
            }
            else if (mouse.leftButton.wasReleasedThisFrame)
            {
                clicked = !_dragged;
            }

            bool overBar = point.y < _camera.pixelRect.yMin;
            if (_voice.isPlaying && (clicked && !overBar || keyboard != null && keyboard.spaceKey.wasPressedThisFrame))
            {
                _skip = true;
            }

            if (Solving)
            {
                if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                {
                    Puzzle.Leave();
                }

                Hud.SetPointer(PointerKind.Default);
                return;
            }

            if (Hud.CloseUpOpen || Hud.JournalOpen)
            {
                Hud.SetPointer(overBar ? PointerKind.Default : PointerKind.Back);
                if (clicked && !overBar && !_voice.isPlaying && !Busy)
                {
                    Hud.CloseModal();
                    Play("sfx_paper");
                }

                return;
            }

            if (Busy || _choosing)
            {
                Hud.SetPointer(PointerKind.Default);
                return;
            }

            Look(mouse, keyboard, point);
            Performer person = null;
            Hotspot target = overBar ? null : Pick(_camera.ScreenPointToRay(point), out person);
            Hud.SetPointer(person != null ? PointerKind.Talk : target == null ? PointerKind.Default : target.Pointer);
            if (clicked && person != null)
            {
                StartCoroutine(Run(Talk(person)));
            }
            else if (clicked && target != null)
            {
                StartCoroutine(Run(Use(target)));
            }
        }

        private void Look(Mouse mouse, Keyboard keyboard, Vector2 point)
        {
            if (mouse.leftButton.isPressed && _dragged)
            {
                Vector2 delta = mouse.delta.ReadValue() * (_camera.fieldOfView / _camera.pixelHeight);
                _yaw -= delta.x;
                _pitch -= delta.y;
            }
            else if (keyboard != null && Application.isFocused)
            {
                float turn = (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed ? 1f : 0f);
                float x = point.x / Screen.width;
                if (turn == 0f && x >= 0f && x <= 1f && point.y > _camera.pixelRect.yMin)
                {
                    turn = Mathf.InverseLerp(.93f, 1f, x) - Mathf.InverseLerp(.07f, 0f, x);
                }

                float tilt = (keyboard.upArrowKey.isPressed || keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.downArrowKey.isPressed || keyboard.sKey.isPressed ? 1f : 0f);
                _yaw += turn * 70f * Time.deltaTime;
                _pitch += tilt * 45f * Time.deltaTime;
            }

            _pitch = Mathf.Clamp(_pitch, -48f, 40f);
        }

        /// <summary>The nearest person or thing under the pointer. Things listed first win ties between themselves.</summary>
        private Hotspot Pick(Ray ray, out Performer person)
        {
            person = null;
            foreach (Performer performer in _chapter.Cast)
            {
                float floor = performer.Posture == Posture.Standing ? .1f : 1.0f;
                Bounds body = new Bounds(_chapter.Feet(performer) + Vector3.up * (floor + 1.76f) / 2f, new Vector3(.5f, 1.76f - floor, .4f));
                if (Visible(performer) && body.IntersectRay(ray))
                {
                    person = performer;
                    return null;
                }
            }

            return Array.Find(_chapter.Hotspots, h => h.From == _place && _chapter.Available(h) && h.Area.IntersectRay(ray));
        }

        private bool Visible(Performer performer)
        {
            return Array.IndexOf(performer.Places, _place) >= 0 && _chapter.Present(performer);
        }

        // ------------------------------------------------------------------ ACTIONS

        private IEnumerator Run(IEnumerator action)
        {
            Busy = true;
            yield return action;
            Busy = false;
            Save();
        }

        private IEnumerator Talk(Performer performer)
        {
            if (_place != performer.TalkFrom)
            {
                yield return Walk(performer.TalkFrom, false);
            }

            yield return Converse(performer);
        }

        private IEnumerator Use(Hotspot hotspot)
        {
            IEnumerator special = _chapter.Use(hotspot);
            if (special != null)
            {
                yield return special;
            }
            else if (hotspot.Id == PhoneId)
            {
                yield return Telephone(hotspot);
            }
            else if (!string.IsNullOrEmpty(hotspot.WalkTo))
            {
                yield return Walk(hotspot.WalkTo, true);
            }
            else
            {
                yield return Examine(hotspot);
            }
        }

        private IEnumerator Examine(Hotspot hotspot)
        {
            if (!string.IsNullOrEmpty(hotspot.Sound))
            {
                Play(hotspot.Sound);
            }

            if (!string.IsNullOrEmpty(hotspot.CloseUp))
            {
                Hud.OpenCloseUp(hotspot.CloseUp);
            }

            Learn(hotspot.Id);
            if (!string.IsNullOrEmpty(hotspot.Line))
            {
                yield return Say(hotspot.Line);
            }

            yield return _chapter.Looked(hotspot.Id);
            Hud.ClearWords();
        }

        public void Learn(string id)
        {
            string note;
            if (Known.Add(id) && _chapter.Notes.TryGetValue(id, out note))
            {
                _notes.Add(note);
            }
        }

        private IEnumerator Walk(string place, bool story)
        {
            Play(_chapter.Steps(_place, place));
            Vector3 heading = _chapter.Viewpoints[place] - _camera.transform.position;
            bool newSet = _chapter.Set(place) != _chapter.Set(_place);
            for (float t = 0; t < 1f; t += Time.deltaTime / .45f)
            {
                _camera.fieldOfView = Mathf.Lerp(WideView, WideView * .74f, t * t);
                if (!newSet)
                {
                    _yaw = Mathf.LerpAngle(_yaw, Mathf.Atan2(heading.x, heading.z) * Mathf.Rad2Deg, Time.deltaTime * 3f);
                }

                SetFade(t);
                yield return null;
            }

            if (newSet)
            {
                Turn(_chapter.Facing(_place, place), -4f);
            }

            Arrive(place);
            _camera.fieldOfView = WideView;
            yield return Fade(0f, .4f, null);
            if (story)
            {
                yield return _chapter.Arrived(place);
            }
        }

        /// <summary>Walks to a place as part of a story beat, then runs what happens there.</summary>
        public IEnumerator Climb(string place)
        {
            yield return Walk(place, true);
        }

        public void Turn(float yaw, float pitch)
        {
            _yaw = yaw;
            _pitch = pitch;
        }

        public void Arrive(string place)
        {
            _place = place;
            _camera.fieldOfView = WideView;
            _camera.transform.position = _chapter.Viewpoints[place];
            Texture2D texture = Resources.Load<Texture2D>("Rooms/" + _chapter.Key + "_" + _chapter.View(place));
            _view.mainTexture = texture;
            _occluder.mainTexture = texture;
            foreach (KeyValuePair<GameObject, string> block in _blocks)
            {
                block.Key.SetActive(block.Value == _chapter.Set(place));
            }

            foreach (Performer performer in _chapter.Cast)
            {
                CastMember member = _cast[performer.Key];
                member.gameObject.SetActive(Visible(performer));
                member.Stand(_chapter.Feet(performer), performer.LooksAt);
            }

            SwapLoop(_music, _chapter.Music(place));
            SwapLoop(_ambience, _chapter.Ambience(place));
        }

        public IEnumerator Converse(Performer performer)
        {
            CastMember member = _cast[performer.Key];
            LeaveTalk = false;
            _scene = true;
            yield return Focus(member.FacePosition + Vector3.down * .10f, Mathf.Min(TalkView, CloseView(member.FacePosition)), .8f);
            if (Known.Add("met_" + performer.Key) && performer.Greeting != null)
            {
                yield return SayAll(performer.Greeting);
            }
            else
            {
                yield return Say(performer.ReturnLine);
            }

            while (!LeaveTalk)
            {
                List<Question> available = new List<Question>(Array.FindAll(performer.Questions, q => q.Requires == null || Array.TrueForAll(q.Requires, Known.Contains)));
                Question picked = null;
                Hud.ShowQuestions(available, _asked, q => { picked = q; _choosing = false; }, () => { _choosing = false; });
                _choosing = true;
                yield return new WaitWhile(() => _choosing);
                Play("sfx_click");
                if (picked == null)
                {
                    break;
                }

                if (_asked.Add(picked.Id) || !picked.Puzzle)
                {
                    yield return SayAll(picked.Lines);
                }

                Learn(picked.Id);
                yield return _chapter.Answered(picked.Id);
            }

            if (!_chapter.SkipsGoodbye())
            {
                yield return SayAll(performer.Goodbye);
            }

            yield return _chapter.TalkEnded();
            Hud.ClearWords();
            _scene = false;
            LeaveTalk = false;
            if (_fade < 1f)
            {
                yield return Release();
            }
        }

        /// <summary>Lets the camera swing between speakers during a scripted scene.</summary>
        public void Scene(bool on)
        {
            _scene = on;
        }

        /// <summary>Returns to the wide view after a close conversation.</summary>
        public IEnumerator Release()
        {
            yield return Glide(_yaw, Mathf.Max(_pitch, -8f), WideView, .7f);
        }

        public IEnumerator Choose(string[] options, Action<int> chosen)
        {
            int picked = -1;
            Hud.ShowChoices(options, i => { picked = i; _choosing = false; });
            _choosing = true;
            yield return new WaitWhile(() => _choosing);
            Play("sfx_click");
            Hud.ClearWords();
            chosen(picked);
        }

        /// <summary>Opens a puzzle and waits until it is solved or put down.</summary>
        public IEnumerator Solve(Func<Action, PuzzlePanel> open)
        {
            bool done = false;
            Play("sfx_paper");
            Puzzle = open(() => done = true);
            yield return new WaitUntil(() => done);
            Puzzle = null;
            Hud.CloseModal();
        }

        public IEnumerator SayAll(string[] lines)
        {
            foreach (string id in lines)
            {
                yield return Say(id);
            }
        }

        public IEnumerator Say(string id)
        {
            SpokenLine line = VoiceLibrary.Get(id);
            Performer speaker = Array.Find(_chapter.Cast, p => Array.IndexOf(p.Speakers, line.speaker) >= 0 && Visible(p));
            if (_scene && speaker != null)
            {
                Vector3 face = _cast[speaker.Key].FacePosition + Vector3.down * .10f;
                Vector3 heading = (face - _camera.transform.position).normalized;
                if (Vector3.Angle(_camera.transform.forward, heading) > 4f || _camera.fieldOfView > TalkView + 6f)
                {
                    yield return Focus(face, CloseView(face), .55f);
                }
            }

            _voice.clip = VoiceLibrary.Clip(id);
            Hud.ShowLine(line);
            SpokenId = id;
            _skip = false;
            _voice.Play();
            foreach (KeyValuePair<string, CastMember> member in _cast)
            {
                if (speaker != null && member.Key == speaker.Key)
                {
                    member.Value.Speak(line, _voice);
                }
                else
                {
                    member.Value.Listen();
                }
            }

            float end = Time.time + line.duration;
            yield return new WaitUntil(() => _skip || Time.time >= end);
            _voice.Stop();
            _skip = false;
            SpokenId = null;
            if (speaker != null)
            {
                _cast[speaker.Key].Listen();
            }

            yield return new WaitForSeconds(_touring ? .02f : .3f);
        }

        private float CloseView(Vector3 face)
        {
            return Mathf.Clamp(2f * Mathf.Atan(.47f / Vector3.Distance(face, _camera.transform.position)) * Mathf.Rad2Deg, 15f, 30f);
        }

        public IEnumerator Focus(Vector3 target, float fieldOfView, float seconds)
        {
            Vector3 heading = (target - _camera.transform.position).normalized;
            yield return Glide(Mathf.Atan2(heading.x, heading.z) * Mathf.Rad2Deg, Mathf.Asin(heading.y) * Mathf.Rad2Deg, fieldOfView, seconds);
        }

        private IEnumerator Glide(float yaw, float pitch, float fieldOfView, float seconds)
        {
            float fromYaw = _yaw;
            float fromPitch = _pitch;
            float fromView = _camera.fieldOfView;
            for (float t = 0; t < 1f; t += Time.deltaTime / seconds)
            {
                float s = Mathf.SmoothStep(0, 1, t);
                _yaw = Mathf.LerpAngle(fromYaw, yaw, s);
                _pitch = Mathf.Lerp(fromPitch, pitch, s);
                _camera.fieldOfView = Mathf.Lerp(fromView, fieldOfView, s);
                yield return null;
            }

            _yaw = yaw;
            _pitch = pitch;
            _camera.fieldOfView = fieldOfView;
        }

        public IEnumerator Dim(float target, float seconds)
        {
            float start = Lamps;
            for (float t = 0; t < 1f; t += Time.deltaTime / seconds)
            {
                Lamps = Mathf.Lerp(start, target, t);
                yield return null;
            }

            Lamps = target;
        }

        /// <summary>Shakes the view, building and dying away, as the great pipe sounds.</summary>
        public IEnumerator Tremble(float seconds, float degrees)
        {
            for (float t = 0; t < seconds; t += Time.deltaTime)
            {
                _shake = degrees * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / seconds));
                yield return null;
            }

            _shake = 0f;
        }

        public void StopTremble(Coroutine tremor)
        {
            if (tremor != null)
            {
                StopCoroutine(tremor);
            }

            _shake = 0f;
        }

        private void SetFade(float amount, string caption = null)
        {
            _fade = Mathf.Clamp01(amount);
            Hud.SetFade(_fade, caption);
        }

        public IEnumerator Fade(float target, float seconds, string caption)
        {
            float start = _fade;
            for (float t = 0; t < 1f; t += Time.deltaTime / seconds)
            {
                SetFade(Mathf.Lerp(start, target, t), caption);
                yield return null;
            }

            SetFade(target, caption);
        }

        /// <summary>Shows words on black until clicked or timed out.</summary>
        public IEnumerator Card(string caption, float seconds)
        {
            SetFade(1f, caption);
            yield return new WaitForSeconds(_touring ? .5f : seconds);
        }

        public void ToggleJournal()
        {
            if (_chapter == null || InMenu || Solving)
            {
                return;
            }

            if (Hud.JournalOpen)
            {
                Hud.CloseModal();
            }
            else if (!Busy && !Hud.CloseUpOpen)
            {
                Hud.OpenJournal(_chapter.Title, _notes, _chapter.Objective);
            }

            Play("sfx_paper");
        }

        // ------------------------------------------------------------------ CALLING HOME

        /// <summary>Walks Nancy to the nearest telephone and back again. Hannah gives a nudge, and her father gives the answer.</summary>
        public void CallHome()
        {
            if (_chapter == null || InMenu || Solving || Busy || Hud.CloseUpOpen || Hud.JournalOpen)
            {
                return;
            }

            Play("sfx_click");
            Hotspot phone = Array.Find(_chapter.Hotspots, h => h.Id == PhoneId && _chapter.Available(h));
            if (phone == null || _chapter.HintKey == null && !_chapter.PhoneRinging)
            {
                Hud.ShowNote(_chapter.QuietHint);
                return;
            }

            StartCoroutine(Run(GoAndCall(phone)));
        }

        private IEnumerator GoAndCall(Hotspot phone)
        {
            string from = _place;
            float yaw = _yaw;
            float pitch = _pitch;
            if (from != phone.From)
            {
                yield return Walk(phone.From, false);
            }

            yield return Focus(phone.Area.center, WideView * .7f, .7f);
            yield return Use(phone);
            _camera.fieldOfView = WideView;
            if (from != phone.From)
            {
                yield return Walk(from, false);
            }

            Turn(yaw, pitch);
        }

        private IEnumerator Telephone(Hotspot phone)
        {
            if (_chapter.HintKey == null)
            {
                Hud.ShowNote(_chapter.QuietHint);
                yield break;
            }

            Hud.OpenCloseUp(phone.CloseUp);
            yield return Call();
            Hud.CloseModal();
        }

        private IEnumerator Call()
        {
            int choice = -1;
            yield return Choose(HintLabels, i => choice = i);
            if (choice == 2)
            {
                yield break;
            }

            string name = choice == 0 ? "hannah" : "carson";
            Play("sfx_dial");
            yield return new WaitForSeconds(_touring ? .2f : 3.9f);
            yield return Say(name + (Known.Add("called_" + name) ? "_hi_1" : "_hi_2"));
            yield return Say(name + "_" + _chapter.HintKey);
            yield return Say(name + "_bye");
            Play("sfx_click");
            Hud.ClearWords();
        }

        // ------------------------------------------------------------------ SELF-RUNNING CHECK

        /// <summary>Plays the chapters through their real code paths and saves screenshots. Run with: -tour folder</summary>
        private IEnumerator Tour(string folder)
        {
            _touring = true;
            Directory.CreateDirectory(folder);
            string[] arguments = Environment.GetCommandLineArgs();
            Chapter first = Array.IndexOf(arguments, "-finale") >= 0 ? new FinaleChapter() : Array.IndexOf(arguments, "-inn") >= 0 ? new InnChapter() : Array.IndexOf(arguments, "-barn") >= 0 ? new BarnChapter() : Array.IndexOf(arguments, "-tent") >= 0 ? (Chapter)new TentChapter() : new OfficeChapter();
            gameObject.AddComponent<TourGuide>().Lead(this, first, folder);
            yield break;
        }

        public Chapter Current { get { return _chapter; } }

        public int NoteCount { get { return _notes.Count; } }

        /// <summary>Uses a hotspot or talks to a person as a click would.</summary>
        public IEnumerator Do(string id)
        {
            Performer performer = Array.Find(_chapter.Cast, p => p.Key == id);
            Hotspot hotspot = Array.Find(_chapter.Hotspots, h => h.Id == id && h.From == _place && _chapter.Available(h));
            if (performer == null && hotspot == null)
            {
                Debug.LogError("[Tour] Nothing called " + id + " at " + _place);
                yield break;
            }

            StartCoroutine(Run(performer != null ? Talk(performer) : Use(hotspot)));
            yield return null;
        }

        public bool SkipNow()
        {
            _skip = _voice.isPlaying;
            return false;
        }

        public IEnumerator UntilChoice()
        {
            yield return new WaitUntil(() => _choosing || SkipNow());
            yield return null;
        }

        public IEnumerator UntilFree()
        {
            yield return new WaitUntil(() => !Busy || SkipNow());
        }

        public void Press(string label)
        {
            foreach (Button button in FindObjectsByType<Button>())
            {
                Text text = button.GetComponentInChildren<Text>();
                if (text != null && text.text == label)
                {
                    button.onClick.Invoke();
                    return;
                }
            }

            Debug.LogError("[Tour] No button labelled: " + label);
        }

        public IEnumerator Shot(string folder, string name)
        {
            yield return null;
            yield return new WaitForEndOfFrame();
            Texture2D image = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(folder, name + ".png"), image.EncodeToPNG());
            Destroy(image);
        }
    }

    /// <summary>Drives the self-running check from outside the root, so chapter changes cannot stop it.</summary>
    public sealed class TourGuide : MonoBehaviour
    {
        public void Lead(ExplorationRoot root, Chapter first, string folder)
        {
            StartCoroutine(Guide(root, first, folder));
        }

        private static IEnumerator Guide(ExplorationRoot root, Chapter first, string folder)
        {
            yield return null;
            root.Begin(first);
            yield return new WaitUntil(() => root.Current == first && !root.InMenu);
            yield return first.Tour(folder);
            if (first is OfficeChapter)
            {
                int notes = root.NoteCount;
                yield return new WaitUntil(() => root.Current is TentChapter || root.SkipNow());
                Debug.Log("[Tour] OFFICE_OK notes=" + notes);
                first = root.Current;
                yield return first.Tour(folder);
            }

            if (first is TentChapter)
            {
                yield return new WaitUntil(() => root.Current is BarnChapter && !root.InMenu || root.SkipNow());
                Debug.Log("[Tour] TENT_OK");
                first = root.Current;
                yield return first.Tour(folder);
            }

            if (first is BarnChapter)
            {
                yield return new WaitUntil(() => root.Current is InnChapter && !root.InMenu || root.SkipNow());
                Debug.Log("[Tour] BARN_OK");
                first = root.Current;
                yield return first.Tour(folder);
            }

            if (first is InnChapter)
            {
                yield return new WaitUntil(() => root.Current is FinaleChapter && !root.InMenu || root.SkipNow());
                Debug.Log("[Tour] INN_OK");
                yield return root.Current.Tour(folder);
            }

            Debug.Log("[Tour] TOUR_OK");
            Application.Quit();
        }
    }
}
