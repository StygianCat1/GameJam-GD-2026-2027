using System;
using UnityEngine;

public class S_MeleeCollision : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        print(other.gameObject.name);
        if (other.tag == "Enemy")
        {
            other.GetComponent<S_EnemyMovement>().TakeKnockBack(gameObject.transform.parent.gameObject.transform);
        }
    }
}
