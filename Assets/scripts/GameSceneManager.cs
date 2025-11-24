using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour{
    public void LoadWelcomeScene()
    {
        SceneManager.LoadScene("WelcomeScene");
    }

    public void LoadMainGameScene()
    {
        SceneManager.LoadScene("homeScene");
    }

    public void LoadGameOverScene()
    {
        SceneManager.LoadScene("gameOver");
    }

    public void LoadGameWinScene()
    {
        SceneManager.LoadScene("gameWin");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
