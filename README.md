# Beratungszimmer

Eine VR-Anwendung für Meta Quest, entwickelt in Unity 6.3 LTS mit der Universal Render Pipeline (URP).

## Projektstruktur (Assets/)

```
Assets/
├── Editor/		    # Import Script für Rocketbox-Avatare
├── Environment/            # Prefabs und Materialien der Umgebung
├── Logo/        	    # ConVRsations Logo
├── NPC/		    # Assets für Animationen und Avatare
├── Prefabs/		    # Avatar-Prefabs
├── Samples/                # XR Interaction Toolkit Beispiel-Assets
├── Scenes/                 # Unity-Szenen der Anwendung
├── SCRIPTS/		    # CSharp Scripts
├── Settings/               # URP-Renderer und Rendering-Settings
├── TextMesh Pro/           # TextMeshPro-Ressourcen (Fonts, Shader)
├── URPDefaultResources/    # Standard-URP-Ressourcen
├── VRTemplateAssets/       # VR-Template Assets (Controller-Modelle etc.)
├── XR/                     # XR Interaction Toolkit Konfiguration
└── XRI/                    # XR Interaction Toolkit Default Input Actions
```

> **Hinweis:** Ordner wie `Library/`, `Temp/`, `Obj/` und `Logs/` werden lokal von Unity generiert und sind nicht im Repository enthalten (siehe `.gitignore`).

## Voraussetzungen

- **Unity 6.3 LTS** (mit Android Build Support / Meta Quest)
- **Universal Render Pipeline (URP)**
- **XR Interaction Toolkit** (via Package Manager)
- **ProBuilder** (via Package Manager)

## Setup

1. Repository klonen:
   ```
   git clone https://gitlab.com/USERNAME/beratungszimmer.git
   ```
2. Projekt in Unity Hub öffnen (Unity 6.3 LTS auswählen)
3. Beim ersten Öffnen generiert Unity die `Library/`-Ordner automatisch – das kann einige Minuten dauern

## Fixes

1. Einige Assets wurden aus Lizenzgründen mit Platzhaltern ersetzt und müssen vor dem Anfertigen eines Build ausgetauscht werden. Die ursprünglich verwendeten Assets sind im Dokument **BasicSceneHierarchy.txt** verlinkt.
2. Der Ordner **Authoring** enthält eine Anleitung zum Erstellen funktionierender Prompts für das Beratungstraining sowie eine zip-komprimierte Anwendung, die diese Prompts korrekt formatiert. Die Datei muss anschließend im **ConfigUIManager.cs** Script ergänzt werden.

## Build & Deployment

1. **File → Build Settings** → Platform: Android → Meta Quest
2. **Build And Run** oder APK exportieren
3. APK via **SideQuest** auf das Quest-Headset übertragen (Developer Mode erforderlich)
