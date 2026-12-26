using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TheInvisibleIntruder.Exploration;
using UnityEngine;

namespace TheInvisibleIntruder.Tests
{
    public sealed class FinaleContentTests
    {
        private static IEnumerable<Question> Questions
        {
            get
            {
                return new[]
                {
                    FinaleContent.NedQuestions, FinaleContent.BessQuestions, FinaleContent.BessInsideQuestions, FinaleContent.JimQuestions, FinaleContent.EliasQuestions,
                    FinaleContent.HelenQuestions, FinaleContent.DaveQuestions, FinaleContent.GeorgeQuestions, FinaleContent.BurtQuestions
                }.SelectMany(q => q);
            }
        }

        private static void AssertSpoken(IEnumerable<string> ids)
        {
            foreach (string id in ids)
            {
                SpokenLine line = VoiceLibrary.Get(id);
                Assert.That(line, Is.Not.Null, "Missing line " + id);
                Assert.That(VoiceLibrary.Clip(id), Is.Not.Null, "Missing audio " + id);
                Assert.That(line.cues.Length, Is.GreaterThan(3), "No lip-sync for " + id);
            }
        }

        [Test]
        public void EverySpokenLine_HasTextAudioAndMouthCues()
        {
            VoiceLibrary.Load("finale");
            AssertSpoken(new[]
                {
                    FinaleContent.NedArrival, FinaleContent.BessArrival, FinaleContent.JimArrival, FinaleContent.EliasArrival, FinaleContent.HelenArrival, FinaleContent.DaveArrival, FinaleContent.GeorgeArrival,
                    FinaleContent.BurtArrival, FinaleContent.Recognised, FinaleContent.Distraction, FinaleContent.CastSolved, FinaleContent.GridSolved, FinaleContent.Missing, FinaleContent.Plan, FinaleContent.Empty,
                    FinaleContent.Upstairs, FinaleContent.Trapped, FinaleContent.Caught, FinaleContent.Speakerphone, FinaleContent.Friends, FinaleContent.Together, FinaleContent.LastCall, FinaleContent.LooseLines
                }.SelectMany(l => l)
                .Concat(Questions.SelectMany(q => q.Lines))
                .Concat(FinaleContent.Hotspots.Where(h => h.Line != null).Select(h => h.Line)));
        }

        [Test]
        public void EveryStep_HasAHintFromHannahAndFromCarson()
        {
            VoiceLibrary.Load("hints");
            AssertSpoken(StopFive.HintSteps.SelectMany(step => new[] { "hannah_" + step, "carson_" + step }));
        }

        [Test]
        public void EveryHotspot_IsTheFirstHitAtItsCentre()
        {
            foreach (Hotspot hotspot in FinaleContent.Hotspots.Where(h => h.WalkTo == null))
            {
                Vector3 eye = FinaleContent.Viewpoints[hotspot.From];
                Ray ray = new Ray(eye, hotspot.Area.center - eye);
                Hotspot first = FinaleContent.Hotspots.First(h => h.From == hotspot.From && h.Area.IntersectRay(ray));
                Assert.That(first.Id, Is.EqualTo(hotspot.Id), hotspot.Id + " is covered by " + first.Id);
            }
        }

        [Test]
        public void EveryViewPictureAndSound_Exists()
        {
            foreach (string view in FinaleContent.Viewpoints.Keys.Concat(new[] { "skulls2" }))
            {
                Assert.That(Resources.Load<Texture2D>("Rooms/finale_" + view), Is.Not.Null, "Missing view " + view);
            }

            foreach (string picture in new[] { "close_phone_museum", "close_wages", "close_letter", "card_levers" }.Concat(Enumerable.Range(0, 6).Select(i => "specimen_" + i)))
            {
                Assert.That(Resources.Load<Texture2D>("Rooms/" + picture), Is.Not.Null, "Missing picture " + picture);
            }

            foreach (string sound in FinaleContent.Hotspots.Where(h => h.Sound != null).Select(h => h.Sound).Concat(new[]
                     {
                         "music_shells", "music_waltz", "music_skulls", "music_porch", "amb_morning", "amb_lobby", "amb_cellar", "amb_mountain", "sting_dread", "sting_discovery", "sfx_knock", "sfx_bolts", "sfx_tape_stop",
                         "sfx_floorboard", "sfx_steps_away", "sfx_steps", "sfx_stairs", "sfx_groan", "sfx_lever", "sfx_click", "sfx_ring", "sfx_paper"
                     }))
            {
                Assert.That(Resources.Load<AudioClip>("Sound/" + sound), Is.Not.Null, "Missing sound " + sound);
            }
        }

        [Test]
        public void Shells_ThreeGrewAndThreeWereMade()
        {
            Assert.That(FinaleContent.Specimens.Select(s => s.Grown), Is.EqualTo(new[] { true, false, true, false, false, true }));
        }

        [Test]
        public void Beam_StartsWrong_AndTheAnswerReachesNed()
        {
            List<Vector2Int> path = new List<Vector2Int>();
            Assert.That(FinaleContent.Trace(FinaleContent.MirrorStart, path), Is.Not.EqualTo(FinaleContent.NedsDoor));
            Assert.That(FinaleContent.Trace(FinaleContent.MirrorAnswer, path), Is.EqualTo(FinaleContent.NedsDoor));
        }

        [Test]
        public void Beam_HasFewSolutions_AndAlwaysEndsSomewhere()
        {
            List<Vector2Int> path = new List<Vector2Int>();
            int count = FinaleContent.Mirrors.Length;
            int good = Enumerable.Range(0, 1 << count).Count(bits => FinaleContent.Trace(Enumerable.Range(0, count).Select(m => (bits >> m & 1) == 1).ToArray(), path) == FinaleContent.NedsDoor);
            Assert.That(good, Is.InRange(1, 8));
            Assert.That(FinaleContent.Mirrors.Concat(FinaleContent.Pillars).Concat(new[] { FinaleContent.Lamp }).Distinct().Count(), Is.EqualTo(count + FinaleContent.Pillars.Length + 1));
        }

        [Test]
        public void Lever_IsCountedFromTheOtherSide()
        {
            Assert.That(FinaleContent.NumberFromBehind(LeverPanel.LitFromLeft), Is.EqualTo(FinaleContent.NedsDoor));
        }
    }
}
