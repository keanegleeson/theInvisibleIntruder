using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>The shell collection: a kind old man, a wife who is always resting, and a round room where every door locks from the other side.</summary>
    public sealed class FinaleChapter : Chapter
    {
        private const string Kiss = "Kiss him, for luck.";
        private const string Collar = "Straighten his collar.";
        private const string Dance = "Dance with me.";
        private const string Blanket = "Share the blanket.";

        private static readonly RoomLight MorningLight = new RoomLight
        {
            Positions = new[] { new Vector4(-3f, 5f, -13f), new Vector4(3f, 3.5f, -9f), new Vector4(0f, 3f, -1.5f), new Vector4(-9f, 7f, -16f) },
            Colours = new[] { new Vector4(58f, 47f, 36f), new Vector4(14f, 13f, 12f), new Vector4(5f, 4.6f, 4.4f), new Vector4(84f, 66f, 49f) },
            AmbientTop = new Vector4(.32f, .34f, .38f),
            AmbientBottom = new Vector4(.16f, .16f, .11f),
            Fire = new Vector3(0f, 9f, -20f),
            Flicker = 0f
        };

        private static readonly RoomLight MuseumLight = new RoomLight
        {
            Positions = new[] { new Vector4(0f, 2.3f, 3f), new Vector4(-2.4f, 1.7f, .3f), new Vector4(2.4f, 1.7f, .3f), new Vector4(-.1f, 2.6f, 3.8f) },
            Colours = new[] { new Vector4(2.8f, 2.2f, 1.6f), new Vector4(2.4f, 2.1f, 1.7f), new Vector4(2.4f, 2.1f, 1.7f), new Vector4(1.9f, 1.8f, 1.6f) },
            AmbientTop = new Vector4(.15f, .14f, .13f),
            AmbientBottom = new Vector4(.10f, .08f, .06f),
            Fire = new Vector3(0f, 2.3f, 3f),
            Flicker = .1f
        };

        private static readonly RoomLight WorkshopLight = new RoomLight
        {
            Positions = new[] { new Vector4(-1.4f, 2.2f, 2.7f), new Vector4(1.3f, 2.2f, 2.6f), new Vector4(-2.3f, 1.6f, -.8f), new Vector4(0f, 2.6f, 1.4f) },
            Colours = new[] { new Vector4(2.6f, 2.0f, 1.3f), new Vector4(2.6f, 2.0f, 1.3f), new Vector4(3.0f, 2.7f, 2.3f), new Vector4(2.0f, 1.7f, 1.4f) },
            AmbientTop = new Vector4(.11f, .095f, .08f),
            AmbientBottom = new Vector4(.075f, .055f, .04f),
            Fire = new Vector3(2.8f, 1.16f, 3.62f),
            Flicker = .3f
        };

        private static readonly RoomLight ParlorLight = new RoomLight
        {
            Positions = new[] { new Vector4(0f, 1.8f, 4.9f), new Vector4(0f, 2.6f, 1.2f), new Vector4(.9f, 2.2f, 4.2f), new Vector4(1.7f, 2.5f, 1.6f) },
            Colours = new[] { new Vector4(4.2f, 3.6f, 3.0f), new Vector4(1.3f, 1.1f, .9f), new Vector4(1.2f, 1.0f, .85f), new Vector4(.7f, .55f, .4f) },
            AmbientTop = new Vector4(.11f, .10f, .095f),
            AmbientBottom = new Vector4(.07f, .055f, .045f),
            Fire = new Vector3(0f, 1.8f, 4.9f),
            Flicker = 0f
        };

        private static readonly RoomLight RoundLight = new RoomLight
        {
            Positions = new[] { new Vector4(0f, 2.6f, 0f), new Vector4(.5f, .6f, -.5f), new Vector4(-2f, 2.4f, -2f), new Vector4(2f, 2.4f, 2f) },
            Colours = new[] { new Vector4(3.6f, 2.8f, 1.9f), new Vector4(.8f, .5f, .28f), new Vector4(1.8f, 1.5f, 1.1f), new Vector4(1.8f, 1.5f, 1.1f) },
            AmbientTop = new Vector4(.10f, .08f, .06f),
            AmbientBottom = new Vector4(.08f, .06f, .045f),
            Fire = new Vector3(-.62f, 1.1f, 1.28f),
            Flicker = .4f
        };

        private static readonly RoomLight EveningLight = new RoomLight
        {
            Positions = new[] { new Vector4(.5f, 2.1f, .2f), new Vector4(0f, 3.4f, -4.4f), new Vector4(0f, 2.7f, -.6f), new Vector4(-6f, 5f, 6f) },
            Colours = new[] { new Vector4(1.9f, 1.55f, 1.25f), new Vector4(5.2f, 3.8f, 2.4f), new Vector4(8.5f, 6.7f, 5.4f), new Vector4(8f, 7f, 9f) },
            AmbientTop = new Vector4(.18f, .16f, .20f),
            AmbientBottom = new Vector4(.075f, .065f, .075f),
            Fire = new Vector3(0f, 3.4f, -4.4f),
            Flicker = .1f
        };

        private readonly Performer _ned = Cue("ned", "Ned Nickerson", FinaleContent.NedArrival, "ned_fagain", "ned_fbye", FinaleContent.NedQuestions);
        private readonly Performer _bess = Cue("bess", "Bess Marvin", FinaleContent.BessArrival, "bess_fagain", "bess_fbye", FinaleContent.BessQuestions);
        private readonly Performer _jim = Cue("jim", "Jim Archer", FinaleContent.JimArrival, "jim_fagain", "jim_fbye", FinaleContent.JimQuestions);
        private readonly Performer _elias = Cue("elias", "Elias Prizer", FinaleContent.EliasArrival, "elias_again", "elias_bye", FinaleContent.EliasQuestions);
        private readonly Performer _helen = Cue("helen", "Helen Archer", FinaleContent.HelenArrival, "helen_fagain", "helen_fbye", FinaleContent.HelenQuestions);
        private readonly Performer _dave = Cue("dave", "Dave Evans", FinaleContent.DaveArrival, "dave_fagain", "dave_fbye", FinaleContent.DaveQuestions);
        private readonly Performer _george = Cue("george", "George Fayne", FinaleContent.GeorgeArrival, "george_fagain", "george_fbye", FinaleContent.GeorgeQuestions);
        private readonly Performer _burt = Cue("burt", "Burt Eddleton", FinaleContent.BurtArrival, "burt_fagain", "burt_fbye", FinaleContent.BurtQuestions);
        private Performer[] _players;

        public override string Key { get { return "finale"; } }
        public override string Title { get { return "The Shell Collection"; } }
        public override string Subtitle { get { return "Sunday morning"; } }
        public override string StartPlace { get { return "drive"; } }
        public override Dictionary<string, Vector3> Viewpoints { get { return FinaleContent.Viewpoints; } }
        public override Hotspot[] Hotspots { get { return FinaleContent.Hotspots; } }
        public override Performer[] Cast { get { return _players ?? (_players = new[] { _ned, _bess, _jim, _elias, _helen, _dave, _george, _burt }); } }
        public override Dictionary<string, string> Notes { get { return FinaleContent.JournalNotes; } }

        public override Occluder[] Occluders
        {
            get
            {
                return new[]
                {
                    new Occluder { Set = "chair", Area = Between(.60f, 2.40f, 0f, 1.36f, 3.0f, .88f) },
                    new Occluder { Set = "chair", Area = Between(-.42f, 2.45f, 0f, .42f, 3.2f, .95f) }
                };
            }
        }

        private static Performer Cue(string key, string name, string[] greeting, string again, string bye, Question[] questions)
        {
            return new Performer
            {
                Key = key, Speakers = new[] { name }, Posture = Posture.Standing, Places = new[] { "drive", "museum", "workshop", "chair", "skulls", "dock" }, TalkFrom = "drive",
                LooksAt = FinaleContent.Viewpoints["drive"], Greeting = greeting, ReturnLine = again, Goodbye = new[] { bye }, Questions = questions
            };
        }

        private static Bounds Between(float x0, float y0, float z0, float x1, float y1, float z1)
        {
            Bounds bounds = new Bounds();
            bounds.SetMinMax(FinaleContent.Room(x0, y0, z0), FinaleContent.Room(x1, y1, z1));
            return bounds;
        }

        public override string Objective
        {
            get
            {
                if (Knows("trapped")) { return Root.Place == "walls" ? "There's a light under one door. Pull its lever." : "Show Ned a light. The lamp and the mirrors all turn."; }
                if (Knows("form")) { return "Turn off the tape recorder."; }
                if (Knows("planned")) { return Root.Place == "parlor" ? "Speak to Mrs. Prizer. She's in the chair, by the window." : "Go up the stairs, and see Mrs. Prizer."; }
                if (Knows("cast")) { return "Read the wage book, on the table in the workshop."; }
                if (Knows("distracted")) { return Root.Place == "workshop" ? "Look at the shells on the workbench. Which ones are real?" : "Try the staff door, while Bess keeps him talking."; }
                if (Knows("recognised"))
                {
                    if (!Knows("met_helen")) { return "Helen has something to tell you, over by the window."; }
                    return Knows("twins") ? "Get through the staff door. Bess can help." : "Look at the shells. Is his best one really the only one?";
                }

                if (Knows("met_elias")) { return "Tell Bess what you heard in his voice."; }
                return !Knows("met_jim") ? "Find out what Jim has been measuring." : "Go in, and meet Mr. Prizer.";
            }
        }

        public override string HintKey
        {
            get
            {
                if (!Knows("met_elias") || Knows("form") || Root.Place == "parlor" || Root.Place == "skulls" || Root.Place == "walls" || Root.Place == "dock") { return null; }
                return Knows("grid") ? "f_stairs" : Knows("cast") ? "f_grid" : Knows("distracted") ? "f_shells" : "f_meet";
            }
        }

        public override string QuietHint
        {
            get
            {
                switch (Root.Place)
                {
                    case "skulls": return "No telephone, and nobody to ask. But the light goes where the mirrors send it, and Ned's on the other side of one door.";
                    case "walls": return "No telephone in a wall. The card says the doors are numbered the way the guest sees them. And I'm not the guest. I'm behind them.";
                    case "chair": return "I don't think I should make a call from in here. I'd like that tape to stop.";
                    case "parlor": return "The telephone's downstairs. I should speak to Mrs. Prizer first.";
                    case "drive": return "The telephone will be inside. I should hear what Ned and Jim have found, and then go in.";
                    default: return base.QuietHint;
                }
            }
        }

        public override string Set(string place)
        {
            return place;
        }

        public override string View(string place)
        {
            return place == "skulls" && Knows("opened") ? "skulls2" : place;
        }

        public override float Facing(string from, string to)
        {
            return to == "drive" ? 180f : 0f;
        }

        public override string Music(string place)
        {
            switch (place)
            {
                case "parlor":
                case "chair": return "music_waltz";
                case "skulls": return Knows("opened") ? "music_porch" : "music_skulls";
                case "walls": return "music_skulls";
                case "dock": return "music_porch";
                default: return "music_shells";
            }
        }

        public override string Ambience(string place)
        {
            return place == "drive" ? "amb_morning" : place == "dock" ? "amb_mountain" : place == "walls" || place == "skulls" ? "amb_cellar" : "amb_lobby";
        }

        public override string Steps(string from, string to)
        {
            return from == "parlor" || to == "parlor" ? "sfx_stairs" : "sfx_steps";
        }

        public override RoomLight Light(string place)
        {
            switch (place)
            {
                case "drive": return MorningLight;
                case "museum": return MuseumLight;
                case "workshop": return WorkshopLight;
                case "parlor":
                case "chair": return ParlorLight;
                case "dock": return EveningLight;
                default: return RoundLight;
            }
        }

        public override Vector3 Feet(Performer performer)
        {
            string place = Root.Place;
            Vector3 mark;
            performer.TalkFrom = place;
            if (FinaleContent.Viewpoints.ContainsKey(place))
            {
                performer.LooksAt = FinaleContent.Viewpoints[place];
            }

            if (performer == _bess)
            {
                bool inside = place == "museum";
                _bess.Questions = inside ? FinaleContent.BessInsideQuestions : FinaleContent.BessQuestions;
                _bess.Greeting = inside ? null : FinaleContent.BessArrival;
                _bess.ReturnLine = inside ? "bess_magain" : "bess_fagain";
                _bess.Goodbye = new[] { inside ? "bess_mbye" : "bess_fbye" };
            }

            Dictionary<string, Vector3> marks;
            return FinaleContent.Marks.TryGetValue(place, out marks) && marks.TryGetValue(performer.Key, out mark) ? mark : Vector3.back * 50f;
        }

        public override bool Present(Performer performer)
        {
            Dictionary<string, Vector3> marks;
            if (!FinaleContent.Marks.TryGetValue(Root.Place, out marks) || !marks.ContainsKey(performer.Key))
            {
                return false;
            }

            switch (Root.Place)
            {
                case "drive": return performer == _jim || !Knows("met_elias");
                case "museum": return !Knows("planned");
                case "workshop": return performer != _ned || Knows("cast") && !Knows("planned");
                case "chair": return Knows("caught_out");
                case "skulls": return Knows("opened");
                case "dock": return performer == _ned || !Knows("just_us");
                default: return true;
            }
        }

        public override bool Available(Hotspot hotspot)
        {
            switch (hotspot.Id)
            {
                case "enter": return KnowsAll("met_ned", "met_jim");
                case "downstairs": return Knows("spoke_up");
                case "slotlamp": return !Knows("beam");
                default: return true;
            }
        }

        public override IEnumerator Arrived(string place)
        {
            if (place == "drive" && !Knows("met_ned"))
            {
                yield return Root.Converse(_ned);
            }
            else if (place == "museum" && !Knows("met_elias"))
            {
                yield return Root.Converse(_elias);
            }
            else if (place == "museum" && !Knows("recognised"))
            {
                yield return Recognise();
            }
            else if (place == "museum" && Knows("planned") && Root.Known.Add("saw_empty"))
            {
                yield return Root.SayAll(FinaleContent.Empty);
                Root.Hud.ClearWords();
            }
            else if (place == "workshop" && !Knows("met_dave"))
            {
                yield return Root.Converse(_dave);
            }
            else if (place == "workshop" && Knows("grid") && !Knows("planned"))
            {
                yield return MakePlan();
            }
            else if (place == "parlor" && Root.Known.Add("spoke_up"))
            {
                yield return Root.SayAll(FinaleContent.Upstairs);
                Root.Hud.ClearWords();
            }
            else if (place == "skulls" && Knows("opened"))
            {
                yield return Catch();
            }
            else if (place == "walls" && Root.Known.Add("saw_walls"))
            {
                yield return Root.Say("ned_w_1");
                yield return Root.Focus(FinaleContent.Room(0f, 3.95f, .3f), 34f, 1.4f);
                yield return Root.Say("ned_w_2");
                Root.Hud.ClearWords();
                yield return Root.Release();
            }
            else if (place == "dock")
            {
                yield return Evening();
            }
        }

        public override IEnumerator TalkEnded()
        {
            if (Root.Place == "museum" && Knows("met_elias") && !Knows("recognised"))
            {
                yield return Recognise();
            }
        }

        private IEnumerator Recognise()
        {
            Root.Hush = true;
            Root.Play("sting_dread");
            Root.Scene(true);
            yield return Root.Focus(FinaleContent.Marks["museum"]["bess"] + Vector3.up * 1.45f, 26f, 1.1f);
            yield return Root.SayAll(FinaleContent.Recognised);
            Root.Scene(false);
            Root.Learn("recognised");
            Root.Hush = false;
            Root.Hud.ClearWords();
            yield return Root.Release();
        }

        public override IEnumerator Looked(string id)
        {
            if (id == "twin_b" && Root.Known.Add("twins_told"))
            {
                Root.Play("sting_discovery");
                Root.Learn("twins");
            }

            yield break;
        }

        public override IEnumerator Use(Hotspot hotspot)
        {
            switch (hotspot.Id)
            {
                case "twin_b": return Knows("twin_a") ? null : Remark("look_drawer_b");
                case "staff": return Knows("distracted") ? null : TryStaffDoor();
                case "stairs": return Knows("planned") ? null : Remark("look_fstairs");
                case "bench": return SortShells();
                case "wages": return ReadWages();
                case "lady": return WalkRound();
                case "recorder": return StopTape();
                case "slotlamp": return TurnMirrors();
                case "levers": return PullLever();
                default: return null;
            }
        }

        private IEnumerator Remark(string line)
        {
            yield return Root.Say(line);
            Root.Hud.ClearWords();
        }

        private IEnumerator TryStaffDoor()
        {
            if (!KnowsAll("twins", "met_helen"))
            {
                yield return Remark("look_fstaff");
                yield break;
            }

            Root.Scene(true);
            yield return Root.SayAll(FinaleContent.Distraction);
            Root.Scene(false);
            Root.Hud.ClearWords();
            Root.Known.Add("distracted");
            yield return Root.Climb("workshop");
        }

        private IEnumerator SortShells()
        {
            bool solved = false;
            yield return Root.Solve(done => new SpecimenPanel(Root.Hud, Root.Play, () => { solved = true; done(); }, done));
            if (!solved || Knows("cast"))
            {
                yield break;
            }

            Root.Play("sting_discovery");
            yield return Root.SayAll(FinaleContent.CastSolved);
            Root.Hud.ClearWords();
            yield return Root.Fade(1f, .4f, null);
            Root.Learn("cast");
            Root.Play("sfx_steps");
            Root.Arrive("workshop");
            yield return Root.Fade(0f, .5f, null);
        }

        private IEnumerator ReadWages()
        {
            if (!Knows("cast"))
            {
                yield return Remark("look_wages_early");
                yield break;
            }

            if (Root.Known.Add("saw_wages"))
            {
                Root.Play("sfx_paper");
                Root.Hud.OpenCloseUp("wages");
                yield return Root.Say("look_fwages");
                Root.Hud.ClearWords();
            }

            bool solved = false;
            yield return Root.Solve(done => new GridPanel(Root.Hud, Root.Play, StopFive.FiveHaunts, () => { solved = true; done(); }, done));
            if (!solved || Knows("grid"))
            {
                yield break;
            }

            Root.Play("sting_discovery");
            yield return Root.SayAll(FinaleContent.GridSolved);
            Root.Learn("grid");
            yield return MakePlan();
        }

        private IEnumerator MakePlan()
        {
            Root.Scene(true);
            if (!Knows("fg_wall"))
            {
                yield return Root.SayAll(FinaleContent.Missing);
                Root.Learn("fg_wall");
            }

            yield return Root.SayAll(FinaleContent.Plan);
            int choice = -1;
            yield return Root.Choose(new[] { Kiss, Collar }, i => choice = i);
            Root.Known.Add(choice == 0 ? "ned_kissed" : "ned_collar");
            yield return Root.Say(choice == 0 ? "ned_fp_kiss" : "ned_fp_collar");
            Root.Scene(false);
            Root.Hud.ClearWords();
            yield return Root.Fade(1f, .7f, null);
            Root.Play("sfx_groan");
            Root.Learn("planned");
            Root.Arrive("workshop");
            yield return new WaitForSeconds(1.4f);
            yield return Root.Fade(0f, .7f, null);
        }

        private IEnumerator WalkRound()
        {
            Root.Hush = true;
            yield return Root.Focus(FinaleContent.Room(0f, 2.8f, 1.3f), 26f, 2.4f);
            yield return Root.Say("nancy_chair_1");
            Root.Hud.ClearWords();
            yield return new WaitForSeconds(1.2f);
            yield return Root.Fade(1f, .5f, null);
            Root.Play("sfx_steps");
            yield return new WaitForSeconds(1.3f);
            Root.Arrive("chair");
            Root.Turn(199f, -14f);
            Root.Play("sting_dread");
            yield return Root.Fade(0f, .12f, null);
            yield return Root.Focus(FinaleContent.Room(0f, 2.8f, 1.12f), 34f, 1.1f);
            yield return new WaitForSeconds(.8f);
            yield return Root.Say("nancy_chair_2");
            yield return Root.Say("adelaide_4");
            yield return Root.Focus(FinaleContent.Room(.98f, 2.7f, .72f), 30f, 1.2f);
            yield return Root.Say("nancy_chair_3");
            Root.Learn("form");
            yield return Root.Focus(FinaleContent.Room(2.2f, 1.7f, .78f), 26f, 1.2f);
            Root.Play("sfx_paper");
            Root.Hud.OpenCloseUp("letter");
            Root.Learn("fletter");
            yield return Root.Say("look_fletter");
            Root.Hud.CloseModal();
            Root.Hud.ClearWords();
            Root.Hush = false;
            yield return Root.Release();
        }

        private IEnumerator StopTape()
        {
            yield return Root.Focus(FinaleContent.Room(.98f, 2.7f, .72f), 30f, .8f);
            Root.Hush = true;
            Root.Listening = true;
            Root.Play("sfx_tape_stop");
            yield return new WaitForSeconds(2.6f);
            yield return Root.Say("nancy_foff");
            Root.Hud.ClearWords();
            Root.Play("sfx_floorboard");
            yield return new WaitForSeconds(1.6f);
            Root.Known.Add("caught_out");
            Root.Arrive("chair");
            Root.Scene(true);
            Root.Play("sting_dread");
            yield return Root.Say("elias_door_1");
            yield return Root.Say("elias_door_2");
            Root.Scene(false);
            Root.Hud.ClearWords();
            Root.Play("sfx_click");
            yield return Root.Dim(0f, .25f);
            yield return Root.Say("nancy_fdark");
            Root.Play("sfx_groan");
            yield return new WaitForSeconds(1f);
            yield return Root.Say("nancy_fdark_2");
            Root.Hud.ClearWords();
            yield return Root.Fade(1f, .5f, null);
            Root.Play("sfx_steps");
            yield return new WaitForSeconds(1.6f);
            Root.Play("sfx_bolts");
            yield return new WaitForSeconds(4.2f);
            Root.Known.Add("trapped");
            Root.Arrive("skulls");
            Root.Turn(0f, 4f);
            Root.Lamps = 0f;
            yield return Root.Fade(0f, .1f, null);
            Root.Listening = false;
            Root.Hush = false;
            yield return Root.Dim(1f, 2.6f);
            yield return new WaitForSeconds(1f);
            yield return Root.SayAll(FinaleContent.Trapped);
            Root.Hud.ClearWords();
            Root.Listening = true;
            Root.Play("sfx_steps_away");
            yield return new WaitForSeconds(4.6f);
            yield return Root.Say("nancy_sk_4");
            Root.Hud.ClearWords();
            yield return new WaitForSeconds(2.2f);
            Root.Play("sfx_knock");
            yield return new WaitForSeconds(1.4f);
            Root.Listening = false;
            yield return Root.Say("nancy_sk_5");
            Root.Hud.ClearWords();
        }

        private IEnumerator TurnMirrors()
        {
            bool solved = false;
            yield return Root.Solve(done => new BeamPanel(Root.Hud, Root.Play, () => { solved = true; done(); }, done));
            if (!solved)
            {
                yield break;
            }

            Root.Play("sting_discovery");
            Root.Learn("beam");
            yield return Root.Say("nancy_beam_1");
            Root.Hud.ClearWords();
            yield return Root.Fade(1f, .6f, null);
            yield return Root.Card("Ned, on the other side of the wall", 1.8f);
            Root.Arrive("walls");
            Root.Turn(0f, -6f);
            yield return Root.Fade(0f, .8f, null);
            yield return Arrived("walls");
        }

        private IEnumerator PullLever()
        {
            bool solved = false;
            yield return Root.Solve(done => new LeverPanel(Root.Hud, Root.Play, () => { solved = true; done(); }, done));
            if (!solved)
            {
                yield break;
            }

            yield return Root.Say("ned_lever_1");
            Root.Hud.ClearWords();
            Root.Play("sfx_bolts");
            yield return Root.Fade(1f, .8f, null);
            yield return new WaitForSeconds(2.4f);
            Root.Known.Add("opened");
            Root.Arrive("skulls");
            Root.Turn(-40f, 0f);
            yield return Root.Fade(0f, 1.2f, null);
            yield return Catch();
        }

        private IEnumerator Catch()
        {
            Root.Scene(true);
            yield return Root.SayAll(FinaleContent.Caught);
            Root.Scene(false);
            Root.Hud.ClearWords();
            yield return Root.Fade(1f, 2.2f, null);
            yield return Root.Card("Pine Grove Camp\n<size=26>That evening</size>", 3f);
            Root.Arrive("dock");
            Root.Turn(180f, 2f);
            yield return Root.Fade(0f, 1.6f, null);
            yield return Evening();
        }

        private IEnumerator Evening()
        {
            Root.Scene(true);
            yield return Root.SayAll(FinaleContent.Speakerphone);
            Root.Play("sfx_click");
            yield return Root.SayAll(FinaleContent.Friends);
            Root.Hud.ClearWords();
            yield return Root.Fade(1f, .8f, null);
            Root.Play("sfx_steps");
            Root.Known.Add("just_us");
            Root.Arrive("dock");
            Root.Turn(-20f, 0f);
            yield return new WaitForSeconds(1.4f);
            yield return Root.Fade(0f, 1.2f, null);
            Root.Scene(false);
            yield return Root.Focus(FinaleContent.Room(0f, 6f, 1.0f), 46f, 2f);
            int choice = -1;
            yield return Root.Choose(new[] { Dance, Blanket }, i => choice = i);
            Root.Scene(true);
            yield return Root.Say(choice == 0 ? "ned_ep_dance" : "ned_ep_blanket");
            yield return Root.SayAll(FinaleContent.Together);
            Root.Scene(false);
            Root.Hud.ClearWords();
            yield return Root.Focus(FinaleContent.Room(0f, 9f, 1.8f), 44f, 3f);
            yield return new WaitForSeconds(1.5f);
            Root.Play("sfx_ring");
            yield return new WaitForSeconds(2.6f);
            yield return Root.SayAll(FinaleContent.LastCall);
            Root.Hud.ClearWords();
            yield return new WaitForSeconds(2f);
            Root.Known.Add("finished");
            yield return Root.Fade(1f, 3f, null);
            yield return Root.Card("The End", 4f);
            yield return Root.Card("Nancy Drew: The Invisible Intruder\n<size=26>From the 1969 mystery by Carolyn Keene. Thank you for playing.</size>", 6f);
            Root.ShowMenu();
        }

        public override IEnumerator Tour(string folder)
        {
            yield return new WaitUntil(() => Root.SpokenId == "ned_fhi_1" || Root.SkipNow());
            yield return new WaitForSeconds(1.3f);
            yield return Root.Shot(folder, "f01_ned");
            yield return Ask(FinaleContent.NedQuestions[0]);
            Root.Turn(0f, 8f);
            yield return Root.Shot(folder, "f02_house");
            Root.Turn(180f, 0f);
            yield return Root.Shot(folder, "f03_lake");
            yield return Meet("bess", "bess_fhi_1", folder, "f04_bess", FinaleContent.BessQuestions[1]);
            yield return Meet("jim", "jim_fhi_1", folder, "f05_jim", FinaleContent.JimQuestions[0]);
            foreach (string id in new[] { "fwindow", "fsign", "flake" })
            {
                yield return Root.Do(id);
                yield return Root.UntilFree();
            }

            yield return Root.Do("enter");
            yield return new WaitUntil(() => Root.SpokenId == "elias_hi_1" || Root.SkipNow());
            yield return new WaitForSeconds(1.3f);
            yield return Root.Shot(folder, "f06_elias");
            yield return Root.UntilChoice();
            yield return Root.Shot(folder, "f07_questions");
            Root.Press(FinaleContent.EliasQuestions[3].Text);
            yield return Root.UntilChoice();
            Root.Press(ExplorationHud.LeaveLabel);
            yield return new WaitUntil(() => Root.SpokenId == "bess_fvoice_1" || Root.SkipNow());
            yield return new WaitForSeconds(1f);
            yield return Root.Shot(folder, "f08_recognised");
            yield return Root.UntilFree();
            Root.Turn(0f, -4f);
            yield return Root.Shot(folder, "f09_museum");
            Root.Turn(-82f, -6f);
            yield return Root.Shot(folder, "f10_cabinet");
            Root.Turn(82f, -8f);
            yield return Root.Shot(folder, "f11_drawers");
            yield return Meet("helen", "helen_fhi_1", folder, "f12_helen", FinaleContent.HelenQuestions[0]);
            foreach (string id in new[] { "stairs", "staff", "twin_b", "twin_a", "twin_b", "cowries", "clam", "fbell" })
            {
                yield return Root.Do(id);
                yield return Root.UntilFree();
            }

            Root.CallHome();
            yield return Root.UntilChoice();
            yield return Root.Shot(folder, "f13_phone");
            Root.Press(ExplorationRoot.HintLabels[0]);
            yield return Root.UntilFree();
            yield return Root.Do("staff");
            yield return new WaitUntil(() => Root.SpokenId == "dave_fhi_1" || Root.SkipNow());
            yield return new WaitForSeconds(1.3f);
            yield return Root.Shot(folder, "f14_dave");
            yield return Ask(FinaleContent.DaveQuestions[1]);
            Root.Turn(0f, -4f);
            yield return Root.Shot(folder, "f15_workshop");
            Root.Turn(-75f, -4f);
            yield return Root.Shot(folder, "f16_rack");
            Root.Turn(190f, 0f);
            yield return Root.Shot(folder, "f17_door");
            yield return Meet("george", "george_fhi_1", folder, "f18_george", FinaleContent.GeorgeQuestions[1]);
            yield return Meet("burt", "burt_fhi_1", folder, "f19_burt", FinaleContent.BurtQuestions[0]);
            foreach (string id in new[] { "molds", "reels", "mints", "fpanel", "wages" })
            {
                yield return Root.Do(id);
                yield return Root.UntilFree();
            }

            yield return Root.Do("bench");
            yield return Puzzle();
            ((SpecimenPanel)Root.Puzzle).Fill(false);
            Root.Press(PuzzlePanel.CheckLabel);
            yield return Root.Shot(folder, "f20_shells_wrong");
            ((SpecimenPanel)Root.Puzzle).Fill(true);
            yield return Root.Shot(folder, "f21_shells");
            Root.Press(PuzzlePanel.CheckLabel);
            yield return Root.UntilFree();
            yield return Root.Do("wages");
            yield return new WaitUntil(() => Root.SpokenId == "look_fwages" || Root.SkipNow());
            yield return Root.Shot(folder, "f22_wages");
            yield return Puzzle();
            ((GridPanel)Root.Puzzle).Fill();
            yield return Root.Shot(folder, "f23_grid");
            Root.Press(PuzzlePanel.CheckLabel);
            yield return new WaitUntil(() => Root.SpokenId == "ned_fp_2" || Root.SkipNow());
            yield return new WaitForSeconds(1f);
            yield return Root.Shot(folder, "f24_plan");
            yield return Root.UntilChoice();
            Root.Press(Kiss);
            yield return Root.UntilFree();
            Root.ToggleJournal();
            yield return Root.Shot(folder, "f25_journal");
            Root.Hud.CloseModal();
            yield return Root.Do("tomuseum");
            yield return Root.UntilFree();
            yield return Root.Do("stairs");
            yield return new WaitUntil(() => Root.SpokenId == "adelaide_4" || Root.SkipNow());
            yield return Root.Shot(folder, "f26_parlor");
            yield return Root.UntilFree();
            foreach (string id in new[] { "wedding", "fcup", "fshawl", "fbasket" })
            {
                yield return Root.Do(id);
                yield return Root.UntilFree();
            }

            yield return Root.Do("lady");
            yield return new WaitUntil(() => Root.SpokenId == "nancy_chair_2" || Root.SkipNow());
            yield return Root.Shot(folder, "f27_chair");
            yield return new WaitUntil(() => Root.SpokenId == "look_fletter" || Root.SkipNow());
            yield return Root.Shot(folder, "f28_letter");
            yield return Root.UntilFree();
            Root.Turn(190f, -8f);
            yield return Root.Shot(folder, "f29_form");
            yield return Root.Do("recorder");
            yield return new WaitUntil(() => Root.SpokenId == "elias_door_1" || Root.SkipNow());
            yield return new WaitForSeconds(1.2f);
            yield return Root.Shot(folder, "f30_doorway");
            yield return new WaitUntil(() => Root.SpokenId == "elias_sk_1" || Root.SkipNow());
            yield return Root.Shot(folder, "f31_skulls");
            yield return Root.UntilFree();
            Root.Turn(110f, 6f);
            yield return Root.Shot(folder, "f32_skulls");
            foreach (string id in new[] { "skull", "shellwall", "smirror", "sdoor" })
            {
                yield return Root.Do(id);
                yield return Root.UntilFree();
            }

            yield return Root.Do("slotlamp");
            yield return Puzzle();
            yield return Root.Shot(folder, "f33_beam_start");
            ((BeamPanel)Root.Puzzle).Listen();
            ((BeamPanel)Root.Puzzle).Fill();
            yield return Root.Shot(folder, "f34_beam");
            Root.Press("Hold it there");
            yield return new WaitUntil(() => Root.SpokenId == "ned_w_2" || Root.SkipNow());
            yield return Root.Shot(folder, "f35_walls");
            yield return Root.UntilFree();
            Root.Turn(-40f, -6f);
            yield return Root.Shot(folder, "f36_levers");
            foreach (string id in new[] { "hole", "hanky", "levercard" })
            {
                yield return Root.Do(id);
                yield return Root.UntilFree();
            }

            yield return Root.Do("levers");
            yield return Puzzle();
            ((LeverPanel)Root.Puzzle).Pull(LeverPanel.LitFromLeft);
            yield return Root.Shot(folder, "f37_lever_wrong");
            ((LeverPanel)Root.Puzzle).Pull(FinaleContent.NedsDoor);
            foreach (string id in new[] { "ned_sk_1", "elias_end_1", "burt_end_1", "george_end_1", "dave_end_1", "bess_end_1", "elias_end_3" })
            {
                string line = id;
                yield return new WaitUntil(() => Root.SpokenId == line || Root.SkipNow());
                yield return new WaitForSeconds(1.1f);
                yield return Root.Shot(folder, "f38_" + id);
            }

            foreach (string id in new[] { "nancy_ep_1", "ned_ep_1", "jim_ep_1", "helen_ep_1", "dave_ep_1", "burt_ep_1" })
            {
                string line = id;
                yield return new WaitUntil(() => Root.SpokenId == line || Root.SkipNow());
                yield return new WaitForSeconds(.9f);
                yield return Root.Shot(folder, "f39_" + id);
            }

            yield return Root.UntilChoice();
            yield return Root.Shot(folder, "f40_choice");
            Root.Press(Dance);
            yield return new WaitUntil(() => Root.SpokenId == "ned_ep_5" || Root.SkipNow());
            yield return new WaitForSeconds(1.2f);
            yield return Root.Shot(folder, "f41_together");
            yield return new WaitUntil(() => Root.SpokenId == "nancy_ep_5" || Root.SkipNow());
            yield return Root.Shot(folder, "f42_end");
            yield return new WaitUntil(() => Root.InMenu || Root.SkipNow());
            yield return new WaitForSeconds(1f);
            yield return Root.Shot(folder, "f43_menu");
        }

        private IEnumerator Puzzle()
        {
            yield return new WaitUntil(() => Root.Solving || Root.SkipNow());
            yield return null;
        }

        private IEnumerator Ask(Question question)
        {
            yield return Root.UntilChoice();
            Root.Press(question.Text);
            yield return Root.UntilChoice();
            Root.Press(ExplorationHud.LeaveLabel);
            yield return Root.UntilFree();
        }

        private IEnumerator Meet(string key, string line, string folder, string shot, Question question)
        {
            yield return Root.Do(key);
            yield return new WaitUntil(() => Root.SpokenId == line || Root.SkipNow());
            yield return new WaitForSeconds(1.3f);
            yield return Root.Shot(folder, shot);
            yield return Ask(question);
        }
    }
}
