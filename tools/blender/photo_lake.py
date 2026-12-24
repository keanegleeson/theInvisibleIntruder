"""Renders the old lake photograph that hangs in the camp office, from the same sky the windows show."""
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import kit

kit.reset()
kit.sky("lake_pier", 1.0, 90)
kit.box("Dock", (-14, -.9, -1.3), (-2.5, .5, -1.18), kit.haven_material("wood_floor_deck"), 2, "x")
for x in range(-13, -2, 3):
    for y in (-.85, .45):
        kit.cylinder(f"Post{x}{y}", (x, y, -1.2), .11, 1.5, kit.haven_material("wood_table_001"))
kit.cycles(64)
kit.camera((0, -1.4, .5), (-10, .9, -.35), 32)
kit.render(os.path.join(kit.WORK, "photo_lake_colour.png"), 1200, 792)
