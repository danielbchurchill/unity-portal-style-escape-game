# Unity Portal-Style Escape Game

A Portal-inspired Unity game featuring object manipulation, pressure plates, animated enemies, and a liquid glass health UI. Built for Unity 2025 with URP (Universal Render Pipeline).

## 🎮 Game Features

### Core Mechanics
- **Portal-Style Object Carrying**: Pick up and carry objects with the E key, just like in Portal
- **Pressure Plate Puzzles**: Use carried objects to activate pressure plates and open doors
- **Interactive Environment**: Multiple objects can be carried and placed strategically

### Visual Features
- **Apple Liquid Glass UI**: Translucent health display with smooth animations and color transitions
- **Professional Assets**: High-quality brick walls and ground textures from Unity Asset Store
- **URP Compatibility**: Modern rendering pipeline with proper material setup

### AI & Combat
- **Animated Ghost Enemy**: AI ghost that chases and damages the player
- **Damage Over Time**: Ghost deals continuous damage when in contact with player
- **Smart AI**: Ghost maintains distance to avoid overlap while pursuing

### Game States
- **Win/Lose Conditions**: Clear victory (escape) and defeat (health reaches zero) states
- **Game Freeze System**: Movement locks when game ends
- **Restart Functionality**: Button and keyboard (R key) restart options

## 🛠️ Technical Requirements

- **Unity Version**: 2025.x or newer
- **Render Pipeline**: Universal Render Pipeline (URP)
- **Platform**: macOS/Windows/Linux

## 📁 Project Structure

```
Assets/
├── Scripts/                    # All game scripts
│   ├── Editor/                # Editor tools
│   │   └── BasicSceneSetup.cs # Scene generation tool
│   ├── CarryableObject.cs     # Portal-style object pickup
│   ├── CameraLinkedHealthDisplay.cs # Liquid glass health UI
│   ├── GhostCollisionAnimator.cs # Ghost AI and animation
│   ├── PlayerCarrySystem.cs   # Player carrying mechanics
│   ├── SimplePlayerController.cs # Player movement
│   ├── SimplePlayerHealth.cs  # Health system
│   ├── SimplePressurePlate.cs # Pressure plate mechanics
│   └── SimplePressurePlateController.cs # Door control
├── GhostCharacter_Free/       # Ghost character assets
├── Halloween Pumpkin/         # Carryable pumpkin model
├── TileableBricksWall/        # Professional wall textures
├── Texture_Me/                # Ground textures
└── Materials/                 # URP materials
```

## 🚀 Setup Instructions

### 1. Clone the Repository
```bash
git clone [your-repo-url]
cd unity-portal-escape-game
```

### 2. Open in Unity
1. Open Unity Hub
2. Click "Open" or "Add project from disk"
3. Navigate to the cloned project folder
4. Open the project in Unity 2025.x

### 3. Generate the Scene
1. Go to `Tools > Basic Scene Setup` in the Unity menu bar
2. Click through steps 1-9 to generate the complete game scene:
   - Create Player with health and movement
   - Add walls and floor
   - Create pressure plate and door
   - Add carryable pumpkin
   - Add animated ghost enemy

### 4. Play the Game
Press Play in Unity to start the game immediately!

## 🎯 How to Play

### Controls
- **WASD**: Move around
- **Mouse**: Look around
- **E**: Pick up/drop objects when near them
- **R**: Restart game (when game over/victory screen appears)

### Objectives
1. **Survive**: Avoid the ghost enemy that deals damage over time
2. **Solve Puzzles**: Use the pumpkin to activate pressure plates
3. **Escape**: Reach the escape area (past x = -8) to win
4. **Health Management**: Monitor your health with the liquid glass HUD

### Gameplay Tips
- The ghost will chase you when you're within range
- Keep your distance from the ghost to avoid taking damage
- Use the pumpkin to hold down pressure plates and keep doors open
- The health bar changes color based on your current health
- Watch for the translucent health display that follows your camera

## 🎨 Visual Features

### Liquid Glass Health HUD
- **Apple-inspired Design**: Translucent panels with subtle animations
- **Dynamic Colors**: Health bar changes from green → yellow → orange → red
- **Smooth Animations**: Liquid-like fill animations and breathing effects
- **Camera-Linked**: UI follows player camera naturally

### Professional Assets
- **Tileable Brick Walls**: High-quality seamless brick textures
- **Ground Textures**: Professional terrain materials
- **URP Materials**: Properly configured for modern rendering

## 🤖 AI Behavior

### Ghost Enemy
- **Chase Range**: 10 units - ghost starts pursuing when player enters range
- **Stop Distance**: 1.5 units - maintains distance to avoid overlap
- **Damage Rate**: 10 damage per second when in contact
- **Animation**: Plays appropriate animations when attacking
- **Smart Movement**: Only moves horizontally to prevent floating/sinking

## 🔧 Development Features

### Editor Tools
- **BasicSceneSetup.cs**: Complete scene generation in 9 easy steps
- **Automatic Setup**: Creates player, enemies, objects, and environment
- **URP Material Creation**: Automatically converts assets to URP-compatible materials

### Modular Scripts
- **CarryableObject**: Reusable component for any pickup object
- **SimplePressurePlate**: Configurable pressure-sensitive trigger
- **GhostCollisionAnimator**: Flexible AI enemy system

## 📝 Technical Implementation

### Portal-Style Mechanics
- Object position locking during carry
- Smooth position interpolation
- Physics state management
- Collision handling

### Health System
- Component-based health management
- Visual feedback integration
- Game state management
- Win/lose condition handling

### AI System
- Distance-based behavior
- Smooth movement and rotation
- Animation state management
- Damage over time mechanics

## 🐛 Known Issues

- Button interaction may occasionally need the R key fallback
- Ghost animation depends on available animator parameters
- Some textures may need manual URP conversion if assets change

## 🚧 Future Enhancements

- Multiple levels with increasing difficulty
- Additional puzzle mechanics
- More enemy types
- Save/load system
- Audio integration
- Menu system

## 📄 License

This project uses various Unity Asset Store assets. Please ensure you have proper licenses for:
- GhostCharacter_Free
- Halloween Pumpkin
- TileableBricksWall
- Texture_Me assets

## 🤝 Contributing

Feel free to fork this project and submit pull requests for improvements!

## 📧 Contact

For questions or support, please open an issue on GitHub.

---

**Enjoy your Portal-style escape adventure!** 🎮✨