# Lab 13 - Singleton and Facade Design Patterns (C#)

**Course:** Software Modeling Technologies (SMT)
**Project type:** C# Console Application (.NET 10, Visual Studio)

## Patterns implemented

### 1. Singleton (Creational) - Activity Logger
`Singleton/ActivityLogger.cs` - private constructor, static instance and a public `GetInstance()` method. Every module writes to the same logger, so all messages end up in one list.

### 2. Facade (Structural) - Smart Home
`Facade/` - subsystem classes `SecuritySystem`, `LightingSystem`, `AirConditioner` and `MusicSystem`, plus `SmartHomeFacade`, which gives the client one simple method: `ArriveHome()`.

## Expected output

```
========== SINGLETON DESIGN PATTERN ==========
Logger started.
Total log entries: 2
[Login] User signed in.
[Payment] Payment completed.
Are both references the same object? True

========== FACADE DESIGN PATTERN ==========
Security alarm disarmed.
Lights turned on.
Air conditioner set to 24 degrees.
Relaxing music started.

Press Enter to exit...
```

## How to run
Open `Lab13_DesignPatterns.sln` in Visual Studio and press **F5** (or Ctrl + F5).
