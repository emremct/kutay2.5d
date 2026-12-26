# Kutay

**[Tarayıcıda oyna](https://emremct.github.io/kutay2.5d/)** · **[Play in English](https://emremct.github.io/kutay2.5d/?lang=en)** (computer, tablet or phone; best with sound)

![Title](docs/title.png)

A 2.5D shooter on the roofs of Neo Istanbul, 2087. The robots took Kutay's cat, Boncuk. He wants him back.

There is not a single animation clip in this game. Kutay and every robot are 13 rigid bodies held together by 12 joints, and motors in those joints do the walking, aiming, falling and getting up. The world is real 3D, drawn into a picture 270 pixels high with 56 colours.

| | |
|---|---|
| ![](docs/fight.png) | **Shoot the arm** and the gun drops. Shoot the legs and it goes down. What is left keeps coming. |
| ![](docs/fan.png) | **Everything has weight.** Rope bridges sag, containers swing on chains, a big fan carries you up. |
| ![](docs/drone.png) | **Drones fly on two thrusts.** Take one rotor away and the flight controller cannot save them. |
| ![](docs/boss.png) | **DEV-1** has the same body as everyone else. It is just four and a half metres tall. |

## Controls

| | Keyboard and mouse | Touch | Gamepad |
|---|---|---|---|
| Walk | A D | left stick | left stick |
| Jump (hold for higher) | Space or W | arrow button, or left stick up | A |
| Crouch, slide while running | S | wave button | left stick down |
| Aim and fire | mouse, left button | right stick | right stick, right trigger |
| Slow motion | right button or Shift | clock button | left trigger |
| Change gun | 1-4, Q, E, wheel | swap button | Y |
| Let go of all muscles | C | | B |

**Esc** or the sign in the top right corner opens the menu: sound, language, easy mode, fullscreen. **M** is sound, **F** is fullscreen. On a phone, hold it sideways.

The shotgun really kicks. Fire it downwards in the air.

## How it is made

Unity 6 (URP) and C#. There are no model, texture or animation files; scripts build everything when the game starts.

- **The body** (`Assets/Kutay/Scripts/Humanoid.cs`). A hundred times a second it looks at where the body is, decides where each foot and hand should be, solves the knees and elbows, and tells the joint motors to pull there. A damped spring between the hips and the ground carries the weight and pushes down on whatever is underneath, so crates, planks and hanging containers feel it. The body does get help: torques keep the hips and chest upright, and running pushes at the hips and chest. A hard hit switches the muscles off and he is a ragdoll until they come back.
- **The robots** (`Robots.cs`) use the same class. Each limb has its own strength; when it is gone the joint is deleted and the limb becomes a loose object. The balance code goes on with whatever legs are left.
- **The pixels** (`Pixels.cs`, `Resources/Shaders`). The camera moves only by whole pixels, and the remainder is added when the picture is shown, so nothing crawls. One pass adds outlines and lets wet roofs mirror the picture; after bloom, another dithers every pixel to the nearest colour of the palette.
- **Letters** (`PixelFont.cs`). The alphabet, with Ç Ğ İ Ö Ş Ü, is drawn in code. The HUD prints with it and the neon signs are bent into it.
- **Sound** (`tools/sound.py`). Every shot, meow and all three pieces of music are synthesised with NumPy: a synthwave bass and a darbuka.
- **The test pilot** (`Bot` in `Game.cs`) plays the game by itself, faster than real time, so that every roof is checked by physics: `Kutay.app/Contents/MacOS/Kutay -bot -check 0 -batchmode -nographics -logFile pilot.log`

Open the folder with Unity 6000.7.1f1 and the scene `Assets/Kutay/Kutay.unity`, then press Play. The menu **Kutay** has **Prepare project**, **Build for Mac** and **Build for the web**.

## Credits

Design, code, shapes, sounds and music were made for this game. The story is invented. It runs on Unity and its packages; no other assets are used.
