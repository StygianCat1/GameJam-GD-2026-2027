using Unity.VisualScripting;
using UnityEngine;

public class S_BoomerangMovement : MonoBehaviour
{
    
    public S_Boomerang boomerangScript;
    
    //[SerializeField] public S_RotateBoomerang rotator;
    [SerializeField] public S_Boomerang boomerangSpawnerRef;
    [SerializeField] public Vector3 attackTarget;
    [SerializeField] public Vector3 playerTarget;
    [SerializeField] public float moveSpeed;
    private bool isThrown = true;
    private bool isReturning = false;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //rotator = GetComponent<S_RotateBoomerang>();
    }

    // Update is called once per frame
    void Update()
    {
        playerTarget = GameObject.FindGameObjectWithTag("Player").transform.position;
        BoomerangThrownMovement();
    }

    private void BoomerangThrownMovement()
    {
        if (isThrown)
        {
            transform.LookAt(attackTarget);
            transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, attackTarget) <= 0.1f)
            {
                isThrown = false;
                isReturning = true;
            }
        }

        if (isReturning)
        {
            transform.LookAt(playerTarget);
            transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
            
            if (Vector3.Distance(transform.position, playerTarget) <= 0.1f)
            {

                boomerangSpawnerRef.RecoverBoomerang();
                Destroy(gameObject);
            }
        }
    }
}
