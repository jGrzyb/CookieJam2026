using UnityEngine;
using UnityEngine.UI;

public class TutorialUI : MonoBehaviour
{
    public void GoToLevel()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("level3");
    }
}
