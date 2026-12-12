using UnityEngine;

public class Furnace : IInteractable
{
    [SerializeField]
    private HeatingRoom heatingRoom;
    public GameObject lightView;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(WeaponHolder.instance);
        WeaponHolder.instance.onItemUsed.AddListener(TurnOnFurnace);
    }

    protected override void Interact()
    {
        bool physicsOverlap = Physics2D.OverlapCircle(transform.position, 3f, playerLayerMask);
        Debug.Log("Furn");
        if (physicsOverlap && WeaponHolder.instance.holdingType == PickableItem.Type.WOOD)
        {
            Debug.Log("ON!!!!!!!!!!");
            heatingRoom.isOn = true;
            WeaponHolder.instance.holdingType = PickableItem.Type.NONE;
            // TODO odpala dupny dźwięk ale niewidzialny + cutscenka
            Debug.Log(heatingRoom.name);
            //Debug.Log(heatingRoom.transform.parent.name);
            if (lightView != null)
            {
                lightView.SetActive(true);

            }
        }
    }
}
