/// <summary>
/// Pure C# board logic — no Unity dependency.
/// Tracks cell values and exposes win/draw detection.
/// </summary>
public class BoardState
{
    public const int Size = 9;
    private readonly string[] cells = new string[Size];

    private static readonly int[][] WinPatterns =
    {
        new[]{0,1,2}, new[]{3,4,5}, new[]{6,7,8}, // rows
        new[]{0,3,6}, new[]{1,4,7}, new[]{2,5,8}, // columns
        new[]{0,4,8}, new[]{2,4,6}                 // diagonals
    };

    public string GetCell(int index) => cells[index];

    public void SetCell(int index, string symbol) => cells[index] = symbol;

    public bool IsCellEmpty(int index) => string.IsNullOrEmpty(cells[index]);

    public void Reset()
    {
        for (int i = 0; i < Size; i++) cells[i] = "";
    }

    /// <summary>Returns the winning pattern index (0-7), or -1 if no winner.</summary>
    public int GetWinPatternIndex()
    {
        for (int i = 0; i < WinPatterns.Length; i++)
        {
            var w = WinPatterns[i];
            if (!string.IsNullOrEmpty(cells[w[0]]) &&
                cells[w[0]] == cells[w[1]] && cells[w[1]] == cells[w[2]])
                return i;
        }
        return -1;
    }

    public bool HasWinner() => GetWinPatternIndex() != -1;

    public bool IsFull()
    {
        foreach (var c in cells)
            if (string.IsNullOrEmpty(c)) return false;
        return true;
    }

    public string[] GetSnapshot() => (string[])cells.Clone();
}
