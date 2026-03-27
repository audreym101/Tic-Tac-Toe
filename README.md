# Tic-Tac-Toe — Unity OOP Assignment

## How to Run
1. Open the project in Unity 2022+
2. Open `Assets/Scenes/MainMenu.unity`
3. Press Play
4. Navigate to Settings to choose game mode, then press Play to start
5. For builds: `File → Build Settings → select platform → Build`

---

## Scenes

| Scene | Purpose |
|---|---|
| MainMenu | Play / Settings / Quit buttons |
| Settings | Dropdown (mode), Slider (AI difficulty + brightness), Toggle (sound) |
| Game | Human vs Human — 3×3 grid, turn display, win/draw detection, reload |
| GameAI | Human vs AI — same grid, AI plays as O automatically |

---

## Class Structure

```
Assets/Scripts/
├── GameLogic/
│   ├── BoardState.cs            Pure C# — tracks cell values, win/draw detection
│   └── TurnManager.cs           Pure C# — tracks and switches current player
├── AI/
│   ├── IAIStrategy.cs           Interface — defines GetAIMove()
│   └── RuleBasedAIStrategy.cs   Implements win → block → random algorithm
└── UI/
    ├── GameManager.cs           MonoBehaviour — wires UI to BoardState/TurnManager
    ├── SettingsManager.cs       MonoBehaviour — dropdown, sliders, toggle, brightness
    ├── SceneLoader.cs           MonoBehaviour — handles scene transitions
    ├── PlatformUI.cs            MonoBehaviour — platform-specific UI (#if directives)
    └── PointerEnter.cs          MonoBehaviour — button hover scale effect

Assets/Tests/
└── BoardStateTests.cs           NUnit tests — board state, win/draw, AI blocking/winning
```

---

## AI Algorithm

The AI uses a **Rule-Based Strategy** implemented in `RuleBasedAIStrategy.cs`:

1. **Win check** — loop all empty cells, simulate placing AI symbol, check if that wins → take it immediately
2. **Block check** — loop all empty cells, simulate placing human symbol, check if that wins → block it
3. **Random fallback** — if no win or block found, pick a random empty cell
4. **Delay** — AI waits 0.8 seconds before moving to feel natural

This follows the **Strategy Pattern** via `IAIStrategy`, meaning a different AI (e.g. Minimax) can be swapped in without changing `GameManager`.

---

## Design Patterns Used

- **Strategy Pattern** — `IAIStrategy` / `RuleBasedAIStrategy` for swappable AI
- **Observer-like** — `GameManager` reads from pure logic classes and updates UI, keeping logic and visuals separate
- **Singleton** — `SettingsManager` persists across scenes using `DontDestroyOnLoad`

---

## Settings

| Control | Type | Effect |
|---|---|---|
| Game Mode | Dropdown | Human vs Human / Human vs AI |
| AI Difficulty | Slider (0-2) | Easy / Medium / Hard |
| Sound | Toggle | On / Off |
| Brightness | Slider (10%-100%) | Darkens background overlay |

---

## Platform Differences

- **WebGL** — Quit button hidden (`#if UNITY_WEBGL`)
- **Android** — Mobile hint text shown (`#if UNITY_ANDROID`)
- **Android/iOS** — `Screen.brightness` used for brightness control
- **PC/WebGL** — Black overlay alpha used for brightness control

---

## OOP Principles Applied

- **Separation of concerns** — `BoardState` and `TurnManager` are pure C# with no Unity dependency
- **Interface segregation** — `IAIStrategy` defines a single method contract
- **Single responsibility** — each class has one clear purpose
- **Open/closed** — new AI strategies can be added without modifying `GameManager`

---

## NUnit Tests

Located in `Assets/Tests/BoardStateTests.cs`:

- `Test_BoardState_IsEmpty_OnReset`
- `Test_BoardState_IsFull_WhenAllCellsSet`
- `Test_BoardState_IsNotFull_WhenOneCellEmpty`
- `Test_WinDetection_TopRow`
- `Test_WinDetection_MiddleColumn`
- `Test_WinDetection_DiagonalTopLeftToBottomRight`
- `Test_NoWinner_OnEmptyBoard`
- `Test_Draw_WhenBoardFullNoWinner`
- `Test_AI_TakesWinningMove`
- `Test_AI_BlocksImmediateWin`
- `Test_AI_PrefersWinOverBlock`
- `Test_AI_PicksEmptyCell_WhenNoWinOrBlock`

Run via: `Window → General → Test Runner → EditMode → Run All`
