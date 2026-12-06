using System;
using UnityEngine;

public class S_CatSoundPlayer : MonoBehaviour
{
    
    
    [SerializeField] AudioSource cat;
    [SerializeField] AudioClip catSound;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            
            AudioSource.PlayClipAtPoint(catSound, transform.position);
            
        }
    }
}
