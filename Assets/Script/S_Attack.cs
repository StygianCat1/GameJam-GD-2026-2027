using UnityEngine;

public class S_Attack : MonoBehaviour
{
    private S_Boomerang _boomerang;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _boomerang = GetComponent<S_Boomerang>();
    }

    public void UseMeleeAttack()
    {
        print("use melee");   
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
