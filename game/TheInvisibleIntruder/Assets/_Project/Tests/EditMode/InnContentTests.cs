using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TheInvisibleIntruder.Exploration;
using UnityEngine;

namespace TheInvisibleIntruder.Tests
{
    public sealed class InnContentTests
    {
        private static IEnumerable<Question> Questions
        {
            get { return InnContent.NedQuestions.Concat(InnContent.JimQuestions).Concat(InnContent.HelenQuestions).Concat(InnContent.GeorgeQuestions).Concat(InnContent.BurtQuestions); }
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
            VoiceLibrary.Load("inn");
            AssertSpoken(new[]
                {
                    InnContent.NedArrival, InnContent.JimArrival, InnContent.HelenArrival, InnContent.GeorgeArrival, InnContent.BurtArrival, InnContent.FirstCall, InnContent.Singing, InnContent.PipesSolved,
                    InnContent.ShadowSolved, InnContent.Intruding, InnContent.Waited, InnContent.Alone, InnContent.LogSolved, InnContent.Promise, InnContent.Together, InnContent.LooseLines
                }.SelectMany(l => l)
                .Concat(Questions.SelectMany(q => q.Lines))
                .Concat(InnContent.Hotspots.Where(h => h.Line != null).Select(h => h.Line)));
        }

        [Test]
        public void EveryStep_HasAHintFromHannahAndFromCarson()
        {
            VoiceLibrary.Load("hints");
            AssertSpoken(StopFour.HintSteps.SelectMany(step => new[] { "hannah_" + step, "carson_" + step }));
        }

        [Test]
        public void EveryHotspot_IsTheFirstHitAtItsCentre()
        {
            foreach (Hotspot hotspot in InnContent.Hotspots.Where(h => h.WalkTo == null))
            {
                Vector3 eye = InnContent.Viewpoints[hotspot.From];
                Ray ray = new Ray(eye, hotspot.Area.center - eye);
                Hotspot first = InnContent.Hotspots.First(h => h.From == hotspot.From && h.Area.IntersectRay(ray));
                Assert.That(first.Id, Is.EqualTo(hotspot.Id), hotspot.Id + " is covered by " + first.Id);
            }
        }

        [Test]
        public void EveryViewPictureAndSound_Exists()
        {
            foreach (string view in InnContent.Viewpoints.Keys.Concat(new[] { "porch2" }))
            {
                Assert.That(Resources.Load<Texture2D>("Rooms/inn_" + view), Is.Not.Null, "Missing view " + view);
            }

            foreach (string picture in InnContent.Hotspots.Where(h => h.CloseUp != null).Select(h => "close_" + h.CloseUp).Concat(InnContent.Figures.Select(f => "figure_" + f)).Concat(new[] { "close_signals" }))
            {
                Assert.That(Resources.Load<Texture2D>("Rooms/" + picture), Is.Not.Null, "Missing picture " + picture);
            }

            foreach (string sound in InnContent.Hotspots.Where(h => h.Sound != null).Select(h => h.Sound).Concat(InnContent.Pipes.Select(p => p.Sound)).Concat(new[]
                     {
                         "music_inn", "music_fort", "music_porch", "amb_mountain", "amb_lobby", "sfx_song_wrong", "sfx_song_right", "sfx_radio", "sfx_hoist", "sfx_stairs"
                     }))
            {
                Assert.That(Resources.Load<AudioClip>("Sound/" + sound), Is.Not.Null, "Missing sound " + sound);
            }
        }

        [Test]
        public void Pipes_PlayTheTuneInTheRegister_AndOnlyTheTwoLowOnesCanSwap()
        {
            for (int slot = 0; slot < InnContent.Tune.Length; slot++)
            {
                Assert.That(InnContent.Sings(slot, InnContent.PipeAnswer[slot]), Is.True, "Slot " + slot);
                Assert.That(Enumerable.Range(0, 5).Count(p => InnContent.Sings(slot, p)), Is.EqualTo(InnContent.Tune[slot] == 1f ? 2 : 1), "Slot " + slot);
            }

            Assert.That(InnContent.PipeAnswer.OrderBy(p => p), Is.EqualTo(Enumerable.Range(0, 5)));
        }

        [Test]
        public void Hoist_WorksWithFourStrandsOnly()
        {
            Assert.That(Enumerable.Range(1, 6).Where(InnContent.Lifts), Is.EqualTo(new[] { 4 }));
        }

        [Test]
        public void Shadow_FitsAtFourFeet_WithTheLanternOnly()
        {
            List<string> fits = (from figure in Enumerable.Range(0, 3) from distance in Enumerable.Range(2, 11) where InnContent.Fits(figure, distance) select figure + "@" + distance).ToList();
            Assert.That(fits, Is.EqualTo(new[] { "1@4" }));
        }
    }
}
