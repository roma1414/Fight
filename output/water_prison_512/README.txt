WATER PRISON ATTACK

12 sequential RGBA PNG frames, each exactly 512 x 512 pixels.
Transparent background; semitransparent water interior.
No fighter is included. Draw the effect over the targeted fighter.

Sprite sheet: 2048 x 1536 pixels, 4 columns x 3 rows.
Read left to right across each row, then continue with the next row.
Slice the sheet with a 512 x 512 pixel grid and no padding.

Sequence:
01-04: water rises from the bottom and closes into a centered sphere.
05-07: the sphere holds with circulating water.
08: pressure builds and the water begins to tear apart.
09-12: outward burst, dispersing splashes, then fading droplets.

Suggested frame durations in seconds:
01 0.08
02 0.08
03 0.08
04 0.10
05 0.20
06 0.20
07 0.20
08 0.10
09 0.08
10 0.08
11 0.08
12 0.12

Total duration: 1.40 seconds. The main hold lasts 0.60 seconds.
Play once, then hide or clear the effect.

In Unity, enable Alpha Is Transparency and use a material that supports
alpha blending to preserve the water interior's translucency.
