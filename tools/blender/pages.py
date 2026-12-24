"""Draws the printed pages of the camp library's readable books.

tools/.venv/Scripts/python.exe tools/blender/pages.py
"""
import math
import pathlib
import textwrap

from PIL import Image, ImageDraw, ImageFilter, ImageFont

OUT = pathlib.Path(__file__).resolve().parents[1] / "_work" / "pages"
W, H = 1240, 1700
INK = (52, 40, 30)
PAPER = (238, 226, 198)
FONTS = pathlib.Path(r"C:\Windows\Fonts")


def font(size, style=""):
    return ImageFont.truetype(str(FONTS / {"": "georgia.ttf", "b": "georgiab.ttf", "i": "georgiai.ttf", "hand": "segoepr.ttf"}[style]), size)


def sheet():
    image = Image.new("RGB", (W, H), PAPER)
    return image, ImageDraw.Draw(image)


def body(draw, text, y, size=46, x=120, width=1000, style="", colour=INK, spacing=1.36):
    face = font(size, style)
    for paragraph in text.split("\n"):
        line = ""
        for word in paragraph.split():
            trial = (line + " " + word).strip()
            if draw.textlength(trial, font=face) > width:
                draw.text((x, y), line, font=face, fill=colour)
                y += int(size * spacing)
                line = word
            else:
                line = trial
        draw.text((x, y), line, font=face, fill=colour)
        y += int(size * (spacing + .35))
    return y


def centred(draw, text, y, size, style="b", colour=INK):
    draw.text((W / 2, y), text, font=font(size, style), fill=colour, anchor="mm")


def ornament(draw, y):
    draw.line((420, y, 820, y), fill=INK, width=3)
    draw.regular_polygon((620, y, 13), 4, fill=INK)


def save(image, name):
    image.filter(ImageFilter.GaussianBlur(.6)).save(OUT / f"{name}.png")


