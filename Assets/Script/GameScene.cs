using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class NextSceneOnClick : MonoBehaviour
{
    [Header("Scene Settings")]
    public string nextSceneName = "GameScene";
    public float delayBeforeLoad = 0f;
    public void LoadNextScene()
    {
        StartCoroutine(LoadSceneWithDelay());
    }

    private IEnumerator LoadSceneWithDelay()
    {
        yield return new WaitForSeconds(delayBeforeLoad);
        SceneManager.LoadScene(nextSceneName);
    }
}