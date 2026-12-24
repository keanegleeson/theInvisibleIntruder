using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TheInvisibleIntruder.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>First-person exploration of a pre-rendered room, with real-time characters and spoken dialogue.</summary>
    public sealed class ExplorationRoot : MonoBehaviour
    {
        private const float WideView = 52f;
        private const float TalkView = 23f;

        private readonly HashSet<string> _known = new HashSet<string>();
        private readonly HashSet<string> _asked = new HashSet<string>();
        private readonly List<string> _notes = new List<string>();
        private readonly List<Hotspot> _hits = new List<Hotspot>();

        private Camera _camera;
        private Material _view;
        private Material _occluder;
        private CastMember _lena;
        private ExplorationHud _hud;
        private AudioSource _voice;
        private AudioSource _music;
        private AudioSource _ambience;
        private AudioSource _effects;
        private AudioSource _phone;
        private string _place = "door";
        private float _yaw;
        private float _pitch = -3f;
        private float _fade = 1f;
        private float _lamps = 1f;
        private bool _busy = true;
        private bool _choosing;
        private bool _ringing;
        private bool _skip;
        private Vector2 _pressedAt;
        private bool _dragged;

        private string Objective
        {
            get
            {
                if (_ringing) { return "The office telephone is ringing."; }
                if (_known.Contains("seven")) { return "Find out who took the key to Cabin 7."; }
                if (_known.Contains("keys") && _known.Contains("register")) { return "Ask Lena about Cabin 7."; }
                return _known.Contains("met_lena") ? "Look around the office, and ask Lena questions." : "Speak to Lena Hart at the counter.";
            }
        }

        private void Start()
        {
            Application.targetFrameRate = 60;
            QualitySettings.skinWeights = SkinWeights.FourBones;
            QualitySettings.antiAliasing = 4;
            Cursor.visible = false;
            Ui.Init();
            VoiceLibrary.Load("office");
            BuildCamera();
            BuildRoom();
            BuildHud();
            _voice = Source(1f, false);
            _effects = Source(.8f, false);
            _phone = Source(.75f, true);
            _phone.clip = Resources.Load<AudioClip>("Sound/sfx_ring");
            _music = Loop("music_pinegrove", .34f);
            _ambience = Loop("amb_office", .55f);
            Arrive("door");

            string[] arguments = Environment.GetCommandLineArgs();
            int tour = Array.IndexOf(arguments, "-tour");
            if (tour >= 0 && tour + 1 < arguments.Length)
            {
                StartCoroutine(Tour(arguments[tour + 1]));
            }
            else
            {
                StartCoroutine(Open());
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

        /// <summary>Fills everything above the bar with the view, in any window shape.</summary>
        private void FitWindow()
        {
            float scale = Mathf.Min(Screen.width / Ui.DesignWidth, Screen.height / Ui.DesignHeight);
            float bar = ExplorationHud.BarHeight * scale / Screen.height;
            _camera.rect = new Rect(0, bar, 1, 1 - bar);
        }

        private void BuildRoom()
        {
            Shader shader = Resources.Load<Shader>("Shaders/Panorama");
            _view = new Material(shader);
            _occluder = new Material(shader) { renderQueue = 2000 };
            _occluder.SetFloat("_ZWrite", 1f);
            Block("View", new Bounds(Vector3.zero, Vector3.one * 100f), _view);
            foreach (Bounds bounds in OfficeContent.Occluders)
            {
                Block("Occluder", bounds, _occluder);
            }

            _lena = CastMember.Create("lena", OfficeContent.LenaFeet, OfficeContent.Viewpoints["counter"]);
        }

        private static void Block(string name, Bounds bounds, Material material)
        {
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
            _hud = new ExplorationHud(canvas.GetComponent<RectTransform>(), ToggleJournal, Application.Quit);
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

        private AudioSource Loop(string clip, float volume)
        {
            AudioSource source = Source(volume, true);
            source.clip = Resources.Load<AudioClip>("Sound/" + clip);
            source.Play();
            return source;
        }

        private void Play(string clip)
        {
            _effects.PlayOneShot(Resources.Load<AudioClip>("Sound/" + clip));
        }

        private void Update()
        {
            FitWindow();
            _music.volume = Mathf.MoveTowards(_music.volume, _ringing || _lamps < 1f ? 0f : _voice.isPlaying ? .17f : .34f, Time.deltaTime * .3f);
            float flicker = .10f + (Mathf.PerlinNoise(Time.time * 5.5f, 3f) - .5f) * .34f + (Mathf.PerlinNoise(Time.time * 13f, 8f) - .5f) * .12f;
            Vector3 fire = new Vector3(2.4f, .45f, .35f) - _camera.transform.position;
            foreach (Material material in new[] { _view, _occluder })
            {
                material.SetVector("_FireDirection", new Vector4(fire.x, fire.y, fire.z, flicker));
                material.SetFloat("_Brightness", _lamps);
            }

            _lena.SetBrightness(_lamps);
            LightCast(flicker);
            HandleInput();
            _camera.transform.rotation = Quaternion.Euler(-_pitch, _yaw, 0f);
        }

        private static void LightCast(float flicker)
        {
            Shader.SetGlobalVectorArray("_RoomLampPosition", new[] { new Vector4(-.15f, 2.12f, 1.35f), new Vector4(-3.3f, 1.65f, .2f), new Vector4(0f, 2.48f, -.4f), new Vector4(1.15f, 2.6f, 2.75f) });
            Shader.SetGlobalVectorArray("_RoomLampColour", new[] { new Vector4(1.7f, 1.15f, .70f), new Vector4(5.4f, 3.5f, 2.3f), new Vector4(1.7f, 1.2f, .78f), new Vector4(.95f, .62f, .36f) });
            Shader.SetGlobalVector("_RoomAmbientTop", new Vector4(.12f, .088f, .062f));
            Shader.SetGlobalVector("_RoomAmbientBottom", new Vector4(.075f + flicker * .1f, .043f + flicker * .04f, .027f));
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

            if (_hud.CloseUpOpen || _hud.JournalOpen)
            {
                _hud.SetPointer(overBar ? PointerKind.Default : PointerKind.Back);
                if (clicked && !overBar && !_voice.isPlaying && !_busy)
                {
                    _hud.CloseModal();
                    Play("sfx_paper");
                }

                return;
            }

            if (_busy || _choosing)
            {
                _hud.SetPointer(PointerKind.Default);
                return;
            }

            Look(mouse, keyboard, point);
            Hotspot target = overBar ? null : Pick(point);
            _hud.SetPointer(target == null ? PointerKind.Default : target.Pointer);
            if (clicked && target != null)
            {
                StartCoroutine(Use(target));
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

        private Hotspot Pick(Vector2 point)
        {
            Ray ray = _camera.ScreenPointToRay(point);
            Bounds body = new Bounds(OfficeContent.LenaFeet + Vector3.up * 1.38f, new Vector3(.55f, .75f, .4f));
            if ((_place == "door" || _place == "counter") && body.IntersectRay(ray))
            {
                return new Hotspot { Id = "lena", Pointer = PointerKind.Talk, WalkTo = _place == "counter" ? null : "counter" };
            }

            foreach (Hotspot hotspot in OfficeContent.Hotspots)
            {
                if (hotspot.From == _place && hotspot.Area.IntersectRay(ray))
                {
                    return hotspot;
                }
            }

            return null;
        }

        // ------------------------------------------------------------------ ACTIONS

        private IEnumerator Open()
        {
            _hud.SetFade(1f, "Pine Grove Camp\n<size=26>Lake Sevanee, August 1969</size>");
            yield return new WaitForSeconds(2.6f);
            yield return Fade(0f, 1.6f, "Pine Grove Camp\n<size=26>Lake Sevanee, August 1969</size>");
            _busy = false;
        }

        private IEnumerator Use(Hotspot hotspot)
        {
            _busy = true;
            if (!string.IsNullOrEmpty(hotspot.WalkTo))
            {
                yield return Walk(hotspot.WalkTo);
            }
            else if (hotspot.Id == "lena")
            {
                yield return Converse();
            }
            else if (hotspot.Id == "phone" && _ringing)
            {
                yield return AnswerPhone();
            }
            else
            {
                yield return Examine(hotspot);
            }

            _busy = false;
        }

        private IEnumerator Examine(Hotspot hotspot)
        {
            if (!string.IsNullOrEmpty(hotspot.Sound))
            {
                Play(hotspot.Sound);
            }

            if (!string.IsNullOrEmpty(hotspot.CloseUp))
            {
                _hud.OpenCloseUp(hotspot.CloseUp);
            }

            bool deduced = _known.Contains("deduced");
            Learn(hotspot.Id);
            if (!string.IsNullOrEmpty(hotspot.Line))
            {
                yield return Say(hotspot.Line);
            }

            if (!deduced && _known.Contains("keys") && _known.Contains("register"))
            {
                _known.Add("deduced");
                Play("sting_discovery");
                yield return Say(OfficeContent.DeductionLine);
            }

            _hud.ClearWords();
        }

        private void Learn(string id)
        {
            string note;
            if (_known.Add(id) && OfficeContent.JournalNotes.TryGetValue(id, out note))
            {
                _notes.Add(note);
            }
        }

        private IEnumerator Walk(string place)
        {
            Play("sfx_steps");
            Vector3 from = _camera.transform.position;
            Vector3 heading = (OfficeContent.Viewpoints[place] - from).normalized;
            for (float t = 0; t < 1f; t += Time.deltaTime / .45f)
            {
                _camera.fieldOfView = Mathf.Lerp(WideView, WideView * .74f, t * t);
                _yaw = Mathf.LerpAngle(_yaw, Mathf.Atan2(heading.x, heading.z) * Mathf.Rad2Deg, Time.deltaTime * 3f);
                SetFade(t);
                yield return null;
            }

            Arrive(place);
            _camera.fieldOfView = WideView;
            yield return Fade(0f, .4f, null);
            if (place == "counter" && !_known.Contains("met_lena"))
            {
                yield return Converse();
            }
        }

        private void Arrive(string place)
        {
            _place = place;
            _camera.transform.position = OfficeContent.Viewpoints[place];
            Texture2D texture = Resources.Load<Texture2D>("Rooms/office_" + place);
            _view.mainTexture = texture;
            _occluder.mainTexture = texture;
        }

        private IEnumerator Converse()
        {
            yield return Focus(_lena.FacePosition + Vector3.down * .10f, TalkView);
            if (_known.Add("met_lena"))
            {
                yield return SayAll(OfficeContent.Greeting);
            }
            else
            {
                yield return SayAll(new[] { OfficeContent.ReturnLine });
            }

            bool leaving = false;
            while (!leaving)
            {
                Question picked = null;
                List<Question> available = new List<Question>();
                foreach (Question question in OfficeContent.Questions)
                {
                    if (question.Requires == null || Array.TrueForAll(question.Requires, _known.Contains))
                    {
                        available.Add(question);
                    }
                }

                _hud.ShowQuestions(available, _asked, q => { picked = q; _choosing = false; }, () => { leaving = true; _choosing = false; });
                _choosing = true;
                yield return new WaitWhile(() => _choosing);
                Play("sfx_click");
                if (picked == null)
                {
                    continue;
                }

                _asked.Add(picked.Id);
                yield return SayAll(picked.Lines);
                bool first = !_known.Contains(picked.Id);
                Learn(picked.Id);
                if (first && picked.Id == OfficeContent.KeyQuestion)
                {
                    Play("sting_discovery");
                    leaving = true;
                    _ringing = true;
                }
            }

            if (_ringing)
            {
                yield return new WaitForSeconds(2.2f);
                _phone.Play();
            }
            else
            {
                yield return SayAll(OfficeContent.Goodbye);
            }

            _hud.ClearWords();
            yield return Focus(OfficeContent.LenaFeet + Vector3.up * 1.4f, WideView);
        }

        private IEnumerator AnswerPhone()
        {
            _phone.Stop();
            Play("sfx_click");
            yield return Focus(new Vector3(1.25f, 1.7f, 3f), 24f);
            yield return SayAll(OfficeContent.PhoneCall);
            Play("sfx_click");
            for (int i = 0; i < 5; i++)
            {
                _lamps = i % 2 == 0 ? .25f : .8f;
                yield return new WaitForSeconds(.09f + i * .02f);
            }

            _lamps = 0f;
            _hud.ClearWords();
            yield return new WaitForSeconds(1.6f);
            yield return Fade(1f, 1.2f, "End of the office preview\n<size=26>Click Quit to close</size>");
            yield return new WaitWhile(() => true);
        }

        private IEnumerator SayAll(string[] lines)
        {
            foreach (string id in lines)
            {
                yield return Say(id);
            }
        }

        private IEnumerator Say(string id)
        {
            SpokenLine line = VoiceLibrary.Get(id);
            _voice.clip = VoiceLibrary.Clip(id);
            _hud.ShowLine(line);
            _skip = false;
            _voice.Play();
            if (line.speaker == "Lena Hart")
            {
                _lena.Speak(line, _voice);
            }
            else
            {
                _lena.Listen();
            }

            float end = Time.time + line.duration;
            yield return new WaitUntil(() => _skip || Time.time >= end);
            _voice.Stop();
            _skip = false;
            _lena.Listen();
            yield return new WaitForSeconds(.3f);
        }

        private IEnumerator Focus(Vector3 target, float fieldOfView)
        {
            Vector3 heading = (target - _camera.transform.position).normalized;
            float yaw = Mathf.Atan2(heading.x, heading.z) * Mathf.Rad2Deg;
            float pitch = Mathf.Asin(heading.y) * Mathf.Rad2Deg;
            float fromYaw = _yaw;
            float fromPitch = _pitch;
            float fromView = _camera.fieldOfView;
            for (float t = 0; t < 1f; t += Time.deltaTime / .8f)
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

        private void SetFade(float amount, string caption = null)
        {
            _fade = Mathf.Clamp01(amount);
            _hud.SetFade(_fade, caption);
        }

        private IEnumerator Fade(float target, float seconds, string caption)
        {
            float start = _fade;
            for (float t = 0; t < 1f; t += Time.deltaTime / seconds)
            {
                SetFade(Mathf.Lerp(start, target, t), caption);
                yield return null;
            }

            SetFade(target, caption);
        }

        private void ToggleJournal()
        {
            if (_hud.JournalOpen)
            {
                _hud.CloseModal();
            }
            else if (!_busy && !_hud.CloseUpOpen)
            {
                _hud.OpenJournal(_notes, Objective);
            }

            Play("sfx_paper");
        }

        // ------------------------------------------------------------------ SELF-RUNNING CHECK

        /// <summary>Plays the scene through its real code paths and saves screenshots. Run with: -tour folder</summary>
        private IEnumerator Tour(string folder)
        {
            Directory.CreateDirectory(folder);
            SetFade(0f);
            yield return new WaitForSeconds(3f);
            yield return Shot(folder, "01_door");
            _yaw = -75f;
            yield return Shot(folder, "02_door_west");
            _yaw = 0f;
            StartCoroutine(Use(Array.Find(OfficeContent.Hotspots, h => h.Id == "to_counter")));
            yield return new WaitUntil(() => _voice.isPlaying);
            yield return new WaitForSeconds(1.1f);
            yield return Shot(folder, "03_lena_speaks");
            yield return new WaitForSeconds(1.7f);
            yield return Shot(folder, "04_lena_speaks");
            yield return SkipUntilChoice();
            yield return Shot(folder, "05_questions");
            Press("I'll take a look around.");
            yield return SkipUntilFree();
            yield return Shot(folder, "06_counter");
            foreach (string id in new[] { "keys", "register" })
            {
                StartCoroutine(Use(Array.Find(OfficeContent.Hotspots, h => h.Id == id)));
                yield return new WaitForSeconds(.6f);
                yield return Shot(folder, "07_" + id);
                yield return SkipUntilFree();
                _hud.CloseModal();
            }

            ToggleJournal();
            yield return Shot(folder, "08_journal");
            _hud.CloseModal();
            StartCoroutine(Use(new Hotspot { Id = "lena" }));
            yield return SkipUntilChoice();
            yield return Shot(folder, "09_new_question");
            Press("Cabin Seven is closed for repairs. So where's the key?");
            yield return new WaitUntil(() => _voice.isPlaying && _voice.clip.name == "lena_seven_2" || SkipNow());
            yield return new WaitForSeconds(1.2f);
            yield return Shot(folder, "10_lena_afraid");
            yield return SkipUntilFree();
            StartCoroutine(Use(Array.Find(OfficeContent.Hotspots, h => h.Id == "to_stove")));
            yield return new WaitForSeconds(1.6f);
            _yaw = 35f;
            yield return Shot(folder, "11_stove");
            StartCoroutine(Use(Array.Find(OfficeContent.Hotspots, h => h.Id == "to_shelf" && h.From == "stove")));
            yield return SkipUntilFree();
            _yaw = 90f;
            _pitch = -14f;
            yield return Shot(folder, "11_shelf");
            foreach (Hotspot book in Array.FindAll(OfficeContent.Hotspots, h => h.CloseUp != null && h.From == "shelf"))
            {
                StartCoroutine(Use(book));
                yield return new WaitForSeconds(.6f);
                yield return Shot(folder, "11_" + book.Id);
                yield return SkipUntilFree();
                _hud.CloseModal();
            }

            ToggleJournal();
            yield return Shot(folder, "11_journal_full");
            _hud.CloseModal();
            _pitch = -3f;
            StartCoroutine(Use(Array.Find(OfficeContent.Hotspots, h => h.Id == "to_stove" && h.From == "shelf")));
            yield return SkipUntilFree();
            StartCoroutine(Use(Array.Find(OfficeContent.Hotspots, h => h.Id == "to_counter" && h.From == "stove")));
            yield return SkipUntilFree();
            StartCoroutine(Use(Array.Find(OfficeContent.Hotspots, h => h.Id == "phone")));
            yield return new WaitUntil(() => _voice.isPlaying);
            yield return Shot(folder, "12_phone_call");
            yield return new WaitUntil(() => _fade >= 1f || SkipNow());
            yield return Shot(folder, "13_end");
            Debug.Log("[Tour] TOUR_OK notes=" + _notes.Count + " ringing=" + _ringing);
            Application.Quit();
        }

        private bool SkipNow()
        {
            _skip = _voice.isPlaying;
            return false;
        }

        private IEnumerator SkipUntilChoice()
        {
            yield return new WaitUntil(() => _choosing || SkipNow());
            yield return null;
        }

        private IEnumerator SkipUntilFree()
        {
            yield return new WaitUntil(() => !_busy || SkipNow());
        }

        private static void Press(string label)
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

        private static IEnumerator Shot(string folder, string name)
        {
            yield return null;
            yield return new WaitForEndOfFrame();
            Texture2D image = ScreenCapture.CaptureScreenshotAsTexture();
            File.WriteAllBytes(Path.Combine(folder, name + ".png"), image.EncodeToPNG());
            Destroy(image);
        }
    }
}
