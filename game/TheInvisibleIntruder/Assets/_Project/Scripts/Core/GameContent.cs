using System;
using System.Collections.Generic;

namespace TheInvisibleIntruder.Core
{
    public sealed class EvidenceDef
    {
        public string Id;
        public string Title;
        public string Kind;
        public string Summary;
        public string Detail;

        public EvidenceDef(string id, string title, string kind, string summary, string detail)
        {
            Id = id;
            Title = title;
            Kind = kind;
            Summary = summary;
            Detail = detail;
        }
    }

    public sealed class NoteDef
    {
        public string Id;
        public string Title;
        public string Subtitle;
        public string Body;
        public string WhyItMatters;

        public NoteDef(string id, string title, string subtitle, string body, string whyItMatters)
        {
            Id = id;
            Title = title;
            Subtitle = subtitle;
            Body = body;
            WhyItMatters = whyItMatters;
        }
    }

    public sealed class HubSceneDef
    {
        public string Id;
        public string TabLabel;
        public string Title;
        public string Description;

        public HubSceneDef(string id, string tabLabel, string title, string description)
        {
            Id = id;
            TabLabel = tabLabel;
            Title = title;
            Description = description;
        }
    }

    /// <summary>
    /// Pine Grove content catalog: evidence, applied Field Notes, Kitchen Note, objective text, and hints.
    /// The presentation layer only reads these definitions; it never invents clue text.
    /// </summary>
    public static class GameContent
    {
        public static readonly EvidenceDef[] EvidenceCatalog =
        {
            new EvidenceDef(
                "offer_letter",
                "Lena's Offer Letter",
                "Document",
                "A low-ball option to buy Pine Grove Camp — including 'all appurtenances and service ways.'",
                "The letter offers far below the camp's value. The unusual clause is 'all appurtenances and service ways': the buyer wants not just the cabins and shoreline, but the old paths, cellars, and passages that go with the land."),
            new EvidenceDef(
                "recipe_card",
                "Lena's Recipe Card",
                "Document",
                "Mushroom Barley Soup, in Lena's hand. A practical note from Hannah's kitchen: read a recipe all the way through first.",
                "A grease-spotted index card from the camp's recipe box. It serves six and calls for one and a half cups of pearl barley, a pound of mushrooms, onions, carrots, and a long, gentle simmer."),
            new EvidenceDef(
                "grocery_receipt",
                "Grocery Receipt",
                "Document",
                "A can of tomatoes and a box of barley are circled in pencil — and missing from the pantry.",
                "Lena bought the soup groceries only two days ago. The circled tomatoes and barley are gone from the locked pantry. Someone else has been in the camp's stores."),
            new EvidenceDef(
                "rope_fibers",
                "New Rope Fibers",
                "Physical",
                "Fresh hemp fibers caught on the dock cleat. The boathouse's old rope is frayed and grey; this line is new.",
                "Short, bright fibers cling to the cleat where the canoe was tied. The line itself has been pulled away, but the fresh fiber shows something was fastened here very recently."),
            new EvidenceDef(
                "shell_card",
                "Shell Buyer's Card",
                "Document",
                "A crisp card tucked in the boathouse rafters: 'Prizer & Son Shells — Private Acquisitions. Ask for E. Prizer.'",
                "A heavy cream card with a shell-spiral engraving. The Prizer name is on the buyer's offer and on this card. 'Ask for E. Prizer' — not Wilbur. Someone in the family prefers not to be advertised."),
            new EvidenceDef(
                "fresh_mud",
                "Fresh Mud in the Boathouse",
                "Location",
                "Mud matching the lake shore is tracked inside a boathouse that has been locked for weeks.",
                "The tracks lead from the side window to the crate and back. The lock is old but scratches around the hasp are fresh. Someone has a key — or a route that doesn't need one."),
            new EvidenceDef(
                "drag_marks",
                "Drag Marks at the Reeds",
                "Location",
                "A shallow furrow in the silt and a buried cable housing leading toward the boathouse.",
                "From the reeds, a straight drag mark runs under the dock. A thin dark housing peeks out of the mud: something was laid along the lakebed on purpose."),
            new EvidenceDef(
                "tow_rig",
                "The Canoe's Tow Rig",
                "Mechanism",
                "A drowned drum, a small battery motor, and a new hemp tow line. The 'ghost canoe' was pulled along a fixed line.",
                "The drum and battery motor sit on a crated frame just below the waterline. A new hemp line runs from the drum to the canoe. Released or reeled in from shore, it would make the empty canoe glide out and back on its own."),
            new EvidenceDef(
                "octopus_prop",
                "Rubber Octopus Prop",
                "Physical",
                "Seamed rubber tentacles on a collapsing wire frame. No suckers, no beak, no gills — and no octopus lives in a freshwater lake.",
                "The tentacles are mottled rubber with visible seams. A wire harness inside can be raised and collapsed from a line. It is a stage prop, not an animal."),
            new EvidenceDef(
                "canoe_photo",
                "Photograph of the Ghost Canoe",
                "Document",
                "Nancy's flash catches the empty canoe mid-channel, the tow line cutting the water behind it.",
                "The photograph shows no rower and no paddle. What it does show is a thin pale line leaving the bow and disappearing beneath the surface toward the boathouse."),
            new EvidenceDef(
                "window_map_fragment",
                "Service-Passage Map",
                "Document",
                "An 1890s plan hidden behind the Winter panel of the Four Seasons Window.",
                "The plan shows a service passage leaving the dining porch, passing under the boathouse, and ending at an old service court on the lake road. Whoever knows these passages could enter every property on the tour without being seen.")
        };

