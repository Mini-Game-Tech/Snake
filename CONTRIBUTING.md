# Contributing to Snake

Thank you for considering contributing to the Snake project! This document outlines how you can help make this game better.

## 🌟 Ways to Contribute

### 🐛 Bug Reports

Report bugs by opening an issue with:
- Clear title describing the issue
- Steps to reproduce
- Expected vs. actual behavior
- Game version and platform
- Screenshots or videos if applicable

### 💡 Feature Requests

Suggest new features by:
- Opening an issue with the "feature request" label
- Describing the problem the feature solves
- Providing mockups or examples if possible
- Explaining how it fits the project vision

### 🔧 Code Contributions

1. **Fork the repository**
2. **Create a branch**: `git checkout -b feature/amazing-feature`
3. **Make your changes**
4. **Test thoroughly**: `dotnet build && dotnet run`
5. **Commit changes**: `git commit -m 'Add some amazing feature'`
6. **Push to branch**: `git push origin feature/amazing-feature`
7. **Open a Pull Request**

### 📋 Development Setup

#### Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022 or VS Code with C# extension
- Git

#### Local Development

```bash
# Clone your fork
git clone https://github.com/your-username/Snake.git

# Navigate to project
cd Snake

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the game
dotnet run
```

#### Code Style

- Follow existing C# coding conventions
- Use `dotnet format` for code formatting
- Keep changes focused and atomic
- Add comments for complex logic
- Maintain the existing project structure

### 🏗�Project Structure Guidelines

When adding new features, follow these patterns:

#### Adding a New Screen

1. Create a new class implementing `IScreen` in `Screen/` directory
2. Implement: `Enter()`, `Exit()`, `Update(float dt)`, `Draw()`
3. Register the screen in `ScreenManager.cs` if needed
4. Update `Program.cs` to navigate to the new screen
5. Add any necessary palette colors to `Palette.cs`

#### Adding New Visual Effects

1. Add colors to `Palette.cs`
2. Create particle effects in `ParticleSystem.cs`
3. Add shader effects to `Shaders.cs` if needed
4. Use in the appropriate screen's `Draw()` method

### 📝 Pull Request Guidelines

#### Before Submitting

- [ ] Code follows project style conventions
- [ ] All builds pass (`dotnet build` with 0 errors)
- [ ] Tested the change manually
- [ ] Updated README if needed
- [ ] Code covers the happy path and edge cases

#### Pull Request Template

Fill out the PR template with:
- Description of changes
- Motivation for the changes
- Types of changes (bug fix, feature, docs, etc.)
- Checklist items

#### Review Process

1. Maintainers will review within 7 days
2. Address any feedback or requested changes
3. Once approved, maintainers will merge
4. Your contribution will be acknowledged in the README

### 🐞 Issue Labels

We use the following labels for issues:

- `bug` - Something isn't working
- `feature` - New feature request
- `good first issue` - Great for new contributors
- `help wanted` - Extra attention needed
- `question` - Clarification needed
- `documentation` - Docs improvements
- `enhancement` - Performance or UX improvement

### 📚 Learning the Codebase

#### Key Files to Understand

1. **Program.cs** - Entry point and game loop
2. **ScreenManager.cs** - Screen state management
3. **Game.cs** - Core game logic
4. **Palette.cs** - Color definitions
5. **Shaders.cs** - CRT visual effects
6. **ParticleSystem.cs** - Visual effects system

#### Recommended Learning Path

1. Start with `Program.cs` to understand the main loop
2. Explore `ScreenManager.cs` for screen transition logic
3. Study `Game.cs` for core gameplay mechanics
4. Look at `Rendering/` for graphics pipeline
5. Review `Screen/` for UI screens and transitions

### 🙏 Recognition

Contributors will be acknowledged in:
- README.md (Contributors section, if created)
- Release notes
- GitHub usernames in commit history

Thank you for contributing to Snake! Your help makes this game better for everyone.

---

**Questions?** Open an issue or contact us at codelab.italia@gmail.com