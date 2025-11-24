using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class RPSMasterLogic : MonoBehaviour
{
    [Header("Score & Result Texts")]
public TextMeshProUGUI playerScoreText;
public TextMeshProUGUI computerScoreText;
public TextMeshProUGUI resultText;
    [Header("Displays")]
public RPSDisplay playerDisplay;
public RPSDisplay computerDisplay;
    [Header("Popup - Drag These")]
public GameObject endGamePopup;
public TextMeshProUGUI popupMessage;
public TextMeshProUGUI finalWinner;
private int playerWins = 0;
private int computerWins = 0;
private const int WINNING_SCORE = 3;
    // Colors you wanted
private readonly Color playerWinColor = new Color(0.655f, 0.910f, 0.373f);
private readonly Color computerWinColor = new Color(1f, 0.420f, 0.420f);
private void Start()
    {
playerScoreText.text = "0";
computerScoreText.text = "0";
resultText.text = "";
    }
public void OnPlayerChoice(int playerChoice)
    {
int computerChoice = Random.Range(0, 3);
playerDisplay.ShowChoice(playerChoice);
computerDisplay.ShowChoice(computerChoice);
string result = GetResult(playerChoice, computerChoice);
resultText.text = result;
if (result == "You Win!") playerWins++;
else if (result == "You Lose!") computerWins++;
playerScoreText.text = playerWins.ToString();
computerScoreText.text = computerWins.ToString();
if (playerWins >= WINNING_SCORE || computerWins >= WINNING_SCORE)
Invoke(nameof(ShowPopup), 1.5f);
else
Invoke(nameof(ResetRound), 2f);
    }
private string GetResult(int p, int c)
    {
if (p == c) return "Tie!";
if ((p == 0 && c == 2) || (p == 1 && c == 0) || (p == 2 && c == 1))
return "You Win!";
return "You Lose!";
    }
private void ResetRound()
    {
playerDisplay.ShowChoice(-1);
computerDisplay.ShowChoice(-1);
resultText.text = "";
    }
private void ShowPopup()
    {
resultText.text = "";
if (playerWins >= WINNING_SCORE)
        {
popupMessage.text = "DAMN BRO YOU GOT LUCKY THIS TIME !";
popupMessage.color = playerWinColor;
finalWinner.text = "PLAYER is the winner";
finalWinner.color = playerWinColor;
        }
else
        {
popupMessage.text = "YOU SUCK AT THIS GAME!";
popupMessage.color = computerWinColor;
finalWinner.text = "Go touch some grass";
finalWinner.color = computerWinColor;
        }
endGamePopup.SetActive(true);
    }
public void RestartGame()
    {
SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
public void GoHome()
    {
SceneManager.LoadScene("Home");
    }
}
