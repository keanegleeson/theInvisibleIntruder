using System.Collections.Generic;

namespace TheInvisibleIntruder.Core
{
    public sealed class PhoneTopic
    {
        public string Label;
        public string Body;

        public PhoneTopic(string label, string body)
        {
            Label = label;
            Body = body;
        }
    }

    /// <summary>
    /// Carson and Hannah are phone friends only: they never appear in person or on location.
    /// These are their call topics, advice, perspective, and hint routing.
    /// </summary>
    public static class PhoneContent
    {
        public const string Carson = "carson";
        public const string Hannah = "hannah";

        public static string DisplayName(string friend)
        {
            return friend == Hannah ? "Hannah Gruen" : "Carson Drew";
        }

        public static string RoleLine(string friend)
        {
            return friend == Hannah
                ? "DREW HOME  ·  THE KITCHEN  ·  RIVER HEIGHTS"
                : "DREW HOME  ·  THE OFFICE  ·  RIVER HEIGHTS";
        }

        public static string Initial(string friend)
        {
            return friend == Hannah ? "H" : "C";
        }

        public static string OpeningLine(string friend, GameState state)
        {
            if (friend == Hannah)
            {
                if (!state.HasFlag("in_pine_grove"))
                {
                    return "Drew residence, Hannah speaking. Nancy, is that you? Where on earth are you calling from?";
                }

                if (state.kitchenDone)
                {
                    return "Smells like somebody's been cooking, even over the telephone. I knew you had it in you, sweetheart.";
                }

                return "Drew residence, Hannah speaking. I've got the pot on and both ears free. What is it, Nancy?";
            }

            if (!state.HasFlag("in_pine_grove"))
            {
                return "Carson Drew speaking. Nancy? I can hear road noise behind you.";
            }

            if (state.HasFlag("ending_seen"))
            {
                return "Carson Drew. You did well tonight, Nancy. Now come home — and bring Ned for dinner.";
            }

            return "Carson Drew speaking. Take your time, Nancy. Tell me what you've found.";
        }

        public static List<PhoneTopic> GetTopics(string friend, GameState state)
        {
            List<PhoneTopic> topics = new List<PhoneTopic>();
            if (friend == Hannah)
            {
                AddHannahTopics(topics, state);
            }
            else
            {
                AddCarsonTopics(topics, state);
            }

            return topics;
        }

        private static void AddCarsonTopics(List<PhoneTopic> topics, GameState state)
        {
            // The call on the road / partnership
            if (state.HasFlag("kept_call_secret"))
            {
                topics.Add(new PhoneTopic(
                    "The caller — and Ned",
                    "\"A polite voice that knows your name is not a wrong number, Nancy. Neither is a worried young man sitting three feet from you.\"\n\nA rustle of papers. \"You kept the call from Ned. I understand the instinct — keep the danger close and everyone else safe. But a partner who is kept outside the door learns to stop knocking. Tell him what you should have told him when you're ready. Don't let it sit until it hardens.\""));
            }
            else
            {
                topics.Add(new PhoneTopic(
                    "The caller on the lake road",
                    "\"A voice that knows your name, your route, and your destination is not a wrong number. Someone knew that payphone would ring when you were beside it — or knew where you would stop.\"\n\n\"And you told Ned. Good. Fear shared is easier to carry and harder for someone else to use against you.\""));
            }

            // Offer letter
            if (state.HasEvidence("offer_letter"))
            {
                topics.Add(new PhoneTopic(
                    "Lena's offer letter",
                    "\"I've seen a hundred offers like this one. The price is too low, and the clause is too broad: 'all appurtenances and service ways.' That means more than cabins and a shoreline.\"\n\n\"It means passages that don't show on a deed. An option like that is weak without the owners' association's consent — but weak paper still frightens tired people. Tell Lena not to sign anything until a lawyer reads it aloud.\""));
            }
            else
            {
                topics.Add(new PhoneTopic(
                    "Offer letters",
                    "\"If a land offer looks too smooth, read the small clauses out loud. Words like 'appurtenances' and 'service ways' are where the real purchase hides. And Nancy — no client should sign anything until someone who cares for them reads it first.\""));
            }

            // Evidence trail
            if (state.HasEvidence("shell_card") || state.HasEvidence("fresh_mud"))
            {
                topics.Add(new PhoneTopic(
                    "What the boathouse shows",
                    "\"Fresh mud in a locked boathouse means someone has a key or a path nobody else uses. A buyer's card in the rafters means someone wants their purchases kept quiet.\"\n\n\"When those two facts sit down together, ask who benefits if everyone believes the lake is haunted. Fear is cheaper than a lawyer.\""));
            }

            // Protection vs control / Ned
            topics.Add(new PhoneTopic(
                "Protection is not control",
                "\"You want to keep Ned safe. He wants to keep you safe. Those are good instincts, but they turn into tug-of-war the moment either of you starts deciding for the other.\"\n\n\"Trust isn't the absence of danger, Nancy. It's choosing to face it beside someone and letting them see when you're afraid. You two argue because you both care. Argue honestly, then stay.\""));
        }

        private static void AddHannahTopics(List<PhoneTopic> topics, GameState state)
        {
            topics.Add(new PhoneTopic(
                "That payphone ringing",
                "\"A payphone doesn't ring by accident, sweetheart. Somebody had that number and knew you'd be standing beside it. That's not a ghost. That's a person with a plan — so keep your eyes open and your feet on the ground.\"\n\n\"And be gentle with Ned. He gets quiet when he's worried. Don't mistake quiet for not caring.\""));

            topics.Add(new PhoneTopic(
                "Supper for six",
                "\"Mushroom barley soup, and don't you let it intimidate you. One and a half cups of pearl barley, a pound of mushrooms, an onion, a couple of carrots, vegetable broth, thyme. Pearl barley drinks up the broth, so give it room and keep the lid ajar.\"\n\n\"Vegetable broth, mind. Chicken broth isn't vegetarian, and your campers may not eat meat. Taste before you salt, and finish with a squeeze of lemon. That's the whole secret.\""));

            topics.Add(new PhoneTopic(
                "Cooking with care",
                "\"Wipe mushrooms with a damp cloth — never soak them, they turn to sponges. Curl your knuckles under and let the knife do the work; a sharp knife is a careful knife.\"\n\n\"And a gentle simmer, not a rolling boil. A hard boil breaks the barley and clouds the broth. Good cooking is mostly care and tasting as you go.\""));

            if (state.HasEvidence("recipe_card"))
            {
                topics.Add(new PhoneTopic(
                    "Lena's recipe card",
                    "\"That's a good, plain kitchen card. Six servings, one and a half cups of barley. If you're feeding six hungry travelers, don't skimp on the onions — they'll forgive almost anything but a thin soup.\"\n\n\"Read the whole card through before you light the burner. That's true of recipes and of mysteries, now that I think on it.\""));
            }

            if (state.HasFlag("in_pine_grove"))
            {
                topics.Add(new PhoneTopic(
                    "How Ned is doing",
                    "\"You'd know better than I would. But a young man who tries to fix everything with his own two hands usually needs one person to tell him he doesn't have to do it alone.\"\n\n\"You don't have to be soft to let him in, Nancy. You just have to stop bracing for the fight.\""));
            }
        }
    }
}
