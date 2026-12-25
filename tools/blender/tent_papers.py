"""Draws the signs, letters and charts of Madame Tarantella's tent.

tools/.venv/Scripts/python.exe tools/blender/tent_papers.py
"""
import math
import pathlib
import random

from PIL import Image, ImageChops, ImageDraw, ImageFilter, ImageFont

OUT = pathlib.Path(__file__).resolve().parents[1] / "_work" / "pages"
FONTS = pathlib.Path(r"C:\Windows\Fonts")
BLUE = (38, 52, 104)  # Prizer's ink, as in the shell book
INK = (45, 36, 30)


def font(name, size):
    return ImageFont.truetype(str(FONTS / name), size)


def paper(w, h, colour, seed=1):
    pick = random.Random(seed)
    image = Image.new("RGB", (w, h), colour)
    noise = Image.effect_noise((w // 3, h // 3), 34).resize((w, h)).filter(ImageFilter.GaussianBlur(2))
    image = ImageChops.multiply(image, Image.merge("RGB", [noise.point(lambda v: min(255, 205 + v // 3))] * 3))
    draw = ImageDraw.Draw(image)
    for _ in range(26):
        x, y = pick.randrange(w), pick.randrange(h)
        draw.point((x, y), tuple(int(c * .8) for c in colour))
    return image, draw


def printed(draw, x, y, lines, size, colour=BLUE, step=1.5):
    for line in lines:
        draw.text((x, y), line, font=font("segoepr.ttf", size), fill=colour)
        y += int(size * step)
    return y


def save(image, name):
    image.filter(ImageFilter.GaussianBlur(.5)).save(OUT / f"{name}.png")


def note():
    image, draw = paper(1200, 700, (240, 230, 206), 2)
    printed(draw, 120, 150, ("TELL THE HART WOMAN", "TO SELL."), 74)
    draw.line((0, 352, 1200, 346), fill=(196, 184, 158), width=5)
    printed(draw, 120, 470, ("BEFORE THE LEAVES TURN.",), 54)
    save(image, "note")


def orders():
    image, draw = paper(1500, 1060, (238, 228, 204), 3)
    printed(draw, 100, 60, ("THIS EVENING, MADAME:",), 50)
    y = printed(draw, 100, 165, (
        "TWO YOUNG LADIES, WHO WILL PRETEND TO BE STRANGERS.",
        "MISS MARVIN IS FAIR AND EASILY FRIGHTENED.",
        "MISS DREW HAS REDDISH HAIR. SHE ASKS QUESTIONS.",
        "", "SPEAK OF A KEY, THE NUMBER 7, AND AN EMPTY CABIN.",
        "FINISH WITH THE WARNING TO SELL.",
        "THUNDER THROUGHOUT, IF YOU PLEASE.",
        "", "THE USUAL SUM IS UNDER THE LAMP."), 38, step=1.72)
    save(image, "orders")


def receipt(name, number, buyer, date):
    image, draw = paper(900, 1180, (232, 224, 196), number)
    draw.text((450, 90), "LAKE COUNTRY CURIOS", font=font("ROCKB.TTF", 58), fill=INK, anchor="mm")
    draw.text((450, 155), "P.O. Box 12, Lake Sevanee", font=font("georgiai.ttf", 34), fill=INK, anchor="mm")
    draw.line((70, 205, 830, 205), fill=INK, width=4)
    face = font("cour.ttf", 38)
    lines = (f"No. {number}        {date}", "", f"Sold to: {buyer}", "", "One GLORY OF THE SEAS", "(Conus gloriamaris)", "4 1/2 inches, perfect.", "Small nick near the lip.", "", "THE ONLY SPECIMEN IN", "PRIVATE HANDS.", "", "PAID          $2,000.00")
    y = 255
    for line in lines:
        draw.text((74, y), line, font=face, fill=(40, 40, 60))
        draw.text((75, y + 1), line, font=face, fill=(40, 40, 60))
        y += 60
    draw.line((70, 1060, 830, 1060), fill=INK, width=2)
    stamp = Image.new("L", (360, 130), 0)
    pen = ImageDraw.Draw(stamp)
    pen.rectangle((6, 6, 353, 123), outline=190, width=8)
    pen.text((180, 65), "PAID", font=font("ROCKB.TTF", 78), fill=190, anchor="mm")
    stamp = stamp.rotate(11 if number % 2 else -8, expand=True)
    image.paste((150, 34, 30), (480, 990), stamp)
    save(image, name)


def lake_map():
    w, h = 1700, 1200
    image, draw = paper(w, h, (226, 214, 180), 7)
    draw.rectangle((40, 40, w - 40, h - 40), outline=INK, width=6)
    draw.rectangle((54, 54, w - 54, h - 54), outline=INK, width=2)

    def blob(cx, cy, rx, ry, seed, fill, outline):
        pick = random.Random(seed)
        waves = [(pick.uniform(.02, .09), pick.uniform(0, 6.3)) for _ in range(6)]
        points = []
        for i in range(180):
            a = math.tau * i / 180
            r = 1 + sum(m * math.sin((k + 2) * a + p) for k, (m, p) in enumerate(waves))
            points.append((cx + rx * r * math.cos(a), cy + ry * r * math.sin(a)))
        draw.polygon(points, fill=fill)
        draw.line(points + points[:1], fill=outline, width=5)

    blob(760, 640, 400, 250, 11, (150, 178, 178), (60, 84, 92))
    for i in range(5):
        draw.line([(x, 560 + i * 44 + 5 * math.sin(x / 26 + i)) for x in range(560 + i * 14, 950 - i * 20, 8)], fill=(96, 124, 128), width=2)
    draw.text((760, 505), "LAKE SEVANEE", font=font("georgiai.ttf", 46), fill=(40, 66, 78), anchor="mm")
    pick = random.Random(5)
    for _ in range(120):
        x, y = pick.randrange(90, w - 100), pick.randrange(110, h - 100)
        if (x - 760) ** 2 / 520 ** 2 + (y - 640) ** 2 / 350 ** 2 < 1:
            continue
        draw.polygon([(x - 12, y + 16), (x, y - 18), (x + 12, y + 16)], fill=(170, 172, 130), outline=(110, 112, 84))
    for i in range(4):
        x = 1290 + i * 78
        draw.line([(x - 60, 300), (x, 170 + i % 2 * 30), (x + 64, 300)], fill=INK, width=5)
    road = [(90, 1040), (330, 960), (520, 935), (820, 960), (1130, 900), (1270, 720), (1330, 500), (1400, 340)]
    draw.line(road, fill=(236, 226, 198), width=20, joint="curve")
    draw.line(road, fill=(120, 84, 56), width=4)
    places = ((365, 800, "Pine Grove Camp", 1), (735, 1010, "Halloran's field", 2), (1135, 820, "Red Barn", 3), (1380, 330, "Mountaintop Inn", 4), (1190, 520, "The Collection", 5))
    for x, y, name, number in places:
        draw.rectangle((x - 13, y - 11, x + 13, y + 13), fill=INK)
        draw.polygon([(x - 19, y - 10), (x, y - 30), (x + 19, y - 10)], fill=INK)
    previous = None
    for x, y, name, number in places:
        if previous:
            steps = int(math.dist(previous, (x, y)) / 22)
            for s in range(0, steps, 2):
                a, b = (s / steps, (s + 1) / steps)
                draw.line([(previous[0] + (x - previous[0]) * t, previous[1] + (y - previous[1]) * t) for t in (a, b)], fill=(176, 40, 34), width=5)
        previous = (x, y)
    for x, y, name, number in places:
        for k in range(3):
            draw.arc((x - 92 - k * 3, y - 62 + k * 2, x + 92 + k * 2, y + 66 + k * 3), k * 40, 330 + k * 40, fill=(176, 40, 34), width=5)
        box = draw.textbbox((x, y + 98), name, font=font("georgiab.ttf", 38), anchor="mm")
        draw.rectangle((box[0] - 8, box[1] - 4, box[2] + 8, box[3] + 4), fill=(222, 210, 176))
        draw.text((x, y + 98), name, font=font("georgiab.ttf", 38), fill=INK, anchor="mm")
        draw.text((x + 104, y - 60), str(number), font=font("segoepr.ttf", 62), fill=(176, 40, 34), anchor="mm")
    draw.text((110, 90), "LAKE SEVANEE AND VICINITY", font=font("georgiab.ttf", 44), fill=INK)
    save(image, "map")


def chart():
    """An astrological hanging, hung upside down by somebody who never looked."""
    w, h = 1400, 1900
    image = Image.new("RGB", (w, h), (16, 22, 58))
    draw = ImageDraw.Draw(image)
    gold = (206, 164, 82)
    for inset, width in ((36, 10), (60, 3)):
        draw.rectangle((inset, inset, w - inset, h - inset), outline=gold, width=width)
    cx, cy = w / 2, 1000
    for r, width in ((560, 6), (440, 4), (180, 4)):
        draw.ellipse((cx - r, cy - r, cx + r, cy + r), outline=gold, width=width)
    names = "ARIES TAURUS GEMINI CANCER LEO VIRGO LIBRA SCORPIO SAGITTARIUS CAPRICORN AQUARIUS PISCES".split()
    pick = random.Random(12)
    for i, name in enumerate(names):
        a = math.tau * i / 12
        draw.line((cx + 440 * math.cos(a), cy + 440 * math.sin(a), cx + 560 * math.cos(a), cy + 560 * math.sin(a)), fill=gold, width=4)
        m = a + math.tau / 24
        label = Image.new("L", (300, 60), 0)
        ImageDraw.Draw(label).text((150, 30), name, font=font("GOUDOSB.TTF", 34), fill=255, anchor="mm")
        label = label.rotate(-math.degrees(m) - 90, expand=True, resample=Image.BICUBIC)
        x, y = cx + 500 * math.cos(m), cy + 500 * math.sin(m)
        image.paste(gold, (int(x - label.width / 2), int(y - label.height / 2)), label)
        stars = [(cx + r * math.cos(m + o), cy + r * math.sin(m + o)) for r, o in zip((225, 270, 315, 350, 400), [pick.uniform(-.2, .2) for _ in range(5)])]
        draw.line(stars, fill=(120, 116, 130), width=3)
        for x, y in stars:
            draw.regular_polygon((x, y, pick.randrange(9, 17)), 4, rotation=45, fill=(244, 232, 190))
    for i in range(24):
        a = math.tau * i / 24
        long = 165 if i % 2 else 120
        draw.polygon([(cx + 78 * math.cos(a - .09), cy + 78 * math.sin(a - .09)), (cx + long * math.cos(a), cy + long * math.sin(a)), (cx + 78 * math.cos(a + .09), cy + 78 * math.sin(a + .09))], fill=gold)
    draw.ellipse((cx - 78, cy - 78, cx + 78, cy + 78), fill=gold)
    draw.text((cx, 220), "THE HEAVENS", font=font("GOUDOSB.TTF", 120), fill=gold, anchor="mm")
    draw.text((cx, 1740), "AS ABOVE, SO BELOW", font=font("GOUDOSB.TTF", 74), fill=gold, anchor="mm")
    save(image.rotate(180), "chart")


def sign():
    w, h = 1300, 1700
    image = Image.new("RGB", (w, h), (74, 12, 26))
    draw = ImageDraw.Draw(image)
    gold, cream = (222, 170, 70), (244, 230, 196)
    for inset, width in ((34, 14), (64, 4)):
        draw.rounded_rectangle((inset, inset, w - inset, h - inset), 60, outline=gold, width=width)
    draw.text((w / 2, 220), "MADAME", font=font("GOUDYSTO.TTF", 84), fill=cream, anchor="mm")
    draw.text((w / 2, 380), "TARANTELLA", font=font("GOUDYSTO.TTF", 92), fill=gold, anchor="mm")
    cx, cy = w / 2, 800
    for i in range(32):
        a = math.tau * i / 32
        r = 330 if i % 2 else 280
        draw.line((cx + 215 * math.cos(a), cy + 215 * math.sin(a), cx + r * math.cos(a), cy + r * math.sin(a)), fill=gold, width=9)
    draw.polygon([(cx - 250, cy)] + [(cx - 250 + i * 12.5, cy - 140 * math.sin(math.pi * i / 40)) for i in range(41)] + [(cx + 250 - i * 12.5, cy + 140 * math.sin(math.pi * i / 40)) for i in range(41)], fill=cream)
    draw.ellipse((cx - 112, cy - 112, cx + 112, cy + 112), fill=(28, 88, 92))
    draw.ellipse((cx - 52, cy - 52, cx + 52, cy + 52), fill=(12, 10, 14))
    draw.ellipse((cx - 44, cy - 70, cx - 8, cy - 34), fill=cream)
    draw.text((w / 2, 1210), "She Sees All", font=font("GOUDOSI.TTF", 120), fill=cream, anchor="mm")
    draw.text((w / 2, 1340), "She Knows All", font=font("GOUDOSI.TTF", 120), fill=cream, anchor="mm")
    draw.text((w / 2, 1530), "$2  \u2022  NO REFUNDS", font=font("ROCKB.TTF", 80), fill=gold, anchor="mm")
    save(image, "sign")


def sale():
    image, draw = paper(1100, 760, (236, 232, 220), 9)
    red = (164, 30, 26)
    draw.text((550, 200), "FOR SALE", font=font("ROCKEB.TTF", 190), fill=red, anchor="mm")
    draw.text((550, 390), "BY OWNER", font=font("ROCKEB.TTF", 120), fill=red, anchor="mm")
    draw.text((550, 590), "Mrs. A. Halloran", font=font("BRUSHSCI.TTF", 110), fill=(30, 30, 36), anchor="mm")
    save(image, "sale")


def machine():
    """The operating card pinned to the thunder machine."""
    image, draw = paper(1000, 1250, (238, 228, 204), 14)
    printed(draw, 90, 70, ("TO MAKE A STORM",), 66)
    printed(draw, 90, 230, (
        "FILL THE BELLOWS BEFORE", "ANYTHING ELSE.", "",
        "THE GREAT PIPE IS DUMB", "UNLESS ITS VALVE IS OPEN.", "",
        "START THE RAIN BEFORE THE", "VALVE, TO HIDE THE HISS.", "",
        "THEY MUST FEEL THE PIPE,", "AND THE VERY NEXT MOMENT", "HEAR THE IRON SHEET."), 48, step=1.45)
    save(image, "machine")


if __name__ == "__main__":
    OUT.mkdir(parents=True, exist_ok=True)
    note(); orders(); lake_map(); chart(); sign(); sale(); machine()
    receipt("receipt_a", 31, "Mr. T. Aldous", "June 4")
    receipt("receipt_b", 38, "Dr. R. Finch", "July 19")
    sheet = Image.new("RGB", (2000, 1000), "grey")
    for i, name in enumerate(("note", "orders", "receipt_a", "receipt_b", "map", "chart", "sign", "sale", "machine")):
        page = Image.open(OUT / f"{name}.png")
        page.thumbnail((390, 490))
        sheet.paste(page, (i % 5 * 400 + 5, i // 5 * 500 + 5))
    sheet.save(OUT.parent / "previews" / "tent_papers.png")
    print("PAPERS_OK")
