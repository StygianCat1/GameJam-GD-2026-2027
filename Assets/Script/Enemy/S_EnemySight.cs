using UnityEngine;

public class S_EnemySight : MonoBehaviour
{
    [SerializeField] public float sightDistance;

    private S_EnemyMovement _enemyMovement;
    private GameObject _playerRef;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _playerRef = GameObject.FindGameObjectWithTag("Player");
        _enemyMovement = GetComponent<S_EnemyMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector3.Distance(_playerRef.transform.position, transform.position) <= sightDistance)
        {
            _enemyMovement.FleeFromCharacter();
        }
    }
}
