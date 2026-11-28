# 🎯 Hangman Game

A classic **Hangman** word-guessing game built with **C# Windows Forms** (.NET Framework 4.7.2).
A random word is chosen along with a hint, and the player guesses it one letter at a time before the hangman drawing is completed.

## 📸 Screenshots
| Start Screen | Game Screen |
|:---:|:---:|
| ![Start screen](screenshots/start-screen.png) | ![Game screen](screenshots/game-screen.png) |

## ✨ Features
- Random word selection with a **hint** and the **word length** shown
- Letter-by-letter guessing with input validation (single letters only, no repeated guesses)
- **Wrong guesses** list and a hangman image that updates with each mistake
- **Score system:** start with 100 points, lose 10 for each wrong guess
- Win / lose messages that reveal the word at the end
- Start screen and an exit button

## 🛠️ Tech Stack
- C# · Windows Forms · .NET Framework 4.7.2 · Visual Studio 2022

## 🚀 How to Run
1. Clone the repository:
   ```bash
   git clone https://github.com/CananMutlu/HangmanGame.git
   ```
2. Open `HangmanGame.sln` in **Visual Studio**.
3. Press **F5** to build and run.

The hangman images in `HangmanGame/images/` are copied to the output folder automatically on build.

## 📁 Project Structure
```
HangmanGame/
├── Program.cs           # Entry point
├── Form1.cs             # Start screen
├── FormGame.cs          # Game logic (words, guesses, score)
├── images/              # Hangman stages (0.jpg – 9.jpg)
└── Properties/
screenshots/             # README images
```

## ➕ Adding Words
Words and hints are defined in the `kelimeler` list in `FormGame.cs`:
```csharp
("elma", "Kırmızı ve yuvarlak bir meyve."),
```
