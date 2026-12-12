using System;
using UnityEngine;

public class HeatingRoom : MonoBehaviour
{
    [SerializeField]
    private float heatingTemp = 1;
    [SerializeField]
    private float maxHeatingTemp = 10;
    [SerializeField]
    private float radius = 5;
    [SerializeField]
    Transform furnacePosition;
    bool isPlayerInRoom = false;

    public bool isOn = false;
    SpriteRenderer spriteRenderer;
    // float entryDistance = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(!isOn)
            return;
            
        if (isPlayerInRoom)
        {
            float currentDistance = Vector2.Distance(PlayerMovement.instance.transform.position, furnacePosition.position);
            float distanceFactor  = radius / currentDistance;
            float adjustedHeatingTemp = Mathf.Clamp(heatingTemp * distanceFactor, 0, maxHeatingTemp);
            // Debug.Log("Current Distance: " + currentDistance + ", Distance Factor: " + distanceFactor + ", Adjusted Heating Temp: " + adjustedHeatingTemp);
            
            PlayerHeat.instance.SetSpeedDeltaTemp(adjustedHeatingTemp);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
                // entryDistance = Vector2.Distance(other.transform.position, furnacePosition.position);
                isPlayerInRoom = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
                isPlayerInRoom = false;
                PlayerHeat.instance.SetDefaultDeltaTemp();
        }
    }
}
