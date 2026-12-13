using System.Collections.Generic;
// using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using System.Collections;
using Unity.Scripting.LifecycleManagement;

[AutoStaticsCleanup]
public partial class WeaponHolder : MonoBehaviour
{
    [SerializeField]
    Dictionary<PickableItem.Type, GameObject> itemPrefabs = new Dictionary<PickableItem.Type, GameObject>();
    

    
    public static WeaponHolder instance;

    public PickableItem.Type holdingType =  PickableItem.Type.NONE;
    
    public SpriteRenderer itemSprite;
    [SerializeField] private Sprite axeSprite;
    [SerializeField] private Sprite woodSprite;
    [SerializeField] private Sprite[] axeSwingSprites;
    public InputAction equipAction;
    public InputAction attackAction;
    public PickableItem itemInProximity;
    public bool isSwinging = false;

    [SerializeField] private LayerMask PickupLayers;
    
    public UnityEvent onItemUsed;
    [SerializeField] private AudioSource pickupSound;
    [SerializeField] private AudioSource axeSound;
    [SerializeField] private AudioSource fireSound;

    [SerializeField] private GameObject axeKillHitbox;
    [SerializeField] private float useCooldown = 1f;
    private float timer = 1f;
    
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
    
    public void DropItem(float force)
    {
        if(holdingType == PickableItem.Type.NONE)
            return;
        GameObject item = Instantiate(itemPrefabs[holdingType], LookAtMouse.instance.transform.position,
            LookAtMouse.instance.transform.rotation);
        Rigidbody2D rb = item.GetComponent<Rigidbody2D>();
        rb.AddForce(LookAtMouse.instance.transform.up * force, ForceMode2D.Impulse);
        holdingType = PickableItem.Type.NONE;
    }

    private IEnumerator swingCoroutine()
    {
        if (holdingType == PickableItem.Type.AXE)
        {
            timer = 0;
            isSwinging = true;
            PlayAxeSound();
            for(int i = 0; i < axeSwingSprites.Length; i++)
            {
                itemSprite.sprite = axeSwingSprites[i];
                yield return new WaitForSeconds(0.15f);
            }
            isSwinging = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Collider2D[] itemsInProximity = Physics2D.;
        axeKillHitbox.SetActive(isSwinging);
        timer += Time.deltaTime;
        if (attackAction.WasPressedThisFrame() && timer > useCooldown && !PlayerMovement.instance.isDodging)
        {
            onItemUsed.Invoke();
            StartCoroutine(swingCoroutine());
        }
        if(equipAction.WasPressedThisFrame() && instance.holdingType == PickableItem.Type.NONE && instance.itemInProximity != null)
        {
            itemInProximity.PickUp();
            if (!pickupSound.isPlaying) pickupSound.Play();
        } else if (equipAction.WasPressedThisFrame())
        {
            DropItem();
            // copyOfHoldedItem = null;
        }
        if(isSwinging) return;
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

    public void PlayAxeSound()
    {
        axeSound.Play();   
    }
        
    public void PlayFireSound()
    {
        fireSound.Play();
    } 
}
