using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>The Red Barn: hoofprints that aren't, a ghost painted on glass, and the ten seconds when nobody watched Ned.</summary>
    public sealed class BarnChapter : Chapter
    {
        private const string Share = "There's a card with your name on it. Stay where I can see you.";
        private const string Hide = "Just stay by the car. I'll explain it all later.";
        private static readonly Vector3 InnLight = BarnContent.Room(94.5f, -56.2f, 38f);

        private static readonly RoomLight YardLamps = new RoomLight
        {
            Positions = new[] { new Vector4(-2.35f, 3.3f, -.9f), new Vector4(2.35f, 3.3f, -.9f), new Vector4(1.6f, 3.9f, -9.5f), new Vector4(8f, 9f, -12f) },
            Colours = new[] { new Vector4(5.2f, 3.5f, 1.9f), new Vector4(5.2f, 3.5f, 1.9f), new Vector4(17f, 12.4f, 8.6f), new Vector4(18f, 22f, 30f) },
            AmbientTop = new Vector4(.085f, .098f, .130f),
            AmbientBottom = new Vector4(.060f, .052f, .046f),
            Fire = new Vector3(-6.2f, 1.05f, -5.6f),
            Flicker = .3f
        };

        private static readonly RoomLight BarnLamps = new RoomLight
        {
            Positions = new[] { new Vector4(3.4f, 1.1f, 8.3f), new Vector4(0f, 3.4f, 7.6f), new Vector4(-2f, 3.5f, 8.8f), new Vector4(1f, 3.2f, 5.9f) },
            Colours = new[] { new Vector4(2.0f, 1.25f, .65f), new Vector4(4.4f, 3.1f, 1.95f), new Vector4(2.4f, 1.7f, 1.05f), new Vector4(5.4f, 3.9f, 2.6f) },
            AmbientTop = new Vector4(.10f, .074f, .050f),
            AmbientBottom = new Vector4(.070f, .046f, .028f),
            Fire = new Vector3(3.75f, .5f, 10.65f),
            Flicker = .6f
        };

        private readonly Performer _ned = new Performer
        {
            Key = "ned", Speakers = new[] { "Ned Nickerson" }, Feet = BarnContent.NedFeet, LooksAt = BarnContent.Viewpoints["yard"], Posture = Posture.Standing,
            Places = new[] { "yard" }, TalkFrom = "yard", ReturnLine = "ned_again", Goodbye = new[] { "ned_bye" }, Questions = BarnContent.NedQuestions
        };

        private readonly Performer _dave = new Performer
        {
            Key = "dave", Speakers = new[] { "Dave Evans" }, Feet = BarnContent.DaveFeet, LooksAt = BarnContent.Viewpoints["yard"], Posture = Posture.Standing,
            Places = new[] { "yard" }, TalkFrom = "yard", Greeting = BarnContent.DaveArrival, ReturnLine = "dave_again", Goodbye = new[] { "dave_bye" }, Questions = BarnContent.DaveQuestions
        };

        private readonly Performer _burt = new Performer
        {
            Key = "burt", Speakers = new[] { "Burt Eddleton" }, Feet = BarnContent.BurtFeet, LooksAt = BarnContent.Viewpoints["floor"], Posture = Posture.Standing,
            Places = new[] { "floor" }, TalkFrom = "floor", Greeting = BarnContent.BurtArrival, ReturnLine = "burt_again", Goodbye = new[] { "burt_bye" }, Questions = BarnContent.BurtQuestions
        };

        private Performer[] _players;

        public override string Key { get { return "barn"; } }
        public override string Title { get { return "The Red Barn"; } }
        public override string Subtitle { get { return "Later the same night"; } }
        public override string StartPlace { get { return "yard"; } }
        public override float StartYaw { get { return -4f; } }
        public override Dictionary<string, Vector3> Viewpoints { get { return BarnContent.Viewpoints; } }
        public override Hotspot[] Hotspots { get { return BarnContent.Hotspots; } }
        public override Occluder[] Occluders { get { return BarnContent.Occluders; } }
        public override Performer[] Cast { get { return _players ?? (_players = new[] { _ned, _dave, _burt }); } }
        public override Dictionary<string, string> Notes { get { return BarnContent.JournalNotes; } }

        private bool Taken { get { return Knows("taken"); } }
        private bool Below { get { return Knows("below") && !Knows("escaped"); } }

        public override string Objective
        {
            get
            {
                if (Below) { return "Find a way out of the cellar."; }
                if (Taken) { return "Find out what happened to Ned."; }
                if (KnowsAll("lantern", "schedule")) { return "Go down and tell Ned how the ghost is done."; }
                if (KnowsAll("tracked", "timed")) { return Knows("saw_loft") ? "Find out how the ghost horse works." : "Climb up to the loft and find that window."; }
                if (Knows("tracked")) { return "Read the guest book in the barn. Who saw the horse, and where?"; }
                return Knows("met_ned") ? "Ask Dave about the hoofprints in the yard." : "Talk to Ned.";
            }
        }

        public override string HintKey
        {
            get
            {
                if (Taken) { return Knows("below") ? null : "b_gone"; }
                if (!Knows("met_ned")) { return "b_meet"; }
                if (!Knows("tracked")) { return "b_tracks"; }
                if (!Knows("timed")) { return "b_times"; }
                return KnowsAll("lantern", "schedule") ? "b_plan" : Knows("saw_loft") ? "b_lantern" : "b_loft";
            }
        }

        public override string QuietHint
        {
            get { return Below ? "No telephone down here. All right, think. If I fill the five and pour it into the three, what's left over?" : base.QuietHint; }
        }

        public override string Set(string place)
        {
            return place;
        }

        public override string View(string place)
        {
            return place == "yard" && Taken ? "yard2" : place;
        }

        public override float Facing(string from, string to)
        {
            return to == "loft" ? 180f : to == "yard" ? -8f : 0f;
        }

        public override string Music(string place)
        {
            return place == "cellar" ? "music_cellar" : place == "loft" || Taken ? "music_loft" : "music_barn";
        }

        public override string Ambience(string place)
        {
            return place == "cellar" ? "amb_cellar" : place == "yard" ? "amb_yard" : "amb_barn";
        }

        public override string Steps(string from, string to)
        {
            return from == "loft" || to == "loft" ? "sfx_ladder" : "sfx_steps";
        }

        public override RoomLight Light(string place)
        {
            return place == "yard" ? YardLamps : BarnLamps;
        }

        public override Vector3 Feet(Performer performer)
        {
            return performer == _burt && Taken ? BarnContent.BurtYardFeet : performer.Feet;
        }

        public override bool Present(Performer performer)
        {
            return performer == _ned ? !Taken || Knows("escaped") : true;
        }

        public override bool Available(Hotspot hotspot)
        {
            switch (hotspot.Id)
            {
                case "flashlight": return Taken;
                case "drag": return Taken;
                case "enter": return !Taken;
                default: return true;
            }
        }

        public override IEnumerator Arrived(string place)
        {
            Rewrite();
            if (place == "loft")
            {
                Root.Known.Add("saw_loft");
            }
            else if (place == "yard" && !Knows("met_ned"))
            {
                List<string> greeting = new List<string>(BarnContent.Meeting);
                if (Knows("ned_told")) { greeting.Add("ned_hi_told"); }
                if (Knows("ned_waits")) { greeting.Add("ned_hi_waits"); }
                greeting.Add("ned_hi_2");
                _ned.Greeting = greeting.ToArray();
                yield return Root.Converse(_ned);
            }
        }

        /// <summary>Once Ned is gone, nobody makes jokes. Dave and Burt wait together in the yard.</summary>
        private void Rewrite()
        {
            if (!Taken)
            {
                return;
            }

            _burt.Places = new[] { "yard" };
            _burt.TalkFrom = "yard";
            _burt.LooksAt = BarnContent.Viewpoints["yard"];
            _dave.ReturnLine = BarnContent.Gone[0];
            _burt.ReturnLine = BarnContent.Gone[1];
            _dave.Questions = _burt.Questions = new Question[0];
            _dave.Goodbye = _burt.Goodbye = new string[0];
            _dave.Greeting = _burt.Greeting = null;
        }

        public override IEnumerator Use(Hotspot hotspot)
        {
            switch (hotspot.Id)
            {
                case "ladder": return KnowsAll("tracked", "timed") ? null : TooSoon();
                case "guestbook": return ReadBook();
                case "lantern": return WorkLantern();
                case "lift":
                case "pails": return WorkLift();
                default: return null;
            }
        }

        public override IEnumerator Looked(string id)
        {
            if (Taken && KnowsAll("flashlight", "drag") && Root.Known.Add("below"))
            {
                yield return Wake();
            }
        }

        public override bool SkipsGoodbye()
        {
            return Taken;
        }

        public override IEnumerator Answered(string question)
        {
            if (question == "d_tracks" && !Knows("tracked"))
            {
                Root.Hud.ClearWords();
                bool solved = false;
                yield return Root.Solve(done => new TracksPanel(Root.Hud, Root.Play, () => { solved = true; done(); }, done));
                if (!solved)
                {
                    yield break;
                }

                Root.Learn("tracked");
                Root.Play("sting_discovery");
                yield return Root.Say("dave_tracks_done");
            }
            else if (question == "n_plan")
            {
                int choice = -1;
                yield return Root.Choose(new[] { Share, Hide }, i => choice = i);
                Root.Known.Add(choice == 0 ? "ned_shared" : "ned_hid");
                yield return Root.SayAll(choice == 0 ? BarnContent.SharePlan : BarnContent.HidePlan);
                Root.LeaveTalk = true;
                yield return RunTheHorse();
            }
        }

        private IEnumerator TooSoon()
        {
            yield return Root.Say("look_ladder_no");
            Root.Hud.ClearWords();
        }

        private IEnumerator ReadBook()
        {
            if (Root.Known.Add("saw_book"))
            {
                Root.Play("sfx_paper");
                Root.Hud.OpenCloseUp("guestbook");
                yield return Root.Say("look_guestbook");
            }

            Root.Hud.ClearWords();
            bool solved = false;
            yield return Root.Solve(done => new GridPanel(Root.Hud, Root.Play, BarnContent.Sightings, () => { solved = true; done(); }, done));
            if (solved && !Knows("timed"))
            {
                Root.Learn("timed");
                Root.Play("sting_discovery");
                yield return Root.Say("times_done");
            }

            Root.Hud.ClearWords();
        }

        private IEnumerator WorkLantern()
        {
            if (Root.Known.Add("saw_lantern"))
            {
                yield return Root.Say("look_lantern");
            }

            Root.Hud.ClearWords();
            bool solved = false;
            yield return Root.Solve(done => new LanternPanel(Root.Hud, Root.Play, () => { solved = true; done(); }, done));
            if (!solved)
            {
                yield break;
            }

            Root.Turn(180f, -7f);
            GameObject ghost = Ghost();
            Root.Play("sfx_slide");
            yield return Glow(ghost, 0f, 1f, 1.2f);
            if (!Knows("lantern"))
            {
                Root.Learn("lantern");
                Root.Play("sting_discovery");
                yield return Root.Say("lantern_done");
            }

            yield return Glow(ghost, 1f, 0f, .7f);
            Object.Destroy(ghost);
            if (!Knows("schedule"))
            {
                yield return Root.Focus(BarnContent.Room(-1.65f, 1.93f, 4.98f), 24f, 1.2f);
                Root.Play("sfx_paper");
                Root.Hud.OpenCloseUp("schedule");
                Root.Learn("schedule");
                yield return Root.Say("look_schedule");
                Root.Hud.CloseModal();
                yield return Root.Release();
            }

            Root.Hud.ClearWords();
        }

        /// <summary>The slide's picture on the milk house wall. It is mirrored so the horse faces the pond as seen from the loft.</summary>
        private static GameObject Ghost()
        {
            GameObject ghost = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(ghost.GetComponent<Collider>());
            ghost.name = "GhostHorse";
            ghost.transform.position = BarnContent.Room(-1f, -16.9f, 1.95f);
            ghost.transform.localScale = new Vector3(-5.5f, 4.1f, 1f);
            Material material = new Material(Resources.Load<Shader>("Shaders/Ghost"));
            material.mainTexture = Resources.Load<Texture2D>("Rooms/ghost_horse");
            material.SetFloat("_Strength", 0f);
            ghost.GetComponent<MeshRenderer>().sharedMaterial = material;
            return ghost;
        }

        private static IEnumerator Glow(GameObject ghost, float from, float to, float seconds)
        {
            Material material = ghost.GetComponent<MeshRenderer>().sharedMaterial;
            for (float t = 0; t < 1f; t += Time.deltaTime / seconds)
            {
                material.SetFloat("_Strength", Mathf.Lerp(from, to, t) * (.9f + .1f * Mathf.PerlinNoise(Time.time * 14f, 1f)));
                yield return null;
            }

            material.SetFloat("_Strength", to);
        }

        private static IEnumerator Gallop(GameObject ghost, float seconds)
        {
            for (float t = 0; ghost != null && t < seconds; t += Time.deltaTime)
            {
                float stride = t * 2.1f * Mathf.PI;
                ghost.transform.position = BarnContent.Room(Mathf.Lerp(-5.4f, 3.4f, Mathf.PingPong(t / 7f, 1f)), -16.9f, 1.95f + .16f * Mathf.Abs(Mathf.Sin(stride)));
                ghost.transform.rotation = Quaternion.Euler(0f, 0f, 3.5f * Mathf.Sin(stride * 2f));
                yield return null;
            }
        }

        private IEnumerator RunTheHorse()
        {
            Root.Hud.ClearWords();
            yield return Root.Fade(1f, .8f, null);
            Root.Play("sfx_ladder");
            Root.Arrive("loft");
            Root.Turn(180f, -7f);
            Root.Hush = true;
            Root.Scene(false);
            yield return new WaitForSeconds(1f);
            yield return Root.Fade(0f, .8f, null);
            GameObject ghost = Ghost();
            ghost.transform.position = BarnContent.Room(-5.4f, -16.9f, 1.95f);
            yield return Glow(ghost, 0f, 1f, .5f);
            Root.Play("sfx_hooves");
            Root.StartCoroutine(Gallop(ghost, 60f));
            yield return Root.Say("nancy_show_1");
            yield return Root.SayAll(BarnContent.Show);
            yield return new WaitForSeconds(.8f);
            yield return Glow(ghost, 1f, 0f, .25f);
            Object.Destroy(ghost);
            Root.Hud.ClearWords();
            yield return Root.Dim(.5f, .8f);
            yield return Root.Focus(BarnContent.Room(-4f, 3f, 4.7f), 34f, 1.5f);
            yield return Root.SayAll(BarnContent.VoiceInWall);
            Root.Play("sting_discovery");
            yield return Root.Say("nancy_show_2");
            Root.Hud.ClearWords();
            yield return Root.Fade(1f, .5f, null);
            Root.Play("sfx_ladder");
            Root.Learn("taken");
            Rewrite();
            Root.Arrive("yard");
            Root.Turn(-24f, -12f);
            Root.Lamps = 1f;
            Root.Hush = false;
            yield return new WaitForSeconds(1f);
            yield return Root.Fade(0f, .7f, null);
            Root.Scene(true);
            yield return Root.SayAll(BarnContent.Gone);
            Root.Known.Add("met_dave");
            Root.Known.Add("met_burt");
            Root.Hud.ClearWords();
            yield return Root.Focus(BarnContent.Room(-1.45f, -5.25f, .1f), 40f, 1f);
        }

        private IEnumerator Wake()
        {
            Root.Hud.ClearWords();
            yield return Root.Fade(1f, 1f, null);
            yield return Root.Card("Meanwhile, somewhere underneath", 3f);
            Root.Arrive("cellar");
            Root.Turn(-70f, -14f);
            Root.Lamps = .15f;
            Root.StartCoroutine(Root.Dim(1f, 5f));
            yield return Root.Fade(0f, 1.8f, null);
            yield return Root.Say(BarnContent.Waking[0]);
            yield return Root.Focus(BarnContent.Room(.2f, 2.4f, 1.2f), 52f, 2f);
            yield return Root.Say(BarnContent.Waking[1]);
            Root.Hud.ClearWords();
        }

        private IEnumerator WorkLift()
        {
            if (Root.Known.Add("saw_lift"))
            {
                yield return Root.Say("ned_look_lift");
            }

            Root.Hud.ClearWords();
            bool solved = false;
            yield return Root.Solve(done => new PailPanel(Root.Hud, Root.Play, () => { solved = true; done(); }, done));
            if (!solved)
            {
                yield break;
            }

            Root.Turn(0f, -2f);
            Root.Play("sfx_lift");
            Root.StartCoroutine(Root.Tremble(5f, .35f));
            yield return new WaitForSeconds(1.4f);
            yield return Root.Say("ned_lift_done");
            Root.Hud.ClearWords();
            yield return Root.Fade(1f, 1.2f, null);
            Root.Known.Add("escaped");
            yield return new WaitForSeconds(1f);
            yield return Reunite();
        }

        private IEnumerator Reunite()
        {
            Root.Arrive("yard");
            Root.Turn(-20f, -4f);
            Root.Scene(true);
            yield return Root.Fade(0f, 1f, null);
            yield return Root.SayAll(BarnContent.Reunion);
            yield return Root.Say(Knows("ned_shared") ? "ned_r_told" : "ned_r_hid");
            yield return Root.SayAll(BarnContent.Quarrel);
            Root.Hud.ClearWords();
            Root.Scene(false);
            yield return Root.Focus(InnLight, 26f, 3f);
            yield return new WaitForSeconds(3f);
            yield return Root.Fade(1f, 1.6f, null);
            Root.Begin(new InnChapter());
        }

        public override IEnumerator Tour(string folder)
        {
            yield return new WaitUntil(() => Root.SpokenId == "ned_hi_1" || Root.SkipNow());
            yield return new WaitForSeconds(1.3f);
            yield return Root.Shot(folder, "b01_ned");
            yield return Root.UntilChoice();
            Root.Press(BarnContent.NedQuestions[1].Text);
            yield return Root.UntilChoice();
            Root.Press(ExplorationHud.LeaveLabel);
            yield return Root.UntilFree();
            Root.Turn(-4f, 2f);
            yield return Root.Shot(folder, "b02_yard");
            Root.CallHome();
            yield return Root.UntilChoice();
            yield return Root.Shot(folder, "b03_phone");
            Root.Press(ExplorationRoot.HintLabels[1]);
            yield return new WaitUntil(() => Root.SpokenId == "carson_b_tracks" || Root.SkipNow());
            yield return Root.Shot(folder, "b04_carson");
            yield return Root.UntilFree();
            yield return Root.Do("prints");
            Root.Turn(48f, -16f);
            yield return Root.Shot(folder, "b05_prints");
            yield return Root.UntilFree();
            Root.Turn(180f, -3f);
            yield return Root.Shot(folder, "b06_whitewall");
            yield return Root.Do("dave");
            yield return new WaitUntil(() => Root.SpokenId == "dave_hi_2" || Root.SkipNow());
            yield return new WaitForSeconds(1.3f);
            yield return Root.Shot(folder, "b07_dave");
            yield return Root.UntilChoice();
            Root.Press(BarnContent.DaveQuestions[0].Text);
            yield return new WaitUntil(() => Root.Solving || Root.SkipNow());
            yield return null;
            Root.Press("Leave it for now");
            yield return Root.UntilChoice();
            Root.Press(BarnContent.DaveQuestions[0].Text);
            yield return new WaitUntil(() => Root.Solving || Root.SkipNow());
            yield return null;
            ((TracksPanel)Root.Puzzle).Fill(false);
            yield return Root.Shot(folder, "b08_tracks");
            ((TracksPanel)Root.Puzzle).Fill(true);
            Root.Press(PuzzlePanel.CheckLabel);
            yield return Root.UntilChoice();
            Root.Press(ExplorationHud.LeaveLabel);
            yield return Root.UntilFree();
            yield return Root.Do("enter");
            yield return Root.UntilFree();
            yield return Root.Shot(folder, "b09_floor");
            Root.Turn(80f, -14f);
            yield return Root.Shot(folder, "b10_table");
            Root.Turn(-95f, -4f);
            yield return Root.Shot(folder, "b11_tack");
            yield return Root.Do("ladder");
            yield return Root.UntilFree();
            yield return Root.Do("burt");
            yield return new WaitUntil(() => Root.SpokenId == "burt_hi_2" || Root.SkipNow());
            yield return new WaitForSeconds(1.3f);
            yield return Root.Shot(folder, "b12_burt");
            yield return Root.UntilChoice();
            Root.Press(BarnContent.BurtQuestions[0].Text);
            yield return Root.UntilChoice();
            Root.Press(ExplorationHud.LeaveLabel);
            yield return Root.UntilFree();
            foreach (string id in new[] { "deedbox", "tack", "piano" })
            {
                yield return Root.Do(id);
                yield return Root.UntilFree();
            }

            yield return Root.Do("guestbook");
            yield return new WaitUntil(() => Root.SpokenId == "look_guestbook");
            yield return Root.Shot(folder, "b13_guestbook");
            yield return new WaitUntil(() => Root.Solving || Root.SkipNow());
            yield return null;
            ((GridPanel)Root.Puzzle).Fill();
            yield return Root.Shot(folder, "b14_times");
            Root.Press(PuzzlePanel.CheckLabel);
            yield return Root.UntilFree();
            yield return Root.Do("ladder");
            yield return Root.UntilFree();
            yield return Root.Shot(folder, "b15_loft");
            Root.Turn(-85f, -4f);
            yield return Root.Shot(folder, "b16_gap");
            Root.Turn(130f, -28f);
            yield return Root.Shot(folder, "b17_sounds");
            foreach (string id in new[] { "coconut", "paint", "peephole" })
            {
                yield return Root.Do(id);
                yield return Root.UntilFree();
            }

            yield return Root.Do("lantern");
            yield return new WaitUntil(() => Root.Solving || Root.SkipNow());
            yield return null;
            ((LanternPanel)Root.Puzzle).Set(true, false, 1);
            yield return Root.Shot(folder, "b18_lantern");
            ((LanternPanel)Root.Puzzle).Set(true, true, 2);
            yield return Root.Shot(folder, "b19_lantern_done");
            Root.Press(PuzzlePanel.CheckLabel);
            yield return new WaitUntil(() => Root.SpokenId == "lantern_done" || Root.SkipNow());
            yield return Root.Shot(folder, "b20_ghost");
            yield return new WaitUntil(() => Root.SpokenId == "look_schedule" || Root.SkipNow());
            yield return Root.Shot(folder, "b21_schedule");
            yield return Root.UntilFree();
            Root.ToggleJournal();
            yield return Root.Shot(folder, "b22_journal");
            Root.Hud.CloseModal();
            yield return Root.Do("down");
            yield return Root.UntilFree();
            yield return Root.Do("leave");
            yield return Root.UntilFree();
            yield return Root.Do("ned");
            yield return Root.UntilChoice();
            Root.Press(BarnContent.NedQuestions[0].Text);
            yield return Root.UntilChoice();
            yield return Root.Shot(folder, "b23_plan");
            Root.Press(Share);
            yield return new WaitUntil(() => Root.SpokenId == "dave_show_1" || Root.SkipNow());
            yield return new WaitForSeconds(.8f);
            yield return Root.Shot(folder, "b24_run");
            yield return new WaitUntil(() => Root.SpokenId == "voice_b_1" || Root.SkipNow());
            yield return Root.Shot(folder, "b25_voice");
            yield return new WaitUntil(() => Root.SpokenId == "burt_gone_1" || Root.SkipNow());
            yield return new WaitForSeconds(1.2f);
            yield return Root.Shot(folder, "b26_burt");
            yield return Root.UntilFree();
            Root.Turn(-24f, -12f);
            yield return Root.Shot(folder, "b27_gone");
            yield return Root.Do("flashlight");
            yield return Root.UntilFree();
            yield return Root.Do("drag");
            yield return Root.UntilFree();
            yield return Root.Shot(folder, "b28_cellar");
            Root.Turn(-70f, -14f);
            yield return Root.Shot(folder, "b29_bed");
            Root.Turn(180f, -10f);
            yield return Root.Shot(folder, "b30_tunnel");
            foreach (string id in new[] { "tag", "scrap", "tunnel", "supper" })
            {
                yield return Root.Do(id);
                yield return new WaitForSeconds(.4f);
                if (id == "scrap") { yield return Root.Shot(folder, "b31_scrap"); }
                yield return Root.UntilFree();
                Root.Hud.CloseModal();
            }

            yield return Root.Do("pails");
            yield return new WaitUntil(() => Root.Solving || Root.SkipNow());
            yield return null;
            PailPanel pails = (PailPanel)Root.Puzzle;
            foreach (int move in new[] { 0, 2, 4, 2, 0 })
            {
                pails.Move(move);
            }

            yield return Root.Shot(folder, "b32_pails");
            pails.Move(2);
            pails.Hang();
            yield return new WaitUntil(() => Root.SpokenId == "ned_r_1" || Root.SkipNow());
            yield return new WaitForSeconds(1.2f);
            yield return Root.Shot(folder, "b33_reunion");
            yield return new WaitUntil(() => Root.SpokenId == "burt_r_1" || Root.SkipNow());
            yield return new WaitUntil(() => !Root.Speaking || Root.SkipNow());
            yield return new WaitForSeconds(3.4f);
            yield return Root.Shot(folder, "b34_mountain");
        }
    }
}
