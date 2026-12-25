using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>The Mountaintop Inn: two people, two radios, and a wall between them that only comes down from both sides.</summary>
    public sealed class InnChapter : Chapter
    {
        private const string Wait = "Wait for Ned, and go up together.";
        private const string Alone = "Go up now, and tell him everything by radio.";
        private const string Hand = "Take his hand.";
        private const string Chair = "Offer him the other rocking chair.";
        private const string ToNed = "Switch to Ned, in the fort.";
        private const string ToNancy = "Switch to Nancy, in the inn.";
        private const string Never = "Never mind.";

        private static readonly RoomLight PorchLamps = new RoomLight
        {
            Positions = new[] { new Vector4(-1.0f, 2.1f, -.45f), new Vector4(3.7f, .9f, -.6f), new Vector4(.6f, 2.6f, -2.0f), new Vector4(-6f, 9f, -12f) },
            Colours = new[] { new Vector4(3.6f, 2.5f, 1.45f), new Vector4(1.2f, .75f, .38f), new Vector4(2.0f, 1.5f, 1.05f), new Vector4(15f, 19f, 27f) },
            AmbientTop = new Vector4(.078f, .090f, .120f),
            AmbientBottom = new Vector4(.055f, .047f, .042f),
            Fire = new Vector3(3.75f, .8f, -.55f),
            Flicker = .4f
        };

        private static readonly RoomLight DawnLight = new RoomLight
        {
            Positions = new[] { new Vector4(-1.0f, 2.1f, -.45f), new Vector4(-1f, 3.0f, -6.0f), new Vector4(.6f, 2.6f, -1.2f), new Vector4(9f, 7f, -12f) },
            Colours = new[] { new Vector4(2.2f, 1.5f, .9f), new Vector4(7.5f, 7.2f, 8.2f), new Vector4(2.2f, 1.8f, 1.5f), new Vector4(34f, 25f, 20f) },
            AmbientTop = new Vector4(.20f, .20f, .25f),
            AmbientBottom = new Vector4(.12f, .105f, .10f),
            Fire = new Vector3(3.75f, .8f, -.55f),
            Flicker = .2f
        };

        private static readonly RoomLight LobbyLamps = new RoomLight
        {
            Positions = new[] { new Vector4(0f, 2.35f, 3.9f), new Vector4(3.1f, 1.5f, 4.2f), new Vector4(.9f, 2.7f, 4.3f), new Vector4(0f, 2.8f, 2.4f) },
            Colours = new[] { new Vector4(3.4f, 2.4f, 1.5f), new Vector4(1.6f, 1.1f, .64f), new Vector4(1.7f, 1.3f, .9f), new Vector4(2.6f, 2.0f, 1.4f) },
            AmbientTop = new Vector4(.095f, .075f, .055f),
            AmbientBottom = new Vector4(.065f, .046f, .032f),
            Fire = new Vector3(3.2f, 1.5f, 4.25f),
            Flicker = .4f
        };

        private static readonly RoomLight TowerLamps = new RoomLight
        {
            Positions = new[] { new Vector4(2.0f, 1.2f, .6f), new Vector4(0f, 1.8f, 1.2f), new Vector4(-1.0f, 2.7f, .1f), new Vector4(.3f, 2.7f, -.9f) },
            Colours = new[] { new Vector4(1.7f, 1.15f, .65f), new Vector4(1.5f, .95f, .48f), new Vector4(1.7f, 1.3f, .85f), new Vector4(2.6f, 1.95f, 1.35f) },
            AmbientTop = new Vector4(.085f, .075f, .070f),
            AmbientBottom = new Vector4(.060f, .046f, .036f),
            Fire = new Vector3(2.06f, 1.1f, .62f),
            Flicker = .4f
        };

        private static readonly RoomLight CourtLamps = new RoomLight
        {
            Positions = new[] { new Vector4(-2.4f, .7f, 1.3f), new Vector4(2.2f, 3.7f, .4f), new Vector4(-1.2f, 3.6f, -.4f), new Vector4(0f, 4.6f, -2.8f) },
            Colours = new[] { new Vector4(2.4f, 1.5f, .75f), new Vector4(5.6f, 4.1f, 2.7f), new Vector4(4.6f, 3.6f, 2.6f), new Vector4(4.6f, 5.4f, 7.2f) },
            AmbientTop = new Vector4(.080f, .088f, .112f),
            AmbientBottom = new Vector4(.056f, .048f, .042f),
            Fire = new Vector3(-2.6f, .5f, 1.6f),
            Flicker = .5f
        };

        private readonly Performer _ned = new Performer
        {
            Key = "ned", Speakers = new[] { "Ned Nickerson" }, Feet = InnContent.NedFeet, LooksAt = InnContent.Viewpoints["porch"], Posture = Posture.Standing,
            Places = new[] { "porch", "tower" }, TalkFrom = "porch", Greeting = InnContent.NedArrival, ReturnLine = "ned_iagain", Goodbye = new[] { "ned_ibye" }, Questions = InnContent.NedQuestions
        };

        private readonly Performer _jim = new Performer
        {
            Key = "jim", Speakers = new[] { "Jim Archer" }, Feet = InnContent.JimFeet, LooksAt = InnContent.Viewpoints["porch"], Posture = Posture.Standing,
            Places = new[] { "porch" }, TalkFrom = "porch", Greeting = InnContent.JimArrival, ReturnLine = "jim_again", Goodbye = new[] { "jim_bye" }, Questions = InnContent.JimQuestions
        };

        private readonly Performer _helen = new Performer
        {
            Key = "helen", Speakers = new[] { "Helen Archer" }, Feet = InnContent.HelenFeet, LooksAt = InnContent.Viewpoints["lobby"], Posture = Posture.Standing,
            Places = new[] { "lobby" }, TalkFrom = "lobby", Greeting = InnContent.HelenArrival, ReturnLine = "helen_again", Goodbye = new[] { "helen_bye" }, Questions = InnContent.HelenQuestions
        };

        private readonly Performer _george = new Performer
        {
            Key = "george", Speakers = new[] { "George Fayne" }, Feet = InnContent.GeorgeFeet, LooksAt = InnContent.Viewpoints["court"], Posture = Posture.Standing,
            Places = new[] { "court" }, TalkFrom = "court", Greeting = InnContent.GeorgeArrival, ReturnLine = "george_iagain", Goodbye = new[] { "george_ibye" }, Questions = InnContent.GeorgeQuestions
        };

        private readonly Performer _burt = new Performer
        {
            Key = "burt", Speakers = new[] { "Burt Eddleton" }, Feet = InnContent.BurtFeet, LooksAt = InnContent.Viewpoints["court"], Posture = Posture.Standing,
            Places = new[] { "court" }, TalkFrom = "court", Greeting = InnContent.BurtArrival, ReturnLine = "burt_iagain", Goodbye = new[] { "burt_ibye" }, Questions = InnContent.BurtQuestions
        };

        private Performer[] _players;
        private GameObject _lakeLamp;

        public override string Key { get { return "inn"; } }
        public override string Title { get { return "The Mountaintop Inn"; } }
        public override string Subtitle { get { return "Past one in the morning"; } }
        public override string StartPlace { get { return "porch"; } }
        public override float StartYaw { get { return 8f; } }
        public override Dictionary<string, Vector3> Viewpoints { get { return InnContent.Viewpoints; } }
        public override Hotspot[] Hotspots { get { return InnContent.Hotspots; } }
        public override Occluder[] Occluders { get { return new Occluder[0]; } }
        public override Performer[] Cast { get { return _players ?? (_players = new[] { _ned, _jim, _helen, _george, _burt }); } }
        public override Dictionary<string, string> Notes { get { return InnContent.JournalNotes; } }

        /// <summary>The player is Ned on the fort's side of the wall, and Nancy everywhere else.</summary>
        private bool AsNed { get { return Root.Place == "court" || Root.Place == "cells"; } }

        public override string Objective
        {
            get
            {
                if (Knows("logged")) { return "Find Ned. He's on the porch."; }
                if (Knows("hoisted")) { return AsNed ? "Use the radio, and tell Nancy the way is clear." : "Try the hidden door, beside the clock."; }
                if (Knows("door_found")) { return AsNed ? "Ask George about the crate against the hidden door." : "Use the radio. Ned and George can clear the door."; }
                if (Knows("gatekey")) { return AsNed ? "Go through the gate, and see how the prisoners walk." : "Use the radio. Ned has the key to the cells."; }
                if (Knows("split"))
                {
                    if (!Knows("register")) { return AsNed ? "Nancy may be able to find the tune. Use the radio to switch to her." : "Search the lobby. Did anyone write down the song?"; }
                    return AsNed ? "Put the pipes back, so they play the tune in the register." : "Use the radio, and give Ned the tune.";
                }

                return "Ask Jim how he wants to search the place.";
            }
        }

        private string Step
        {
            get
            {
                if (Knows("logged")) { return "i_porch"; }
                if (Knows("hoisted")) { return "i_log"; }
                if (Knows("door_found")) { return "i_hoist"; }
                if (Knows("gatekey")) { return "i_cells"; }
                if (!Knows("split")) { return "i_meet"; }
                return KnowsAll("register", "radioed") ? "i_pipes" : "i_radio";
            }
        }

        public override string HintKey { get { return AsNed ? null : Step; } }

        public override string QuietHint
        {
            get
            {
                switch (AsNed ? Step : "")
                {
                    case "i_radio": return "No telephone in a fort. Nancy's side has one, and it might have that tune, too. The radio's on the barrel.";
                    case "i_pipes": return "No telephone in a fort. All right. Long pipe, low note. Half as long is an octave up. And that plugged one is lower than it looks.";
                    case "i_cells": return "No telephone in a fort. Well, the closer that paper man gets to the lamp, the bigger his shadow ought to be.";
                    case "i_hoist": return "No telephone in a fort. But two hundred pounds, shared out among enough strands of rope, isn't so bad.";
                    case "i_log": return "No telephone in a fort. The door's clear, so I should tell Nancy. The radio will do.";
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
            return place == "porch" && Knows("logged") ? "porch2" : place;
        }

        public override float Facing(string from, string to)
        {
            return to == "porch" ? 172f : to == "court" ? 14f : to == "lobby" && from == "tower" ? 60f : 0f;
        }

        public override string Music(string place)
        {
            return place == "porch" && Knows("logged") ? "music_porch" : place == "court" || place == "cells" ? "music_fort" : "music_inn";
        }

        public override string Ambience(string place)
        {
            return place == "lobby" ? "amb_lobby" : place == "cells" ? "amb_cellar" : "amb_mountain";
        }

        public override string Steps(string from, string to)
        {
            return from == "tower" || to == "tower" ? "sfx_stairs" : "sfx_steps";
        }

        public override RoomLight Light(string place)
        {
            switch (place)
            {
                case "porch": return Knows("logged") ? DawnLight : PorchLamps;
                case "tower": return TowerLamps;
                case "court":
                case "cells": return CourtLamps;
                default: return LobbyLamps;
            }
        }

        public override Vector3 Feet(Performer performer)
        {
            if (performer != _ned)
            {
                return performer.Feet;
            }

            _ned.LooksAt = InnContent.Viewpoints[Root.Place == "tower" ? "tower" : "porch"];
            return Root.Place == "tower" ? InnContent.NedTowerFeet : Knows("logged") ? InnContent.NedRailFeet : InnContent.NedFeet;
        }

        public override bool Present(Performer performer)
        {
            if (performer == _ned)
            {
                return Root.Place == "tower" ? Knows("ned_waited") : !Knows("parted") || Knows("logged");
            }

            return performer != _jim || !Knows("logged");
        }

        public override bool Available(Hotspot hotspot)
        {
            switch (hotspot.Id)
            {
                case "enter": return Knows("split");
                case "jib": return Knows("door_found");
                default: return true;
            }
        }

        public override IEnumerator Arrived(string place)
        {
            if (place == "porch" && !Knows("met_ned"))
            {
                yield return Root.Converse(_ned);
            }
            else if (place == "porch" && Knows("logged"))
            {
                yield return Repair();
            }
            else if (place == "court" && Root.Known.Add("heard_song"))
            {
                Root.Hush = true;
                Root.Play("sfx_song_wrong");
                yield return new WaitForSeconds(5.2f);
                Root.Scene(true);
                yield return Root.SayAll(InnContent.Singing);
                Root.Scene(false);
                Root.Hush = false;
                Root.Hud.ClearWords();
                yield return Root.Release();
            }
            else if (place == "cells" && Root.Known.Add("saw_cells"))
            {
                yield return Root.Say("ned_cells_1");
                Root.Hud.ClearWords();
            }
            else if (place == "tower" && Root.Known.Add("saw_tower"))
            {
                yield return Root.Say("nancy_tower_1");
                if (Knows("ned_waited"))
                {
                    yield return Root.Say("ned_tower_1");
                    yield return Root.Release();
                }

                Root.Hud.ClearWords();
            }
        }

        public override IEnumerator TalkEnded()
        {
            if (Knows("split") && Root.Known.Add("parted"))
            {
                Root.Hud.ClearWords();
                yield return Root.Fade(1f, .6f, null);
                Root.Play("sfx_steps");
                Root.Arrive("porch");
                yield return new WaitForSeconds(.8f);
                yield return Root.Fade(0f, .7f, null);
            }
        }

        public override IEnumerator Use(Hotspot hotspot)
        {
            switch (hotspot.Id)
            {
                case "radio": return UseRadio();
                case "pipes": return WorkPipes();
                case "gate": return Knows("gatekey") ? null : Remark("ned_look_gate");
                case "turntable": return WorkShadow();
                case "jib": return TryDoor();
                case "log": return ReadLog();
                default: return null;
            }
        }

        public override IEnumerator Answered(string question)
        {
            if (question != "g_crate" || Knows("hoisted"))
            {
                yield break;
            }

            Root.Hud.ClearWords();
            bool solved = false;
            yield return Root.Solve(done => new HoistPanel(Root.Hud, Root.Play, () => { solved = true; done(); }, done));
            if (!solved)
            {
                yield break;
            }

            Root.Play("sfx_hoist");
            yield return new WaitForSeconds(2.2f);
            Root.Learn("hoisted");
            Root.Play("sting_discovery");
            yield return Root.Say("george_hoist_done");
        }

        private IEnumerator Remark(string line)
        {
            yield return Root.Say(line);
            Root.Hud.ClearWords();
        }

        private IEnumerator UseRadio()
        {
            bool ned = AsNed;
            Root.Play("sfx_radio");
            if (!ned && Root.Known.Add("radioed"))
            {
                yield return Root.SayAll(InnContent.FirstCall);
            }

            int choice = -1;
            yield return Root.Choose(new[] { ned ? ToNancy : ToNed, Never }, i => choice = i);
            if (choice == 0)
            {
                yield return Switch(ned ? "lobby" : "court");
            }
        }

        private IEnumerator Switch(string place)
        {
            Root.Play("sfx_radio");
            yield return Root.Fade(1f, .5f, null);
            yield return Root.Card(place == "court" ? "Ned, in the fort" : "Nancy, in the inn", 1.2f);
            Root.Arrive(place);
            Root.Turn(place == "court" ? 14f : 40f, -4f);
            yield return Root.Fade(0f, .6f, null);
            yield return Arrived(place);
            if (place == "lobby" && Knows("hoisted") && Root.Known.Add("told_clear"))
            {
                yield return Root.Say("ned_door_clear");
                Root.Hud.ClearWords();
            }
        }

        private IEnumerator WorkPipes()
        {
            if (Knows("gatekey"))
            {
                Root.Play("sfx_song_right");
                yield return new WaitForSeconds(4f);
                yield break;
            }

            if (!Knows("register"))
            {
                yield return Remark("ned_look_pipes");
                yield break;
            }

            bool solved = false;
            yield return Root.Solve(done => new PipePanel(Root.Hud, Root.Play, Root.PlayLater, () => { solved = true; done(); }, done));
            if (!solved)
            {
                yield break;
            }

            yield return Root.Focus(InnContent.Room(-5f, .2f, 2f), 40f, .8f);
            Root.Hush = true;
            Root.Play("sfx_song_right");
            yield return new WaitForSeconds(4.6f);
            Root.Learn("gatekey");
            yield return Root.SayAll(InnContent.PipesSolved);
            Root.Hush = false;
            Root.Hud.ClearWords();
            yield return Root.Release();
        }

        private IEnumerator WorkShadow()
        {
            if (!Knows("door_found") && Root.Known.Add("called_bars"))
            {
                Root.Play("sfx_radio");
                yield return Root.Say("nancy_bars_1");
                Root.Hud.ClearWords();
            }

            bool solved = false;
            yield return Root.Solve(done => new ShadowPanel(Root.Hud, Root.Play, () => { solved = true; done(); }, done));
            if (!solved || Knows("door_found"))
            {
                yield break;
            }

            yield return Root.Focus(InnContent.Room(0f, 9.6f, 1.7f), 34f, 1f);
            Root.Play("sting_discovery");
            Root.Learn("door_found");
            yield return Root.SayAll(InnContent.ShadowSolved);
            Root.Hud.ClearWords();
            yield return Root.Release();
        }

        private IEnumerator TryDoor()
        {
            if (!Knows("hoisted"))
            {
                yield return Remark("look_jib_stuck");
                yield break;
            }

            if (!KnowsAny("ned_waited", "ned_alone"))
            {
                Root.Hush = true;
                yield return Root.Dim(.55f, .5f);
                Root.Play("sfx_radio");
                yield return new WaitForSeconds(.7f);
                yield return Root.SayAll(InnContent.Intruding);
                yield return Root.Dim(1f, .8f);
                int choice = -1;
                yield return Root.Choose(new[] { Wait, Alone }, i => choice = i);
                Root.Known.Add(choice == 0 ? "ned_waited" : "ned_alone");
                yield return Root.SayAll(choice == 0 ? InnContent.Waited : InnContent.Alone);
                Root.Hush = false;
                Root.Hud.ClearWords();
            }

            Root.Play("sfx_groan");
            yield return Root.Climb("tower");
        }

        private bool KnowsAny(string one, string other)
        {
            return Knows(one) || Knows(other);
        }

        private IEnumerator ReadLog()
        {
            if (Root.Known.Add("saw_log"))
            {
                Root.Play("sfx_paper");
                Root.Hud.OpenCloseUp("signals");
                yield return Root.Say("look_log");
            }

            Root.Hud.ClearWords();
            bool solved = false;
            yield return Root.Solve(done => new GridPanel(Root.Hud, Root.Play, StopFour.SignalLog, () => { solved = true; done(); }, done));
            if (!solved || Knows("logged"))
            {
                yield break;
            }

            Root.Play("sting_discovery");
            yield return Root.SayAll(InnContent.LogSolved);
            if (!Knows("tmap"))
            {
                yield return Root.Focus(InnContent.Room(-2.55f, 0f, 1.57f), 34f, 1.2f);
                Root.Play("sfx_paper");
                Root.Hud.OpenCloseUp("ways");
                Root.Learn("tmap");
                yield return Root.Say("look_tmap");
                Root.Hud.CloseModal();
                yield return Root.Release();
            }

            Root.Learn("logged");
            Root.Hud.ShowNote("I should find Ned. He'll be on the porch by now, and it's nearly morning.");
        }

        private IEnumerator Repair()
        {
            Root.Scene(true);
            yield return Root.Say(Knows("ned_shared") ? "nancy_p_told" : "nancy_p_hid");
            yield return Root.Say("ned_p_1");
            if (Knows("ned_waited"))
            {
                yield return Root.Say("ned_p_waited");
            }

            yield return Root.SayAll(InnContent.Promise);
            Root.Learn("promised");
            int choice = -1;
            yield return Root.Choose(new[] { Hand, Chair }, i => choice = i);
            Root.Known.Add(choice == 0 ? "ned_held" : "ned_sat");
            yield return Root.Say(choice == 0 ? "ned_p_hand" : "ned_p_chair");
            Root.StartCoroutine(Signal());
            yield return Root.Say("ned_p_3");
            Root.Scene(false);
            yield return Root.Focus(InnContent.LakeLamp, 17f, 2.4f);
            yield return new WaitForSeconds(3.5f);
            yield return Root.Say(InnContent.Together[0]);
            Root.Scene(true);
            for (int i = 1; i < InnContent.Together.Length; i++)
            {
                yield return Root.Say(InnContent.Together[i]);
            }

            Root.Scene(false);
            Root.Hud.ClearWords();
            yield return Root.Focus(InnContent.LakeLamp, 30f, 2.5f);
            yield return new WaitForSeconds(2f);
            Root.Known.Add("finished");
            yield return Root.Fade(1f, 2f, null);
            Object.Destroy(_lakeLamp);
            yield return Root.Card("The tour continues at the Shell Collection\n<size=26>End of this section. Thank you for playing.</size>", 6f);
            Root.ShowMenu();
        }

        /// <summary>The lamp across the lake, flashing HOME in Morse code until the scene ends.</summary>
        private IEnumerator Signal()
        {
            const int size = 64;
            Texture2D glow = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int i = 0; i < size * size; i++)
            {
                float r = Vector2.Distance(new Vector2(i % size + .5f, i / size + .5f), Vector2.one * size / 2f) / (size / 2f);
                glow.SetPixel(i % size, i / size, new Color(1f, .90f, .68f, Mathf.Clamp01(Mathf.Pow(Mathf.Clamp01(1f - r), 2.6f) + Mathf.Clamp01(1.6f - r * 14f))));
            }

            glow.Apply();
            GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.Destroy(lamp.GetComponent<Collider>());
            lamp.name = "LakeLamp";
            _lakeLamp = lamp;
            lamp.transform.position = InnContent.LakeLamp;
            lamp.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            lamp.transform.localScale = Vector3.one * 5f;
            Material material = new Material(Resources.Load<Shader>("Shaders/Ghost")) { mainTexture = glow };
            lamp.GetComponent<MeshRenderer>().sharedMaterial = material;
            while (lamp != null)
            {
                foreach (char mark in ".... --- -- .   ")
                {
                    material.SetFloat("_Strength", mark == ' ' ? 0f : 1f);
                    yield return new WaitForSeconds(mark == '-' ? .66f : mark == '.' ? .22f : .44f);
                    material.SetFloat("_Strength", 0f);
                    yield return new WaitForSeconds(.2f);
                    if (lamp == null)
                    {
                        yield break;
                    }
                }
            }
        }

        public override IEnumerator Tour(string folder)
        {
            yield return new WaitUntil(() => Root.SpokenId == "ned_ihi_1" || Root.SkipNow());
            yield return new WaitForSeconds(1.3f);
            yield return Root.Shot(folder, "i01_ned");
            yield return Root.UntilChoice();
            Root.Press(InnContent.NedQuestions[0].Text);
            yield return Root.UntilChoice();
            Root.Press(ExplorationHud.LeaveLabel);
            yield return Root.UntilFree();
            Root.Turn(0f, 2f);
            yield return Root.Shot(folder, "i02_porch");
            Root.Turn(172f, -6f);
            yield return Root.Shot(folder, "i03_valley");
            Root.Turn(100f, 8f);
            yield return Root.Shot(folder, "i04_fort");
            yield return Root.Do("jim");
            yield return new WaitUntil(() => Root.SpokenId == "jim_hi_2" || Root.SkipNow());
            yield return new WaitForSeconds(1.3f);
            yield return Root.Shot(folder, "i05_jim");
            yield return Root.UntilChoice();
            Root.Press(InnContent.JimQuestions[1].Text);
            yield return Root.UntilChoice();
            Root.Press(ExplorationHud.LeaveLabel);
            yield return Root.UntilFree();
            yield return Root.Do("enter");
            yield return Root.UntilFree();
            Root.Turn(0f, -4f);
            yield return Root.Shot(folder, "i06_lobby");
            Root.Turn(-62f, 0f);
            yield return Root.Shot(folder, "i07_clock");
            Root.Turn(80f, -8f);
            yield return Root.Shot(folder, "i08_desk");
            yield return Root.Do("helen");
            yield return new WaitUntil(() => Root.SpokenId == "helen_hi_1" || Root.SkipNow());
            yield return new WaitForSeconds(1.3f);
            yield return Root.Shot(folder, "i09_helen");
            yield return Root.UntilChoice();
            Root.Press(InnContent.HelenQuestions[2].Text);
            yield return Root.UntilChoice();
            Root.Press(ExplorationHud.LeaveLabel);
            yield return Root.UntilFree();
            foreach (string id in new[] { "clock", "moose", "tray", "bars" })
            {
                yield return Root.Do(id);
                yield return Root.UntilFree();
            }

            yield return Root.Do("register");
            yield return new WaitUntil(() => Root.SpokenId == "look_register" || Root.SkipNow());
            yield return Root.Shot(folder, "i10_register");
            yield return Root.UntilFree();
            Root.Hud.CloseModal();
            Root.CallHome();
            yield return Root.UntilChoice();
            yield return Root.Shot(folder, "i11_phone");
            Root.Press(ExplorationRoot.HintLabels[0]);
            yield return Root.UntilFree();
            yield return Radio(ToNed);
            yield return Root.UntilFree();
            Root.Turn(0f, 2f);
            yield return Root.Shot(folder, "i12_court");
            Root.Turn(-75f, 0f);
            yield return Root.Shot(folder, "i13_pipes");
            Root.Turn(55f, 0f);
            yield return Root.Shot(folder, "i14_hoist");
            yield return Root.Do("gate");
            yield return Root.UntilFree();
            foreach (string key in new[] { "george", "burt" })
            {
                yield return Root.Do(key);
                yield return new WaitUntil(() => Root.SpokenId == key + "_ihi_1" || Root.SkipNow());
                yield return new WaitForSeconds(1.3f);
                yield return Root.Shot(folder, "i15_" + key);
                yield return Root.UntilChoice();
                Root.Press((key == "george" ? InnContent.GeorgeQuestions : InnContent.BurtQuestions)[0].Text);
                yield return Root.UntilChoice();
                Root.Press(ExplorationHud.LeaveLabel);
                yield return Root.UntilFree();
            }

            yield return Root.Do("pipes");
            yield return new WaitUntil(() => Root.Solving || Root.SkipNow());
            yield return null;
            ((PipePanel)Root.Puzzle).Fill(false);
            Root.Press("Let the wind blow");
            yield return Root.Shot(folder, "i16_pipes_wrong");
            ((PipePanel)Root.Puzzle).Fill(true);
            yield return Root.Shot(folder, "i17_pipes");
            Root.Press("Let the wind blow");
            yield return Root.UntilFree();
            yield return Root.Do("gate");
            yield return Root.UntilFree();
            Root.Turn(0f, -6f);
            yield return Root.Shot(folder, "i18_cells");
            yield return Root.Do("chains");
            yield return Root.UntilFree();
            yield return Root.Do("turntable");
            yield return new WaitUntil(() => Root.Solving || Root.SkipNow());
            yield return null;
            ((ShadowPanel)Root.Puzzle).Set(1, 8);
            Root.Press("Hold it there");
            yield return Root.Shot(folder, "i19_shadow_small");
            ((ShadowPanel)Root.Puzzle).Set(1, 4);
            yield return Root.Shot(folder, "i20_shadow");
            Root.Press("Hold it there");
            yield return Root.UntilFree();
            yield return Root.Do("back");
            yield return Root.UntilFree();
            yield return Root.Do("george");
            yield return Root.UntilChoice();
            Root.Press(InnContent.GeorgeQuestions[1].Text);
            yield return new WaitUntil(() => Root.Solving || Root.SkipNow());
            yield return null;
            Root.Press("Leave it for now");
            yield return Root.UntilChoice();
            Root.Press(InnContent.GeorgeQuestions[1].Text);
            yield return new WaitUntil(() => Root.Solving || Root.SkipNow());
            yield return null;
            ((HoistPanel)Root.Puzzle).Set(5);
            Root.Press("Pull!");
            yield return Root.Shot(folder, "i21_hoist_long");
            ((HoistPanel)Root.Puzzle).Set(4);
            yield return Root.Shot(folder, "i22_hoist");
            Root.Press("Pull!");
            yield return Root.UntilChoice();
            Root.Press(ExplorationHud.LeaveLabel);
            yield return Root.UntilFree();
            yield return Radio(ToNancy);
            yield return Root.UntilFree();
            Root.ToggleJournal();
            yield return Root.Shot(folder, "i23_journal");
            Root.Hud.CloseModal();
            yield return Root.Do("jib");
            yield return Root.UntilChoice();
            yield return Root.Shot(folder, "i24_choice");
            Root.Press(Wait);
            yield return Root.UntilFree();
            Root.Turn(0f, -4f);
            yield return Root.Shot(folder, "i25_tower");
            Root.Turn(88f, -14f);
            yield return Root.Shot(folder, "i26_desk");
            Root.Turn(-60f, -2f);
            yield return Root.Shot(folder, "i27_ned_tower");
            foreach (string id in new[] { "lamp", "chair", "tin" })
            {
                yield return Root.Do(id);
                yield return Root.UntilFree();
            }

            yield return Root.Do("log");
            yield return new WaitUntil(() => Root.SpokenId == "look_log" || Root.SkipNow());
            yield return Root.Shot(folder, "i28_log");
            yield return new WaitUntil(() => Root.Solving || Root.SkipNow());
            yield return null;
            ((GridPanel)Root.Puzzle).Fill();
            yield return Root.Shot(folder, "i29_log_done");
            Root.Press(PuzzlePanel.CheckLabel);
            yield return new WaitUntil(() => Root.SpokenId == "look_tmap" || Root.SkipNow());
            yield return Root.Shot(folder, "i30_map");
            yield return Root.UntilFree();
            yield return Root.Do("down");
            yield return Root.UntilFree();
            yield return Root.Do("leave");
            yield return new WaitUntil(() => Root.SpokenId == "ned_p_1" || Root.SkipNow());
            yield return new WaitForSeconds(1.3f);
            yield return Root.Shot(folder, "i31_repair");
            yield return Root.UntilChoice();
            yield return Root.Shot(folder, "i32_choice");
            Root.Press(Hand);
            yield return new WaitUntil(() => Root.SpokenId == "nancy_p_4" || Root.SkipNow());
            for (int i = 0; i < 5; i++)
            {
                yield return Root.Shot(folder, "i33_signal" + i);
                yield return new WaitForSeconds(.27f);
            }

            yield return new WaitUntil(() => Root.SpokenId == "ned_p_5" || Root.SkipNow());
            yield return new WaitForSeconds(1f);
            yield return Root.Shot(folder, "i34_together");
            yield return new WaitUntil(() => Root.InMenu || Root.SkipNow());
            yield return new WaitForSeconds(1f);
            yield return Root.Shot(folder, "i35_menu");
        }

        private IEnumerator Radio(string label)
        {
            yield return Root.Do("radio");
            yield return Root.UntilChoice();
            Root.Press(label);
        }
    }
}
