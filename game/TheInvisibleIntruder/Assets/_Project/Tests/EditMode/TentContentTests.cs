using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TheInvisibleIntruder.Exploration;
using UnityEngine;

namespace TheInvisibleIntruder.Tests
{
    public sealed class TentContentTests
    {
        private static IEnumerable<Question> Questions
        {
            get { return TentContent.GeorgeQuestions.Concat(TentContent.MadameQuestions).Concat(TentContent.BessQuestions); }
        }

        [Test]
        public void EverySpokenLine_HasTextAudioAndMouthCues()
        {
            VoiceLibrary.Load("tent");
            IEnumerable<string> ids = new[]
                {
                    TentContent.Arrival, TentContent.Welcome, TentContent.SeanceOne, TentContent.SeanceTwo, TentContent.SeanceThree, TentContent.AfterNote, TentContent.TellNed, TentContent.WaitNed,
                    TentContent.AccuseOne, TentContent.Thunder, TentContent.AccuseTwo, TentContent.AccuseThree, TentContent.VoiceBelow, TentContent.Ending, TentContent.LooseLines
                }.SelectMany(l => l)
                .Concat(new[] { "george_again", "george_bye", "mt_again", "mt_bye", "bess_again", "bess_bye" })
                .Concat(Questions.SelectMany(q => q.Lines))
                .Concat(TentContent.Hotspots.Where(h => h.Line != null).Select(h => h.Line));
            foreach (string id in ids)
            {
                SpokenLine line = VoiceLibrary.Get(id);
                Assert.That(line, Is.Not.Null, "Missing line " + id);
                Assert.That(VoiceLibrary.Clip(id), Is.Not.Null, "Missing audio " + id);
                Assert.That(line.cues.Length, Is.GreaterThan(3), "No lip-sync for " + id);
            }
        }

        [Test]
        public void EveryViewpoint_CanBeReachedAndLeft()
        {
            foreach (string place in TentContent.Viewpoints.Keys)
            {
                Assert.That(TentContent.Hotspots.Any(h => h.From == place && h.WalkTo != null), Is.True, "No way out of " + place);
                Assert.That(TentContent.Hotspots.Any(h => h.WalkTo == place), Is.True, "No way into " + place);
            }
        }

        [Test]
        public void EveryHotspot_IsTheFirstHitAtItsCentre()
        {
            foreach (Hotspot hotspot in TentContent.Hotspots.Where(h => h.WalkTo == null))
            {
                Vector3 eye = TentContent.Viewpoints[hotspot.From];
                Ray ray = new Ray(eye, hotspot.Area.center - eye);
                Hotspot first = TentContent.Hotspots.First(h => h.From == hotspot.From && h.Area.IntersectRay(ray));
                Assert.That(first.Id, Is.EqualTo(hotspot.Id), hotspot.Id + " is covered by " + first.Id);
            }
        }

        [Test]
        public void EveryViewCloseUpAndSound_Exists()
        {
            foreach (string place in TentContent.Viewpoints.Keys)
            {
                Assert.That(Resources.Load<Texture2D>("Rooms/tent_" + place), Is.Not.Null, "Missing view " + place);
            }

            foreach (string page in TentContent.Hotspots.Where(h => h.CloseUp != null).Select(h => h.CloseUp).Concat(new[] { "note" }))
            {
                Assert.That(Resources.Load<Texture2D>("Rooms/close_" + page), Is.Not.Null, "Missing close-up " + page);
            }

            foreach (string sound in TentContent.LeverSounds.Concat(new[] { "music_tent", "music_tent_far", "amb_field", "amb_tent", "sfx_storm", "sfx_thunder_low", "sfx_canvas", "sfx_grass", "sfx_lever", "sfx_wheeze" }))
            {
                Assert.That(Resources.Load<AudioClip>("Sound/" + sound), Is.Not.Null, "Missing sound " + sound);
            }
        }

        [Test]
        public void SeatingPuzzle_HasExactlyOneAnswer_WithMrShoreAtMrsHalloransLeft()
        {
            List<Dictionary<string, int>> answers = new List<Dictionary<string, int>>();
            foreach (int[] guests in Orders())
            {
                foreach (int[] items in Orders())
                {
                    Dictionary<string, int> seats = new Dictionary<string, int>();
                    for (int i = 0; i < 4; i++)
                    {
                        seats[TentContent.Guests[i]] = guests[i];
                        seats[TentContent.Wore[i]] = items[i];
                    }

                    if (TentContent.SeatingRules.All(r => r.Test(seats)))
                    {
                        answers.Add(seats);
                    }
                }
            }

            Assert.That(answers.Count, Is.EqualTo(1));
            Assert.That(answers[0]["Mr. Shore"], Is.EqualTo(answers[0]["Mrs. Halloran"] - 1));
            Assert.That(answers[0]["a shell pin"], Is.EqualTo(answers[0]["Mr. Shore"]));
        }

        [Test]
        public void StormOrder_IsTheOnlyOneTheCardAllows()
        {
            List<string[]> allowed = new List<string[]>();
            foreach (int[] order in Orders(5))
            {
                string[] pulled = order.Select(i => TentContent.Levers[i]).ToArray();
                Dictionary<string, int> at = pulled.Select((lever, i) => new { lever, i }).ToDictionary(p => p.lever, p => p.i);
                if (at["BELLOWS"] == 0 && at["VALVE"] < at["PIPE"] && at["RAIN"] < at["VALVE"] && at["SHEET"] == at["PIPE"] + 1)
                {
                    allowed.Add(pulled);
                }
            }

            Assert.That(allowed.Count, Is.EqualTo(1));
            Assert.That(allowed[0], Is.EqualTo(TentContent.StormOrder));
        }

        [Test]
        public void QuestionRequirements_AreDiscoverable()
        {
            foreach (string need in Questions.Where(q => q.Requires != null).SelectMany(q => q.Requires).Where(n => n != "sorted"))
            {
                Assert.That(TentContent.Hotspots.Any(h => h.Id == need) || Questions.Any(q => q.Id == need), Is.True, "Nothing teaches " + need);
            }
        }

        private static IEnumerable<int[]> Orders(int count = 4)
        {
            return Permute(new int[0], Enumerable.Range(0, count).ToArray());
        }

        private static IEnumerable<int[]> Permute(int[] chosen, int[] rest)
        {
            return rest.Length == 0 ? new[] { chosen } : rest.SelectMany(n => Permute(chosen.Concat(new[] { n }).ToArray(), rest.Where(r => r != n).ToArray()));
        }
    }
}
