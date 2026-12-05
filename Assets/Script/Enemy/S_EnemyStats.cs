using UnityEngine;
using UnityEngine.AI;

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
    
    [Header("Other")]
    [SerializeField] public float trashRummagingTime;
    [SerializeField] public float stunDuration;
    
    
    private NavMeshAgent _agent;
    private S_EnemyMovement _enemyMovement;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        _agent = GetComponent<NavMeshAgent>();
        _agent.speed = enemySpeed;
        _enemyMovement = GetComponent<S_EnemyMovement>();
        FindNearestTrash();
        GiveInformationToOtherScript();
    }

    private void FindNearestTrash()
    {
        GameObject[] trashArray = GameObject.FindGameObjectsWithTag("Trash");
        GameObject nearestTrash = null;
        for (int i = 0; i < trashArray.Length; i++)
        {
            if (nearestTrash == null)
            {
                nearestTrash = trashArray[0];
            }
            
            if (Vector3.Distance(transform.position, trashArray[i].transform.position) < Vector3.Distance(transform.position, nearestTrash.transform.position))
            {
                nearestTrash = trashArray[i];
            }
        }
        print(nearestTrash);
        trashPoint = nearestTrash;
    }

    private void GiveInformationToOtherScript()
    {
        _enemyMovement.stunTime = stunDuration;
        _enemyMovement.nearestTrash = trashPoint;
        _enemyMovement.trashRummaging = trashRummagingTime;
        _enemyMovement.extractionPoint =  transform; 
    }
}
