# 🥕 Carrot Collect 2 - Unity Game Portfolio Project

A complete, production-ready 2D top-down adventure game built with Unity 6.0, featuring a fox protagonist collecting carrots while avoiding wolves across 10 challenging levels.

## 🎮 Game Overview

**Carrot Collect 2** is a polished 2D action-adventure game where players control a nimble fox navigating through various environments to collect carrots while avoiding dangerous wolves. The game features progressive difficulty, smooth controls, and engaging gameplay mechanics perfect for showcasing Unity development skills.

### Core Gameplay Features
- **10 Progressive Levels** with increasing difficulty
- **Smooth Movement System** with dash mechanics
- **Intelligent Enemy AI** (Penguin and Duck with different behaviors)
- **Collectible System** with carrot gathering objectives
- **Level Progression** with unlockable content
- **Professional Audio** with dynamic BGM and sound effects

📷 GamePlay


[![Watch the video](https://img.youtube.com/vi/rGKJBLt4RlY/hqdefault.jpg)](https://youtu.be/rGKJBLt4RlY)

## 🚀 Technical Features

### Core Systems
- **Player Controller** with Rigidbody2D physics
- **Enemy AI System** with pathfinding and dash mechanics
- **Level Management** with ScriptableObject-based data
- **Audio Management** with persistent BGM across scenes
- **UI System** with level selection and progression tracking

### Mobile Integration
- **Google AdMob 10.4.1** fully integrated
- **Android Build Support** with proper configuration
- **Mobile-Optimized Controls** and performance

### Architecture
- **Singleton Pattern** for managers (BGM, AdMob)
- **ScriptableObject Data** for level configuration
- **Event-Driven Systems** for scene management
- **Modular Component Design** for easy maintenance

## 🎯 Game Mechanics

### Player Movement
- **WASD/Touchpad joystick** for movement
- **Dash Ability Space or Dash button** with cooldown system
- **Smooth Rotation** towards movement direction
- **Boundary Constraints** to keep player in level

### Enemy Behavior
- **Ducks**: Fast movement speed but can't dash.
- **Penguins**: Can dash but slow moving
- **Smart Pathfinding** around obstacles
- **Dynamic Animation** based on movement state

### Level Progression
- **10 Unique Levels** with different enemy configurations
- **Progressive Unlocking** system
- **Collectible Objectives** (carrots) per level
- **Win Conditions** based on carrot collection

### Audio Experience
- **Background Music** that changes per scene
- **Sound Effects** for actions and interactions
- **Persistent Audio** across scene transitions

## 📱 Mobile Features

### AdMob Integration
- **Interstitial Ads** with proper lifecycle management
- **Ad Preloading** for smooth user experience
- **Platform-Specific** ad unit IDs
- **Error Handling** and fallback systems

### Performance Optimization
- **Mobile-First Design** principles
- **Efficient Rendering** with 2D pipeline
- **Memory Management** for mobile devices
- **Touch-Friendly Controls**

## 🛠️ Development Setup

### Prerequisites
- Unity 6.0.1.16f1 or later
- Visual Studio 2019/2022 or VS Code
- Android SDK (for mobile builds)

### Installation
1. Clone this repository
2. Open the project in Unity Hub
3. Install required packages (AdMob, Input System)
4. Configure your AdMob app ID in `AdMobManager.cs`

### Build Configuration
- **Target Platform**: Android, Windows, macOS
- **Graphics API**: OpenGL ES 3.0 (Android), DirectX 11 (Windows)
- **Scripting Backend**: IL2CPP for mobile, Mono for desktop

## 📊 Project Structure

```
Assets/
├── Scripts/
│   ├── Player/          # Player controller and camera
│   ├── Enemy/           # Wolf AI and behavior
│   ├── Managers/        # Game systems (BGM, AdMob)
│   ├── UI/              # Level selection and UI
│   ├── Data/            # Level configuration
│   └── Systems/         # Core game systems
├── Scenes/              # 10 game levels + UI scenes
├── Prefabs/             # Reusable game objects
├── Materials/            # Visual materials and shaders
├── Audio/               # BGM and sound effects
└── Animations/          # Character and UI animations
```

## 🎯 Portfolio Highlights

### Technical Excellence
- **Modern Unity 6.0** implementation
- **Professional Code Architecture** with proper patterns
- **Mobile-First Development** with AdMob integration
- **Performance Optimization** for various platforms

### Game Design
- **Complete Game Loop** with 10 levels
- **Progressive Difficulty** system
- **Engaging Mechanics** (dash, collectibles, enemies)
- **Polish and Polish** - production-ready quality

### Industry Standards
- **AdMob Integration** following Google's best practices
- **Proper Input Handling** with Unity's Input System
- **Scene Management** with proper transitions
- **Data Persistence** using PlayerPrefs

## 🚀 Future Enhancements

### Potential Additions
- **More Enemy Types** with unique behaviors
- **Power-ups and Special Abilities**
- **Level Editor** for custom content
- **Multiplayer Support** for cooperative play
- **Achievement System** for player engagement

### Technical Improvements
- **Save System** with cloud backup
- **Analytics Integration** for player insights
- **Localization** for multiple languages
- **Cross-Platform** save data synchronization

## 📝 License

This project is developed as a portfolio piece. All assets and code are created for demonstration purposes.

## 🤝 Contact

This game was developed as part of a professional portfolio showcasing Unity development skills. The project demonstrates proficiency in:

- **Game Development** with Unity
- **Mobile Game Development** and optimization
- **AdMob Integration** and monetization
- **Professional Code Architecture** and best practices
- **Complete Game Production** from concept to deployment

---

*Built with Unity 6.0.1.16f1 | Production Ready | Portfolio Project*
