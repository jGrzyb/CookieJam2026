using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHeat : MonoBehaviour
{
    [SerializeField]
    Slider heatSlider;
    private float maxTemp = 100;
    public float currentTemp = 100;

    private float snowDeltaTemp = -10f;
    [SerializeField] private float defaultDeltaTemp = -1f;
    private float deltaTemp = -1f; // O ile się będzie zmieniać temperatura na sekundę
    public static PlayerHeat instance;
    private PlayerDie die;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;
        die = GetComponentInChildren<PlayerDie>();
    }
    public bool IsHeated()
    {
        return deltaTemp > 0;
    }

    // Update is called once per frame
    void Update()
    {
        currentTemp += deltaTemp * Time.deltaTime;
        currentTemp = Mathf.Clamp(currentTemp, 0, maxTemp);
        if (currentTemp <= 0)
        {
            die.playerGrabbed();
        }

        heatSlider.value = currentTemp;
    }
    
    public void SetDefaultDeltaTemp()
    {
        deltaTemp = defaultDeltaTemp;
    }
    
    public void SetSnowDeltaTemp()
    {
        deltaTemp = snowDeltaTemp;
    }

    public void SetSpeedDeltaTemp(float newDeltaTemp)
    {
        deltaTemp = newDeltaTemp;
    }
    
    
    
    
}
