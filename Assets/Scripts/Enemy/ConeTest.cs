using System.Collections;
using UnityEngine;

public class ConeTest : MonoBehaviour
{
    [SerializeField] private ConeVision coneVision;

    void Start()
    {
        coneVision.onPlayerDetected.AddListener(OnPlayerDetected);
        StartCoroutine(ConeTestCoroutine());
    }

    private IEnumerator ConeTestCoroutine()
    {
        while(true)
        {
            Vector2 direction = Random.onUnitCircle.normalized;
            coneVision.setDirection(direction);
            yield return new WaitForSeconds(1f);
        }
    }

    private void OnPlayerDetected(GameObject player)
    {
        Debug.Log("Player detected: " + player.transform.position);
    }
}
