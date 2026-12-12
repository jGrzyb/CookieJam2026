using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDie : MonoBehaviour
{
    public float DieTimer = 0.0f;
    public float MaxDieTime = 1.0f;
    public bool isDead=false;
    public GameObject body;
    public void die()
    {
        isDead = true;
        body.SetActive(true);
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
