using System.Collections.Generic;
using NUnit.Framework;
using TheInvisibleIntruder.Core;

namespace TheInvisibleIntruder.Tests
{
    public sealed class ContentIntegrityTests
    {
        [Test]
        public void StoryGraph_HasOnlyValidLinks()
        {
            foreach (StoryNode node in StoryContent.AllNodes())
            {
                Assert.That(string.IsNullOrEmpty(node.AutoNext) || StoryContent.Get(node.AutoNext) != null, Is.True, node.Id + " has a dangling AutoNext.");
                Assert.That(string.IsNullOrEmpty(node.AutoNext) || string.IsNullOrEmpty(node.EndAction), Is.True, node.Id + " mixes AutoNext with EndAction.");

                if (node.Choices == null)
                {
                    continue;
                }

                foreach (StoryChoice choice in node.Choices)
                {
                    bool verified = StoryContent.Get(choice.Next) != null;
                    Assert.That(verified, Is.True, node.Id + " choice '" + choice.Text + "' links to a missing node.");
                    Assert.That(!string.IsNullOrEmpty(choice.Text), Is.True, node.Id + " has an unlabeled choice.");
                    Assert.That(!string.IsNullOrEmpty(choice.Next) || !string.IsNullOrEmpty(choice.OpenPhone), Is.True, node.Id + " has a choice that goes nowhere.");
                }
            }
        }

        [Test]
        public void StoryGraph_EveryNodeIsReachableFromTheStart()
        {
            HashSet<string> seen = new HashSet<string>();
            Queue<string> pending = new Queue<string>();
            // Story entry points launched from the hub: prologue, Night Watch set piece, and case resolution.
            pending.Enqueue("pro_start");
            pending.Enqueue("nw_start");
            pending.Enqueue("res_start");

            while (pending.Count > 0)
            {
                string id = pending.Dequeue();
                if (seen.Contains(id))
                {
                    continue;
                }

                StoryNode node = StoryContent.Get(id);
                Assert.That(node, Is.Not.Null, "Missing node " + id);
                seen.Add(id);

                if (!string.IsNullOrEmpty(node.AutoNext))
                {
                    pending.Enqueue(node.AutoNext);
                }

                if (node.Choices != null)
                {
                    foreach (StoryChoice choice in node.Choices)
                    {
                        if (!string.IsNullOrEmpty(choice.Next))
                        {
                            pending.Enqueue(choice.Next);
                        }
                    }
                }
            }

            foreach (StoryNode node in StoryContent.AllNodes())
            {
                Assert.That(seen.Contains(node.Id), Is.True, "Unreachable story node: " + node.Id);
            }
        }

        [Test]
        public void EvidenceCatalog_HasUniqueIdsAndCompleteText()
        {
            HashSet<string> ids = new HashSet<string>();
            foreach (EvidenceDef def in GameContent.EvidenceCatalog)
            {
                Assert.That(ids.Add(def.Id), Is.True, "Duplicate evidence id " + def.Id);
                Assert.That(def.Title, Is.Not.Empty);
                Assert.That(def.Summary, Is.Not.Empty);
                Assert.That(def.Detail, Is.Not.Empty);
            }

            Assert.That(GameContent.EvidenceCatalog.Length, Is.EqualTo(11));
            Assert.That(GameContent.FieldNotes.Length, Is.EqualTo(3));
            Assert.That(GameContent.KitchenNotes.Length, Is.EqualTo(1));
        }

        [Test]
        public void NextObjective_WalksTheWholeSliceInOrder()
        {
            GameState state = new GameState();
            Assert.That(GameContent.NextObjective(state), Does.Contain("Lena Hart"));

            state.AddFlag("met_lena");
            Assert.That(GameContent.NextObjective(state), Does.Contain("shell collector"));

            state.AddFlag("met_elias");
            Assert.That(GameContent.NextObjective(state), Does.Contain("marked crate"));

            state.AddFlag("panels_found");
            Assert.That(GameContent.NextObjective(state), Does.Contain("kitchen"));

            state.AddFlag("pantry_searched");
            Assert.That(GameContent.NextObjective(state), Does.Contain("kitchen"));

            state.AddFlag("recipe_found");
            Assert.That(GameContent.NextObjective(state), Does.Contain("mushroom barley soup"));

            state.kitchenDone = true;
            Assert.That(GameContent.NextObjective(state), Does.Contain("Four Seasons Window"));

            state.windowSolved = true;
            Assert.That(GameContent.NextObjective(state), Does.Contain("boathouse"));

            state.AddFlag("lock_checked");
            state.AddFlag("cleat_found");
            state.AddFlag("rafters_checked");
            Assert.That(GameContent.NextObjective(state), Does.Contain("boathouse"));

            state.AddFlag("waterline_checked");
            Assert.That(GameContent.NextObjective(state), Does.Contain("Night Watch roster"));

            state.watchSolved = true;
            Assert.That(GameContent.NextObjective(state), Does.Contain("Run the Night Watch"));

            state.AddFlag("nightwatch_done");
            Assert.That(GameContent.NextObjective(state), Does.Contain("counter-haunt"));

            state.AddFlag("counter_haunt_ready");
            Assert.That(GameContent.NextObjective(state), Does.Contain("Case Board"));

            state.caseSolved = true;
            Assert.That(GameContent.NextObjective(state), Does.Contain("safe for tonight"));
        }

