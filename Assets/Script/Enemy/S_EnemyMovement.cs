using UnityEngine;
using UnityEngine.AI;

public class S_EnemyMovement : MonoBehaviour
{
    [SerializeField] public GameObject nearestTrash;
    [SerializeField] public Transform extractionPoint;
    [SerializeField] public float trashRummaging;
    [SerializeField] public float stunTime;
    
    private GameObject _playerRef;
    private NavMeshAgent _agent;
    private Rigidbody _rigidbody;
    
    public bool fleePlayer = false;
    private float trashCounter = 0;
    private bool stunned = false;
    private bool rummaging = false;
    private bool fleeingScene = false;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerRef = GameObject.FindGameObjectWithTag("Player");
        _agent = GetComponent<NavMeshAgent>();
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.freezeRotation = true;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (fleeingScene)
        {
            MovementToFlee();
            return;
        }
        if (rummaging)
        {
            Rummage();
            return;
        }
        MovementToTrash();
    }

    private void MovementToTrash()
    {
        
        _agent.SetDestination(nearestTrash.transform.position);
        if (Vector3.Distance(transform.position, nearestTrash.transform.position) <= _agent.stoppingDistance + 1)
        {
            rummaging = true;   
        }
    }

    private void Rummage()
    {
        
        if (trashCounter >= trashRummaging)
        {
            fleeingScene = true;
            return;
        }
        trashCounter += Time.deltaTime;
    }

    private void MovementToFlee()
    {
        print("Fleeing");
        _agent.SetDestination(extractionPoint.transform.position);
        /*if (Vector3.Distance(transform.position, nearestTrash.transform.position) <= _agent.stoppingDistance + 1)
        {
            rummaging = true;   
        }*/
    }
}

