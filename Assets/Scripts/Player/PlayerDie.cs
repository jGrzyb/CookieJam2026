using System.Collections;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

[AutoStaticsCleanup]
public partial class PlayerDie : MonoBehaviour
{
    public float DieTimer = 0.0f;
    public float MaxDieTime = 5.0f;
    public bool isDead=false;
    public GameObject body;
    public static PlayerDie instance;
    [SerializeField] private GameObject playerVisuals;
    [SerializeField] private AudioSource deathSound;
    public void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

    }
    public void playerGrabbed(bool isCaught)
    {
        if (isDead)
            return;
        isDead = true;
        Instantiate(body, transform.position, LookAtMouse.instance.transform.rotation);
        PlayerMovement.instance.isEnabledToMove = false;
        playerVisuals.SetActive(false);
        deathSound.Play();
        Debug.Log("StartSound");
        StartCoroutine(ShowDeathScreenCoroutine(isCaught));
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead)
        {
            DieTimer += Time.deltaTime;
            if(DieTimer > MaxDieTime )
            {
                Debug.Log("EndSound");
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }   
    }

    public IEnumerator ShowDeathScreenCoroutine(bool isCaught)
    {
        yield return new WaitForSeconds(1f);
        DeathScreenUI deathScreenUI = FindAnyObjectByType<DeathScreenUI>();
        if (deathScreenUI != null)
        {
            deathScreenUI.ShowDeathScreen(isCaught);
        }
        else
        {
            Debug.LogError("DeathScreenUI not found in the scene. Please ensure it is present.");
        }

        yield return new WaitForSeconds(2);
    }
}