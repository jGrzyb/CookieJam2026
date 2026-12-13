using UnityEngine;

public class CutScene : MonoBehaviour
{
    public void LoadLevel()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Tutorial");
    }
}
