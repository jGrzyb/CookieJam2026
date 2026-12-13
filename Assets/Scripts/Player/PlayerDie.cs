using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDie : MonoBehaviour
{
    public float DieTimer = 0.0f;
    public float MaxDieTime = 2.0f;
    public bool isDead=false;
    public GameObject body;
    public static PlayerDie instance;
    [SerializeField] private GameObject playerVisuals;
    public void Start()
    {
        instance = this;
    }
    public void playerGrabbed()
    {
        if (isDead)
            return;
        isDead = true;
        Instantiate(body, transform.position, LookAtMouse.instance.transform.rotation);
        PlayerMovement.instance.isEnabledToMove = false;
        playerVisuals.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead)
        {
            DieTimer += Time.deltaTime;
            if(DieTimer > MaxDieTime )
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }   
    }
}