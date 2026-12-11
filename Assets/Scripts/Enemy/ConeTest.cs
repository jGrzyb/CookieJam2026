using System.Collections;
using UnityEngine;

public class ConeTest : MonoBehaviour
{
    [SerializeField] private ConeVision coneVision;

    void Start()
    {
        // coneVision.onPlayerEntered.AddListener(OnPlayerEntered);
        StartCoroutine(ConeTestCoroutine());
    }

    private IEnumerator ConeTestCoroutine()
    {
        while(true)
        {
            Vector2 direction = Random.onUnitCircle.normalized;
            coneVision.SetDirection(direction);
            yield return new WaitForSeconds(1f);
        }
    }

    private void OnPlayerEntered(GameObject player)
    {
        Debug.Log("Player entered: " + player.transform.position);
    }

    private void OnPlayerExited(GameObject player)
    {
        Debug.Log("Player exited: " + player.transform.position);
    }
}
