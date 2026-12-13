using System;
using UnityEngine;

public class PickableItem : MonoBehaviour
{
    public enum Type
    {
        NONE,
        AXE,
        WOOD
    }
    public Type itemType;
    public GameObject prefab;
    


    public void PickUp()
    {

        WeaponHolder.instance.holdingType = itemType;
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //Debug.Log(other.name);
        if (other.CompareTag("Player"))
        {
            WeaponHolder.instance.itemInProximity = this;
        }
    }
    
    private void OnTriggerStay2D(Collider2D other)
    {
        // Debug.Log(other.name);
        if (other.CompareTag("Player") && WeaponHolder.instance.itemInProximity == null)
        {
            WeaponHolder.instance.itemInProximity = this;
        }
    }
    
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            WeaponHolder.instance.itemInProximity = null;
        }
    }
}
