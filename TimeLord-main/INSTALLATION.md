# TimeLord - Installation & Setup Guide

This guide provides detailed instructions for setting up TimeLord for both players and developers.

## 🎮 For Players

### System Requirements

#### Minimum Requirements
- **OS**: Windows 10 (64-bit) / macOS 10.14+ / Ubuntu 18.04+
- **Processor**: Intel i3-4160 / AMD FX-6300 or equivalent
- **Memory**: 4 GB RAM
- **Graphics**: DirectX 11 compatible / OpenGL 3.3 support
- **DirectX**: Version 11
- **Storage**: 2 GB available space

#### Recommended Requirements
- **OS**: Windows 11 (64-bit) / macOS 12+ / Ubuntu 20.04+
- **Processor**: Intel i5-8400 / AMD Ryzen 5 2600 or better
- **Memory**: 8 GB RAM
- **Graphics**: Dedicated graphics card with 2GB VRAM
- **DirectX**: Version 12
- **Storage**: 4 GB available space (SSD recommended)

### Quick Installation (Pre-built Game)

1. **Download the Game**
   - Go to the [Releases](https://github.com/yourusername/TimeLord/releases) page
   - Download the latest version for your platform:
     - `TimeLord-Windows-v1.0.zip` (Windows)
     - `TimeLord-Mac-v1.0.dmg` (macOS)
     - `TimeLord-Linux-v1.0.tar.gz` (Linux)

2. **Extract the Files**
   - **Windows**: Right-click the ZIP file and select "Extract All"
   - **macOS**: Double-click the DMG file and drag TimeLord to Applications
   - **Linux**: `tar -xzf TimeLord-Linux-v1.0.tar.gz`

3. **Run the Game**
   - **Windows**: Double-click `TimeLord.exe`
   - **macOS**: Open TimeLord from Applications or Launchpad
   - **Linux**: `./TimeLord.x86_64` (you may need to make it executable first: `chmod +x TimeLord.x86_64`)

### Troubleshooting for Players

#### Windows Issues
- **"The application was unable to start correctly"**: Install [Visual C++ Redistributables](https://support.microsoft.com/en-us/help/2977003/the-latest-supported-visual-c-downloads)
- **DirectX issues**: Update DirectX through Windows Update
- **Graphics issues**: Update your graphics drivers

#### macOS Issues
- **"App can't be opened"**: Go to System Preferences > Security & Privacy > General, and click "Open Anyway"
- **Gatekeeper blocking**: Right-click the app and select "Open" from the context menu

#### Linux Issues
- **Missing libraries**: Install required packages:
  ```bash
  sudo apt-get update
  sudo apt-get install libgl1-mesa-glx libasound2-dev
  ```

## 🛠️ For Developers

### Prerequisites

Before setting up the development environment, ensure you have:

1. **Unity Hub** - [Download here](https://unity3d.com/get-unity/download)
2. **Unity 2022.3 LTS** (or compatible version)
3. **Git** - [Download here](https://git-scm.com/)
4. **Code Editor** - Visual Studio, VS Code, or JetBrains Rider

### Unity Setup

#### 1. Install Unity

1. Download and install **Unity Hub**
2. In Unity Hub, go to **Installs** tab
3. Click **Install Editor** and select **Unity 2022.3 LTS**
4. During installation, include these modules:
   - **Windows Build Support** (if on Windows)
   - **Mac Build Support** (if on Mac)
   - **Linux Build Support**
   - **WebGL Build Support** (optional)
   - **Microsoft Visual Studio Community** (Windows only)

#### 2. Clone the Repository

```bash
git clone https://github.com/yourusername/TimeLord.git
cd TimeLord
```

#### 3. Open the Project

1. Open **Unity Hub**
2. Click **Open** button
3. Navigate to and select the `TimeLord-main/TimeLord-main` folder
4. Unity will import all assets (this may take a few minutes)

### Wwise Audio Setup

TimeLord uses Wwise for audio. To set up audio development:

#### 1. Install Wwise

1. Download **Wwise** from [Audiokinetic](https://www.audiokinetic.com/download/)
2. Install Wwise (free license available for indie developers)
3. During installation, include:
   - Wwise SDK
   - Unity Integration

#### 2. Setup Wwise Integration

1. In the TimeLord Unity project, the Wwise integration should already be configured
2. If needed, you can find additional Wwise files in:
   - `WwiseUnityIntegration_Windows_Src.zip`
   - `WwiseUnityIntegration_Mac_Src.zip`
3. Open the Wwise project: `TimeLord_WwiseProject/TimeLord_WwiseProject.wproj`

### Building the Game

#### Build Settings Configuration

1. In Unity, go to **File > Build Settings**
2. Select your target platform
3. Click **Add Open Scenes** to add current scenes
4. Configure platform-specific settings as needed

#### Windows Build

1. Select **PC, Mac & Linux Standalone**
2. Set **Target Platform** to **Windows**
3. Set **Architecture** to **x86_64**
4. Click **Build** and choose output folder

#### Mac Build

1. Select **PC, Mac & Linux Standalone**
2. Set **Target Platform** to **Mac OSX**
3. Set **Architecture** to **Universal**
4. Click **Build** and choose output folder

#### Linux Build

1. Select **PC, Mac & Linux Standalone**
2. Set **Target Platform** to **Linux**
3. Set **Architecture** to **x86_64**
4. Click **Build** and choose output folder

### Development Workflow

#### Project Structure
```
TimeLord-main/
├── TimeLord-main/           # Main Unity project
│   ├── Assets/
│   │   ├── Art/            # All artwork and sprites
│   │   ├── Scripts/        # C# scripts organized by feature
│   │   │   ├── Player/     # Player-related scripts
│   │   │   ├── Enemy/      # Enemy AI and behavior
│   │   │   ├── UI/         # User interface scripts
│   │   │   └── Managers/   # Game managers and systems
│   │   ├── Scenes/         # Unity scene files
│   │   ├── Prefabs/        # Reusable game objects
│   │   └── Wwise/          # Audio integration
│   ├── ProjectSettings/    # Unity project configuration
│   └── Packages/           # Package dependencies
└── TimeLord_WwiseProject/  # Wwise audio project
```

#### Key Scripts to Understand
- `PlayerMovement.cs` - Main player controller
- `PlayerData.cs` - Player configuration (ScriptableObject)
- `EnemyAI2D.cs` - Basic enemy AI
- `PlayerHealth.cs` - Player health system
- `PlayerAttack.cs` - Combat system

### Testing and Debugging

#### Play Mode Testing
1. Open any scene from the `Assets/Scenes/` folder
2. Press **Play** button in Unity Editor
3. Test gameplay mechanics and features

#### Build Testing
1. Create development builds with **Development Build** checked
2. Test on target platforms
3. Use Unity Console for debugging

### Version Control Best Practices

#### .gitignore Setup
The project includes a Unity-specific `.gitignore` file. Key ignored items:
- `Library/` folder
- `Temp/` folder
- `*.tmp` files
- Platform-specific files

#### Commit Guidelines
- Use descriptive commit messages
- Commit frequently but logically
- Don't commit build files or temporary files

### Package Dependencies

The project uses these Unity packages:
- Universal RP
- 2D Animation
- 2D Sprite
- TextMeshPro
- Visual Scripting (if applicable)

### Performance Optimization

#### General Tips
- Use object pooling for frequently spawned objects
- Optimize sprite atlases
- Profile regularly using Unity Profiler
- Test on target hardware

#### Audio Optimization
- Use appropriate sample rates for audio
- Compress audio files appropriately
- Use Wwise's built-in optimization tools

## 🔧 Advanced Configuration

### Custom Build Scripts

You can create custom build scripts by placing them in an `Editor` folder:

```csharp
using UnityEditor;
using UnityEngine;

public class BuildScript
{
    [MenuItem("Build/Build All Platforms")]
    public static void BuildAllPlatforms()
    {
        // Custom build logic here
    }
}
```

### Setting Up CI/CD

For automated builds, consider setting up GitHub Actions or similar CI/CD solutions.

## 📞 Support

If you encounter issues during setup:

1. Check the [Issues](https://github.com/yourusername/TimeLord/issues) page
2. Create a new issue with detailed information
3. Include your platform, Unity version, and error logs
4. Contact the development team

## 📚 Additional Resources

- [Unity Documentation](https://docs.unity3d.com/)
- [Wwise Documentation](https://www.audiokinetic.com/library/)
- [Git Tutorials](https://git-scm.com/docs/gittutorial)
- [Unity Best Practices](https://unity.com/how-to)

---

**Happy Developing!** 🚀

*For the latest updates and detailed technical discussions, join our development Discord server.*
