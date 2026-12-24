using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TheInvisibleIntruder.Core;
using TheInvisibleIntruder.UI;

namespace TheInvisibleIntruder.Screens
{
    /// <summary>
    /// Hannah's Harvest Kitchen: a calm, no-reflex cooking minigame. Pick the right ingredients for
    /// vegetarian mushroom barley soup, put the method in order, and finish it with care.
    /// </summary>
    public sealed class SoupScreen
    {
        private sealed class Ingredient
        {
            public string Id;
            public string Name;
            public string Note;
            public bool Correct;
            public string WrongReason;

            public Ingredient(string id, string name, string note, bool correct, string wrongReason = null)
            {
                Id = id;
                Name = name;
                Note = note;
                Correct = correct;
                WrongReason = wrongReason;
            }
        }

        private static readonly Ingredient[] Ingredients =
        {
            new Ingredient("barley", "Pearl barley", "1 1/2 cups · the heart of the soup", true),
            new Ingredient("mushrooms", "Mushrooms", "1 lb · wipe, don't soak", true),
            new Ingredient("onion", "Yellow onion", "1 large · diced", true),
            new Ingredient("carrots", "Carrots", "2 · diced", true),
            new Ingredient("broth", "Vegetable broth", "6 cups · keeps it vegetarian", true),
            new Ingredient("thyme", "Fresh thyme", "a few sprigs", true),
            new Ingredient("lemon", "Lemon", "1 · a squeeze at the end", true),
            new Ingredient("chicken", "Chicken broth", "a traditional shortcut", false, "Chicken broth isn't vegetarian, Nancy — vegetable broth gives just as much body."),
            new Ingredient("bacon", "Bacon", "smoky and rich", false, "Bacon isn't vegetarian either. Leave it in the pantry and let the mushrooms do the work."),
            new Ingredient("marshmallow", "Marshmallows", "for campfire cones", false, "Marshmallows are for campfire cones, not barley soup."),
            new Ingredient("rice", "White rice", "quick-cooking", false, "The recipe card asks for pearl barley, not rice. Barley is what thickens the broth.")
        };

        private static readonly string[] Steps =
        {
            "Wipe the mushrooms with a damp cloth, then slice them.",
            "Warm a little butter or oil; sweat the onion, carrots, and mushrooms until soft.",
            "Stir in the pearl barley, vegetable broth, and thyme.",
            "Simmer gently with the lid ajar until the barley is tender — never a hard boil.",
            "Taste first; add salt and pepper, then finish with a squeeze of lemon."
        };

        // Display order: indices into Steps, with 5 standing for the wrong "hard boil" step.
        private static readonly int[] ShuffledSteps = { 3, 5, 0, 4, 2, 1 };

        private static readonly string[] FinishOptions =
        {
            "Taste first, then add salt, pepper, and a squeeze of lemon.",
            "Add all the salt right away — you can always add more.",
            "Turn the heat to high for a rolling boil."
        };

        private readonly GameRoot _app;
        private readonly HashSet<string> _basket = new HashSet<string>();
        private readonly List<int> _method = new List<int>();
        private int _stage;
        private string _feedback = "";
        private bool _feedbackGood = true;

        public SoupScreen(GameRoot app)
        {
            _app = app;
            SetFeedback("Choose the ingredients for Mushroom Barley Soup for six, then take them to the counter.", true);
            Build();
        }

        private string HannahLine
        {
            get
            {
                if (_stage == 0)
                {
                    return "Start with what you need, sweetheart. Pearl barley, mushrooms, onion, carrots, vegetable broth, thyme — and a lemon for the end. And remember: vegetarian means vegetable broth and no bacon.";
                }

                if (_stage == 1)
                {
                    return "Now put the steps in order before you light the burner. Wipe the mushrooms; don't soak them. Sweat the vegetables first, then add the barley and broth. Keep the heat gentle — barley likes a simmer, not a hard boil.";
                }

                return "Taste before you salt. Then a little salt, some pepper, and a squeeze of lemon right at the end. That's supper, Nancy.";
            }
        }

        private void SetFeedback(string text, bool good)
        {
            _feedback = text;
            _feedbackGood = good;
        }

        private void Rebuild()
        {
            Ui.DestroyChildren(_app.ScreenLayer);
            Build();
        }

