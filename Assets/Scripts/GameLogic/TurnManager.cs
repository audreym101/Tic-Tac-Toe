/// <summary>
/// Pure C# turn manager — no Unity dependency.
/// Tracks whose turn it is and switches between players.
/// </summary>
public class TurnManager
{
    public string CurrentPlayer { get; private set; } = "X";

    public void SwitchTurn() =>
        CurrentPlayer = CurrentPlayer == "X" ? "O" : "X";

    public void Reset() => CurrentPlayer = "X";
}
