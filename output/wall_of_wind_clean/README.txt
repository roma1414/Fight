Wall of Wind - transparent background cleanup

12 RGBA PNG sprite frames, each exactly 512 x 512 pixels.
Atlas: 3072 x 1024 pixels, 6 columns x 2 rows, zero gutters.
Frame order matches the supplied sheet: left to right across the first row, then left to right across the second row.

The external pale fog and weak background alpha have been removed. Only the primary wind wall and its dissolving wind ribbons remain visible.
The wind itself retains soft edges and semi-transparent shading.
Every frame has a 16-pixel outer border with alpha exactly zero, including all four corners. Transparent pixels also have zero RGB values.

Use the PNG atlas or the numbered PNG files as the game sprites.
Unity atlas slicing: Sprite Mode Multiple, Grid By Cell Size 512 x 512, zero offset/padding, centered pivot (0.5,0.5). Enable Alpha Is Transparency.
The 12 unique cells retain their order; existing repeated/held animation frames can keep their timing.
The GIF previews the 12 unique cells at approximately 12 FPS with a brief final hold. GIF transparency is palette-limited; the PNG files preserve the full soft alpha.
Wall_Of_Wind_Transparency_Check.png shows the sprites against dark and gray backgrounds for inspection; it is a preview, not the transparent sprite atlas.

Artwork cleaned with the built-in image generation tool, followed by removal of residual near-transparent background alpha and exact-size export.
Final edit prompt: generation_prompt.txt. Per-frame alpha and dimension checks: verification.json.

