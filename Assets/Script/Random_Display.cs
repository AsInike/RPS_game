using UnityEngine;

public class RPSBot : MonoBehaviour
{
    public RPSDisplay botDisplay;

    public int GenerateRandomChoice()
    {
        int botIndex = Random.Range(0, 3); 
        if (botDisplay != null)
        {
            botDisplay.ShowChoice(botIndex);
            Debug.Log("Bot chose: " + botIndex);
        }
        else
        {
            Debug.LogError("botDisplay is null!");
        }
        return botIndex;
    }
}
