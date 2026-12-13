using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public partial class PlayerHeat : MonoBehaviour
{
    private TemperatureUI temperatureUI;
    private float maxTemp = 100;
    private float currentTemp = 100;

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
        temperatureUI = FindAnyObjectByType<TemperatureUI>();
        if (temperatureUI == null) Debug.LogError("TemperatureUI not found in the scene. Please ensure it is present.");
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
            die.playerGrabbed(false);
        }

        temperatureUI?.SetTemperaturePercentage(currentTemp / maxTemp);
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
