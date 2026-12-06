using UnityEngine;

public class S_Attack : MonoBehaviour
{
    private S_Boomerang _boomerang;
    private S_MeleeAttack _meleeAttack;
    
   
    [SerializeField] AudioSource kickHit;
    [SerializeField] AudioClip kickSound;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _boomerang = GetComponent<S_Boomerang>();
        _meleeAttack = GetComponent<S_MeleeAttack>();
    }
    
    public void UseMeleeAttack()
    {
        _meleeAttack.MeleeAttackLaunch();
        PlayStepSound();
    }

    public void UseProjectileAttack(bool prepareAttack)
    {
        if (prepareAttack)
        {
            _boomerang.PrepareLaunch();
            return;
        }

        _boomerang.BoomerangLaunch();
    }
    
    public void PlayStepSound()
    {
        AudioSource.PlayClipAtPoint(kickSound, transform.position);
    }
}
