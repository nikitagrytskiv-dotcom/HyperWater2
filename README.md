# Hyper Water 2

An interactive real-time 3D water sandbox for Windows. Explore six environments, create ripples with the mouse, change weather and lighting, and generate giant waves or whirlpools.

![Six locations and two effects rendered by Hyper Water 2](preview.png)

## Run

- Windows 10 or 11 (64-bit)
- .NET Framework 4.x (included with modern Windows)
- A graphics driver supporting OpenGL 3.3 compatibility shaders

Download the Windows executable from the repository's Actions build artifact, or compile locally using the included build script. Run **HyperWater2.exe**.

## Build from source

Open PowerShell in this folder and run:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build.ps1
.\dist\HyperWater2.exe
```

The build uses the Windows .NET Framework C# compiler. No third-party packages or assets are needed.

## Locations

| Shortcut | Environment |
| --- | --- |
| F1 | Sunset Sound |
| F2 | Coral Lagoon |
| F3 | Neon Harbor |
| F4 | Aurora Lake |
| F5 | Red Canyon |
| F6 | Storm Sea |

## Controls

| Input | Action |
| --- | --- |
| Left mouse drag | Create splashes and ripples |
| Right mouse button / M | Open the controls menu |
| Mouse wheel | Adjust the camera height |
| G | Generate a giant wave |
| V | Toggle whirlpool |
| B | Toggle moving wake |
| R | Toggle rain |
| W | Cycle wave intensity |
| 1 / 2 / 3 | Sunset / daylight / night |
| S | Slow motion |
| Space | Pause |
| C | Reset current environment |
| F11 | Toggle fullscreen |
| Esc | Exit |

## How it works

Hyper Water uses an OpenGL fragment shader to render a procedural 3D ocean surface with multi-scale waves, reflections, lighting, and foam. A 384-by-384 height-field wave equation propagates interactive surface ripples. The giant wave and whirlpool are procedural effects. The program simulates surface motion and does not solve full volumetric fluid dynamics.

The code is self-contained in `Water2.cs`. The scene preview was rendered by the application itself.

## Render test

Run `HyperWater2.exe test` from a writable directory to render eight sample frames. This test needs a working OpenGL graphics context on a Windows desktop.

