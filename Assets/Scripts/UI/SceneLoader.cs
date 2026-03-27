using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    [Header("Scene Names — must match exactly in Build Settings")]
    public string humanVsHumanScene = "Game";
    public string humanVsAIScene = "GameAI";

    public void LoadGameScene()
    {
        string target = SettingsManager.gameMode == 1 ? humanVsAIScene : humanVsHumanScene;
        Debug.Log("Loading scene: " + target + " (gameMode=" + SettingsManager.gameMode + ")");
        StartCoroutine(LoadScene(target));
    }

    public void LoadSettingsScene() => StartCoroutine(LoadScene("Settings"));
    public void LoadMainMenu() => StartCoroutine(LoadScene("MainMenu"));

    private IEnumerator LoadScene(string sceneName)
    {
        yield return Resources.UnloadUnusedAssets();
        SceneManager.LoadScene(sceneName);
    }
}
