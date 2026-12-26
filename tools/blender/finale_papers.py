"""Draws the papers and signs for the shell collection.

tools/.venv/Scripts/python.exe tools/blender/finale_papers.py
"""
import math

from PIL import Image, ImageDraw, ImageFilter

from tent_papers import BLUE, INK, font, paper, printed, save

RED = (150, 34, 28)


def sign():
    w, h = 1500, 620
    image = Image.new("RGB", (w, h), (238, 234, 220))
    draw = ImageDraw.Draw(image)
    for inset, thick in ((26, 8), (46, 3)):
        draw.rectangle((inset, inset, w - inset, h - inset), outline=(40, 66, 96), width=thick)
    draw.text((w / 2, 190), "The Prizer Shell Collection", font=font("georgiab.ttf", 98), fill=(34, 56, 86), anchor="mm")
    draw.text((w / 2, 340), "OPEN EVERY DAY", font=font("georgia.ttf", 62), fill=(34, 56, 86), anchor="mm")
    draw.text((w / 2, 460), "Kindly wipe your feet", font=font("georgiai.ttf", 64), fill=(34, 56, 86), anchor="mm")
    save(image, "f_sign")


def label(name, title, lines, w=900, h=420):
    image, draw = paper(w, h, (244, 238, 220), 41)
    draw.rectangle((18, 18, w - 18, h - 18), outline=BLUE, width=4)
    printed(draw, 56, 50, (title,), 58)
    printed(draw, 56, 170, lines, 40)
    save(image, name)


def wages():
    """The wage book: who was paid each Friday, and one name with nothing beside it."""
    w, h = 1700, 1150
    image, draw = paper(w, h, (240, 232, 208), 43)
    draw.line((w / 2, 0, w / 2, h), fill=(176, 160, 130), width=10)
    printed(draw, 90, 70, ("WAGES. FRIDAY.",), 56)
    for y in range(200, h - 80, 86):
        draw.line((70, y, w / 2 - 50, y), fill=(178, 190, 200), width=2)
    for i, (name, pay) in enumerate((("W. PRIZER", "$40"), ("B. PRIZER", "$40"), ("M. GRUBB", "$25"), ("JEFFERS", "$30"), ("MR. SHORE", ""))):
        printed(draw, 90, 222 + i * 86, (name,), 46)
        if pay:
            printed(draw, 590, 222 + i * 86, (pay,), 46)
        else:
            draw.line((590, 252 + i * 86, 690, 252 + i * 86), fill=BLUE, width=6)
    printed(draw, 90, 730, ("PEPPERMINTS          $1.10", "TAPE, 6 REELS       $9.00", "ROSES, FOR A.        $2.50"), 40, INK)
    printed(draw, 910, 70, ("REMINDERS",), 56)
    y = 200
    for line in ("JEFFERS WILL NOT WORK", "NEAR WATER. HE SINKS.", "", "WILBUR TO TURN THE PAPER", "MEN MORE SLOWLY.", "", "MISS GRUBB TO OIL", "THE BELLOWS.", "", "THE LANTERN IN THE LOFT", "TO BE LEFT TO MR. SHORE.", "NOBODY ELSE HAS THE HANDS."):
        printed(draw, 910, y, (line,), 42)
        y += 74 if line else 34
    save(image, "wages")


def letter():
    w, h = 1050, 1350
    image, draw = paper(w, h, (236, 226, 204), 45)
    pen = (54, 48, 70)
    y = 110
    for line in ("                    May 9, 1948", "", "Dear Elias,", "", "I'm not angry, but I'm not", "coming back.", "", "A person can't live in a house", "that is always listening. You", "knew what I'd said to my sister", "before I'd hung up the telephone.", "",
                 "You could simply have asked me.", "I'd have told you.", "", "Please water the roses.", "", "                         Adelaide"):
        draw.text((90, y), line, font=font("BRUSHSCI.TTF", 62), fill=pen)
        y += 66
    save(image, "letter")


def levers():
    w, h = 960, 720
    image, draw = paper(w, h, (240, 232, 208), 47)
    printed(draw, 60, 56, ("DOORS ARE NUMBERED", "FROM LEFT TO RIGHT", "AS THE GUEST SEES THEM.", "", "ONE LEVER, ONE DOOR.", "A WRONG LEVER RINGS", "THE BELL UPSTAIRS."), 56)
    save(image, "f_levers")


def wedding():
    """Two cut-paper portraits. He faces her, and she faces away. The heads come from tools/_work/wedding.py."""
    w, h = 1100, 850
    image, _ = paper(w, h, (226, 214, 186), 49)
    import pathlib
    folder = pathlib.Path(__file__).resolve().parents[1] / "_work" / "previews"
    for name, x in (("him", 40), ("her", 540)):
        head = Image.open(folder / f"wedding_{name}.png").convert("RGBA").getchannel("A").resize((520, 650)).filter(ImageFilter.GaussianBlur(1))
        image.paste(Image.new("RGB", head.size, (24, 20, 20)), (x, 60), head)
    draw = ImageDraw.Draw(image)
    draw.text((w / 2, 775), "June, 1926", font=font("BRUSHSCI.TTF", 66), fill=(70, 50, 34), anchor="mm")
    save(image, "f_wedding")


if __name__ == "__main__":
    sign()
    label("f_chank", "LEFT-HANDED CHANK", ("TURBINELLA PYRUM", "THE ONLY ONE ON", "THIS CONTINENT."))
    label("f_cowries", "MONEY COWRIES", ("MONETARIA MONETA", "ONE COW: ABOUT 2,500."))
    label("f_clam", "GIANT CLAM", ("TRIDACNA GIGAS", "PLEASE DO NOT SIT."))
    label("f_staff", "STAFF ONLY", ("THANK YOU SO MUCH.",), 900, 300)
    for name, title in (("f_reel1", "MORNING"), ("f_reel2", "AFTERNOON"), ("f_reel3", "WHEN WE HAVE COMPANY")):
        label(name, title, (), 900, 170)
    label("f_shelf", "GLUE", ("THIS SIDE UP.",), 600, 300)
    wages()
    letter()
    levers()
    wedding()
    print("FINALE_PAPERS_OK")
