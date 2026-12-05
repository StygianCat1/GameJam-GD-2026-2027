using UnityEngine;

public class S_EnemyStats : MonoBehaviour
{
    [Header("Movement stats")]
    [SerializeField] public float enemySpeed;
    [SerializeField] public float seeDistance;
    [SerializeField] public float fleeSpeed;
    [SerializeField] public float fleeDuration;
    
    [Header("Movement target point")]
    [SerializeField] public GameObject extractionPoint;
    [SerializeField] public GameObject trashPoint;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
