# ConVRsations

ConVRsations is a VR-application for Meta Quest, developed in Unity 6.3 LTS using the Universal Render Pipeline (URP).

## Structure (Assets/)

```
Assets/
├── Environment/            # Prefabs and materials for the virtual environment
├── Logo/        	    # ConVRsations Logo
├── NPC/		    # Assets for avatars and their animations
├── Prefabs/		    # Avatar prefabs
├── Samples/                # XR Interaction Toolkit sample assets
├── Scenes/                 # Unity Scenes
├── SCRIPTS/		    # CSharp Scripts
├── Settings/               # URP renderer and renderer settings
├── TextMesh Pro/           # TextMeshPro resources (Fonts, Shader)
├── URPDefaultResources/    # Standard URP resources
├── VRTemplateAssets/       # VR-Template Assets (Controller-Models etc.)
├── XR/                     # XR Interaction Toolkit configurations
└── XRI/                    # XR Interaction Toolkit Default Input Actions
```

## Prerequisites

- **Unity 6.3 LTS** (Build Support for Android / Meta Quest)
- **Universal Render Pipeline (URP)**
- **XR Interaction Toolkit** (via Package Manager)
- **ProBuilder** (via Package Manager)

## Setup

1. Clone this repo:
   ```
   git clone https://gitlab.com/USERNAME/ConVRsations.git
   ```
2. Open project in Unity

3. Create an ApiConfig.asset file and add your API keys. We use Azure and Claude, you'll have to adapt the scripts in the SCRIPTS/AI folder if you use different AI.  Drag the file to all necessary fields in the inspector window (AIConversationManager.cs, AvatarSelectionUI.cs, AvatarSpawner.cs).

4. Change the reference link (MainMenu/Canvas/Panel_Config/Prompt Cloud URL) to wherever you store your prompts, or use the default: https://raw.githubusercontent.com/kris-trg/ConVR-Light-Release/main/Prompts/prompts.json

5. The folder **Authoring** contains instructions for creating usable pormpts for the virtual conversation training as well as a zip-compressed application that formats those prompts correctly. Files created through this app need to be referneces in the **ConfigUIManager.cs** script, so ConVRsations can access them.

6. For licensing reasons, some assets have been replaced with placeholders. Swap them out before creating a build. The original assets are linked in the **BasicSceneHierarchy.txt** document.

## Build & Deployment

1. **File → Build Settings** → Platform: Android → Meta Quest
2. **Build And Run** or export as APK 
3. Load APK onto head mounted display (for example via **SideQuest**)

## License

- The software code of this project is licensed under the GNU General Public License v3.0
- Educational materials and original learning resources accompanying the application are licensed under Creative Commons Attribution-ShareAlike 4.0 International (CC BY-SA 4.0)
- Assets in the Folder Assets/Environment/Furniture have been released into the Public Domain (CC0 1.0) by the creators of ConVRsations.