        private void Build()
        {
            Ui.Background(_app.ScreenLayer, "KitchenBackdrop", Art.Backdrop("kitchen"));
            Ui.Box(_app.ScreenLayer, "KitchenShade", 0, 0, 1920, 1080, new Color(0.03f, 0.07f, 0.075f, 0.80f), false, false);

            Ui.Button(_app.ScreenLayer, "Back to Camp", 36, 30, 230, 54, () => _app.EnterHub("kitchen"), new Color(0.16f, 0.38f, 0.40f, 0.96f), Ui.Cream, 20, true);
            Ui.CenteredLabel(_app.ScreenLayer, "KitchenKicker", "HANNAH'S HARVEST KITCHEN  ·  RECIPE NO. 1", 0, 20, 1920, 28, 18, Ui.Amber, FontStyle.Bold);
            Ui.CenteredLabel(_app.ScreenLayer, "KitchenTitle", "Mushroom Barley Soup", 0, 46, 1920, 62, 50, Ui.Cream, FontStyle.Bold);
            Ui.CenteredLabel(_app.ScreenLayer, "KitchenSub", "Supper for six  ·  Three calm steps  ·  Hannah is on the camp phone", 0, 110, 1920, 34, 22, new Color(0.74f, 0.84f, 0.8f, 1f));

            BuildMainCard();
            BuildHannahCard();
            BuildRecipeCard();
        }

