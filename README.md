# Space Shooter

A **C# Windows Forms** Space Shooter game built at **UET Lahore**, featuring smooth player movement, enemy waves, and multi-level gameplay.

## About

This project was developed using the **EZInput** library for responsive keyboard controls, with each class following the **Single Responsibility Principle (SRP)** for a clean and modular codebase. Built as an Object-Oriented Programming (OOP) project, it demonstrates practical application of OOP concepts in a game development context.

## Features

- **Smooth Player Movement** — Responsive controls powered by the EZInput library
- **Enemy Waves** — Progressive waves of enemies for increasing challenge
- **Multi-Level Gameplay** — Multiple levels with escalating difficulty
- **Modular Codebase** — Each class follows SRP, keeping logic clean, organized, and maintainable

## Tech Stack

- **Language:** C#
- **UI Framework:** Windows Forms
- **Input Handling:** EZInput library
- **Design Principle:** Object-Oriented Programming (OOP), Single Responsibility Principle (SRP)

## Getting Started

### Prerequisites

- [Visual Studio](https://visualstudio.microsoft.com/) (2022 or later recommended)
- .NET Framework / .NET 6 (as per project configuration)

### Running the Project

1. Clone the repository
   ```
   git clone <https://github.com/Yameen6/Space-Shooter-Game-/tree/main>
   ```
2. Open the solution file (`.sln`) in Visual Studio
3. Restore NuGet packages (if prompted), including EZInput
4. Build and run the project (F5)

## Controls

 **Movement:** Arrow keys / WASD (as configured via EZInput)
 **Shoot:** Spacebar (or configured key)

## Project Structure


SpaceShooter/
├── Player.cs         # Player movement and shooting logic
├── Enemy.cs           # Enemy behavior and wave logic
├── Level.cs           # Level progression logic
├── GameForm.cs        # Main game window and render loop
└── ...                # Additional supporting classes


## Author

**Muhammad Yameen Aslam**
BS Computer Science, UET Lahore
[GitHub](https://github.com/Yameen6) · [LinkedIn](https://www.linkedin.com/in/muhammad-yameen-aslam)

## License

This project is developed for academic purposes as part of the Object-Oriented Programming course at UET Lahore.
