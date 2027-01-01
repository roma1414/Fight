Flame Lance - edited attached sprite sequence

16 transparent RGBA PNG frames, each exactly 512 x 512 pixels.
Atlas: 2048 x 2048 pixels; 4 columns x 4 rows; no gaps, gutters or borders.
Order: left to right, then top to bottom; individual frames 01 through 16.

Changes: flame jets spit outward to both sides during lance creation, then recede before launch. The projectile contacts and bursts at (256,220), just above the middle of the frame.
Coordinates are measured from the top-left. The forming spear remains near the bottom, with its base around y=480.
The attached spear design, 16-keyframe sequence and warm fire palette are retained.

Suggested timing: 12 FPS for motion, with frame 06 held for one second to retain the aiming pause. Exact durations are in animation_timing.json.
The preview GIF includes that hold and a short final pause before replaying.
The PNGs preserve soft alpha; the GIF is a palette-limited preview.

Unity: set Sprite Mode to Multiple, slice by cell size 512 x 512, zero offset/padding, and centered pivot (0.5,0.5). Enable Alpha Is Transparency.
No caster, target, floor or scene is included.

Artwork edited with the built-in image generation tool from the attached image. Sprites were exported at exact dimensions and aligned to the requested strike location.
Final generation prompt: generation_prompt.txt. Validation: verification.json.