        private void BuildMainCard()
        {
            RectTransform card = Ui.Box(_app.ScreenLayer, "KitchenCard", 70, 168, 1140, 780, new Color(0.97f, 0.95f, 0.89f, 1f), true, true);
            Ui.Box(card, "CardAccent", 0, 0, 1140, 8, Ui.Amber, false, false);

            string heading;
            string sub;
            if (_stage == 0)
            {
                heading = "Step one — what goes in the pot?";
                sub = "Mushroom Barley Soup for six. Select every ingredient you need, and nothing that doesn't belong.";
            }
            else if (_stage == 1)
            {
                heading = "Step two — put the method in order";
                sub = "Click the steps from first to last. A step that can't come next won't go on the list.";
            }
            else
            {
                heading = "Step three — the finish";
                sub = "The soup has simmered gently and the barley is tender. How do you finish it?";
            }

            Ui.Label(card, "StageHeading", heading, 36, 26, 1060, 40, 27, Ui.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(card, "StageSub", sub, 36, 68, 1060, 30, 18, Ui.Muted, TextAnchor.MiddleLeft);

            if (_stage == 0)
            {
                BuildIngredientStage(card);
            }
            else if (_stage == 1)
            {
                BuildMethodStage(card);
            }
            else
            {
                BuildFinishStage(card);
            }

            Color fg = _feedbackGood ? new Color(0.12f, 0.36f, 0.34f, 1f) : new Color(0.68f, 0.26f, 0.16f, 1f);
            RectTransform bar = Ui.Box(card, "FeedbackBar", 36, 668, 1068, 82, new Color(0.93f, 0.90f, 0.82f, 1f), true, false);
            Ui.Label(bar, "FeedbackText", _feedback, 22, 10, 1024, 62, 19, fg, TextAnchor.MiddleLeft, FontStyle.Bold);
        }

        private void BuildIngredientStage(RectTransform card)
        {
            for (int i = 0; i < Ingredients.Length; i++)
            {
                Ingredient ingredient = Ingredients[i];
                string id = ingredient.Id;
                bool selected = _basket.Contains(id);
                int col = i % 4;
                int row = i / 4;
                float x = 36 + col * 270;
                float y = 110 + row * 132;

                Button tile = Ui.Button(card, "", x, y, 256, 118, () =>
                {
                    if (!_basket.Remove(id))
                    {
                        _basket.Add(id);
                    }

                    SetFeedback("Basket updated. Take everything you need to the counter when you are ready.", true);
                    Rebuild();
                }, selected ? Ui.Amber : new Color(0.91f, 0.88f, 0.80f, 1f), Ui.Ink, 20, true);
                Ui.Label(tile.transform, "TileName", ingredient.Name, 16, 18, 224, 32, 21, Ui.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
                Ui.Label(tile.transform, "TileNote", selected ? "IN THE BASKET" : ingredient.Note, 16, 58, 224, 44, 15,
                    selected ? new Color(0.25f, 0.15f, 0.05f, 1f) : Ui.Muted, TextAnchor.UpperLeft, selected ? FontStyle.Bold : FontStyle.Normal);
            }

            Ui.Button(card, "Take these to the counter", 36, 596, 360, 56, ValidateIngredients, Ui.Teal, Ui.Cream, 21, true);
            Ui.Label(card, "BasketCount", "In the basket: " + _basket.Count + " item" + (_basket.Count == 1 ? "" : "s"), 420, 604, 600, 40, 19, Ui.Muted, TextAnchor.MiddleLeft);
        }

        private void ValidateIngredients()
        {
            foreach (Ingredient ingredient in Ingredients)
            {
                if (ingredient.Correct || !_basket.Contains(ingredient.Id))
                {
                    continue;
                }

                SetFeedback(ingredient.WrongReason, false);
                Rebuild();
                return;
            }

            List<string> missing = new List<string>();
            foreach (Ingredient ingredient in Ingredients)
            {
                if (ingredient.Correct && !_basket.Contains(ingredient.Id))
                {
                    missing.Add(ingredient.Name.ToLowerInvariant());
                }
            }

            if (missing.Count > 0)
            {
                SetFeedback("The pot still needs: " + string.Join(", ", missing) + ".", false);
                Rebuild();
                return;
            }

            _stage = 1;
            SetFeedback("Everything for a vegetarian supper for six. Now put the method in order.", true);
            Rebuild();
        }

        private void BuildMethodStage(RectTransform card)
        {
            for (int i = 0; i < ShuffledSteps.Length; i++)
            {
                int stepIndex = ShuffledSteps[i];
                bool placed = stepIndex < 5 && _method.Contains(stepIndex);
                int col = i % 2;
                int row = i / 2;
                float x = 36 + col * 536;
                float y = 108 + row * 104;
                string label = ShuffledSteps[i] < 5 ? Steps[ShuffledSteps[i]] : "Boil hard for ten minutes to hurry the barley along.";
                Color bg = placed ? new Color(0.84f, 0.82f, 0.76f, 1f) : new Color(0.16f, 0.38f, 0.40f, 0.96f);
                Color fg = placed ? Ui.Muted : Ui.Cream;

                Button tile = Ui.Button(card, label, x, y, 522, 92, () =>
                {
                    OnStepClicked(stepIndex);
                }, bg, fg, 19, true, TextAnchor.MiddleLeft);
                if (placed)
                {
                    tile.interactable = false;
                    ColorBlock cb = tile.colors;
                    cb.disabledColor = Color.white;
                    cb.colorMultiplier = 1f;
                    tile.colors = cb;
                }
            }

            Ui.Label(card, "MethodLabel", "YOUR METHOD SO FAR", 36, 434, 600, 24, 15, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
            for (int i = 0; i < _method.Count; i++)
            {
                int step = _method[i];
                Ui.Label(card, "Method" + i, (i + 1) + ".  " + Steps[step], 36, 464 + i * 38, 1060, 34, 19, new Color(0.1f, 0.32f, 0.32f, 1f), TextAnchor.MiddleLeft, FontStyle.Bold);
            }

            if (_method.Count == 0)
            {
                Ui.Label(card, "MethodEmpty", "No steps chosen yet. Start with the mushrooms.", 36, 464, 1000, 34, 19, Ui.Muted, TextAnchor.MiddleLeft, FontStyle.Italic);
            }
        }

        private void OnStepClicked(int stepIndex)
        {
            if (stepIndex == 5)
            {
                SetFeedback("No — a hard boil breaks the barley and clouds the broth. Take it gently, lid ajar.", false);
                Rebuild();
                return;
            }

            if (stepIndex != _method.Count)
            {
                SetFeedback("That isn't the next step. Read the recipe card from the top: what has to happen to the mushrooms and vegetables first?", false);
                Rebuild();
                return;
            }

            _method.Add(stepIndex);
            if (_method.Count >= Steps.Length)
            {
                _stage = 2;
                SetFeedback("The method is right. One last touch at the stove.", true);
            }
            else
            {
                SetFeedback("Step " + _method.Count + " is right where it belongs.", true);
            }

            Rebuild();
        }

        private void BuildFinishStage(RectTransform card)
        {
            for (int i = 0; i < FinishOptions.Length; i++)
            {
                int choice = i;
                Button option = Ui.Button(card, FinishOptions[i], 36, 118 + i * 122, 1068, 102, () => OnFinish(choice), new Color(0.91f, 0.88f, 0.80f, 1f), Ui.Ink, 23, true, TextAnchor.MiddleLeft);
                Ui.Box(option.transform, "OptionBar", 0, 16, 7, 70, Ui.Amber, false, false);
            }

            Ui.Label(card, "FinishNote", "There is no timer here. Read the choices, think of Hannah's kitchen note, and taste as you go.", 36, 506, 1068, 60, 19, Ui.Muted, TextAnchor.UpperLeft);
        }

        private void OnFinish(int choice)
        {
            if (choice == 0)
            {
                _app.CompleteSoup();
                return;
            }

            SetFeedback(choice == 1
                ? "Once salt is in, you can't take it out. Taste first, then season."
                : "High heat would break the gentle simmer. The soup is already nearly there — finish it with care.", false);
            Rebuild();
        }

        private void BuildHannahCard()
        {
            RectTransform card = Ui.Box(_app.ScreenLayer, "HannahCard", 1240, 168, 610, 360, new Color(0.05f, 0.12f, 0.135f, 0.95f), true, false);
            Ui.Box(card, "HannahAccent", 0, 0, 610, 6, new Color(0.72f, 0.42f, 0.24f, 1f), false, false);
            RectTransform avatar = Ui.Box(card, "HannahAvatar", 28, 26, 64, 64, new Color(0.72f, 0.42f, 0.24f, 1f), true, false);
            Ui.CenteredLabel(avatar, "HannahInitial", "H", 0, 0, 64, 64, 32, Ui.Cream, FontStyle.Bold);
            Ui.Label(card, "HannahName", "Hannah Gruen  ·  on the phone", 108, 28, 470, 32, 23, Ui.Cream, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(card, "HannahRole", "DREW HOME  ·  THE KITCHEN  ·  RIVER HEIGHTS", 108, 62, 470, 24, 13, Ui.AmberLight, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Box(card, "HannahRule", 28, 106, 554, 2, new Color(0.85f, 0.62f, 0.3f, 0.35f), false, false);
            Ui.Label(card, "HannahLine", "\"" + HannahLine + "\"", 28, 122, 554, 218, 20, new Color(0.93f, 0.9f, 0.84f, 1f), TextAnchor.UpperLeft);
        }

        private void BuildRecipeCard()
        {
            RectTransform card = Ui.Box(_app.ScreenLayer, "RecipeCard", 1240, 548, 610, 400, new Color(0.96f, 0.92f, 0.82f, 1f), true, false);
            Ui.Box(card, "RecipeAccent", 0, 0, 610, 6, new Color(0.72f, 0.55f, 0.28f, 1f), false, false);
            Ui.Label(card, "RecipeKicker", "LENA'S RECIPE CARD  ·  SERVES SIX", 28, 22, 550, 24, 15, Ui.Rust, TextAnchor.MiddleLeft, FontStyle.Bold);
            Ui.Label(card, "RecipeTitle", "Mushroom Barley Soup", 28, 46, 550, 36, 25, Ui.Ink, TextAnchor.MiddleLeft, FontStyle.Bold);
            string[] lines =
            {
                "•  1 1/2 cups pearl barley",
                "•  1 lb mushrooms, wiped and sliced",
                "•  1 large onion and 2 carrots, diced",
                "•  6 cups vegetable broth",
                "•  A few sprigs of fresh thyme",
                "•  Salt, pepper, and 1 lemon for the finish"
            };
            for (int i = 0; i < lines.Length; i++)
            {
                Ui.Label(card, "RecipeLine" + i, lines[i], 30, 96 + i * 36, 550, 32, 19, Ui.Ink, TextAnchor.MiddleLeft);
            }

            Ui.Box(card, "RecipeRule", 28, 318, 554, 2, new Color(0.55f, 0.44f, 0.28f, 0.4f), false, false);
            Ui.Label(card, "RecipeFoot", "Gentle simmer, lid ajar, until the barley is tender. Read the whole card before you begin.", 28, 328, 554, 58, 17, Ui.Muted, TextAnchor.UpperLeft, FontStyle.Italic);
        }
    }
}
