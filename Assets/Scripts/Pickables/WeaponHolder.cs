using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponHolder : MonoBehaviour
{
    
    public static WeaponHolder instance;

    public PickableItem.Type holdingType =  PickableItem.Type.NONE;
    
    public SpriteRenderer itemSprite;
    [SerializeField] private Sprite axeSprite;
    [SerializeField] private Sprite woodSprite;
    public InputAction equipAction;
    public PickableItem itmeInProximity;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        instance = this;
        equipAction = InputSystem.actions.FindAction("Interact");
    }

    // Update is called once per frame
    void Update()
    {
        if(equipAction.WasPressedThisFrame() && instance.holdingType == PickableItem.Type.NONE && instance.itmeInProximity != null)
        {
            instance.itmeInProximity.PickUp();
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
