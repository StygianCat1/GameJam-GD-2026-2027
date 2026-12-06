using System;
using UnityEngine;

public class S_SpawnSoundPlayer : MonoBehaviour
{
    
    
    [SerializeField] AudioSource spawn;
    [SerializeField] AudioClip spawnSound;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            
            AudioSource.PlayClipAtPoint(spawnSound, transform.position);
            
        }
    }
}
