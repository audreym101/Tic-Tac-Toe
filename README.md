# Tic-Tac-Toe — Unity OOP Assignment

## How to Run
1. Open the project in Unity 2022+
2. Open `Assets/Scenes/MainMenu.unity`
3. Press Play — navigate to Settings to choose mode, then Play to start the game
4. For builds: File → Build Settings → select platform → Build

---

## Class Structure

```
Assets/Scripts/
├── GameLogic/
│   ├── BoardState.cs       Pure C# — tracks cell values, win/draw detection
│   └── TurnManager.cs      Pure C# — tracks and switches current player
├── AI/
│   ├── IAIStrategy.cs      Interface — defines GetAIMove()
│   └── RuleBasedAIStrategy.cs  Implements win → block → random algorithm
└── UI/
    ├── GameManager.cs      MonoBehaviour — wires UI to BoardState/TurnManager
    ├── SettingsManager.cs  MonoBehaviour — dropdown, slider, toggle settings
    ├── SceneLoader.cs      MonoBehaviour — handles scene transitions
    ├── PlatformUI.cs       MonoBehaviour — platform-specific UI (#if directives)
    └── PointerEnter.cs     MonoBehaviour — button hover scale effect
```

---

## AI Algorithm

The AI uses a **Rule-Based Strategy** implemented in `RuleBasedAIStrategy.cs`:

1. **Win check** — loop all empty cells, simulate placing AI symbol, check if that wins → take it immediately
2. **Block check** — loop all empty cells, simulate placing human symbol, check if that wins → block it
3. **Random fallback** — if no win or block found, pick a random empty cell

This follows the **Strategy Pattern** via `IAIStrategy`, meaning a different AI (e.g. Minimax) can be swapped in without changing `GameManager`.

---

## Design Patterns Used

- **Strategy Pattern** — `IAIStrategy` / `RuleBasedAIStrategy` for swappable AI
- **Observer-like** — `GameManager` reads from pure logic classes and updates UI, keeping logic and visuals separate

---

## Platform Differences

- **WebGL** — Quit button hidden (`#if UNITY_WEBGL`)
- **Android** — Mobile hint text shown (`#if UNITY_ANDROID`)

---

## Scenes

| Scene | Purpose |
|---|---|
| MainMenu | Play / Settings / Quit buttons |
| Settings | Dropdown (mode), Slider (AI difficulty), Toggle (sound) |
| Game | 3×3 grid, turn display, win/draw detection, reload |
