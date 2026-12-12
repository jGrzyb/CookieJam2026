using UnityEngine;

public class Furnace : MonoBehaviour
{
    [SerializeField]
    private HeatingRoom heatingRoom;
    [SerializeField]
    private LayerMask playerLayerMask;
    public GameObject lightView;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        WeaponHolder.instance.onItemUsed.AddListener(TurnOnFurnace);
    }

    void TurnOnFurnace()
    {
        bool physicsOverlap = Physics2D.OverlapCircle(transform.position, 3f, playerLayerMask);
        if (physicsOverlap && WeaponHolder.instance.holdingType == PickableItem.Type.WOOD)
        {
            heatingRoom.isOn = true;
            WeaponHolder.instance.holdingType = PickableItem.Type.NONE;
            // TODO odpala dupny dźwięk ale niewidzialny + cutscenka
            if (lightView != null)
            {
                lightView.SetActive(true);
            }
        }
    }
}