        public static readonly NoteDef[] FieldNotes =
        {
            new NoteDef(
                "octopus",
                "The Octopus in the Lake",
                "Field Note · Marine Science",
                "An octopus is a marine mollusk: eight arms lined with suckers, a beak, three hearts, and gills. It moves by crawling or by jetting water through its siphon. There is no freshwater octopus in an American lake. The 'monster' has rubber seams, a wire frame, and no suckers, gills, or beak, so it is a prop rather than an animal.",
                "Knowing what a real octopus must have lets Nancy reject a lake monster in seconds. The same habit — check the anatomy, habitat, and traces — works on ghost lights, 'ghost' writing, and forged shell labels."),
            new NoteDef(
                "canoe_mechanism",
                "The Canoe That Rowed Itself",
                "Field Note · Evidence & Mechanics",
                "A floating canoe can be moved without a passenger by a tow line under tension from a submerged drum or motor. A cleat anchors the line; a release or slow reel lets the canoe glide away from shore and return. The physical clues are a line, fresh rope fibers, a submerged mechanism, and a wake that does not match wind or current.",
                "A haunting becomes solvable once you ask what force moved the object and where that force left a trace. Test the ordinary explanation before accepting an impossible one."),
            new NoteDef(
                "glorious_shell",
                "The Most Expensive Shell in the World",
                "Field Note · Natural History",
                "Conus gloriamaris, the Glory of the Sea cone, is a rare Indo-Pacific marine snail shell that became one of the most expensive shells in the world. Its price comes from rarity, condition, size, and documented provenance — the recorded history of who owned it and where it came from. A label or a dealer's card is evidence that can be checked, and it can also be forged. Live cone snails are venomous predators; collectors value the empty shell.",
                "When a shell is worth more than a house, people steal specimens, invent histories, and hide shipments behind ordinary paperwork. Provenance turns a pretty shell into a claim that can be tested.")
        };

        public static readonly NoteDef[] KitchenNotes =
        {
            new NoteDef(
                "cooking_with_care",
                "Hannah's Kitchen Note: Cooking with Care",
                "Kitchen Note · Mushroom Barley Soup",
                "Start with clean hands, a clean board, and a sharp knife; curl your knuckles and keep the blade on the board. Wipe mushrooms clean with a damp cloth rather than soaking them. Pearl barley is a whole grain with fiber that thickens the broth as it simmers. Keep the soup at a gentle simmer, not a rolling boil, so the barley stays tender and the broth stays clear. Taste before salting. A squeeze of lemon or a splash of vinegar wakes the flavors at the end.",
                "Barley and mushrooms give a vegetarian supper real savor and body. Serve the soup with bread and cheese or a bean dish to make a balanced meal. Good cooking is mostly care, preparation, and tasting as you go.")
        };

