[한국어](README.md) · [日本語](README.ja.md) · English
<h1 align="center">Redirected Walking: Interactive Spatial Experience</h1>
<p align="center">
  <img src="https://img.shields.io/badge/-Unity-000000?style=flat-square&amp;logo=unity&amp;logoColor=white" alt="Unity">
  <img src="https://img.shields.io/badge/C%23-239120?style=flat&amp;logo=unity&amp;logoColor=white" alt="C#">
</p>

![Redirected Walking Simulator](cover.svg)

“Redirected Walking”, Eurographics 2001
A Unity desktop simulator that shows how movement in a virtual world maps to movement in a physical room. Use the keyboard and mouse to move straight down a virtual forest path. Depending on the curvature setting, the corresponding trail in the room follows an arc. Unity simulates movement in both spaces, so you can run the simulator without a headset.
![Demo](demo.gif)

Interface
View	What it shows
Left	A first-person view of the forest path
Right	An overhead view of the room, the user's position, and the trail from the last 15 seconds
Bottom	Current gain settings and the total distance travelled in each space


Features
- Toggle redirected walking (RDW) on or off in the settings panel while the simulator is running.
- Curvature Gain sets how many degrees the heading in the simulated room turns per metre of forward movement.
- Translation Gain sets the ratio of virtual distance to physical distance.
- A warning prompts the user to turn when approaching a wall.

Development environment
Unity 6 · C# · Universal Render Pipeline (URP) · Unity Input System

Roadmap
- Add support for head-mounted displays (HMDs).
- Implement collision avoidance through steering techniques such as Steer-to-Center and potential fields, as well as reset techniques.

External assets
The forest scene uses textures from a separate Unity asset package. After cloning the repository, add the package to My Assets in the Unity Asset Store. Then open My Assets in Unity Package Manager to download and import it. Keep the default import path, Assets/TerrainDemoScene_URP/.

Unity Terrain – URP Demo Scene · Unity Asset Store
