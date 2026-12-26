"""Calms the orange in Elias's skin after he is exported. The stock old-man skin is sunburnt.

python tools/blender/elias_skin.py   (run once after each character export of elias)
"""
import os

from PIL import Image, ImageEnhance

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
PATH = os.path.join(ROOT, "game", "TheInvisibleIntruder", "Assets", "_Project", "Resources", "Cast", "elias", "body_albedo.png")

skin = Image.open(PATH).convert("RGB")
average = skin.resize((1, 1)).getpixel((0, 0))
if average[0] - average[2] < 65:
    print("Already calm", average)
else:
    skin = ImageEnhance.Brightness(ImageEnhance.Color(skin).enhance(.62)).enhance(.95)
    skin.save(PATH)
    print("ELIAS_SKIN_OK", average, skin.resize((1, 1)).getpixel((0, 0)))
