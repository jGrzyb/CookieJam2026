using UnityEngine;

public class Furnace : IInteractable
{
    [SerializeField]
    private HeatingRoom heatingRoom;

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
