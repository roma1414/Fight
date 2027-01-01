Flame Lance - flashy formation, left/right aiming, upward launch

30 transparent RGBA PNG frames, each exactly 512 x 512 pixels.
Atlas: 3072 x 2560 pixels, 6 columns x 5 rows, no gutters.
Frame order: left to right, then top to bottom. Individual files 01 through 30.

PLAY AT 12 FPS, ONE SHOT. Total duration: 2.5 seconds.
Frames 01-06: swirling fire, gathering sparks, flame ribbons and an ignition flare create the spear near the bottom.
Frames 07-18: one FULL SECOND of aiming. The spear visibly turns left, across to the right, back left and then locks upward.
Frames 19-24: launch upward and contact.
Frames 25-30: impact flare, fragments and fading embers.
The hover frames are already included in the numbered PNG sequence. Do not add another pause.

Coordinates use the top-left as origin. The aiming tail pivot is near (256,480), with the spear entirely near the bottom. The impact is anchored at (256,220), 36 pixels above the middle.
No caster or enemy is drawn. Position the effect over your target fighter.

Unity: Sprite Mode Multiple, slice by cell size 512 x 512, zero padding and offset, centered pivot (0.5,0.5), Alpha Is Transparency enabled.
Set animation sampling to 12 FPS and disable Loop Time for a single spell.
The PNGs retain soft alpha. Transparent PNG previewers may show hidden RGB colors in nearly transparent pixels; normal alpha compositing shows only the fire effect.
The GIF is a palette-limited looping preview at about 12 FPS, with exactly 1 second of aiming and an extra half-second final hold.

Artwork was created and refined with the built-in image generation tool, then exported at exact frame dimensions and aligned to the requested positions.
See animation_timing.json for timing, verification.json for frame dimensions and alpha checks, and generation_prompt.txt for the final prompt set.

