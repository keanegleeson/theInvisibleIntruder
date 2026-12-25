using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TheInvisibleIntruder.Exploration;
using UnityEngine;

namespace TheInvisibleIntruder.Tests
{
    public sealed class BarnContentTests
    {
        private static readonly string[] OfficeSteps = { "o_meet", "o_look", "o_ask" };
        private static readonly string[] TentSteps = { "t_meet", "t_look", "t_sort", "t_lure", "t_machine", "t_desk", "t_seats", "t_confront" };

        private static IEnumerable<Question> Questions
        {
            get { return BarnContent.NedQuestions.Concat(BarnContent.DaveQuestions).Concat(BarnContent.BurtQuestions); }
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
            VoiceLibrary.Load("barn");
            AssertSpoken(new[]
                {
                    BarnContent.Meeting, BarnContent.DaveArrival, BarnContent.BurtArrival, BarnContent.SharePlan, BarnContent.HidePlan, BarnContent.Show, BarnContent.VoiceInWall,
                    BarnContent.Gone, BarnContent.Waking, BarnContent.Reunion, BarnContent.Quarrel, BarnContent.LooseLines
                }.SelectMany(l => l)
                .Concat(Questions.SelectMany(q => q.Lines))
                .Concat(BarnContent.Hotspots.Where(h => h.Line != null).Select(h => h.Line)));
        }

        [Test]
        public void EveryStepOfEveryStop_HasAHintFromHannahAndFromCarson()
        {
            VoiceLibrary.Load("hints");
            foreach (string name in new[] { "hannah_", "carson_" })
            {
                AssertSpoken(OfficeSteps.Concat(TentSteps).Concat(BarnContent.HintSteps).Concat(new[] { "hi_1", "hi_2", "bye" }).Select(step => name + step));
            }
        }

        [Test]
        public void EveryViewpoint_CanBeReachedAndLeft_ExceptTheLockedCellar()
        {
            foreach (string place in BarnContent.Viewpoints.Keys.Where(p => p != "cellar"))
            {
                Assert.That(BarnContent.Hotspots.Any(h => h.From == place && h.WalkTo != null), Is.True, "No way out of " + place);
                Assert.That(BarnContent.Hotspots.Any(h => h.WalkTo == place), Is.True, "No way into " + place);
            }

            Assert.That(BarnContent.Hotspots.Any(h => h.From == "cellar" && h.Id == "lift"), Is.True);
        }

        [Test]
        public void EveryHotspot_IsTheFirstHitAtItsCentre()
        {
            foreach (Hotspot hotspot in BarnContent.Hotspots.Where(h => h.WalkTo == null))
            {
                Vector3 eye = BarnContent.Viewpoints[hotspot.From];
                Ray ray = new Ray(eye, hotspot.Area.center - eye);
                Hotspot first = BarnContent.Hotspots.First(h => h.From == hotspot.From && h.Area.IntersectRay(ray));
                Assert.That(first.Id, Is.EqualTo(hotspot.Id), hotspot.Id + " is covered by " + first.Id);
            }
        }

        [Test]
        public void EveryViewPictureAndSound_Exists()
        {
            foreach (string view in BarnContent.Viewpoints.Keys.Concat(new[] { "yard2" }))
            {
                Assert.That(Resources.Load<Texture2D>("Rooms/barn_" + view), Is.Not.Null, "Missing view " + view);
            }

            foreach (string picture in BarnContent.Hotspots.Where(h => h.CloseUp != null).Select(h => "close_" + h.CloseUp).Concat(BarnContent.TrackSheets.Select(s => "tracks_" + s))
                         .Concat(new[] { "close_guestbook", "ghost_horse", "ghost_horse_soft", "ghost_horse_blur" }))
            {
                Assert.That(Resources.Load<Texture2D>("Rooms/" + picture), Is.Not.Null, "Missing picture " + picture);
            }

            foreach (string sound in BarnContent.Hotspots.Where(h => h.Sound != null).Select(h => h.Sound).Concat(new[]
                     {
                         "music_barn", "music_loft", "music_cellar", "amb_yard", "amb_barn", "amb_cellar", "sfx_hooves", "sfx_ladder", "sfx_slide", "sfx_water", "sfx_groan", "sfx_lift", "sfx_dial"
                     }))
            {
                Assert.That(Resources.Load<AudioClip>("Sound/" + sound), Is.Not.Null, "Missing sound " + sound);
            }
        }

        [Test]
        public void GuestBook_HasExactlyOneAnswer()
        {
            GridPuzzle puzzle = BarnContent.Sightings;
            int answers = 0;
            foreach (int[] people in Orders(4))
            {
                foreach (int[] places in Orders(4))
                {
                    Dictionary<string, int> at = new Dictionary<string, int>();
                    for (int slot = 0; slot < 4; slot++)
                    {
                        at[puzzle.First[people[slot]]] = slot;
                        at[puzzle.Second[places[slot]]] = slot;
                    }

                    if (puzzle.Rules.All(r => r.Test(at)))
                    {
                        answers++;
                        Assert.That(people, Is.EqualTo(puzzle.FirstAnswer));
                        Assert.That(places, Is.EqualTo(puzzle.SecondAnswer));
                    }
                }
            }

            Assert.That(answers, Is.EqualTo(1));
        }

        [Test]
        public void Tracks_UseEachAnswerOnce_AndOnlyOneIsFake()
        {
            Assert.That(BarnContent.TrackKey.OrderBy(k => k), Is.EqualTo(new[] { 0, 1, 2, 3 }));
            Assert.That(BarnContent.TrackSheets[System.Array.IndexOf(BarnContent.TrackKey, 3)], Is.EqualTo("fake"));
        }

        [Test]
        public void Lantern_WorksOneWayOnly()
        {
            int working = 0;
            for (int i = 0; i < 12; i++)
            {
                working += LanternPanel.Works(i % 2 == 1, i / 2 % 2 == 1, i / 4) ? 1 : 0;
            }

            Assert.That(working, Is.EqualTo(1));
        }

        [Test]
        public void FourGallons_CanBeMeasured_InSixMoves()
        {
            HashSet<string> seen = new HashSet<string>();
            List<Pails> now = new List<Pails> { new Pails() };
            int moves = 0;
            while (now.Count > 0 && now.All(p => p.Five != Pails.Wanted))
            {
                now = now.SelectMany(p => Enumerable.Range(0, Pails.Moves.Length).Select(p.After)).Where(p => seen.Add(p.Five + "," + p.Three)).ToList();
                moves++;
            }

            Assert.That(now, Is.Not.Empty);
            Assert.That(moves, Is.EqualTo(6));
        }

        private static IEnumerable<int[]> Orders(int count)
        {
            return Permute(new int[0], Enumerable.Range(0, count).ToArray());
        }

        private static IEnumerable<int[]> Permute(int[] chosen, int[] rest)
        {
            return rest.Length == 0 ? new[] { chosen } : rest.SelectMany(n => Permute(chosen.Concat(new[] { n }).ToArray(), rest.Where(r => r != n).ToArray()));
        }
    }
}
