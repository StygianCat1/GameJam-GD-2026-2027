using System;
using UnityEngine;

public class S_TrashSoundPlayer : MonoBehaviour
{
    
    
    [SerializeField] AudioSource trashSearch;
    [SerializeField] AudioClip trashSound;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            
            AudioSource.PlayClipAtPoint(trashSound, transform.position);
            
        }
    }
}
