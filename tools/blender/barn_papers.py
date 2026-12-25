"""Draws the signs, papers, straw and lantern slide for the Red Barn.

tools/.venv/Scripts/python.exe tools/blender/barn_papers.py
Needs tools/_work/pages/horse_shape.png, rendered by: blender -b --python tools/blender/room_barn.py -- horse
"""
import math
import random

from PIL import Image, ImageChops, ImageDraw, ImageFilter, ImageOps

import tent_papers as pen
from tent_papers import BLUE, INK, OUT, font, paper, printed, save

UNITY = OUT.parents[2] / "game/TheInvisibleIntruder/Assets/_Project/Resources/Rooms"


def guestbook():
    w, h = 1700, 1150
    image, draw = paper(w, h, (240, 232, 210), 21)
    draw.line((w / 2, 0, w / 2, h), fill=(176, 160, 130), width=10)
    draw.text((w * .25, 90), "Red Barn Guesthouse", font=font("georgiai.ttf", 56), fill=INK, anchor="mm")
    draw.text((w * .75, 90), "Guests, please sign!", font=font("georgiai.ttf", 56), fill=INK, anchor="mm")
    for x in (70, w // 2 + 60):
        for y in range(190, h - 60, 74):
            draw.line((x, y, x + 710, y), fill=(178, 190, 200), width=2)
    entries = (
        (70, 142, "segoescb.ttf", 40, (40, 40, 48), ("It went right past me", "at the gate. No head!", "          Mr. H. Ames")),
        (70, 438, "MISTRAL.TTF", 58, (90, 34, 40), ("I was the last of us to", "see it. Never again.", "          Miss R. Dunn")),
        (70, 734, "BRUSHSCI.TTF", 52, (34, 60, 54), ("I never went near the pond,", "and I saw it all the same.", "          Mrs. L. Beck")),
        (910, 142, "FREESCPT.TTF", 58, (50, 44, 90), ("Somebody saw it in the", "orchard just before", "Mr. Ames did. The first", "of all was at the pond.", "          Mr. C. Lyle")),
        (910, 590, "segoescb.ttf", 38, (60, 60, 60), ("7:30, 8:00, 8:30 and 9:00.", "It keeps better time than", "the trains.")),
    )
    for x, y, face, size, colour, lines in entries:
        for line in lines:
            draw.text((x + 8, y), line, font=font(face, size), fill=colour)
            y += 74
    save(image, "guestbook")


def schedule():
    image, draw = paper(1100, 1300, (238, 228, 204), 23)
    printed(draw, 90, 80, ("TONIGHT:",), 60)
    y = 230
    for time, place in (("7:30", "THE POND"), ("8:00", "THE ORCHARD"), ("8:30", "THE GATE"), ("9:00", "THE WHITE WALL")):
        printed(draw, 90, y, (time,), 52)
        printed(draw, 330, y, (place,), 52)
        y += 105
    printed(draw, 90, y + 40, ("HOOFBEATS TO FOLLOW.",), 46)
    printed(draw, 90, y + 210, ("9:15", ), 52)
    printed(draw, 330, y + 210, ("MR. NICKERSON.",), 52)
    printed(draw, 330, y + 300, ("GENTLY.",), 46)
    save(image, "schedule")


def tag():
    image, draw = paper(1200, 760, (214, 196, 150), 25)
    draw.rectangle((36, 36, 1164, 724), outline=INK, width=8)
    draw.text((600, 180), "GRAIN LIFT", font=font("ROCKEB.TTF", 120), fill=INK, anchor="mm")
    draw.text((600, 350), "Counterweight:", font=font("ROCKB.TTF", 70), fill=INK, anchor="mm")
    draw.text((600, 480), "4 GALLONS EXACTLY", font=font("ROCKEB.TTF", 92), fill=(150, 34, 28), anchor="mm")
    draw.text((600, 630), "No more. No less. It jams.", font=font("georgiai.ttf", 56), fill=INK, anchor="mm")
    save(image, "lift")


def scrap():
    """One torn quarter of a plan of the tunnels, joining the five places."""
    w, h = 1300, 1000
    image, draw = paper(w, h, (222, 208, 170), 27)
    ink = (60, 60, 92)
    places = {"PINE GROVE": (210, 700), "FIELD": (500, 850), "RED BARN": (760, 610), "INN": (1010, 190), "COLLECTION": (900, 400)}
    links = (("PINE GROVE", "FIELD"), ("FIELD", "RED BARN"), ("RED BARN", "COLLECTION"), ("COLLECTION", "INN"), ("PINE GROVE", "RED BARN"))
    pick = random.Random(4)
    for a, b in links:
        (x0, y0), (x1, y1) = places[a], places[b]
        bend = [pick.uniform(-40, 40) for _ in range(2)]
        for side in (-9, 9):
            draw.line([(x0 + (x1 - x0) * t + bend[0] * math.sin(math.pi * t) + side, y0 + (y1 - y0) * t + bend[1] * math.sin(math.pi * t) + side * .6) for t in (i / 20 for i in range(21))], fill=ink, width=5)
    for name, (x, y) in places.items():
        draw.rectangle((x - 34, y - 28, x + 34, y + 28), fill=(222, 208, 170), outline=ink, width=7)
        draw.text((x, y + 62), name, font=font("segoepr.ttf", 40), fill=BLUE, anchor="mm")
    draw.text((90, 70), "WAYS BELOW", font=font("segoepr.ttf", 70), fill=BLUE)
    draw.text((92, 180), "KEEP DRY. KEEP QUIET.", font=font("segoepr.ttf", 38), fill=BLUE)
    draw.text((610, 330), "locked", font=font("georgiai.ttf", 34), fill=(150, 34, 28))
    save(image, "scrap")


def barn_sign():
    w, h = 2000, 560
    image = Image.new("RGB", (w, h), (232, 222, 196))
    draw = ImageDraw.Draw(image)
    red = (128, 24, 20)
    draw.rectangle((26, 26, w - 26, h - 26), outline=red, width=16)
    draw.text((w / 2, 210), "RED BARN GUESTHOUSE", font=font("ROCKEB.TTF", 142), fill=red, anchor="mm")
    draw.text((w / 2, 410), "Supper at six  \u2022  Music Saturdays", font=font("georgiai.ttf", 88), fill=INK, anchor="mm")
    save(image, "barn_sign")


def straw():
    size = 1024
    pick = random.Random(8)
    image = Image.new("RGB", (size, size), (74, 52, 20))
    draw = ImageDraw.Draw(image)
    for i in range(16000):
        x, y, a, l = pick.randrange(size), pick.randrange(size), pick.gauss(0, .45), pick.uniform(30, 130)
        depth = .45 + .55 * i / 16000
        tone = pick.uniform(.75, 1.1) * depth
        colour = tuple(int(c * tone) for c in (214, 170, 84))
        for ox in (-size, 0, size):
            draw.line((x + ox, y, x + ox + l * math.cos(a), y + l * math.sin(a)), fill=colour, width=pick.choice((2, 2, 3)))
    image.save(OUT / "straw.png")


def slide():
    """The ghost horse as painted on glass: white, glowing, and carrying a rider with no head."""
    shape = Image.open(OUT / "horse_shape.png").convert("RGBA")
    alpha = shape.getchannel("A")
    box = alpha.getbbox()
    box = (box[0], box[1], box[2], box[3] - int((box[3] - box[1]) * .062))
    shape, alpha = shape.crop(box), alpha.crop(box)
    w, h = 1024, 768
    scale = h * .70 / shape.height
    size = (int(shape.width * scale), int(shape.height * scale))
    shape, alpha = shape.resize(size, Image.LANCZOS), alpha.resize(size, Image.LANCZOS)
    place = ((w - size[0]) // 2 - 40, h - size[1] - 26)
    mask = Image.new("L", (w, h), 0)
    mask.paste(alpha, place)
    light = Image.new("L", (w, h), 200)
    light.paste(ImageOps.autocontrast(shape.convert("L"), cutoff=2).point(lambda v: 90 + int(v * .6)), place, alpha)
    # The rider: a cloaked trunk astride the back, with an empty collar
    unit = size[1]

    def at(*points):
        return [(place[0] + size[0] * .66 + x * unit, place[1] + unit * .335 + y * unit) for x, y in points]

    def curve(points, steps=10):
        """A closed smooth outline through the points."""
        n, out = len(points), []
        for i in range(n):
            p0, p1, p2, p3 = (points[(i + k) % n] for k in (-1, 0, 1, 2))
            for s in range(steps):
                t = s / steps
                out.append(tuple(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3) for a, b, c, d in zip(p0, p1, p2, p3)))
        return out

    rider, glow = ImageDraw.Draw(mask), ImageDraw.Draw(light)
    shapes = (
        (((-.10, -.385), (.0, -.37), (.12, -.29), (.27, -.27), (.45, -.32), (.40, -.22), (.47, -.13), (.33, -.10), (.34, .0), (.20, -.03), (.07, .03), (-.05, .02), (-.11, -.10), (-.15, -.26)), 170),
        (((-.06, -.05), (.05, -.03), (.0, .10), (-.08, .19), (-.10, .32), (-.16, .33), (-.21, .31), (-.15, .29), (-.15, .17), (-.13, .05)), 232),
        (((-.13, -.375), (-.03, -.375), (.03, -.29), (.02, -.14), (.07, .05), (.0, .09), (-.09, .07), (-.10, -.12), (-.155, -.28)), 214),
        (((-.10, -.33), (-.05, -.29), (-.12, -.17), (-.25, -.20), (-.26, -.235), (-.14, -.225)), 240),
    )
    for points, tone in shapes:
        outline = curve(at(*points))
        rider.polygon(outline, fill=255)
        glow.polygon(outline, fill=tone)
        glow.line(outline + outline[:1], fill=110, width=4)
    for i in range(5):
        glow.line(curve(at((-.02 + i * .02, -.33 + i * .012), (.12 + i * .02, -.22 + i * .04), (.36 - i * .02, -.25 + i * .055), (.12 + i * .02, -.22 + i * .04))), fill=120, width=3)
    collar = at((-.125, -.40), (-.03, -.365))
    glow.ellipse((*collar[0], *collar[1]), fill=30)
    mask, light = mask.filter(ImageFilter.GaussianBlur(1.6)), light.filter(ImageFilter.GaussianBlur(1.2))
    halo = mask.filter(ImageFilter.GaussianBlur(20)).point(lambda v: int(v * .45))
    alpha = ImageChops.lighter(mask, halo)
    colour = Image.merge("RGB", [light.point(lambda v: int(min(255, v * .86 + 30))), light.point(lambda v: min(255, v + 34)), light.point(lambda v: min(255, v + 44))])
    ghost = colour.convert("RGBA")
    ghost.putalpha(alpha)
    ghost.save(UNITY / "ghost_horse.png")
    for name, radius in (("ghost_horse_soft", 9), ("ghost_horse_blur", 26)):
        fade = Image.merge("RGBA", [c.filter(ImageFilter.GaussianBlur(radius)) for c in ghost.split()])
        fade.save(UNITY / f"{name}.png")
    glass = Image.new("RGB", (w, h), (18, 22, 30))
    glass.paste(ghost, (0, 0), ghost)
    glass.save(OUT / "glass.png")


def tracks():
    """Four lines of hoofprints drawn to scale: a walk, a trot, a gallop and a fake."""
    w, h = 1500, 210

    def shoe(draw, x, y, angle, front):
        wide, long = (21, 20) if front else (13.5, 21)
        points = []
        for i in range(25):
            a = math.radians(-140 + 280 * i / 24)
            points.append((long * math.cos(a), wide * math.sin(a) * (1 if front else 1 - .22 * math.cos(a))))
        c, s = math.cos(angle), math.sin(angle)
        draw.line([(x + px * c - py * s, y + px * s + py * c) for px, py in points], fill=(74, 50, 30) if front else (120, 62, 34), width=9 if front else 7, joint="curve")

    sets = {"walk": [], "trot": [], "gallop": [], "fake": []}
    for i in range(12):
        sets["walk"].append((70 + i * 120, 72 if i % 2 else 138, 1))
        sets["walk"].append((60 + i * 120, 73 if i % 2 else 139, 0))
    for i in range(5):
        x = 90 + i * 300
        sets["trot"] += [(x + 20, 70, 1), (x - 30, 138, 0), (x + 170, 138, 1), (x + 120, 70, 0)]
    for i in range(3):
        x = 60 + i * 500
        sets["gallop"] += [(x, 128, 0), (x + 62, 80, 0), (x + 142, 124, 1), (x + 214, 78, 1)]
    for i in range(14):
        sets["fake"].append((60 + i * 106, 105, 1))
    for name, prints in sets.items():
        image = Image.new("RGBA", (w, h), (0, 0, 0, 0))
        draw = ImageDraw.Draw(image)
        pick = random.Random(3)
        for x, y, front in prints:
            loose = 0 if name == "fake" else 1
            shoe(draw, x + pick.uniform(-4, 4) * loose, y + pick.uniform(-5, 5) * loose, pick.uniform(-.09, .09) * loose, front)
        image.filter(ImageFilter.GaussianBlur(.8)).save(UNITY / f"tracks_{name}.png")


if __name__ == "__main__":
    guestbook(); schedule(); tag(); scrap(); barn_sign(); straw(); tracks()
    if (OUT / "horse_shape.png").exists():
        slide()
    print("BARN_PAPERS_OK")
