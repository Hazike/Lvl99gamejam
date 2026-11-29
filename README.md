# Hydro

A small underwater game prototype made in **5 days** for the **Lvl99 Game Jam** (April 2023). You play as a dolphin: catch fish and come back to the surface before you run out of air.

**[▶ Play it in the browser on itch.io](https://hazike.itch.io/hydro)**

![Hydro screenshot: the dolphin swimming over the sea floor next to a fish, with the oxygen bubbles at the top](docs/screenshot.png)

> **Status:** jam prototype, no longer in development. See [Known issues](#known-issues) for what is unfinished.

## Controls

| Key | Action |
| --- | --- |
| → or D | Swim forward when the dolphin faces right |
| ← or A | Swim forward when the dolphin faces left |
| ↑ ↓ or W S | Turn the dolphin |
| Space | Boost |
| Z | Echo |

A gamepad's left stick also moves the dolphin. Boost and echo are keyboard only.

## How it works

The bubbles at the top are the dolphin's oxygen. They drain underwater, drain faster while boosting, refill at the surface, and turn green when air is getting low and red when it is almost gone. Fish swim around on their own and flee when the dolphin gets close; each one caught adds to the counter.

Main scripts:

| Script | What it does |
| --- | --- |
| `Dolphing` | Player controller. Reads the Move, Boost and Echo actions from the Input System and moves the dolphin with `Rigidbody2D` forces and torque, capped by max move and turn speeds. |
| `WaterDetection` | Oxygen. Drains it underwater, refills it at the surface, updates the oxygen slider and its color, and switches to air gravity out of the water. |
| `Fish` | Fish behavior. Random swimming forces, rotation toward the movement direction, fleeing from the dolphin, and dying when caught. |
| `DolphinDetection` | Trigger around each fish that tells it when the dolphin is near. |
| `FishSpawner` | Spawns fish at random positions around the dolphin. |
| `GameSession` | Keeps the score and updates the fish counter. |

## Built with

- Unity 2021.3.23f1 and C#
- Universal Render Pipeline with 2D Pixel Perfect
- Input System (action maps for keyboard and gamepad)
- Cinemachine for the follow camera
- WebGL build, hosted on itch.io

## Run it locally

1. Install Unity 2021.3.23f1 through Unity Hub.
2. Add this folder as a project in Unity Hub and open it.
3. Open `Assets/Scenes/SampleScene.unity` and press Play.

## Known issues

- Running out of oxygen has no consequence: there is no game over or restart.
- ↑ and ↓ rotate the dolphin instead of moving it up and down, and ← or → only swims in the direction the dolphin already faces, so going the other way means turning it around with ↑ or ↓ first. The tilt stays after you release the key, and holding ↑ to reach the surface makes the dolphin swim in circles.
- Swimming into the surface pins the dolphin at the waterline instead of making it jump. Turn away from the surface with ↑ or ↓ to dive back in.
- There is no title screen or in-game explanation of the controls, so boost and echo are easy to miss.
- The WebGL build still uses the jam's working title, "Lvl99", as its product name.

## If I came back to it

1. Add a game over and restart screen when oxygen reaches zero.
2. Switch to direct steering: move toward the pressed direction and rotate the sprite to match the velocity.
3. Let the dolphin leave the water with its momentum and fall back with air gravity, so jumps work.
4. Add a start screen that shows the controls.
