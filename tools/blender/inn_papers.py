"""Draws the papers and signs for the Mountaintop Inn.

tools/.venv/Scripts/python.exe tools/blender/inn_papers.py
"""
import math

from PIL import Image, ImageDraw, ImageFilter, ImageOps

from tent_papers import BLUE, INK, OUT, font, paper, printed, save

RED = (150, 34, 28)


def tunes():
    """The guest register, with the choirmaster's page on the right."""
    w, h = 1700, 1150
    image, draw = paper(w, h, (240, 232, 210), 31)
    draw.line((w / 2, 0, w / 2, h), fill=(176, 160, 130), width=10)
    draw.text((w * .25, 90), "The Mountaintop Inn", font=font("georgiai.ttf", 56), fill=INK, anchor="mm")
    for y in range(190, h - 60, 74):
        draw.line((70, y, 780, y), fill=(178, 190, 200), width=2)
    y = 142
    for face, size, colour, lines in (("segoescb.ttf", 38, (40, 40, 48), ("Lovely views. Dreadful noises.", "          The Pattersons")),
                                      ("MISTRAL.TTF", 56, (90, 34, 40), ("We came for a week and", "stayed for an evening.", "          Mrs. G. Holloway")),
                                      ("BRUSHSCI.TTF", 50, (34, 60, 54), ("My husband says it was the", "pipes. We are leaving anyway.", "          Mrs. T. Birch"))):
        for line in lines:
            draw.text((78, y), line, font=font(face, size), fill=colour)
            y += 74
        y += 74
    pen = (40, 44, 92)
    draw.text((910, 70), "What the prisoners sang", font=font("segoescb.ttf", 48), fill=pen)
    left, top, gap = 920, 250, 30
    for i in range(5):
        draw.line((left, top + i * gap, 1630, top + i * gap), fill=(90, 90, 110), width=3)
    draw.text((left + 6, top - 62), "\U0001D11E", font=font("seguisym.ttf", 170), fill=pen)
    # E, low C, G, high C, low C on a treble staff
    for i, (step, name) in enumerate(((0, "E"), (-2, "C"), (2, "G"), (5, "C"), (-2, "C"))):
        x, y = left + 190 + i * 112, top + 4 * gap - step * gap / 2
        draw.ellipse((x - 19, y - 14, x + 19, y + 14), fill=pen)
        draw.line((x + 17, y, x + 17, y - 92) if step < 4 else (x - 17, y, x - 17, y + 92), fill=pen, width=5)
        if step == -2:
            draw.line((x - 32, y, x + 32, y), fill=(90, 90, 110), width=3)
        draw.text((x, top + 205), name + ("\u2032" if step == 5 else ""), font=font("georgiai.ttf", 44), fill=RED, anchor="mm")
    y = 540
    for line in ("A middling note, then the lowest.", "Up a fifth. Up to the very top,", "an octave above the lowest.", "Then home to the lowest again,", "though the last is stuffy, as if", "it had a cold.", "", "     Mr. A. Penrose, choirmaster"):
        draw.text((910, y), line, font=font("segoescb.ttf", 38), fill=pen)
        y += 66
    save(image, "tunes")


def signals():
    w, h = 1500, 1150
    image, draw = paper(w, h, (238, 228, 204), 33)
    printed(draw, 90, 60, ("SIGNALS RECEIVED. SATURDAY.",), 54)
    for x in (70, 330, 860, w - 70):
        draw.line((x, 180, x, 700), fill=(150, 138, 112), width=4)
    for i in range(6):
        y = 180 + i * 104
        draw.line((70, y, w - 70, y), fill=(150, 138, 112), width=4)
    for x, word in ((95, "TIME"), (355, "STATION"), (885, "MESSAGE")):
        printed(draw, x, 200, (word,), 42, INK)
    for i, time in enumerate(("1:00", "1:15", "1:30", "1:45")):
        printed(draw, 95, 306 + i * 104, (time,), 46)
        draw.line((370, 370 + i * 104, 800, 370 + i * 104), fill=(190, 176, 146), width=3)
        draw.line((900, 370 + i * 104, 1390, 370 + i * 104), fill=(190, 176, 146), width=3)
    y = 770
    for line in ("THE COLLECTION SIGNS OFF LAST, AS ALWAYS.", "THE FIELD ANSWERED DIRECTLY AFTER THE BARN.", "THE CAMP HAS THE ONLY BOAT.", "THURSDAY, THE TENT: THE TEA WAS COLD."):
        printed(draw, 90, y, (line,), 38)
        y += 82
    save(image, "signals")


