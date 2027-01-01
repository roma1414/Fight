Flame Lance - revised bottom formation, aiming hover, upward launch and centered impact

24 transparent RGBA PNG frames. Every frame is exactly 512 x 512 pixels.
Atlas: 3072 x 2048 pixels, 6 columns x 4 rows, no gutters or spacing.
Order: left to right, then top to bottom. Individual files are numbered 01 to 24.

PLAYBACK: 12 FPS, one shot. Total animation: 2 seconds.
Frames 01-04: the spear forms near the bottom.
Frames 05-16: a full ONE SECOND of hovering and aiming near the bottom, with subtle flame motion.
Frames 17-18: launch upward.
Frame 19: first contact just above the center.
Frames 20-24: impact flare, scattered flame fragments and dying embers.

Positions are measured from the top-left of the 512 x 512 frame.
During the hover, the spear occupies approximately y=355..480 at x=256.
The impact is anchored at x=256, y=220 (36 pixels above the middle).
No enemy or caster is drawn into the effect.

The 12 hovering PNGs are included directly in the numbered sequence: no extra pause is needed in Unity.
The four aiming keyframes repeat three times, preserving a 1.000-second hover at 12 FPS.
The GIF uses 80/80/90-ms timing, with exactly one second of hover and an extra half-second hold at the end for preview looping.
The PNGs preserve soft alpha; the GIF is only a palette-limited preview.

Unity: Sprite Mode Multiple; slice Grid By Cell Size 512 x 512; zero padding and offset; centered pivot (0.5,0.5).
Enable Alpha Is Transparency. Set the animation sample rate to 12 FPS and disable Loop Time for the spell.

The artwork was edited with the built-in image generation tool. Exported cells were aligned and sized to the requested bottom-hover and impact coordinates.
The final artwork prompt is included in generation_prompt.txt. Full timing information is in animation_timing.json.

