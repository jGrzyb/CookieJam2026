using UnityEngine;
using UnityEngine.UI;

public class DeathScreenUI : MonoBehaviour
{
    [SerializeField] private Image coughtImage;
    [SerializeField] private Image freezeImage;

    void Awake()
    {
        coughtImage.gameObject.SetActive(false);
        freezeImage.gameObject.SetActive(false);
    }

    public void ShowDeathScreen(bool isCaught)
    {
        coughtImage.gameObject.SetActive(isCaught);
        freezeImage.gameObject.SetActive(!isCaught);
    }
}