def ways():
    """The whole plan of the tunnels, and one room with no door."""
    w, h = 1600, 1150
    image, draw = paper(w, h, (222, 208, 170), 35)
    ink = (60, 60, 92)
    places = {"PINE GROVE": (250, 800), "FIELD": (590, 950), "RED BARN": (860, 690), "INN": (1200, 240), "COLLECTION": (1050, 480)}
    for index, (a, b) in enumerate((("PINE GROVE", "FIELD"), ("FIELD", "RED BARN"), ("RED BARN", "COLLECTION"), ("COLLECTION", "INN"), ("PINE GROVE", "RED BARN"))):
        (x0, y0), (x1, y1) = places[a], places[b]
        bend = 34 * (-1) ** index
        for side in (-10, 10):
            draw.line([(x0 + (x1 - x0) * t + bend * math.sin(math.pi * t) + side, y0 + (y1 - y0) * t + bend * math.sin(math.pi * t) + side * .6) for t in (i / 20 for i in range(21))], fill=ink, width=5)
    for name, (x, y) in places.items():
        draw.rectangle((x - 38, y - 30, x + 38, y + 30), fill=(222, 208, 170), outline=ink, width=7)
        draw.text((x, y + 68), name, font=font("segoepr.ttf", 42), fill=BLUE, anchor="mm")
    draw.text((90, 60), "WAYS BELOW", font=font("segoepr.ttf", 76), fill=BLUE)
    draw.text((92, 180), "FIVE PLACES. ONE HOUSE.", font=font("segoepr.ttf", 40), fill=BLUE)
    draw.rectangle((1330, 560, 1470, 670), outline=RED, width=8)
    draw.text((1400, 710), "NO DOOR", font=font("segoepr.ttf", 38), fill=RED, anchor="mm")
    draw.text((1400, 760), "MR. SHORE", font=font("segoepr.ttf", 42), fill=RED, anchor="mm")
    draw.line((1100, 520, 1322, 604), fill=RED, width=4)
    save(image, "ways")


def signs():
    image = Image.new("RGB", (1400, 420), (58, 40, 26))
    draw = ImageDraw.Draw(image)
    gold = (206, 164, 84)
    draw.rectangle((22, 22, 1378, 398), outline=gold, width=9)
    draw.text((700, 160), "THE MOUNTAINTOP INN", font=font("georgiab.ttf", 92), fill=gold, anchor="mm")
    draw.text((700, 290), "Rooms  \u2022  Meals  \u2022  Voices by Night", font=font("georgiai.ttf", 60), fill=gold, anchor="mm")
    save(image, "inn_sign")
    image, draw = paper(1100, 700, (236, 226, 202), 37)
    draw.text((550, 190), "CLOSED", font=font("ROCKEB.TTF", 170), fill=RED, anchor="mm")
    draw.text((550, 380), "for repairs", font=font("georgiai.ttf", 100), fill=INK, anchor="mm")
    printed(draw, 250, 500, ("WITH MANY REGRETS",), 46)
    save(image, "inn_closed")


