using System;
using UnityEngine;

public class S_MeleeCollision : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Enemy")
        {
            other.GetComponent<S_EnemyMovement>().TakeKnockBack(transform);
        }
    }
}
