using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Unity UI controller — delegates all game logic to BoardState and TurnManager.
/// Follows Observer-like pattern: logic classes hold state, this class updates visuals.
/// </summary>
public class GameManager : MonoBehaviour
{
    public TMP_Text titleText;
    public TMP_Text modeLabel;     // Shows "Human vs Human" or "Human vs AI"
    public Button[] cellButtons;   // 9 cell buttons
    public Image[] strikeLines;    // 8 strike images (one per win pattern)
    public Button reloadButton;

    private readonly BoardState board = new BoardState();
    private readonly TurnManager turns = new TurnManager();
    private readonly IAIStrategy ai = new RuleBasedAIStrategy();

    void Start() => InitializeGame();

    void InitializeGame()
    {
        board.Reset();
        turns.Reset();

        if (titleText != null)
            titleText.text = "Player X's Turn";
        if (modeLabel != null)
            modeLabel.text = SettingsManager.gameMode == 1 ? "Human vs AI" : "Human vs Human";

        if (cellButtons != null)
            for (int i = 0; i < cellButtons.Length; i++)
            {
                int index = i;
                cellButtons[i].GetComponentInChildren<TMP_Text>().text = "";
                cellButtons[i].interactable = true;
                cellButtons[i].onClick.RemoveAllListeners();
                cellButtons[i].onClick.AddListener(() => OnCellClicked(index));
            }

        if (strikeLines != null)
            foreach (var strike in strikeLines)
                strike.gameObject.SetActive(false);

        if (reloadButton != null)
        {
            reloadButton.onClick.RemoveAllListeners();
            reloadButton.onClick.AddListener(InitializeGame);
        }
    }

    void OnCellClicked(int index)
    {
        if (!board.IsCellEmpty(index)) return;

        board.SetCell(index, turns.CurrentPlayer);
        cellButtons[index].GetComponentInChildren<TMP_Text>().text = turns.CurrentPlayer;
        cellButtons[index].interactable = false;

        int winIndex = board.GetWinPatternIndex();
        if (winIndex != -1)
        {
            titleText.text = "Player " + turns.CurrentPlayer + " Wins!";
            if (winIndex < strikeLines.Length)
                strikeLines[winIndex].gameObject.SetActive(true);
            DisableAllCells();
        }
        else if (board.IsFull())
        {
            titleText.text = "Draw!";
        }
        else
        {
            turns.SwitchTurn();
            titleText.text = "Player " + turns.CurrentPlayer + "'s Turn";

            // AI takes over when Human vs AI mode and it's O's turn
            if (SettingsManager.gameMode == 1 && turns.CurrentPlayer == "O")
                StartCoroutine(AIMove());
        }
    }

    IEnumerator AIMove()
    {
        DisableAllCells();
        titleText.text = "AI is thinking...";
        yield return new WaitForSeconds(0.8f);
        OnCellClicked(ai.GetAIMove(board.GetSnapshot(), "O", "X"));
        if (!board.HasWinner() && !board.IsFull())
            EnableAllCells();
    }

    void EnableAllCells()
    {
        for (int i = 0; i < cellButtons.Length; i++)
            if (board.IsCellEmpty(i))
                cellButtons[i].interactable = true;
    }

    void DisableAllCells()
    {
        foreach (var btn in cellButtons)
            btn.interactable = false;
    }
}
