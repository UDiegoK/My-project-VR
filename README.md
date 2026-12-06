# My-project-VR
Onsen VR by Meta Quest

A virtual reality experience for Meta Quest in which the player explores a closed environment and must interact with six objects before the timer runs out. Each object plays a 3D sound and shows its name when interacted with. The experience includes a main menu, an in-game HUD (timer and object counter), and independent win and lose screens.

Demo and links
APK: https://unadvirtualedu-my.sharepoint.com/:u:/g/personal/datenjop_unadvirtual_edu_co/IQAopnPqF6s2QqGSsqvSRwmlASNPCq5arOudXGSoZq5PCVs
Demo video: https://youtu.be/oXAzdBF23hw
Showcase post: https://discussions.unity.com/u/elkamus/activity

Technologies used
Unity 6000.3.6f1 LTS
XR Interaction Toolkit 
OpenXR Plugin with the Meta Quest Support feature
TextMeshPro, Unity Input System
Target device: Meta Quest

Main features
Main menu (Play, Credits, Quit) in the same scene as the game.
Interactions with XR Interaction Toolkit: hover, select and activate events.
InteractionSound: plays a sound when an object is interacted with.
InteractionNameDisplay: shows the object name while the player points at it.
ObjectiveInteractable: counts each object once and notifies the GameManager.
GameManager: state machine (Menu, Playing, Won, Lost), countdown timer, HUD, win/lose screens with "Try again" and "Main menu" buttons.

How to build and install the APK
1.Open the project with Unity 6.3 LTS and the Android Build Support module installed.
2.Open File > Build Profiles, select Meta Quest (or Android) and click Switch Platform.
3.In Scene List, make sure the game scene is added, checked and first in the list.
4.Open Project Settings > XR Plug-in Management > Android tab and enable OpenXR, Initialize XR on Startup, and, under OpenXR, Meta Quest Support and the Oculus Touch Controller Profile.
5.In Player Settings: Graphics API Vulkan, Scripting Backend IL2CPP, Target Architecture ARM64, Minimum API Level Android 10 (API 29).
6.Sign the APK: [FILL IN: keystore steps; never commit the keystore or its passwords].
7.Connect the headset by USB (Developer Mode and USB debugging enabled), select it in Run Device, and click Build And Run.
8.To install an existing APK: adb install -r <file>.apk, then launch it from Unknown Sources in the headset library.

Known issues and future improvements

Known issues:

status of the black screen / loading dots on device
the player can still physically walk through walls in real space
Performance has not been profiled on a headset yet.

Future improvements:

* Profile on device with the Unity Profiler and target a stable 72 FPS (13.9 ms per frame).
* Add comfort options (continuous movement with vignette, teleport fade, seated mode).
* Use baked lighting and primitive colliders to reduce rendering and physics cost.
* Spatial audio cues to help orientation after teleporting.

AI / tools used
Tool: 
Claude (Anthropic).
Used for: generating the first versions of the C# scripts listed above, explaining the XR Interaction Toolkit setup (locomotion, UI, collisions), and diagnosing build problems.
ChatGPT
Used for: Error correction and debugging of code.(black screen, OpenXR settings)
Gemini
Used for:Generation of image-based assets textures, UI images, skybox.
Blender
Used for:3D modeling.
Adobe Photoshop	
Used for: Image editing and creation of assets.
Kdenlive
Used for: Audio editing
YouTube	
Used for: Source of music and sound material.
C#: Scripting language and editor for the project code.
Unity
Game engine: scene building, XR Interaction Toolkit and OpenXR setup, UI, build and deployment to Android/Meta Quest.

Author: Diego Tenjo

