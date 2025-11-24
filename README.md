# Rock Paper Scissors Game

A Rock Paper Scissors game built with Unity featuring:

- **Interactive gameplay** with a home scene and game scene
- **Bot opponent** with randomized moves
- **Visual feedback** with sprite-based buttons for rock, paper, and scissors
- **Audio effects** including game music and sound effects
- **UI animations** for enhanced user experience

## Project Structure

- **Assets/Script/** - Game logic and controller scripts
  - `RPSMasterLogic.cs` - Core game logic
  - `BotRandomizer.cs` - AI opponent logic
  - `GameScene.cs` - Game scene controller
  - `Display.cs` - UI display controller
  - `button.cs` - Button interaction handler
  - `Shaky.cs` - Animation effects
  
- **Assets/Scenes/** - Game scenes
  - `HomeScene.unity` - Main menu/home scene
  - `GameScene.unity` - Gameplay scene

- **Assets/sprite image/** - Game assets including rock, paper, and scissors button sprites

## Requirements

- Unity (version as specified in ProjectSettings/ProjectVersion.txt)
- .NET Framework

## Getting Started

1. Clone the repository
2. Open the project in Unity
3. Navigate to HomeScene to start the game

## How to Play

1. Select your move (Rock, Paper, or Scissors)
2. The AI opponent will randomly select their move
3. The winner is determined by classic RPS rules

## License

This project is open source and available for personal and educational use.
