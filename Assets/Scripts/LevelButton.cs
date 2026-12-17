using UnityEngine;
using UnityEngine.UI;
public class LevelButton : MonoBehaviour
{
    public int level;
    void Start()
    {
        Button button = GetComponent<Button>();
        if (PlayerPrefs.GetInt("levelreached") < level)
        {
            button.interactable = false;
        }
    }
}
