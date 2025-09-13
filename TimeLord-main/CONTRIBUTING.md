# Contributing to TimeLord

Thank you for your interest in contributing to TimeLord! This document provides guidelines for contributing to the project.

## 🤝 How to Contribute

There are many ways to contribute to TimeLord:

### 🐛 Bug Reports
- Report bugs through GitHub Issues
- Include detailed reproduction steps
- Provide system information and Unity version
- Attach screenshots or videos if helpful

### 💡 Feature Requests
- Suggest new features or improvements
- Explain the use case and benefits
- Consider implementation complexity
- Check existing issues to avoid duplicates

### 🔧 Code Contributions
- Fix bugs or implement new features
- Follow the code style guidelines
- Write clear commit messages
- Include tests where applicable

### 🎨 Art Contributions
- Create new sprites or animations
- Follow the established art style
- Provide source files when possible
- Consider performance implications

### 🎵 Audio Contributions
- Compose music or create sound effects
- Match the game's audio aesthetic
- Provide Wwise-compatible formats
- Consider audio compression needs

### 📚 Documentation
- Improve existing documentation
- Write tutorials or guides
- Translate content to other languages
- Fix typos or unclear explanations

## 🚀 Getting Started

### Prerequisites
1. **Unity 2022.3 LTS** or compatible version
2. **Git** for version control
3. **Code editor** (Visual Studio, VS Code, or JetBrains Rider)
4. **Wwise** (for audio contributions)

### Setting Up Your Development Environment

1. **Fork the Repository**
   ```bash
   # Click 'Fork' on GitHub, then clone your fork
   git clone https://github.com/yourusername/TimeLord.git
   cd TimeLord
   ```

2. **Set Up Upstream Remote**
   ```bash
   git remote add upstream https://github.com/originaluser/TimeLord.git
   ```

3. **Open in Unity**
   - Open Unity Hub
   - Add the `TimeLord-main/TimeLord-main` folder as a project
   - Wait for Unity to import all assets

4. **Test the Build**
   - Play the game in the Unity Editor
   - Ensure everything works correctly
   - Try building for your platform

## 📋 Contribution Guidelines

### Code Style

#### C# Conventions
```csharp
// Use PascalCase for public members and methods
public class PlayerController : MonoBehaviour
{
    // Use camelCase for private fields
    private float jumpForce = 10f;
    
    // Use descriptive names
    public void HandleJumpInput()
    {
        // Use clear, readable code
        if (CanJump() && Input.GetKeyDown(KeyCode.Space))
        {
            PerformJump();
        }
    }
}
```

#### Unity-Specific Guidelines
- Use `[SerializeField]` instead of public fields where appropriate
- Prefer composition over inheritance
- Use Unity's built-in methods efficiently
- Cache frequently used components

#### Performance Considerations
- Avoid `GameObject.Find()` in Update methods
- Use object pooling for frequently spawned objects
- Profile your changes using Unity Profiler
- Consider mobile platform limitations

### Art Guidelines

#### Sprite Requirements
- **Format**: PNG with transparency
- **Resolution**: Consistent with existing assets
- **Style**: Pixel art matching the game's aesthetic
- **Animation**: Frame-by-frame animations preferred

#### File Organization
```
Assets/Art/
├── Characters/
│   ├── Player/
│   └── Enemies/
├── Environment/
│   ├── Backgrounds/
│   └── Platforms/
└── UI/
    ├── Menus/
    └── HUD/
```

### Audio Guidelines

#### Technical Specifications
- **Format**: WAV (uncompressed) for source files
- **Sample Rate**: 44.1 kHz
- **Bit Depth**: 16-bit minimum, 24-bit preferred
- **Wwise Integration**: Use Wwise events and banks

#### Style Guidelines
- Match the game's dark fantasy atmosphere
- Consider dynamic music implementation
- Provide loops for background music
- Create variations for combat and exploration

## 🔄 Workflow Process

### 1. Issue Assignment
- Check existing issues for your planned contribution
- Comment on the issue to indicate you're working on it
- Create a new issue if one doesn't exist

### 2. Branch Creation
```bash
# Create a feature branch from main
git checkout main
git pull upstream main
git checkout -b feature/your-feature-name
```

### 3. Development Process
- Make your changes in logical commits
- Test your changes thoroughly
- Ensure the game builds without errors
- Update documentation if necessary

### 4. Commit Guidelines
```bash
# Good commit messages
git commit -m "Add wall jump sound effects"
git commit -m "Fix player getting stuck on certain platforms"
git commit -m "Update README with new control scheme"

# Avoid vague messages
git commit -m "Fix stuff"
git commit -m "Updates"
```

### 5. Pull Request Process
```bash
# Push your branch
git push origin feature/your-feature-name

# Create Pull Request on GitHub
# Include:
# - Clear title and description
# - Reference related issues
# - List of changes made
# - Testing performed
```

## 🧪 Testing Guidelines

### Manual Testing
- Test your changes in Unity Editor play mode
- Build and test on target platforms
- Verify no existing features are broken
- Test edge cases and error conditions

### Performance Testing
- Use Unity Profiler to check performance impact
- Test on lower-end hardware if possible
- Ensure frame rate remains stable
- Monitor memory usage

### User Experience Testing
- Ensure changes feel intuitive
- Test accessibility considerations
- Verify visual consistency
- Check for any usability issues

## 📝 Pull Request Template

When creating a pull request, use this template:

```markdown
## Description
Brief description of what this PR does.

## Changes Made
- [ ] Change 1
- [ ] Change 2
- [ ] Change 3

## Testing Performed
- [ ] Tested in Unity Editor
- [ ] Built and tested on [platform]
- [ ] No regressions found
- [ ] Performance tested

## Screenshots/Videos
(If applicable)

## Related Issues
Fixes #123
Related to #456

## Checklist
- [ ] Code follows project conventions
- [ ] Documentation updated
- [ ] No console errors
- [ ] Builds successfully
```

## 🏷️ Issue Labels

We use these labels for organization:

- `bug` - Something isn't working correctly
- `enhancement` - New feature or improvement
- `documentation` - Documentation improvements
- `art` - Art-related issues
- `audio` - Audio-related issues
- `performance` - Performance optimization
- `good first issue` - Good for newcomers
- `help wanted` - Extra attention needed

## 🎯 Areas Where Help Is Needed

### High Priority
- Bug fixes and stability improvements
- Performance optimization
- Documentation improvements
- Accessibility features

### Medium Priority
- New enemy types and behaviors
- Additional levels and content
- UI/UX improvements
- Mobile platform support

### Nice to Have
- Achievement system
- Steam integration
- Multiplayer features
- Level editor

## 💬 Communication

### Discord Community
Join our development Discord for:
- Real-time discussion
- Design feedback
- Technical support
- Collaboration coordination

### GitHub Discussions
Use GitHub Discussions for:
- General questions
- Feature discussions
- Community showcase
- Long-form conversations

## 🏆 Recognition

Contributors will be recognized in:
- Game credits
- README contributors section
- Release notes
- Community showcases

## 📄 License

By contributing to TimeLord, you agree that your contributions will be licensed under the same license as the project.

## ❓ Questions?

If you have questions about contributing:

1. Check existing documentation
2. Search closed issues
3. Ask in GitHub Discussions
4. Join the Discord community
5. Create a new issue with the `question` label

---

**Thank you for helping make TimeLord better!** 🎮⏰

*Every contribution, no matter how small, helps create a better gaming experience for everyone.*
