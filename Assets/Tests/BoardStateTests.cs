using NUnit.Framework;

public class BoardStateTests
{
    // ── BoardState ──────────────────────────────────────────────

    [Test]
    public void Test_BoardState_IsEmpty_OnReset()
    {
        var board = new BoardState();
        board.Reset();
        for (int i = 0; i < BoardState.Size; i++)
            Assert.IsTrue(board.IsCellEmpty(i));
    }

    [Test]
    public void Test_BoardState_IsFull_WhenAllCellsSet()
    {
        var board = new BoardState();
        for (int i = 0; i < BoardState.Size; i++)
            board.SetCell(i, i % 2 == 0 ? "X" : "O");
        Assert.IsTrue(board.IsFull());
    }

    [Test]
    public void Test_BoardState_IsNotFull_WhenOneCellEmpty()
    {
        var board = new BoardState();
        for (int i = 0; i < BoardState.Size - 1; i++)
            board.SetCell(i, "X");
        Assert.IsFalse(board.IsFull());
    }

    // ── Win Detection ───────────────────────────────────────────

    [Test]
    public void Test_WinDetection_TopRow()
    {
        var board = new BoardState();
        board.SetCell(0, "X"); board.SetCell(1, "X"); board.SetCell(2, "X");
        Assert.AreNotEqual(-1, board.GetWinPatternIndex());
    }

    [Test]
    public void Test_WinDetection_MiddleColumn()
    {
        var board = new BoardState();
        board.SetCell(1, "O"); board.SetCell(4, "O"); board.SetCell(7, "O");
        Assert.AreNotEqual(-1, board.GetWinPatternIndex());
    }

    [Test]
    public void Test_WinDetection_DiagonalTopLeftToBottomRight()
    {
        var board = new BoardState();
        board.SetCell(0, "X"); board.SetCell(4, "X"); board.SetCell(8, "X");
        Assert.AreNotEqual(-1, board.GetWinPatternIndex());
    }

    [Test]
    public void Test_NoWinner_OnEmptyBoard()
    {
        var board = new BoardState();
        board.Reset();
        Assert.AreEqual(-1, board.GetWinPatternIndex());
    }

    [Test]
    public void Test_Draw_WhenBoardFullNoWinner()
    {
        var board = new BoardState();
        // X O X / O X O / O X O — no winner, full board
        string[] moves = { "X","O","X","O","X","O","O","X","O" };
        for (int i = 0; i < moves.Length; i++) board.SetCell(i, moves[i]);
        Assert.AreEqual(-1, board.GetWinPatternIndex());
        Assert.IsTrue(board.IsFull());
    }

    // ── AI Strategy ─────────────────────────────────────────────

    [Test]
    public void Test_AI_TakesWinningMove()
    {
        // AI (O) can win at index 2
        var ai = new RuleBasedAIStrategy();
        string[] board = { "O","O","","X","X","","","","" };
        int move = ai.GetAIMove(board, "O", "X");
        Assert.AreEqual(2, move);
    }

    [Test]
    public void Test_AI_BlocksImmediateWin()
    {
        // Human (X) would win at index 2 — AI must block
        var ai = new RuleBasedAIStrategy();
        string[] board = { "X","X","","O","","","","","" };
        int move = ai.GetAIMove(board, "O", "X");
        Assert.AreEqual(2, move);
    }

    [Test]
    public void Test_AI_PrefersWinOverBlock()
    {
        // AI can win at 6, human threatens at 2 — AI should win
        var ai = new RuleBasedAIStrategy();
        string[] board = { "X","X","","","","","O","O","" };
        int move = ai.GetAIMove(board, "O", "X");
        Assert.AreEqual(8, move);
    }

    [Test]
    public void Test_AI_PicksEmptyCell_WhenNoWinOrBlock()
    {
        var ai = new RuleBasedAIStrategy();
        string[] board = { "X","O","","","","","","","" };
        int move = ai.GetAIMove(board, "O", "X");
        Assert.IsTrue(board[move] == "");
    }
}