        [Test]
        public void WatchPrerequisites_RequireCrateOpenLenaEliasAndCleat()
        {
            GameState state = new GameState();
            Assert.That(state.IsPuzzlePrerequisitesForWatch(), Is.False);

            // The crate is opened through the dialog card, which sets the flag; prerequisites must respect it.
            state.AddFlag("met_lena");
            state.AddFlag("met_elias");
            state.AddFlag("cleat_found");
            state.AddFlag("panels_found");
            GameContent.RefreshNotes(state);
            Assert.That(state.panelsFound, Is.True, "RefreshNotes should project the crate flag onto the panel bool.");
            Assert.That(state.IsPuzzlePrerequisitesForWatch(), Is.True);

            GameState missingCleat = new GameState();
            missingCleat.AddFlag("met_lena");
            missingCleat.AddFlag("met_elias");
            missingCleat.AddFlag("panels_found");
            Assert.That(missingCleat.IsPuzzlePrerequisitesForWatch(), Is.False);
        }

        [Test]
        public void RefreshNotes_UnlocksOnlyAfterDiscoveryAndApplication()
        {
            GameState state = new GameState();
            state.AddEvidence("octopus_prop");
            GameContent.RefreshNotes(state);
            Assert.That(state.fieldNoteIds, Is.Empty, "Field Note should wait for the Night Watch application.");

            state.AddFlag("nightwatch_done");
            GameContent.RefreshNotes(state);
            Assert.That(state.fieldNoteIds, Contains.Item("octopus"));

            state.AddEvidence("tow_rig");
            state.AddEvidence("shell_card");
            state.AddFlag("knows_glory");
            state.kitchenDone = true;
            GameContent.RefreshNotes(state);
            Assert.That(state.fieldNoteIds, Contains.Item("canoe_mechanism"));
            Assert.That(state.fieldNoteIds, Contains.Item("glorious_shell"));
            Assert.That(state.kitchenNoteIds, Contains.Item("cooking_with_care"));
        }

        [Test]
        public void PhoneFriends_AreAlwaysReachableAndNeverOnLocation()
        {
            GameState fresh = new GameState();
            Assert.That(PhoneContent.GetTopics(PhoneContent.Carson, fresh).Count, Is.GreaterThanOrEqualTo(3));
            Assert.That(PhoneContent.GetTopics(PhoneContent.Hannah, fresh).Count, Is.GreaterThanOrEqualTo(3));
            Assert.That(PhoneContent.OpeningLine(PhoneContent.Carson, fresh), Does.Contain("Carson Drew"));
            Assert.That(PhoneContent.OpeningLine(PhoneContent.Hannah, fresh), Does.Contain("Hannah"));

            // Phone friends speak only over calls; their role lines are home locations, never camp scenes.
            Assert.That(PhoneContent.RoleLine(PhoneContent.Carson), Does.Contain("DREW HOME"));
            Assert.That(PhoneContent.RoleLine(PhoneContent.Hannah), Does.Contain("DREW HOME"));
            Assert.That(PhoneContent.RoleLine(PhoneContent.Carson), Does.Not.Contain("PINE GROVE"));
            Assert.That(PhoneContent.RoleLine(PhoneContent.Hannah), Does.Not.Contain("PINE GROVE"));
        }

        [Test]
        public void SaveNormalize_RepairsPartialSaveObjects()
        {
            GameState broken = new GameState
            {
                flags = null,
                evidenceIds = null,
                fieldNoteIds = null,
                kitchenNoteIds = null,
                windowPlacement = null,
                watchPosts = new[] { "Dock" },
                watchHours = null
            };

            GameState repaired = SaveService.Normalize(broken);
            Assert.That(repaired.flags, Is.Not.Null);
            Assert.That(repaired.evidenceIds, Is.Not.Null);
            Assert.That(repaired.windowPlacement.Length, Is.EqualTo(4));
            Assert.That(repaired.watchPosts.Length, Is.EqualTo(4));
            Assert.That(repaired.watchHours.Length, Is.EqualTo(4));
            Assert.That(repaired.schemaVersion, Is.EqualTo(1));
        }
    }
}