        public static readonly HubSceneDef[] HubScenes =
        {
            new HubSceneDef(
                "office",
                "Office & Porch",
                "Camp Office & Dining Porch",
                "Cedar beams, a coffee urn, and an Art Nouveau transom above the kitchen pass — four leaded panes, all empty. A payphone hangs by the screen door."),
            new HubSceneDef(
                "kitchen",
                "Kitchen",
                "The Camp Kitchen",
                "Coffee, woodsmoke, and a note on the pantry door: 'Supper for six, please — and mind the old recipe box.' A pot large enough for soup sits on the range."),
            new HubSceneDef(
                "dock",
                "Dock & Boathouse",
                "The Dock & Boathouse",
                "The lake slaps softly at the pilings. The boathouse door is latched, but the mud around the sill is fresh, and a crate marked 'DINING PORCH — GLASS' sits inside."),
            new HubSceneDef(
                "lake",
                "Lake Shore",
                "The Lake Shore",
                "Reeds bend over tea-colored water. Across the lake, a single porch light waits for dark, and the dining-porch windows are dark behind their empty panes.")
        };

        public static EvidenceDef FindEvidence(string id)
        {
            foreach (EvidenceDef evidence in EvidenceCatalog)
            {
                if (evidence.Id == id)
                {
                    return evidence;
                }
            }

            return null;
        }

        public static NoteDef FindFieldNote(string id)
        {
            foreach (NoteDef note in FieldNotes)
            {
                if (note.Id == id)
                {
                    return note;
                }
            }

            return null;
        }

        public static NoteDef FindKitchenNote(string id)
        {
            foreach (NoteDef note in KitchenNotes)
            {
                if (note.Id == id)
                {
                    return note;
                }
            }

            return null;
        }

        /// <summary>Applies the "discover -> apply -> explain" rule: notes unlock after the player uses the idea.</summary>
        public static void RefreshNotes(GameState state)
        {
            if (state.HasFlag("panels_found"))
            {
                state.panelsFound = true;
            }

            if (state.HasEvidence("octopus_prop") && state.HasFlag("nightwatch_done"))
            {
                state.AddFieldNote("octopus");
            }

            if (state.HasEvidence("tow_rig") && state.HasFlag("nightwatch_done"))
            {
                state.AddFieldNote("canoe_mechanism");
            }

            if (state.HasFlag("knows_glory") && state.HasEvidence("shell_card"))
            {
                state.AddFieldNote("glorious_shell");
            }

            if (state.kitchenDone)
            {
                state.AddKitchenNote("cooking_with_care");
            }
        }

        public static string NextObjective(GameState state)
        {
            if (!state.HasFlag("met_lena"))
            {
                return "Talk with Lena Hart in the camp office.";
            }

            if (!state.HasFlag("met_elias"))
            {
                return "Meet the shell collector on the dining porch.";
            }

            if (!state.HasFlag("panels_found"))
            {
                return "Open the marked crate in the boathouse and recover the window panels.";
            }

            if (!state.HasFlag("pantry_searched") || !state.HasFlag("recipe_found"))
            {
                return "Search the camp kitchen: the pantry and Lena's recipe card.";
            }

            if (!state.kitchenDone)
            {
                return "Cook mushroom barley soup with Hannah coaching by phone.";
            }

            if (!state.windowSolved)
            {
                return "Assemble the Four Seasons Window on the dining porch.";
            }

            if (!state.HasFlag("lock_checked") || !state.HasFlag("cleat_found") || !state.HasFlag("rafters_checked") || !state.HasFlag("waterline_checked"))
            {
                return "Finish scouting the boathouse and the reeds.";
            }

            if (!state.watchSolved)
            {
                return "Plan the Night Watch roster from the lake shore.";
            }

            if (!state.HasFlag("nightwatch_done"))
            {
                return "Run the Night Watch and recover the mechanism.";
            }

            if (!state.HasFlag("counter_haunt_ready"))
            {
                return "Stage the counter-haunt with Ned and Dave.";
            }

            if (!state.caseSolved)
            {
                return "Open the Case Board and prove How, Who, and What.";
            }

            return "Pine Grove is safe for tonight. The road goes on.";
        }

