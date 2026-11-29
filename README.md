# Snake - Arcade Edition

A modern take on the classic Snake game built with .NET 8 and Raylib-cs, featuring CRT shader effects, smooth animations, and multiple game modes.

## 🎮 Overview

**Snake** is a resurgence of the classic arcade game with modern graphics, particle effects, and CRT scanline shaders. The game features a polished UI, multiple difficulty levels, and satisfying visual feedback for every action.

### 🕹️ Features

- **Three Difficulty Levels**: CHILL, ARCADE, and TURBO with progressively faster gameplay
- **CRT Shader Effect**: Optional retro scanline filter with curvature and color aberration
- **Particle System**: Explosive effects when eating food or game over
- **Screen Shake**: Dynamic camera shake for eating and game over events
- **Progressive Speed**: Snake gets faster as you eat more food
- **Victory Mode**: Collect all food to win!
- **Multiple Screens**: Main menu, settings, how-to-play, pause, game over
- **Resizable Window**: Works at any resolution
- **Mute Toggle**: Full audio control

### 🎯 How to Play

| Action | Key |
|--------|-----|
| Move Up | W / Up Arrow |
| Move Down | S / Down Arrow |
| Move Left | A / Left Arrow |
| Move Right | D / Right Arrow |
| Mute/Unmute | M |
| Toggle CRT Shader | F1 |
| Pause | Esc |

**Objective**: Eat the glowing food to grow your snake and collect all food to achieve victory! Avoid hitting walls or your own tail.

### 🚀 Getting Started

#### Prerequisites

- .NET 8.0 SDK or later
- Visual Studio 2022 or VS Code

#### Running the Game

```bash
# Navigate to the project directory
cd Snake

# Restore dependencies and build
dotnet restore
dotnet build

# Run the game
dotnet run
```

### 📦 Build Specifications

- **Target Framework**: .NET 8.0
- **Output Type**: Executable
- **Dependencies**: Raylib-cs 8.1.0
- **Features**: Allow unsafe blocks, implicit usings, nullable reference types

### 🖥️ Screenshots

*(Add screenshots here if available)*

### 📁 Project Structure

```
Snake/
├── Snake.csproj          # Project file
├── Program.cs           # Entry point
├── Snake.sln            # Solution file
├── LICENSE              # MIT License
├── global.json          # .NET SDK version config
├── .gitignore           # Git ignore rules
├── Audio/               # Sound management
│   ├── AudioManager.cs
│   └── SoundSynth.cs
├── Core/                # Game logic and data structures
│   ├── Game.cs
│   ├── SnakeBody.cs
│   ├── Food.cs
│   ├── Grid.cs
│   ├── Direction.cs
│   └── InputBuffer.cs
├── Rendering/           # Graphics and visual effects
│   ├── Palette.cs
│   ├── Background.cs
│   ├── Render.cs
│   ├── SnakeRender.cs
│   ├── Particle.cs
│   ├── ParticleSystem.cs
│   ├── ScreenShake.cs
│   ├── PixelFont.cs
│   └── Shaders.cs
├── Screen/              # Game screens and UI
│   ├── IScreen.cs
│   ├── MainMenuScreen.cs
│   ├── MenuScreen.cs
│   ├── PlayScreen.cs
│   ├── PauseScreen.cs
│   ├── GameOverScreen.cs
│   ├── SettingsScreen.cs
│   ├── HowToPlayScreen.cs
│   └── ScreenManager.cs
└──/                     # Additional resources
```

### 🛠️ Development

Built with .NET 8 and Raylib-cs. The project structure follows clean code principles with separated concerns:

- **Core**: Game logic, grid, snake body, food, input handling
- **Rendering**: Graphics, particles, shaders, palette, font rendering
- **Screen**: State management, screen transitions, UI screens

### 🎨 Visual Design

The game features a distinctive CRT-inspired aesthetic with:
- Gradient backgrounds transitioning from dark top to slightly lighter bottom
- Neon green snake head with emerald body gradient
- Glowing pink food with pulse effects
- Scanline shader with curvature and color aberration
- Particle explosions on eating and game over
- Screen shake feedback for dramatic events
- Subtle grid lines and arena borders

### 📄 License

This project is licensed under the **MIT License** - see the LICENSE file for details.

### � contact

Created by **Cipriano Salvatore** as a minigame for the site minigame-tech project.