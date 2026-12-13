using System.Collections.Generic;
// using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;


public class WeaponHolder : MonoBehaviour
{
    [SerializeField]
    Dictionary<PickableItem.Type, GameObject> itemPrefabs = new Dictionary<PickableItem.Type, GameObject>();
    

    
    public static WeaponHolder instance;

    public PickableItem.Type holdingType =  PickableItem.Type.NONE;
    
    public SpriteRenderer itemSprite;
    [SerializeField] private Sprite axeSprite;
    [SerializeField] private Sprite woodSprite;
    public InputAction equipAction;
    public InputAction attackAction;
    public PickableItem itemInProximity;

    [SerializeField] private LayerMask PickupLayers;
    
    public UnityEvent onItemUsed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        instance = this;
        equipAction = InputSystem.actions.FindAction("Interact");
        attackAction = InputSystem.actions.FindAction("Attack");
    }

    public void DropItem()
    {
        if(holdingType == PickableItem.Type.NONE)
            return;
        GameObject item = Instantiate(itemPrefabs[holdingType], LookAtMouse.instance.transform.position,
            LookAtMouse.instance.transform.rotation);
        Rigidbody2D rb = item.GetComponent<Rigidbody2D>();
        rb.AddForce(LookAtMouse.instance.transform.up * 5f, ForceMode2D.Impulse);
        holdingType = PickableItem.Type.NONE;
    }

    // Update is called once per frame
    void Update()
    {
        // Collider2D[] itemsInProximity = Physics2D.;
            
        if (attackAction.WasPressedThisFrame())
        {
            onItemUsed.Invoke();
        }
        if(equipAction.WasPressedThisFrame() && instance.holdingType == PickableItem.Type.NONE && instance.itemInProximity != null)
        {
            itemInProximity.PickUp();
        } else if (equipAction.WasPressedThisFrame())
        {
            DropItem();
            // copyOfHoldedItem = null;
        }
        switch (holdingType)
        {
            case PickableItem.Type.NONE:
                itemSprite.enabled = false;
                break;
            case PickableItem.Type.AXE:
                itemSprite.enabled = true;
                itemSprite.sprite = axeSprite;
                break;
            case PickableItem.Type.WOOD:
                itemSprite.enabled = true;
                itemSprite.sprite = woodSprite;
                break;
        }
    }
}
