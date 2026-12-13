using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Animator fadeAnimator;

    private void Awake()
    {
        fadeAnimator = GetComponent<Animator>();
        startButton.onClick.AddListener(StartGame);
        quitButton.onClick.AddListener(QuitGame);
    }

    private void StartGame()
    {
        fadeAnimator.SetTrigger("FadeOut");
    }

    private void QuitGame()
    {
        Application.Quit();
    }

    private void OnFadeComplete()
    {
        SceneManager.LoadScene("CutScene");
    }
}
