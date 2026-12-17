using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject startMenu;
    public GameObject levelSelect;
    public void startGame(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    public void gotolevelselect()
    {
        startMenu.SetActive(false);
        levelSelect.SetActive(true);
    }

    public void Quitgame()
    {
        Application.Quit();
    }
}
