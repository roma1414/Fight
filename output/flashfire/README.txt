Flashfire

16 transparent RGBA PNG frames, each exactly 512 x 512 pixels.
Atlas: 2048 x 2048 pixels, 4 columns x 4 rows, no gutters or spacing.
Read frames left to right, then top to bottom. Individual PNGs are numbered 01 through 16.

Frames 01-06: a tiny spark floats upward from the lower frame toward the target.
Frames 07-09: it stays at the target point and flickers briefly, without growing.
Frame 10: sudden detonation.
Frames 11-13: large expanding fire explosion and breaking flame ribbons.
Frames 14-16: fragments and dying embers.

Recommended playback: 16 FPS, one shot, 1 second total. The stationary pause lasts about 0.19 seconds.
The spark and explosion share a target anchor at (256,220), measured from the top-left, just above the frame center.
All flame tips fit within the frame. No caster or target fighter is drawn.
The preview GIF uses 60/60/70/60-ms timing and adds a half-second final hold before looping.
The PNGs preserve soft alpha; the GIF is a palette-limited preview.

Unity: Sprite Mode Multiple; Grid By Cell Size 512 x 512; zero padding and offset; centered pivot (0.5,0.5); Alpha Is Transparency enabled. Set sample rate to 16 FPS and disable Loop Time for a single spell.

Artwork generated with the built-in image generation tool and exported at exact dimensions with aligned motion and blast positioning.
Generation prompt: generation_prompt.txt. Timing: animation_timing.json. Frame checks: verification.json.

