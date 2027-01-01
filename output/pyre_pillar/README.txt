Pyre Pillar

16 transparent RGBA PNG frames, each exactly 512 x 512 pixels.
Atlas: 2048 x 2048 pixels, 4 columns x 4 rows, zero gaps or gutters.
Read frames left to right, then top to bottom. Individual filenames are 01 through 16.

Sequence:
01-04: a glowing ground circle appears and charges beneath the invisible target.
05-08: fire jets erupt from the circle and merge into a rising column.
09-11: a towering fire pillar burns at nearly the full frame height.
12-16: the column breaks into wisps and fading embers; the circle fades out.

Recommended playback: 12 FPS, one shot, approximately 1.33 seconds. The preview GIF includes a brief extra hold at the end before replaying.
The effect is aligned to a fixed ground anchor near (256,465), measured from the top-left. No target fighter is drawn into the artwork.
The PNGs retain soft alpha; the GIF is a palette-limited preview.

Unity: Sprite Mode Multiple; Grid By Cell Size 512 x 512; zero offset/padding; centered pivot (0.5,0.5); Alpha Is Transparency enabled.
Set animation sample rate to 12 FPS and disable Loop Time for a single spell.

Artwork created using the built-in image generation tool and exported with exact frame dimensions.
The generation prompt is in generation_prompt.txt; timing is in animation_timing.json; frame validation is in verification.json.

