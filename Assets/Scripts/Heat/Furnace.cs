using UnityEngine;

public class Furnace : MonoBehaviour
{
    [SerializeField]
    private HeatingRoom heatingRoom;
    [SerializeField]
    private LayerMask playerLayerMask;
    public GameObject lightView;
    // [SerializeField] private NoiseMakerOneShot noiseMaker;

    [SerializeField] protected float noiseRadius = 5f;
    private Collider2D[] noiseListeners = new Collider2D[16];
    private ContactFilter2D enemyContactFilter;

    protected virtual void Awake()
    {
        enemyContactFilter = new ContactFilter2D()
        {
            useLayerMask = true,
            layerMask = LayerMask.GetMask("Enemy")
        };
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log(WeaponHolder.instance);
        WeaponHolder.instance.onItemUsed.AddListener(TurnOnFurnace);
    }

    void Update()
    {
        // if (heatingRoom.isOn)
                    //        // {
                    //        //    
                    //        // }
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
            FurnaceSlide.instance.StartSlideAnimation();
            EnemyMovement[] allEnemyMovements = FindObjectsByType<EnemyMovement>();
            for (int i = 0; i < allEnemyMovements.Length; i++)
            {
                // if (noiseListeners[i].TryGetComponent(out EnemyMovement enemyMovement))
                // {
                //     enemyMovement.OnNoiseHeard(PlayerMovement.instance.transform.position);
                //     Debug.Log("Enemy " + enemyMovement.name + " heard the noise at position: " + PlayerMovement.instance.transform.position);
                // }
                if (allEnemyMovements[i].movement != EnemyMovement.MovementGoal.Random_plus_heat)
                {
                    allEnemyMovements[i].OnFireSeen(PlayerMovement.instance.transform.position);
                }
            }

            Debug.Log(heatingRoom.name);
            //Debug.Log(heatingRoom.transform.parent.name);
            if (lightView != null)
            {
                lightView.SetActive(true);

            }
        }
    }
}