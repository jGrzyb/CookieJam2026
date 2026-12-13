using System;
using UnityEngine;

public class EnemyGrab : MonoBehaviour
{

    [SerializeField] private Animator anim;


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player")
        {
            anim.SetTrigger("Grabbed");
            PlayerDie.instance.playerGrabbed();
        }
    }
}
