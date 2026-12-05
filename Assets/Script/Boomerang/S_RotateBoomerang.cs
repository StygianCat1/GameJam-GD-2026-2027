using UnityEngine;

public class S_RotateBoomerang : MonoBehaviour
{

    [SerializeField] public float speedX;
    [SerializeField] public float speedY;
    [SerializeField] public float speedZ;

    // Update is called once per frame
    private void Update()
    {
        transform.Rotate(speedX, speedY, speedZ);
    }
}
