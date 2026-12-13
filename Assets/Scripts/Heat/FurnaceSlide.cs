using System;
using UnityEngine;
using System.Collections;

public class FurnaceSlide : MonoBehaviour
{
    [SerializeField] private GameObject animationSlide;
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
        yield return new WaitForSecondsRealtime(2f);
        Time.timeScale = 1f;
        animationSlide.SetActive(false);
        
    }
}
