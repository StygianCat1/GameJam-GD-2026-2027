using UnityEngine;

public class S_EnemyPlaneLook : MonoBehaviour
{
    private GameObject playerRef;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerRef = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        transform.LookAt(new Vector3(playerRef.transform.position.x,transform.position.y , playerRef.transform.position.z));
    }
}
