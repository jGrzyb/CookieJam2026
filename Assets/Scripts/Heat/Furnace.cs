using UnityEngine;

public class Furnace : IInteractable
{
    [SerializeField]
    private HeatingRoom heatingRoom;
    public GameObject lightView;

    protected override void Interact()
    {
        if (WeaponHolder.instance.holdingType == PickableItem.Type.WOOD)
        {
            heatingRoom.isOn = true;
            WeaponHolder.instance.holdingType = PickableItem.Type.NONE;
            // TODO odpala dupny dźwięk ale niewidzialny + cutscenka
        }
    }
}
