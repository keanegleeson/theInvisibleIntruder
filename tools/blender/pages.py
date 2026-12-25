"""Draws the printed pages of the camp library's readable books.

tools/.venv/Scripts/python.exe tools/blender/pages.py
"""
import pathlib

from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageOps

OUT = pathlib.Path(__file__).resolve().parents[1] / "_work" / "pages"
ART = pathlib.Path(__file__).resolve().parents[1] / "art"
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


def plate(image, name, area, fill=False, weight=1.5):
    """Prints an engraving from tools/art in the book's ink. fill crops it to the area instead of fitting it inside.
    weight above 1 inks the middle tones more heavily, since the reading lamp washes them out."""
    x0, y0, x1, y1 = area
    size = (x1 - x0, y1 - y0)
    art = ImageOps.autocontrast(Image.open(next(ART.glob(f"{name}.*"))).convert("L"), cutoff=(1, 3))
    art = art.point(lambda v: int(255 * min(1, v / 238) ** weight))
    if fill:
        art = ImageOps.fit(art, size, Image.LANCZOS)
    else:
        x, y, right, bottom = art.point(lambda v: 255 * (v < 170)).filter(ImageFilter.MedianFilter(3)).getbbox()
        art = ImageOps.expand(art, 60, 255).crop((x + 20, y + 20, right + 100, bottom + 100))
        fade = Image.new("L", art.size, 0)
        fade.paste(255, (30, 30, art.width - 30, art.height - 30))
        art = Image.composite(art, Image.new("L", art.size, 255), fade.filter(ImageFilter.GaussianBlur(14)))
        art = ImageOps.contain(art, size, Image.LANCZOS)
    image.paste(INK, (x0 + (size[0] - art.width) // 2, y0 + (size[1] - art.height) // 2), ImageOps.invert(art))


def save(image, name):
    image.filter(ImageFilter.GaussianBlur(.6)).save(OUT / f"{name}.png")


def lodge():
    image, draw = sheet()
    centred(draw, "THE GRAND LODGES", 190, 68)
    centred(draw, "of the Lake Country", 270, 50, "i")
    ornament(draw, 350)
    y = body(draw, "A door made to vanish is called a jib door. It has no frame, its hinges are buried, and the wallpaper and molding run straight across it. In 1789 the Queen of France escaped a mob through one beside her bed.", 420, 46)
    y = body(draw, "The lodges of the 1890s copied the trick for their maids, porters and lamp boys, who had whole hallways of their own between the walls. A guest was never to be troubled by the sight of work.", y + 14, 46)
    body(draw, "To find such a passage, use arithmetic. Measure the house outside, then add up the rooms. If the two disagree, something is living in the difference.", y + 14, 46)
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
    plate(image, "spider_conch", (170, 300, 1070, 1090))
    y = body(draw, "Found on shallow reefs and sand flats of the Indian and western Pacific Oceans.", 1130, 46)
    body(draw, "The long fingers grow only when the animal is full grown. Despite its fierce look, it grazes on seaweed.", y + 10, 46)
    centred(draw, "88", 1610, 38, "")
    save(image, "shells_right")


def boats():
    image, draw = sheet()
    centred(draw, "HOW A CANOE BEHAVES", 180, 58)
    ornament(draw, 250)
    y = body(draw, "An empty canoe weighs less than most people who paddle it, and floats in about three inches of water. The wind has more say over it than the lake does.", 340, 48)
    y = body(draw, "Left alone, it swings broadside to the breeze and wanders off sideways. It never holds a straight course. Should you see one cross a lake as though it had an appointment, look for the reason.", y + 16, 48)
    body(draw, "Mind what you say aboard, too. On a still evening the cool air over the water bends sound back down, and a murmur in midlake may be heard plainly on the far shore. A good many secrets have been lost this way.", y + 16, 48)
    centred(draw, "26", 1610, 38, "")
    save(image, "boats_left")
    image, draw = sheet()
    centred(draw, "ON TOWING", 180, 64)
    ornament(draw, 250)
    y = body(draw, "Water gives up its burdens easily. On the old canals, one horse on the bank could draw fifty times what it could haul by road. A canoe will follow a thread.", 320, 46)
    start = y + 14
    y = body(draw, "A thin line soaks through and sinks. From shore, in poor light, it cannot be seen at all.", start, 46)
    draw.line((86, start + 4, 78, (start + y) / 2, 86, y - 24), fill=(70, 70, 78), width=7)
    draw.line((88, start - 2, 94, y - 20), fill=(70, 70, 78), width=4)
    body(draw, "Make it fast low at the bow, or the boat will sheer from side to side and give the game away.", y + 14, 46)
    plate(image, "towed_canoe", (110, 960, 1130, 1480))
    draw.text((350, 1410), "sunken line", font=font(38, "i"), fill=INK, anchor="mm")
    centred(draw, "27", 1610, 38, "")
    save(image, "boats_right")


def ghosts():
    image, draw = sheet()
    plate(image, "white_lady", (150, 190, 1090, 1178), fill=True, weight=3.2)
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
