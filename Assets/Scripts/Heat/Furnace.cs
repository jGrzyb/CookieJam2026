using UnityEngine;

public class Furnace : MonoBehaviour
{
    [SerializeField]
    private HeatingRoom heatingRoom;
    [SerializeField]
    private LayerMask playerLayerMask;
    public GameObject lightView;
    [SerializeField] private NoiseMakerOneShot noiseMaker;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(WeaponHolder.instance);
        WeaponHolder.instance.onItemUsed.AddListener(TurnOnFurnace);
    }

    void TurnOnFurnace()
    {
        bool physicsOverlap = Physics2D.OverlapCircle(transform.position, 3f, playerLayerMask);
        Debug.Log("Furn");
        if (physicsOverlap && WeaponHolder.instance.holdingType == PickableItem.Type.WOOD)
        {
            Debug.Log("ON!!!!!!!!!!");
            heatingRoom.isOn = true;
            WeaponHolder.instance.holdingType = PickableItem.Type.NONE;
            WeaponHolder.instance.PlayFireSound();
            // TODO odpala dupny dźwięk ale niewidzialny + cutscenka
            noiseMaker.MakeNoise(transform.position);
            FurnaceSlide.instance.StartSlideAnimation();
            Debug.Log(heatingRoom.name);
            //Debug.Log(heatingRoom.transform.parent.name);
            if (lightView != null)
            {
                lightView.SetActive(true);

            }
        }
    }
}