using UnityEngine;
using UnityEngine.UI;

public class TemperatureUI : MonoBehaviour
{
    [SerializeField] private Slider heatSlider;
    [SerializeField] private Image heatFillImage;
    [SerializeField] Sprite hotSprite;
    [SerializeField] Sprite coldSprite;

    private int widthInPixels;
    private float currentTemperature;

    void Start()
    {
        widthInPixels = (int)heatSlider.GetComponent<RectTransform>().rect.width;
    }

    public void SetTemperaturePercentage(float temperaturePercentage)
    {
        float newTemperature = Mathf.Clamp01(temperaturePercentage);
        heatFillImage.sprite = newTemperature >= currentTemperature ? hotSprite : coldSprite;
        
        currentTemperature = newTemperature;
        float quantizedTemperature = Mathf.Floor(currentTemperature * widthInPixels) / widthInPixels;
        heatSlider.value = quantizedTemperature;
    }
}