def figures():
    """Paper prisoners. The lantern bearer is the one that fits the doorway."""
    unity = OUT.parents[2] / "game/TheInvisibleIntruder/Assets/_Project/Resources/Rooms"
    w, h = 420, 840
    for name in ("chains", "lantern", "tall_hat"):
        image = Image.new("L", (w * 2, h * 2), 0)
        draw = ImageDraw.Draw(image)

        def oval(cx, cy, rx, ry):
            draw.ellipse(((cx - rx) * 2, (cy - ry) * 2, (cx + rx) * 2, (cy + ry) * 2), fill=255)

        def shape(*points):
            draw.polygon([(x * 2, y * 2) for x, y in points], fill=255)

        def limb(points, width):
            draw.line([(x * 2, y * 2) for x, y in points], fill=255, width=width * 2, joint="curve")
            for x, y in points:
                oval(x, y, width / 2, width / 2)
        bowed = 26 if name == "chains" else 0
        top = 96 if name != "tall_hat" else 190
        oval(210 + bowed, top, 44, 54)
        limb(((206 + bowed * .8, top + 40), (200, top + 80)), 40)
        shape((140 + bowed * .4, top + 84), (262 + bowed * .5, top + 82), (284, top + 300), (274, 560), (138, 560), (128, top + 300))
        limb(((172, 540), (150, 680), (146, 812)), 58)
        limb(((240, 540), (264, 670), (250, 812)), 58)
        limb(((146, 818), (184, 822)), 30)
        limb(((250, 818), (292, 822)), 30)
        if name == "chains":
            limb(((158, top + 104), (150, top + 240), (226, top + 316)), 44)
            limb(((256, top + 104), (290, top + 220), (238, top + 316)), 44)
            for i in range(9):
                oval(232 + math.sin(i * .5) * 26, top + 336 + i * 34, 11, 14)
            oval(330, 806, 34, 32)
            limb(((262, 790), (318, 800)), 10)
        elif name == "lantern":
            limb(((156, top + 104), (118, top + 230), (138, top + 340)), 44)
            limb(((254, top + 104), (318, top + 170), (352, top + 90)), 42)
            limb(((352, top + 76), (352, top + 120)), 6)
            draw.rectangle((322 * 2, (top + 120) * 2, 382 * 2, (top + 196) * 2), outline=255, width=16)
            shape((318, top + 120), (386, top + 120), (352, top + 94))
            oval(352, top + 164, 10, 16)
        else:
            limb(((158, top + 104), (112, top + 230), (128, top + 350)), 44)
            limb(((256, top + 104), (300, top + 220), (292, top + 350)), 44)
            draw.rectangle((160 * 2, 34 * 2, 260 * 2, 150 * 2), fill=255)
            draw.rectangle((128 * 2, 142 * 2, 292 * 2, 158 * 2), fill=255)
        mask = image.resize((w, h), Image.LANCZOS)
        figure = Image.new("RGBA", (w, h), (12, 10, 12, 0))
        figure.putalpha(mask)
        figure.crop((0, mask.point(lambda v: 255 * (v > 60)).getbbox()[1], w, h)).save(unity / f"figure_{name}.png")  # the head touches the top edge, so its height can be measured
        soft = Image.new("L", (w + 160, h + 160), 0)
        soft.paste(mask, (80, 80))
        shade = Image.new("RGBA", soft.size, (12, 10, 12, 0))
        shade.putalpha(soft.filter(ImageFilter.GaussianBlur(5)))
        shade.save(OUT / f"figure_{name}_soft.png")


def framed():
    """The book engravings again, as old prints in frames on the lobby walls."""
    art = OUT.parents[1] / "art"
    for name, source in (("art_lodge", "white_lady"), ("art_canoe", "towed_canoe"), ("art_lake", "spider_conch")):
        print_ = ImageOps.autocontrast(Image.open(next(art.glob(f"{source}.*"))).convert("L"), cutoff=(1, 3))
        sheet, _ = paper(1200, 910, (214, 196, 156), 41)
        print_ = ImageOps.contain(print_, (980, 700), Image.LANCZOS)
        sheet.paste((44, 32, 24), ((1200 - print_.width) // 2, (910 - print_.height) // 2), ImageOps.invert(print_))
        save(sheet, name)


if __name__ == "__main__":
    framed(); tunes(); signals(); ways(); signs(); figures()
    print("INN_PAPERS_OK")
