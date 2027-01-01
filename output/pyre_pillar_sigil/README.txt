Pyre Pillar - summoning sigil and explosive eruption

16 transparent RGBA PNG frames, each exactly 512 x 512 pixels.
Atlas: 2048 x 2048 pixels; 4 columns x 4 rows; zero spacing or gutters.
Order: left to right, then top to bottom; individual frame filenames 01 through 16.

Changes:
The ground mark is now an intricate summoning seal with concentric rings, an angular star, spokes and geometric runes.
The sigil flashes yellow-white in frame 04. A broad fire blast reaches almost full height immediately in frame 05 and full strength in frame 06.
At peak, the fire occupies over 400 pixels in width and 470 pixels in height, continuing upward through the top of the canvas. The space around the flame is transparent.
The sigil remains aligned beneath the target, with its front edge near y=480. No fighter is drawn into the effect.

Recommended playback: 16 FPS, one shot. Spell duration: 1 second.
The preview GIF uses 60/60/70/60-ms timing to approximate 16 FPS exactly over each four-frame group, plus a half-second final hold before replaying.

Frames 01-04: sigil appears, charges and flashes.
Frames 05-06: explosive upward eruption.
Frames 07-11: huge sustained fire column.
Frames 12-16: breakup, fading sigil and embers.

Unity: Sprite Mode Multiple; slice by cell size 512 x 512; zero padding and offset; centered pivot (0.5,0.5); Alpha Is Transparency enabled.
Set animation sampling to 16 FPS and disable Loop Time for a single cast.
The PNGs preserve soft alpha. The GIF is a palette-limited preview.

Artwork edited with the built-in image generation tool and exported at exact frame dimensions.
The final prompt is in generation_prompt.txt; timing is in animation_timing.json; validation is in verification.json.

