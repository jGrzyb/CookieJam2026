using System;
using UnityEngine;

public class EnemyGrab : MonoBehaviour
{

    [SerializeField] private Animator anim;
    [SerializeField] private EnemyMovement enemyMovement;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" && (WeaponHolder.instance.holdingType != PickableItem.Type.AXE || enemyMovement.isGrabbing))
        {
            anim.SetTrigger("Grabbed");
            PlayerDie.instance.playerGrabbed(true);
        }
    }
}