def lodge():
    image, draw = sheet()
    centred(draw, "THE GRAND LODGES", 190, 68)
    centred(draw, "of the Lake Country", 270, 50, "i")
    ornament(draw, 350)
    y = body(draw, "The builders of 1893 were proud of one rule above all others. A guest must never be troubled by the sight of work.", 430, 50)
    y = body(draw, "So the maids, the porters and the lamp boys had hallways of their own, set between the walls and entered through panels that a visitor would take for ordinary woodwork.", y + 20, 50)
    body(draw, "When the lodges changed hands, most of these passages were simply papered over and forgotten.", y + 20, 50)
    centred(draw, "41", 1600, 38, "")
    save(image, "lodge_left")

    image, draw = sheet()
    centred(draw, "PLAN OF A TYPICAL LODGE", 170, 52)
    x0, y0, x1, y1 = 170, 280, 1070, 1330
    draw.rectangle((x0, y0, x1, y1), outline=INK, width=16)
    hall = (x0 + 390, x0 + 510)
    for x in hall:
        draw.line((x, y0, x, y1), fill=INK, width=9)
    rooms = [y0 + (y1 - y0) * i // 4 for i in range(5)]
    for i in range(4):
        a, b = rooms[i], rooms[i + 1]
        for left, right, door, name in ((x0, hall[0], hall[0], 2 * i + 1), (hall[1], x1, hall[1], 2 * i + 2)):
            if i:
                draw.line((left, a, right, a), fill=INK, width=9)
            draw.line((door, a + 90, door, a + 165), fill=PAPER, width=13)
            draw.text(((left + right) / 2 + (28 if left == x0 else -28), (a + b) / 2), f"Room {name}", font=font(38, "i"), fill=INK, anchor="mm")
    for side, inner in ((x0 + 8, x0 + 66), (x1 - 66, x1 - 8)):
        draw.rectangle((side, y0 + 8, inner, y1 - 8), fill=(196, 176, 138))
        for y in range(y0 + 8, y1 - 20, 22):
            draw.line((side, y + 18, inner, y), fill=INK, width=2)
        draw.line((inner if side < 600 else side, y0, inner if side < 600 else side, y1), fill=INK, width=6)
    label = Image.new("L", (420, 60), 0)
    ImageDraw.Draw(label).text((210, 30), "GUEST HALL", font=font(42, ""), fill=255, anchor="mm")
    label = label.rotate(90, expand=True)
    image.paste(INK, (W // 2 - 30, (y0 + y1) // 2 - 210), label)
    draw.rectangle((190, 1400, 250, 1450), fill=(196, 176, 138), outline=INK, width=3)
    for i in range(4):
        draw.line((192 + i * 15, 1448, 206 + i * 15, 1402), fill=INK, width=2)
    draw.text((280, 1425), "Staff passage, not shown to guests", font=font(42, "i"), fill=INK, anchor="lm")
    centred(draw, "42", 1600, 38, "")
    save(image, "lodge_right")


def shells():
    image, draw = sheet()
    centred(draw, "SEASHELLS", 330, 96)
    centred(draw, "OF THE WORLD", 430, 60)
    ornament(draw, 520)
    centred(draw, "A Collector's Companion", 590, 48, "i")
    hand = (38, 52, 104)
    y = 860
    for line in ("FOR THE CAMP LIBRARY,", "WITH MY COMPLIMENTS.", "", "ONE NEED ONLY LOOK", "CLOSELY.", "", "        E. PRIZER", "        CABIN 12"):
        draw.text((190, y), line, font=font(58, "hand"), fill=hand)
        y += 82
    save(image, "shells_left")

    image, draw = sheet()
    centred(draw, "THE SPIDER CONCH", 170, 60)
    centred(draw, "Lambis lambis", 245, 46, "i")
    cx, cy = 600, 660

    def outline(points, width=7, fill=None):
        if fill:
            draw.polygon(points, fill=fill)
        draw.line(points + [points[0]], fill=INK, width=width, joint="curve")

    for angle, length in ((-62, 330), (-36, 345), (-12, 350), (12, 345), (36, 340), (60, 330), (92, 360)):
        a = math.radians(angle)
        side = a + math.pi / 2
        base = (cx + 150 * math.cos(a), cy + 200 * math.sin(a))
        bend = (cx + length * .82 * math.cos(a - .05), cy + length * .95 * math.sin(a - .05))
        tip = (cx + length * 1.05 * math.cos(a - .16), cy + length * 1.12 * math.sin(a - .16))
        outline([(base[0] + 34 * math.cos(side), base[1] + 34 * math.sin(side)), (bend[0] + 17 * math.cos(side), bend[1] + 17 * math.sin(side)), tip,
                 (bend[0] - 17 * math.cos(side), bend[1] - 17 * math.sin(side)), (base[0] - 34 * math.cos(side), base[1] - 34 * math.sin(side))], 6, (226, 208, 170))
    outline([(cx + 215 * math.cos(t / 40 * math.tau) * (1 - .16 * math.sin(t / 40 * math.tau)), cy + 285 * math.sin(t / 40 * math.tau)) for t in range(40)], 8, (230, 212, 176))
    for i in range(5):
        r = 150 - i * 28
        draw.arc((cx - r - 30, cy - 255 + i * 6 - r * .42, cx + r - 30, cy - 235 + i * 6 + r * .62), 5, 200, fill=INK, width=6)
    outline([(cx + 40, cy - 120), (cx + 120, cy - 10), (cx + 110, cy + 150), (cx + 40, cy + 235), (cx + 20, cy + 90)], 6, (176, 132, 100))
    for i in range(16):
        y = cy - 90 + i * 19
        draw.line((cx - 180 + abs(i - 8) * 5, y, cx - 60 - i % 3 * 22, y + 12), fill=INK, width=3)
    y = body(draw, "Found on shallow reefs and sand flats of the Indian and western Pacific Oceans.", 1130, 46)
    body(draw, "The long fingers grow only when the animal is full grown. Despite its fierce look, it grazes on seaweed.", y + 10, 46)
    centred(draw, "88", 1610, 38, "")
    save(image, "shells_right")


def boats():
    image, draw = sheet()
    centred(draw, "BEFORE YOU PUT OUT", 180, 64)
    ornament(draw, 250)
    y = 340
    for number, rule in enumerate(("Tell somebody where you are going, and when you expect to be back.", "Wear your life jacket. It does no good under the seat.",
                                   "Look at the sky, then look at it again.", "Carry a lantern if there is any chance of dusk.",
                                   "If you tip over, stay with the boat. She will float, and she is far easier to see than you are."), 1):
        draw.text((120, y), f"{number}.", font=font(50, "b"), fill=INK)
        y = body(draw, rule, y, 50, x=200, width=920) + 26
    centred(draw, "26", 1610, 38, "")
    save(image, "boats_left")
    image, draw = sheet()
    centred(draw, "ON TOWING", 180, 64)
    ornament(draw, 250)
    y = body(draw, "A canoe is easily drawn along by a light line made fast low at the bow. Pull from low down and she will run straight.", 330, 48)
    start = y + 14
    y = body(draw, "A thin line soaks through and sinks. From shore, in poor light, it cannot be seen at all.", start, 48)
    draw.line((86, start + 4, 78, (start + y) / 2, 86, y - 24), fill=(70, 70, 78), width=7)
    draw.line((88, start - 2, 94, y - 20), fill=(70, 70, 78), width=4)
    body(draw, "Always tell those ashore what you are doing. An empty boat under way is an alarming sight.", y + 14, 48)
    water = 1330
    for row in range(3):
        draw.line([(x, water + row * 46 + 7 * math.sin(x / 32 + row)) for x in range(130, 1110, 8)], fill=INK, width=4 - row)
    hull = [(560 + i * 12, water - 14 + 34 * math.sin(math.pi * i / 40)) for i in range(41)]
    draw.polygon([(540, water - 78), *hull, (1060, water - 78), (1000, water - 46), (600, water - 46)], fill=(206, 184, 140), outline=INK, width=6)
    draw.line([(556 - i * 10, water - 10 + 74 * math.sin(math.pi * i / 42)) for i in range(43)], fill=INK, width=4)
    draw.text((330, water + 120), "sunken line", font=font(38, "i"), fill=INK, anchor="mm")
    centred(draw, "27", 1610, 38, "")
    save(image, "boats_right")


def ghosts():
    image, draw = sheet()
    for i in range(26):
        shade = 60 + i * 5
        draw.rectangle((150, 190 + i * 38, 1090, 230 + i * 38), fill=(shade, shade - 4, shade - 10))
    draw.ellipse((800, 250, 920, 370), fill=(232, 224, 200))
    for x in range(150, 1090, 26):
        top = 640 - abs(math.sin(x * .7)) * 150 - (x % 78)
        draw.polygon([(x - 26, 760), (x, top), (x + 26, 760)], fill=(34, 32, 30))
    for i in range(12):
        draw.line([(x, 800 + i * 30 + 6 * math.sin(x / 40 + i)) for x in range(152, 1090, 9)], fill=(170, 164, 148), width=2)
    glow = Image.new("L", (W, H), 0)
    pen = ImageDraw.Draw(glow)
    pen.polygon([(590, 610), (650, 610), (672, 760), (730, 1020), (510, 1020), (568, 760)], fill=235)
    pen.ellipse((588, 535, 652, 618), fill=235)
    pen.ellipse((545, 528, 695, 562), fill=235)
    glow = glow.filter(ImageFilter.GaussianBlur(9))
    image.paste((238, 234, 220), (0, 0), glow)
    draw = ImageDraw.Draw(image)
    draw.rectangle((150, 190, 1090, 1178), outline=INK, width=8)
    centred(draw, "The White Lady of Lake Sevanee", 1260, 50, "i")
    centred(draw, "from a sketch made in 1911", 1325, 40, "i")
    centred(draw, "12", 1610, 38, "")
    save(image, "ghosts_left")

    image, draw = sheet()
    centred(draw, "THE WHITE LADY", 180, 64)
    ornament(draw, 250)
    y = body(draw, "She walks on the water at dusk, always toward the old boathouse, and she never makes a sound.", 330, 50)
    y = body(draw, "Eleven persons have sworn to seeing her. Four recall a wide hat, five a veil, and two are quite certain she was bareheaded.", y + 20, 50)
    y = body(draw, "All agree upon one point. She has never once been seen by anybody standing close.", y + 20, 50)
    body(draw, "The summer hotels did very well that year.", y + 20, 50, style="i")
    centred(draw, "13", 1610, 38, "")
    save(image, "ghosts_right")


OUT.mkdir(parents=True, exist_ok=True)
for book in (lodge, shells, boats, ghosts):
    book()
print("PAGES_OK")
