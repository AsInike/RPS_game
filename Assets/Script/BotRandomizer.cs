using UnityEngine;

public class BotRandomizer : MonoBehaviour
{
    public RPSDisplay botDisplay;   
    public Sprite[] choices;        // Same 3 sprites: Rock, Paper, Scissors

    // This will be called from the buttons' OnClick()
    public void RandomizeBot()
    {
        if (botDisplay == null || choices.Length == 0) return;

        int randomIndex = Random.Range(0, 3);
        botDisplay.ShowChoice(randomIndex);

        Debug.Log("Bot randomly chose: " + randomIndex);
    }
}