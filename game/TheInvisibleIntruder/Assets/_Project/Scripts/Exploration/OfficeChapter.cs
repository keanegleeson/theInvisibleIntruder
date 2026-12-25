using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace TheInvisibleIntruder.Exploration
{
    /// <summary>Pine Grove Camp: Lena Hart, the missing key and the voice on the telephone.</summary>
    public sealed class OfficeChapter : Chapter
    {
        private static readonly Occluder[] Scenery = Array.ConvertAll(OfficeContent.Occluders, b => new Occluder { Area = b, Set = "inside" });

        private static readonly Performer[] Players =
        {
            new Performer
            {
                Key = "lena", Speakers = new[] { "Lena Hart" }, Feet = OfficeContent.LenaFeet, LooksAt = OfficeContent.Viewpoints["counter"],
                Posture = Posture.Counter, Places = new[] { "door", "counter" }, TalkFrom = "counter", Greeting = OfficeContent.Greeting,
                ReturnLine = OfficeContent.ReturnLine, Goodbye = OfficeContent.Goodbye, Questions = OfficeContent.Questions
            }
        };

        private static readonly RoomLight Lamps = new RoomLight
        {
            Positions = new[] { new Vector4(-.15f, 2.12f, 1.35f), new Vector4(-3.3f, 1.65f, .2f), new Vector4(0f, 2.48f, -.4f), new Vector4(1.15f, 2.6f, 2.75f) },
            Colours = new[] { new Vector4(1.7f, 1.15f, .70f), new Vector4(5.4f, 3.5f, 2.3f), new Vector4(1.7f, 1.2f, .78f), new Vector4(.95f, .62f, .36f) },
            AmbientTop = new Vector4(.12f, .088f, .062f),
            AmbientBottom = new Vector4(.075f, .043f, .027f),
            Fire = new Vector3(2.4f, .45f, .35f),
            Flicker = 1f
        };

        public override string Key { get { return "office"; } }
        public override string Title { get { return "Pine Grove Camp"; } }
        public override string Subtitle { get { return "Lake Sevanee, August 1969"; } }
        public override string StartPlace { get { return "door"; } }
        public override Dictionary<string, Vector3> Viewpoints { get { return OfficeContent.Viewpoints; } }
        public override Hotspot[] Hotspots { get { return OfficeContent.Hotspots; } }
        public override Occluder[] Occluders { get { return Scenery; } }
        public override Performer[] Cast { get { return Players; } }
        public override Dictionary<string, string> Notes { get { return OfficeContent.JournalNotes; } }

        private bool Ringing { get { return Knows("seven") && !Knows("phone_call"); } }

        public override string Objective
        {
            get
            {
                if (Ringing) { return "The office telephone is ringing. Answer it for Lena."; }
                if (KnowsAll("keys", "register")) { return "Ask Lena about Cabin 7."; }
                return Knows("met_lena") ? "Look around the office, and ask Lena questions." : "Speak to Lena Hart at the counter.";
            }
        }

        public override string HintKey
        {
            get { return Ringing ? null : !Knows("met_lena") ? "o_meet" : KnowsAll("keys", "register") ? "o_ask" : "o_look"; }
        }

        public override bool PhoneRinging { get { return Ringing; } }

        public override RoomLight Light(string place)
        {
            return Lamps;
        }

        public override IEnumerator Arrived(string place)
        {
            if (place == "counter" && !Knows("met_lena"))
            {
                yield return Root.Converse(Players[0]);
            }

            if (Ringing)
            {
                Root.Ring(true);
            }
        }

        public override IEnumerator Looked(string id)
        {
            if (KnowsAll("keys", "register") && Root.Known.Add("deduced"))
            {
                Root.Play("sting_discovery");
                yield return Root.Say(OfficeContent.DeductionLine);
            }
        }

        public override IEnumerator Answered(string question)
        {
            if (question == OfficeContent.KeyQuestion && !Knows("rang"))
            {
                Root.Known.Add("rang");
                Root.Play("sting_discovery");
                Root.LeaveTalk = true;
            }

            yield break;
        }

        public override bool SkipsGoodbye()
        {
            return Ringing;
        }

        public override IEnumerator TalkEnded()
        {
            if (Ringing)
            {
                yield return new WaitForSeconds(1.4f);
                Root.Ring(true);
                yield return new WaitForSeconds(2.1f);
                yield return Root.Say("lena_phone");
            }
        }

        public override IEnumerator Use(Hotspot hotspot)
        {
            return hotspot.Id == "phone" && Ringing ? AnswerPhone() : null;
        }

        private IEnumerator AnswerPhone()
        {
            Root.Ring(false);
            Root.Play("sfx_click");
            yield return Root.Focus(new Vector3(1.25f, 1.7f, 3f), 24f, .8f);
            yield return Root.SayAll(OfficeContent.PhoneCall);
            Root.Known.Add("phone_call");
            Root.Play("sfx_click");
            for (int i = 0; i < 5; i++)
            {
                Root.Lamps = i % 2 == 0 ? .25f : .8f;
                yield return new WaitForSeconds(.09f + i * .02f);
            }

            Root.Lamps = 0f;
            Root.Hud.ClearWords();
            yield return new WaitForSeconds(1.6f);
            yield return Root.Fade(1f, 1.2f, null);
            yield return new WaitForSeconds(.8f);
            Root.Begin(new TentChapter());
        }

        public override IEnumerator Tour(string folder)
        {
            yield return new WaitForSeconds(2f);
            yield return Root.Shot(folder, "o01_door");
            Root.CallHome();
            yield return Root.UntilChoice();
            yield return Root.Shot(folder, "o01b_phone");
            Root.Press(ExplorationRoot.HintLabels[2]);
            yield return Root.UntilFree();
            yield return Root.Do("to_counter");
            yield return new WaitUntil(() => Root.Speaking);
            yield return new WaitForSeconds(1.2f);
            yield return Root.Shot(folder, "o02_lena");
            yield return Root.UntilChoice();
            Root.Press(ExplorationHud.LeaveLabel);
            yield return Root.UntilFree();
            foreach (string id in new[] { "keys", "register" })
            {
                yield return Root.Do(id);
                yield return Root.UntilFree();
                Root.Hud.CloseModal();
            }

            yield return Root.Do("to_shelf");
            yield return Root.UntilFree();
            foreach (Hotspot book in Array.FindAll(Hotspots, h => h.CloseUp != null && h.From == "shelf"))
            {
                yield return Root.Do(book.Id);
                yield return Root.UntilFree();
                Root.Hud.CloseModal();
            }

            yield return Root.Do("to_stove");
            yield return Root.UntilFree();
            yield return Root.Do("to_counter");
            yield return Root.UntilFree();
            yield return Root.Do("lena");
            yield return Root.UntilChoice();
            Root.Press(OfficeContent.Questions[0].Text);
            yield return new WaitUntil(() => Root.SpokenId == "lena_phone" || Root.SkipNow());
            yield return new WaitForSeconds(1.4f);
            yield return Root.Shot(folder, "o03_lena_asks");
            yield return Root.UntilFree();
            yield return Root.Do("phone");
            yield return new WaitUntil(() => Root.Speaking);
            yield return Root.Shot(folder, "o04_phone");
        }
    }
}
