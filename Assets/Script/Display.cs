using UnityEngine;
using UnityEngine.UI;

public class RPSDisplay : MonoBehaviour
{
    public Image targetImage;
    public Sprite[] choices;          
    public Sprite questionMarkSprite;

    public void ShowChoice(int index)
    {
        if (index == -1 && questionMarkSprite != null)
        {
            targetImage.sprite = questionMarkSprite;
            return;
        }

        if (index >= 0 && index < choices.Length)
            targetImage.sprite = choices[index];
    }
}