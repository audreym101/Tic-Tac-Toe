using System;
using System.Linq;

public class RuleBasedAIStrategy : IAIStrategy
{
    private static readonly Random rng = new Random();

    public int GetAIMove(string[] board, string ai, string human)
    {
        for (int i = 0; i < board.Length; i++)
            if (board[i] == "") { board[i] = ai; if (CheckWinner(board, ai)) return i; board[i] = ""; }

        for (int i = 0; i < board.Length; i++)
            if (board[i] == "") { board[i] = human; if (CheckWinner(board, human)) return i; board[i] = ""; }

        var empty = board.Select((v, idx) => v == "" ? idx : -1).Where(idx => idx != -1).ToArray();
        return empty[rng.Next(0, empty.Length)];
    }

    private bool CheckWinner(string[] b, string p)
    {
        int[][] wins = { new[]{0,1,2}, new[]{3,4,5}, new[]{6,7,8}, new[]{0,3,6}, new[]{1,4,7}, new[]{2,5,8}, new[]{0,4,8}, new[]{2,4,6} };
        foreach (var w in wins)
            if (b[w[0]] == p && b[w[1]] == p && b[w[2]] == p) return true;
        return false;
    }
}
