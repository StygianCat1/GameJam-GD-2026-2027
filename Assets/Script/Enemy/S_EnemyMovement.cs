using Script.Enemy;
using UnityEngine;
using UnityEngine.AI;

public class S_EnemyMovement : MonoBehaviour
{
    [SerializeField] public S_RacoonSpawner _racoonSpawner;
    [SerializeField] public Collider _racoonCollider;
    
    [SerializeField] public GameObject nearestTrash;
    [SerializeField] public Transform extractionPoint;
    [SerializeField] public float trashRummaging;
    [SerializeField] public float stunTime;
    
    [SerializeField] public float fleeSpeed;
    [SerializeField] public float fleeDuration;
    
    private GameObject _playerRef;
    private NavMeshAgent _agent;
    private Rigidbody _rigidbody;

    private E_EnemyState enemyState = E_EnemyState.MoveTowardsTrash;
    private E_EnemyState keptEnemyState;
    private float trashCounter;
    private float normalSpeed;
    private bool stopEverything;
    
    [SerializeField] AudioSource footStep;
    [SerializeField] AudioSource died;
    
    [SerializeField] private AudioClip stepSound;
    [SerializeField] private AudioClip deathSound;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerRef = GameObject.FindGameObjectWithTag("Player");
        _agent = GetComponent<NavMeshAgent>();
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.freezeRotation = true;
        _racoonCollider = GetComponent<Collider>();
    }

    // Update is called once per frame
    void Update()
    {
        if(stopEverything){ return;}
        
        if (enemyState == E_EnemyState.Stun) { return; }
        if (enemyState == E_EnemyState.FleeCharacter) { return; }
        if (enemyState == E_EnemyState.Fleeing ) { MovementToFlee(); return; }
        if (enemyState == E_EnemyState.Rummage) { Rummage(); return; }
        if (enemyState == E_EnemyState.MoveTowardsTrash) { MovementToTrash(); return; }
        
        
        MovementToTrash();
        
        PlayStepSound();
    }

    private void MovementToTrash()
    {
        _agent.SetDestination(nearestTrash.transform.position);
        if (Vector3.Distance(transform.position, nearestTrash.transform.position) <= _agent.stoppingDistance + 1)
        {
            enemyState = E_EnemyState.Rummage;
            keptEnemyState = E_EnemyState.Rummage;
        }
    }

    private void Rummage()
    {
        
        if (trashCounter >= trashRummaging)
        {
            
            enemyState = E_EnemyState.Fleeing;
            keptEnemyState = E_EnemyState.Fleeing;
            return;
        }
        trashCounter += Time.deltaTime;
    }

    private void MovementToFlee()
    {
        _agent.SetDestination(extractionPoint.transform.position);
        if (Vector3.Distance(transform.position, extractionPoint.transform.position) <= _agent.stoppingDistance + 2)
        {
            print("arrived at end");
            stopEverything = true;
            Invoke(nameof(Exited), 4);
        }
    }

    public void FleeFromCharacter()
    {
        Vector3 directionToPlayer = _playerRef.transform.position - transform.position;
        Vector3 oppositeDirection = transform.position - directionToPlayer;
        
        _agent.SetDestination(oppositeDirection);
        
        normalSpeed = _agent.speed;
        _agent.speed = fleeSpeed;
        Invoke(nameof(StopFleeCharacter), fleeDuration);
    }

    private void StopFleeCharacter()
    {
        _agent.speed = normalSpeed;
        if (keptEnemyState == E_EnemyState.Rummage)
        {
            enemyState = E_EnemyState.MoveTowardsTrash;
            return;
        }
        enemyState = keptEnemyState;
    }

    public void Stun()
    {
        _agent.isStopped = true;
        enemyState = E_EnemyState.Stun;
        Invoke(nameof(StopStun), stunTime);
    }

    public void StopStun()
    {
        _agent.isStopped = false;
        enemyState = keptEnemyState;
    }


    public void Exited()
    {
        _agent.enabled = false;
        _racoonCollider.enabled = false;
        _racoonSpawner.LoseRacoon();
        _racoonSpawner.RemoveRacoonForWin();
        Destroy(gameObject, 1);
    }

    public void PlayDeathSound()
    {
        AudioSource.PlayClipAtPoint(deathSound, transform.position);
    }
    
    public void PlayStepSound()
    {
        AudioSource.PlayClipAtPoint(stepSound, transform.position);
    }
    
    
    

    public void TakeKnockBack(Transform knockBackSource)
    {
        stopEverything = true;
        _agent.enabled = false;
        Vector3 dir = (transform.position - knockBackSource.position).normalized + Vector3.up;
        _rigidbody.AddForce(dir * 70, ForceMode.Impulse);
        PlayDeathSound();
        _racoonCollider.enabled = false;
        _racoonSpawner.RemoveRacoonForWin();
        Destroy(gameObject, 2);
    }
}

