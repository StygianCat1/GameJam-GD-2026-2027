using UnityEngine;

public class S_Attack : MonoBehaviour
{
    private S_Boomerang _boomerang;
    private S_MeleeAttack _meleeAttack;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _boomerang = GetComponent<S_Boomerang>();
        _meleeAttack = GetComponent<S_MeleeAttack>();
    }
    
    public void UseMeleeAttack()
    {
        _meleeAttack.MeleeAttackLaunch();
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
}
