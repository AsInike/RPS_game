using UnityEngine;

public class RPSButtonHandler : MonoBehaviour
{
    public int playerIndex;            
    public RPSDisplay playerDisplay;   
    public RPSBot bot;                

    public void OnClick()
    {
        if (playerDisplay != null)
        {
            playerDisplay.ShowChoice(playerIndex);
            Debug.Log("Player chose: " + playerIndex);
        }

        if (bot != null)
        {
            bot.GenerateRandomChoice();
        }
    }
}