        public static string[] HintTiers(GameState state)
        {
            if (!state.HasFlag("met_lena"))
            {
                return new[]
                {
                    "The camp owner is the person who knows what changed here.",
                    "Lena Hart is in the Camp Office. Her worries are the offer letter and the empty window.",
                    "Open Office & Porch and choose 'Talk with Lena Hart'."
                };
            }

            if (!state.HasFlag("met_elias"))
            {
                return new[]
                {
                    "One person here knows shells better than anyone.",
                    "Elias Prizer, the mild collector, is on the dining porch. His shell lesson unlocks later reasoning.",
                    "Open Office & Porch and choose 'Talk with Elias Prizer'."
                };
            }

            if (!state.HasFlag("panels_found"))
            {
                return new[]
                {
                    "Lena said the dining-porch window was taken apart and crated.",
                    "The crate marked 'DINING PORCH — GLASS' is inside the boathouse.",
                    "Open Dock & Boathouse and choose 'Open the marked crate'."
                };
            }

            if (!state.HasFlag("pantry_searched") || !state.HasFlag("recipe_found"))
            {
                return new[]
                {
                    "Supper for six needs a recipe and ingredients.",
                    "Search the pantry for what is missing, then find Lena's recipe card in the kitchen.",
                    "Open the Kitchen and use 'Search the pantry'; then 'Find Lena's recipe card'."
                };
            }

            if (!state.kitchenDone)
            {
                return new[]
                {
                    "Hannah can talk you through supper from the camp phone.",
                    "Scale the barley and broth for six, order the prep sensibly, keep a gentle simmer, and taste before salting.",
                    "Open the Kitchen and choose 'Cook mushroom barley soup'."
                };
            }

            if (!state.windowSolved)
            {
                return new[]
                {
                    "Four panels, four slots, and five couplets of brass-plaque rules.",
                    "C1 and C2 fix Sapphire at West and Snowdrop at East. Test Emerald at slot 2: it forces Pearl to slot 4, which forces Poppy to slot 3 and Wheat to slot 4 — a clash.",
                    "So Emerald is slot 3, Ruby slot 4, Pearl slot 2. Summer/Poppy is slot 1; Wheat follows at slot 2; Winter cannot own Wheat, so Snowdrop is Winter at slot 4 and Violet is Spring at slot 3."
                };
            }

            if (!state.HasFlag("lock_checked") || !state.HasFlag("cleat_found") || !state.HasFlag("rafters_checked") || !state.HasFlag("waterline_checked"))
            {
                return new[]
                {
                    "A ghost did not leave rope fibers or fresh mud.",
                    "Scout the boathouse lock, the dock cleat, and the rafters; then read the reeds with George.",
                    "Use the Dock & Boathouse actions and 'Read the waterline with George' at the Lake Shore."
                };
            }

            if (!state.watchSolved)
            {
                return new[]
                {
                    "Start with the fixed facts: Bess & Dave at 9:00, George & Burt on Lake Path, Nancy & Ned in the Boathouse.",
                    "Test Nancy & Ned at midnight: Jim's clue puts George & Burt at 11 and Lake Path there, so Kitchen Window is at 10 and Bess & Dave are on the Dock. How does that sit with Ned's note?",
                    "Nancy & Ned cannot take the last watch. Put them at 11 in the Boathouse, George & Burt at 10 on the Lake Path, Bess & Dave at 9 at the Kitchen Window, and Helen & Jim at 12 on the Dock."
                };
            }

            if (!state.HasFlag("nightwatch_done"))
            {
                return new[]
                {
                    "The roster is only the plan; the lake is the test.",
                    "Follow the Night Watch sequence and choose whether to photograph first or wade in first.",
                    "Either choice recovers the tow rig. Finish the sequence."
                };
            }

            if (!state.HasFlag("counter_haunt_ready"))
            {
                return new[]
                {
                    "A good counter-haunt sends the scare back to the person watching for it.",
                    "Ned and Dave can rig the recovered drum and canoe; Dave has fishing line and a camera.",
                    "Open Lake Shore and choose 'Stage the counter-haunt'."
                };
            }

            if (!state.caseSolved)
            {
                return new[]
                {
                    "Explain the trick with evidence, then connect it to money and the hidden map.",
                    "How: the tow rig, not a ghost. Who: the offer gives access to service ways, and the buyer's man wanted the pantry/shell trail. What: a staged haunt hides shell forgery and a passage network.",
                    "Open the Case Board and pick the tow rig explanation, the buyer/shell-card explanation, and the combined 'staged haunt + service passages + shell scheme' conclusion."
                };
            }

            return new[] { "The case is closed for tonight.", "Step away from the phone.", "Return to the title or keep exploring." };
        }
    }
}
