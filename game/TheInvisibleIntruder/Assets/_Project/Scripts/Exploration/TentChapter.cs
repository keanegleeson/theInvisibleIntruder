using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>Madame Tarantella's Prophecy Tent: the sitting, the machine behind the curtain, and Nancy's turn to tell a fortune.</summary>
    public sealed class TentChapter : Chapter
    {
        private static readonly Performer George = new Performer
        {
            Key = "george", Speakers = new[] { "George Fayne" }, Feet = TentContent.GeorgeFeet, LooksAt = TentContent.Viewpoints["field"], Posture = Posture.Standing,
            Places = new[] { "field", "generator" }, TalkFrom = "field", Greeting = TentContent.Arrival, ReturnLine = "george_again", Goodbye = new[] { "george_bye" }, Questions = TentContent.GeorgeQuestions
        };

        private static readonly Performer Madame = new Performer
        {
            Key = "tarantella", Speakers = new[] { "Madame Tarantella", "Mabel Grubb" }, Feet = TentContent.MadameFeet, LooksAt = TentContent.Viewpoints["table"], Posture = Posture.Seated,
            Places = new[] { "parlor", "table" }, TalkFrom = "table", ReturnLine = "mt_again", Goodbye = new[] { "mt_bye" }, Questions = TentContent.MadameQuestions
        };

        private static readonly Performer Bess = new Performer
        {
            Key = "bess", Speakers = new[] { "Bess Marvin" }, Feet = TentContent.BessFeet, LooksAt = TentContent.Viewpoints["table"], Posture = Posture.Seated,
            Places = new[] { "parlor", "table" }, TalkFrom = "table", ReturnLine = "bess_again", Goodbye = new[] { "bess_bye" }, Questions = TentContent.BessQuestions
        };

        private static readonly Performer[] Players = { George, Madame, Bess };

        private static readonly RoomLight FieldLamps = new RoomLight
        {
            Positions = new[] { new Vector4(.2f, 2.5f, -8.4f), new Vector4(2.6f, 2.9f, -6.8f), new Vector4(0f, 1.8f, -3.9f), new Vector4(-5f, 9f, 1f) },
            Colours = new[] { new Vector4(6.4f, 4.5f, 2.9f), new Vector4(1.3f, .82f, .46f), new Vector4(2.1f, .82f, .34f), new Vector4(16f, 21f, 30f) },
            AmbientTop = new Vector4(.055f, .070f, .105f),
            AmbientBottom = new Vector4(.030f, .032f, .036f),
            Fire = new Vector3(0f, 1.2f, -4f),
            Flicker = .35f
        };

        private static readonly RoomLight ParlorLamps = new RoomLight
        {
            Positions = new[] { new Vector4(-.46f, 1.10f, .92f), new Vector4(.50f, 1.08f, .72f), new Vector4(0f, 2.55f, .55f), new Vector4(-.2f, 1.75f, -1.3f) },
            Colours = new[] { new Vector4(.40f, .22f, .10f), new Vector4(.36f, .20f, .09f), new Vector4(1.5f, .96f, .56f), new Vector4(3.1f, 1.95f, 1.2f) },
            AmbientTop = new Vector4(.10f, .066f, .055f),
            AmbientBottom = new Vector4(.075f, .032f, .032f),
            Fire = new Vector3(-.45f, 1.0f, .94f),
            Flicker = .8f
        };

        private Coroutine _tremor;
        private bool _guttering;

        public override string Key { get { return "tent"; } }
        public override string Title { get { return "Madame Tarantella's Tent"; } }
        public override string Subtitle { get { return "Halloran's field, the following evening"; } }
        public override string StartPlace { get { return "field"; } }
        public override float StartYaw { get { return 4f; } }
        public override Dictionary<string, Vector3> Viewpoints { get { return TentContent.Viewpoints; } }
        public override Hotspot[] Hotspots { get { return TentContent.Hotspots; } }
        public override Occluder[] Occluders { get { return TentContent.Occluders; } }
        public override Performer[] Cast { get { return Players; } }
        public override Dictionary<string, string> Notes { get { return TentContent.JournalNotes; } }

        private bool Ready { get { return KnowsAll("machine", "orders", "seated"); } }

        public override string Objective
        {
            get
            {
                if (Ready) { return "Go back through the curtain and tell Madame's fortune."; }
                if (Knows("distracted"))
                {
                    if (!Knows("machine")) { return "Madame is outside. Find out how the thunder works."; }
                    return Knows("orders") ? "Find out who sat beside Mrs. Halloran on Thursday." : "Search the desk before Madame comes back.";
                }

                if (Knows("sorted")) { return "Ask Bess to draw Madame outside."; }
                if (Knows("seance")) { return "Look around the parlor, and compare notes with Bess."; }
                return Knows("met_george") ? "Go in and see Madame Tarantella." : "Find George outside the tent.";
            }
        }

        public override string HintKey
        {
            get
            {
                if (Knows("distracted")) { return Ready ? "t_confront" : !Knows("machine") ? "t_machine" : !Knows("orders") ? "t_desk" : "t_seats"; }
                return !Knows("seance") ? "t_meet" : Knows("sorted") ? "t_lure" : KnowsAll("b_lavender", "ball") ? "t_sort" : "t_look";
            }
        }

        public override float Facing(string from, string to)
        {
            return Set(from) == "back" ? -20f : 0f;
        }

        public override string Set(string place)
        {
            return place == "field" || place == "generator" ? "field" : place == "back" ? "back" : "parlor";
        }

        public override string Music(string place)
        {
            return Set(place) == "field" ? "music_tent_far" : "music_tent";
        }

        public override string Ambience(string place)
        {
            return Set(place) == "field" ? "amb_field" : "amb_tent";
        }

        public override string Steps(string from, string to)
        {
            return Set(from) != Set(to) ? "sfx_canvas" : Set(from) == "field" ? "sfx_grass" : "sfx_steps";
        }

        public override RoomLight Light(string place)
        {
            return Set(place) == "field" ? FieldLamps : ParlorLamps;
        }

        public override bool Present(Performer performer)
        {
            return performer == George || !Knows("distracted") || Knows("accusing");
        }

        public override bool Available(Hotspot hotspot)
        {
            return hotspot.Id == "leave" || hotspot.CloseUp == "phone_field" ? !Knows("distracted") : true;
        }

        public override IEnumerator Arrived(string place)
        {
            if (Set(place) != "parlor")
            {
                yield break;
            }

            if (!Knows("seance"))
            {
                yield return Sitting();
            }
            else if (Ready)
            {
                yield return Accuse();
            }
        }

        public override IEnumerator Use(Hotspot hotspot)
        {
            switch (hotspot.Id)
            {
                case "enter": return Knows("met_george") ? null : MeetGeorgeFirst();
                case "curtain": return Knows("distracted") ? null : TooSoon();
                case "machine": return WorkMachine();
                case "cards": return SortCards();
                default: return null;
            }
        }

        private IEnumerator MeetGeorgeFirst()
        {
            yield return Root.Converse(George);
        }

        private IEnumerator TooSoon()
        {
            yield return Root.Say("look_too_soon");
            Root.Hud.ClearWords();
        }

        public override IEnumerator Looked(string id)
        {
            if (Ready && Root.Known.Add("ready"))
            {
                Root.Hud.CloseModal();
                Root.Play("sting_discovery");
                yield return Root.Say("ready_confront");
            }
        }

        public override IEnumerator Answered(string question)
        {
            if (question == "g_ned" && !Knows("ned_told") && !Knows("ned_waits"))
            {
                int choice = -1;
                yield return Root.Choose(new[] { "Not yet. I'll tell him tonight. All of it.", "No. He'll only worry." }, i => choice = i);
                Root.Known.Add(choice == 0 ? "ned_told" : "ned_waits");
                yield return Root.SayAll(choice == 0 ? TentContent.TellNed : TentContent.WaitNed);
            }
            else if (question == "b_sort" && !Knows("sorted"))
            {
                Root.Hud.ClearWords();
                bool solved = false;
                yield return Root.Solve(done => new ClaimPanel(Root.Hud, Root.Play, () => { solved = true; done(); }, done));
                if (!solved)
                {
                    yield break;
                }

                Root.Learn("sorted");
                Root.Play("sting_discovery");
                yield return Root.SayAll(new[] { "nancy_sort_done", "bess_sort_done" });
            }
            else if (question == "b_distract")
            {
                Root.LeaveTalk = true;
                yield return Root.Fade(1f, .8f, null);
                Root.Play("sfx_canvas");
                Root.Known.Add("distracted");
                Root.Arrive("parlor");
                Root.Turn(18f, -3f);
                yield return new WaitForSeconds(1.2f);
                yield return Root.Fade(0f, .8f, null);
            }
        }

        public override bool SkipsGoodbye()
        {
            return Knows("distracted");
        }

        private IEnumerator Sitting()
        {
            Root.Turn(0f, -4f);
            Root.Scene(true);
            yield return Root.SayAll(TentContent.Welcome);
            Root.Hud.ClearWords();
            yield return Root.Fade(1f, .5f, null);
            Root.Play("sfx_steps");
            Root.Arrive("table");
            Root.Turn(0f, -3f);
            yield return Root.Fade(0f, .7f, null);
            yield return Root.Dim(.42f, 1.6f);
            Root.Play("sfx_thunder_low");
            _tremor = Root.StartCoroutine(Root.Tremble(5f, .10f));
            yield return Root.SayAll(TentContent.SeanceOne);
            Root.Play("sfx_storm");
            _tremor = Root.StartCoroutine(Root.Tremble(7.5f, .55f));
            Root.StartCoroutine(Gutter(6f));
            yield return new WaitForSeconds(1.6f);
            yield return Root.SayAll(TentContent.SeanceTwo);
            Root.Hud.ClearWords();
            yield return new WaitForSeconds(2.2f);
            _guttering = false;
            yield return Root.Dim(1f, 1.8f);
            yield return Root.SayAll(TentContent.SeanceThree);
            Root.Play("sfx_paper");
            Root.Hud.OpenCloseUp("note");
            yield return Root.Say(TentContent.AfterNote[0]);
            Root.Hud.CloseModal();
            yield return Root.Say(TentContent.AfterNote[1]);
            Root.Learn("seance");
            Root.Learn("note");
            Root.Known.Add("met_tarantella");
            Root.Known.Add("met_bess");
            Root.Scene(false);
            Root.Hud.ClearWords();
            yield return Root.Release();
        }

        /// <summary>The candles duck and flare while the storm runs.</summary>
        private IEnumerator Gutter(float seconds)
        {
            _guttering = true;
            for (float t = 0; t < seconds && _guttering; t += Time.deltaTime)
            {
                Root.Lamps = .34f + .30f * Mathf.PerlinNoise(Time.time * 9f, 2f);
                yield return null;
            }

            _guttering = false;
        }

        private IEnumerator WorkMachine()
        {
            if (Root.Known.Add("saw_machine"))
            {
                yield return Root.Say("look_machine");
            }

            Root.Hud.ClearWords();
            bool solved = false;
            yield return Root.Solve(done => new StormPanel(Root.Hud, Root.Play, () => { solved = true; done(); }, done));
            if (!solved)
            {
                yield break;
            }

            Root.Play("sfx_storm");
            Root.StartCoroutine(Root.Tremble(7f, .6f));
            yield return new WaitForSeconds(5.2f);
            if (!Knows("machine"))
            {
                Root.Learn("machine");
                yield return Root.Say("machine_done");
                yield return Looked("machine");
            }

            Root.Hud.ClearWords();
        }

        private IEnumerator SortCards()
        {
            if (Root.Known.Add("saw_cards"))
            {
                yield return Root.Say("look_cards");
            }

            Root.Hud.ClearWords();
            bool solved = false;
            yield return Root.Solve(done => new GridPanel(Root.Hud, Root.Play, TentContent.Seating, () => { solved = true; done(); }, done));
            if (solved && !Knows("seated"))
            {
                Root.Learn("seated");
                Root.Play("sting_discovery");
                yield return Root.Say("seating_done");
                yield return Looked("seated");
            }

            Root.Hud.ClearWords();
        }

        private IEnumerator Accuse()
        {
            yield return Root.Fade(1f, .5f, null);
            Root.Play("sfx_canvas");
            Root.Known.Add("accusing");
            Root.Arrive("table");
            Root.Turn(0f, -3f);
            Root.Scene(true);
            yield return Root.Fade(0f, .8f, null);
            yield return Root.SayAll(TentContent.AccuseOne);
            yield return Prove("machine", "mt_wrong");
            Root.StopTremble(_tremor);
            yield return Root.Say("nancy_c_2");
            Root.Play("sfx_storm");
            Root.StartCoroutine(Root.Tremble(6f, .7f));
            Root.StartCoroutine(Gutter(4.5f));
            yield return new WaitForSeconds(3.4f);
            yield return Root.Say(TentContent.Thunder[0]);
            _guttering = false;
            yield return Root.Dim(1f, .8f);
            yield return Root.SayAll(new[] { TentContent.Thunder[1], TentContent.Thunder[2] });
            yield return Prove("orders", "mabel_wrong");
            yield return Root.SayAll(TentContent.AccuseTwo);
            yield return Prove("seated", "mabel_wrong");
            yield return Root.SayAll(TentContent.AccuseThree);

            Root.Hud.ClearWords();
            Root.Hush = true;
            yield return new WaitForSeconds(1.6f);
            yield return Root.Focus(new Vector3(1.3f, .25f, -.2f), 40f, 1.4f);
            yield return Root.Dim(.35f, 1.2f);
            yield return Root.SayAll(TentContent.VoiceBelow);
            Root.Known.Add("finished");
            yield return Root.SayAll(TentContent.Ending);
            Root.Lamps = 0f;
            Root.Play("sfx_canvas");
            Root.Hud.ClearWords();
            Root.Scene(false);
            yield return new WaitForSeconds(1.2f);
            yield return Root.Fade(1f, .8f, null);
            yield return new WaitForSeconds(.8f);
            Root.Begin(new BarnChapter());
        }

        /// <summary>Nancy answers a claim with evidence. A wrong pick gets a retort and another try.</summary>
        private IEnumerator Prove(string answer, string retort)
        {
            List<string> keys = new List<string> { "seated", "machine", "orders" };
            List<string> labels = new List<string> { "Thursday's guest cards", "The machine behind the curtain", "The card with our names on it" };
            if (Knows("receipt")) { keys.Add("receipt"); labels.Add("Two receipts for one shell"); }
            if (Knows("map")) { keys.Add("map"); labels.Add("The map with five red circles"); }
            while (true)
            {
                int choice = -1;
                yield return Root.Choose(labels.ToArray(), i => choice = i);
                if (keys[choice] == answer)
                {
                    yield break;
                }

                yield return Root.Say(retort);
            }
        }

        public override IEnumerator Tour(string folder)
        {
            yield return new WaitUntil(() => !Root.Busy);
            yield return Root.Shot(folder, "t01_field");
            Root.Turn(-62f, -6f);
            yield return Root.Shot(folder, "t02_signs");
            Root.Turn(88f, -3f);
            yield return Root.Shot(folder, "t02b_booth");
            yield return Root.Do("phone");
            yield return Root.UntilChoice();
            yield return Root.Shot(folder, "t02c_phone");
            Root.Press(ExplorationRoot.HintLabels[2]);
            yield return Root.UntilFree();
            Root.Turn(4f, -3f);
            yield return Root.Do("george");
            yield return new WaitUntil(() => Root.Speaking);
            yield return new WaitForSeconds(1.5f);
            yield return Root.Shot(folder, "t03_george");
            yield return Root.UntilChoice();
            Root.Press(TentContent.GeorgeQuestions[2].Text);
            yield return Root.UntilChoice();
            yield return Root.Shot(folder, "t04_choice");
            Root.Press("Not yet. I'll tell him tonight. All of it.");
            yield return Root.UntilChoice();
            Root.Press(ExplorationHud.LeaveLabel);
            yield return Root.UntilFree();
            yield return Root.Shot(folder, "t05_george_wide");
            yield return Root.Do("to_generator");
            yield return Root.UntilFree();
            Root.Turn(12f, -14f);
            yield return Root.Shot(folder, "t06_generator");
            yield return Root.Do("hose");
            yield return Root.UntilFree();
            yield return Root.Do("to_field");
            yield return Root.UntilFree();
            yield return Root.Do("enter");
            yield return new WaitUntil(() => Root.SpokenId == "mt_hi_1");
            yield return new WaitForSeconds(1.4f);
            yield return Root.Shot(folder, "t07_welcome");
            foreach (string id in new[] { "bess_in_1", "mt_s_2", "bess_s_2", "mt_s_6", "nancy_s_2" })
            {
                yield return new WaitUntil(() => Root.SpokenId == id || Root.SkipNow());
                yield return new WaitForSeconds(1.3f);
                yield return Root.Shot(folder, "t08_" + id);
            }

            yield return Root.UntilFree();
            Root.Turn(0f, -6f);
            yield return Root.Shot(folder, "t09_table");
            yield return Root.Do("ball");
            yield return Root.UntilFree();
            yield return Root.Do("bess");
            yield return Root.UntilChoice();
            Root.Press(TentContent.BessQuestions[0].Text);
            yield return Root.UntilChoice();
            Root.Press(TentContent.BessQuestions[2].Text);
            yield return new WaitUntil(() => Root.Solving || Root.SkipNow());
            yield return null;
            ((ClaimPanel)Root.Puzzle).Fill(false);
            yield return Root.Shot(folder, "t10_claims");
            ((ClaimPanel)Root.Puzzle).Fill(true);
            Root.Press(PuzzlePanel.CheckLabel);
            yield return Root.UntilChoice();
            Root.Press(TentContent.BessQuestions[3].Text);
            yield return Root.UntilFree();
            Root.Turn(0f, -4f);
            yield return Root.Shot(folder, "t11_empty_parlor");
            Root.CallHome();
            yield return Root.UntilChoice();
            yield return Root.Shot(folder, "t11b_desk_phone");
            Root.Press(ExplorationRoot.HintLabels[2]);
            yield return Root.UntilFree();
            yield return Root.Do("curtain");
            yield return Root.UntilFree();
            Root.Turn(-14f, -8f);
            yield return Root.Shot(folder, "t12_back_machine");
            Root.Turn(62f, -12f);
            yield return Root.Shot(folder, "t13_back_desk");
            foreach (string id in new[] { "orders", "receipt", "map" })
            {
                yield return Root.Do(id);
                yield return new WaitForSeconds(.6f);
                yield return Root.Shot(folder, "t14_" + id);
                yield return Root.UntilFree();
                Root.Hud.CloseModal();
            }

            yield return Root.Do("crate");
            yield return Root.UntilFree();
            yield return Root.Do("tube");
            yield return Root.UntilFree();
            yield return Root.Do("machine");
            yield return new WaitUntil(() => Root.Solving || Root.SkipNow());
            ((StormPanel)Root.Puzzle).Pull("BELLOWS");
            ((StormPanel)Root.Puzzle).Pull("RAIN");
            yield return new WaitForSeconds(.4f);
            yield return Root.Shot(folder, "t15_levers");
            foreach (string lever in new[] { "VALVE", "PIPE", "SHEET" })
            {
                ((StormPanel)Root.Puzzle).Pull(lever);
            }

            yield return Root.UntilFree();
            yield return Root.Do("cards");
            yield return new WaitUntil(() => Root.Solving || Root.SkipNow());
            yield return null;
            ((GridPanel)Root.Puzzle).Fill();
            yield return Root.Shot(folder, "t16_seating");
            Root.Press(PuzzlePanel.CheckLabel);
            yield return Root.UntilFree();
            Root.ToggleJournal();
            yield return Root.Shot(folder, "t17_journal");
            Root.Hud.CloseModal();
            yield return Root.Do("to_front");
            yield return Root.UntilChoice();
            yield return Root.Shot(folder, "t18_accuse");
            Root.Press("Thursday's guest cards");
            yield return Root.UntilChoice();
            Root.Press("The machine behind the curtain");
            yield return new WaitUntil(() => Root.SpokenId == "mabel_c_2" || Root.SkipNow());
            yield return new WaitForSeconds(1.3f);
            yield return Root.Shot(folder, "t19_mabel");
            yield return Root.UntilChoice();
            Root.Press("The card with our names on it");
            yield return Root.UntilChoice();
            Root.Press("Thursday's guest cards");
            yield return new WaitUntil(() => Root.SpokenId == "mabel_c_6" || Root.SkipNow());
            yield return new WaitForSeconds(1.3f);
            yield return Root.Shot(folder, "t20_mabel_afraid");
            yield return new WaitUntil(() => Root.SpokenId == "voice_t_1" || Root.SkipNow());
            yield return new WaitForSeconds(1f);
            yield return Root.Shot(folder, "t21_voice");
        }
    }
}
