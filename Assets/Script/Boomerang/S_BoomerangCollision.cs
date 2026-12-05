using System;
using UnityEngine;

public class S_BoomerangCollision : MonoBehaviour
{
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.tag == "Enemy")
        {
            print("hit enemy");
        }
    }
}
