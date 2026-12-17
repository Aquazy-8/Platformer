using UnityEngine;

public class NextLevel : MonoBehaviour
{
    public string nextLevelName;
    public int nextlevelValue; 

    public void LoadNextLevel()
    {
        PlayerPrefs.SetInt("levelreached", nextlevelValue);
        UnityEngine.SceneManagement.SceneManager.LoadScene(nextLevelName);
        Time.timeScale = 1;
    }
}
