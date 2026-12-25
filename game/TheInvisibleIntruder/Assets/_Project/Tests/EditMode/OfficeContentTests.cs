using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TheInvisibleIntruder.Exploration;
using UnityEngine;

namespace TheInvisibleIntruder.Tests
{
    public sealed class OfficeContentTests
    {
        [Test]
        public void EverySpokenLine_HasTextAudioAndMouthCues()
        {
            VoiceLibrary.Load("office");
            IEnumerable<string> ids = OfficeContent.Greeting.Concat(OfficeContent.Goodbye).Concat(OfficeContent.PhoneCall)
                .Concat(new[] { OfficeContent.ReturnLine, OfficeContent.DeductionLine, "lena_phone" })
                .Concat(OfficeContent.Questions.SelectMany(q => q.Lines))
                .Concat(OfficeContent.Hotspots.Where(h => h.Line != null).Select(h => h.Line));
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
            foreach (string place in OfficeContent.Viewpoints.Keys)
            {
                Assert.That(OfficeContent.Hotspots.Any(h => h.From == place && h.WalkTo != null), Is.True, "No way out of " + place);
                Assert.That(OfficeContent.Hotspots.Any(h => h.WalkTo == place), Is.True, "No way into " + place);
            }
        }

        [Test]
        public void EveryHotspot_IsTheFirstHitAtItsCentre()
        {
            foreach (Hotspot hotspot in OfficeContent.Hotspots.Where(h => h.WalkTo == null))
            {
                Vector3 eye = OfficeContent.Viewpoints[hotspot.From];
                Ray ray = new Ray(eye, hotspot.Area.center - eye);
                Hotspot first = OfficeContent.Hotspots.First(h => h.From == hotspot.From && h.Area.IntersectRay(ray));
                Assert.That(first.Id, Is.EqualTo(hotspot.Id), hotspot.Id + " is covered by " + first.Id);
            }
        }

        [Test]
        public void EveryViewAndCloseUp_HasItsPicture()
        {
            foreach (string place in OfficeContent.Viewpoints.Keys)
            {
                Assert.That(Resources.Load<Texture2D>("Rooms/office_" + place), Is.Not.Null, "Missing view " + place);
            }

            foreach (Hotspot hotspot in OfficeContent.Hotspots.Where(h => h.CloseUp != null))
            {
                Assert.That(Resources.Load<Texture2D>("Rooms/close_" + hotspot.CloseUp), Is.Not.Null, "Missing close-up " + hotspot.CloseUp);
            }
        }

        [Test]
        public void QuestionRequirements_AreDiscoverable()
        {
            foreach (string need in OfficeContent.Questions.Where(q => q.Requires != null).SelectMany(q => q.Requires))
            {
                Assert.That(OfficeContent.Hotspots.Any(h => h.Id == need), Is.True, "Nothing teaches " + need);
            }
        }
    }
}
