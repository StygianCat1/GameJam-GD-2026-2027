using UnityEngine;

public class S_MeleeAttack : MonoBehaviour
{
    [SerializeField] public GameObject meleeAttackPart;
    
    private bool canMeleeAttack = true;

    public void MeleeAttackLaunch()
    {
        if (canMeleeAttack)
        {
            meleeAttackPart.SetActive(true);
            canMeleeAttack = false;
            Invoke(nameof(MeleeAttackRemove), 0.3f);
        }
    }

    public void MeleeAttackRemove()
    {
        canMeleeAttack = true;
        meleeAttackPart.SetActive(false);
    }

}
