Pyre Pillar - complete flame tips

16 transparent RGBA PNG frames, each exactly 512 x 512 pixels.
Atlas: 2048 x 2048 pixels, 4 columns x 4 rows, no gaps or gutters.
Frame order: left to right, then top to bottom; numbered PNGs 01 through 16.

Correction: the fire columns now have complete natural pointed flame crests, stopping just below the top of each frame. Every sprite has at least 16 fully transparent pixel rows above it. Nothing touches the outer frame edges.
The broad column width, anchored base, flashing summoning sigil and rapid eruption are retained.
The sigil-only frames 01-04 and ending frames 14-16 are byte-identical to the prior version.

Playback remains 16 FPS, one shot, 1 second total.
The preview GIF retains the same timing and an extra half-second final hold before replaying.

01-04: summoning sigil appears, charges and flashes.
05-06: rapid upward eruption.
07-11: massive fire column.
12-16: breakup and embers.

Unity: Sprite Mode Multiple, slice by cell size 512 x 512, zero offset/padding, centered pivot (0.5,0.5), Alpha Is Transparency enabled. Use 16 FPS and disable Loop Time for a single cast.
The PNGs retain soft alpha; the GIF is a palette-limited preview.

Flame crests restored with the built-in image generation tool, then exported and checked for transparent clearance. The final edit prompt is in generation_prompt.txt. Timing is in animation_timing.json and frame checks are in verification.json.

