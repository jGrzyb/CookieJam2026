using System;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class FurnaceSlide : MonoBehaviour
{
    [SerializeField] private GameObject animationSlide;
    [SerializeField] private Image img;
    [SerializeField] private Sprite[] sprites;
    public static FurnaceSlide instance;

    public void Start()
    {
        instance = this;
    }

    public void StartSlideAnimation()
    {
        StartCoroutine(animationCoroutine());
    }

    private IEnumerator animationCoroutine()
    {
        animationSlide.SetActive(true);
        Time.timeScale = 0f;
        img.sprite = sprites[0];
        yield return new WaitForSecondsRealtime(0.5f);
        img.sprite = sprites[1];
        yield return new WaitForSecondsRealtime(0.15f);
        img.sprite = sprites[2];
        yield return new WaitForSecondsRealtime(0.15f);
        img.sprite = sprites[3];
        yield return new WaitForSecondsRealtime(0.5f);
        Time.timeScale = 1f;
        animationSlide.SetActive(false);
        
    }
}
