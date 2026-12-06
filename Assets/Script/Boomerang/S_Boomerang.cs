using UnityEngine;

public class S_Boomerang : MonoBehaviour
{
    [SerializeField] public GameObject aimUI;

    [SerializeField] public GameObject boomerangToShow;
    [SerializeField] public GameObject boomerangToLaunch;
    [SerializeField] public float boomerangDistance;
    [SerializeField] public float boomerangSpeed;

    [SerializeField] public Vector3 throwPosition;
    
    private bool canLaunchBoomerang = true;


    public void PrepareLaunch()
    {
        if (canLaunchBoomerang)
        {
            aimUI.SetActive(true);
            Time.timeScale = 0.8f;
            //Play movement where people aim with boomerang
            //Make sort of bullet time
            //Add aim crosshair
            //Play little sound
        }
    }

    public void BoomerangLaunch()
    {
        if (canLaunchBoomerang)
        {
            canLaunchBoomerang = false;
            boomerangToShow.SetActive(false);
            aimUI.SetActive(false);
            Time.timeScale = 1f;
            GameObject boomerangRef = Instantiate(boomerangToLaunch, boomerangToShow.transform.position, transform.rotation);
            S_BoomerangMovement boomerangMovement = boomerangRef.GetComponent<S_BoomerangMovement>();
            boomerangMovement.boomerangScript = this;
            boomerangMovement.moveSpeed = boomerangSpeed;
            boomerangMovement.boomerangSpawnerRef = this;
            
            
            RaycastHit hit;
            if (Physics.Raycast(boomerangToShow.transform.position, boomerangToShow.transform.forward, out hit, boomerangDistance))
            {
                boomerangMovement.attackTarget = hit.point;
            }
            else
            {
                boomerangMovement.attackTarget = transform.position + boomerangToShow.transform.forward * boomerangDistance;
            }
        }
    }
    

    public void RecoverBoomerang()
    {
        canLaunchBoomerang = true;
        boomerangToShow.SetActive(true);
    }
}