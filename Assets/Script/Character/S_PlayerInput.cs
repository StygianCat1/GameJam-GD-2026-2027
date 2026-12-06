using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class S_PlayerInput : MonoBehaviour
{
    private S_Movement _playerMovements;
    private S_Interact _playerInteract;
    private S_Attack _playerAttack;
    private S_PauseMenu _pauseMenu;
    private S_ChangeCamera _cameraManager;
    


    public Vector2 look;
    public Vector2 movement;
    public bool sprint = false;
    public bool jump = false;
    public bool interact = false;
    public bool launchAttackMelee = false;
    public bool launchAttackProjectile = false;
    public bool pause = false;
    public bool cameraManager = false;

    public bool sprintGetSet
    {
        get { return sprint; }
        set
        {
            sprint = value;
            _playerMovements.Sprint(sprint);
        }
    }
    
    public bool jumpGetSet
    {
        get { return jump; }
        set
        {
            jump = value;
            _playerMovements.Jump();
        }
    }

    public bool interactGetSet
    {
        get { return interact; }
        set
        {
            interact = value;
            _playerInteract.Interact();
        }
    }

    public bool meleeAttackGetSet
    {
        get { return launchAttackMelee; }
        set
        {
            launchAttackMelee = value;
            _playerAttack.UseMeleeAttack();
        }
    }

    public bool projectileAttackGetSet
    {
        get { return launchAttackProjectile; }
        set
        {
            launchAttackProjectile = value;
            _playerAttack.UseProjectileAttack(launchAttackProjectile);
        }
    }

    public bool pauseGetSet
    {
        get { return pause; }
        set
        {
            pause = value;
            _pauseMenu.OpenPauseManu();
        }
    }

    public bool cameraManagerGetSet
    {
        get { return cameraManager; }
        set
        {
            cameraManager = value;
            _cameraManager.ChangeCamera();
        }
    }
    
    
    
    

    private void Start()
    {
        Time.timeScale = 1.0f;
        _playerMovements = GetComponent<S_Movement>();
        _playerInteract = GetComponent<S_Interact>();
        _playerAttack = GetComponent<S_Attack>();
        _pauseMenu = GetComponent<S_PauseMenu>();
        _cameraManager = GetComponent<S_ChangeCamera>();
    }

    private void OnLook(InputValue value)
    {
        look = value.Get<Vector2>();
    }

    private void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
    }
    
    private void OnSprint(InputValue value)
    {
        sprintGetSet = value.isPressed;
    }
    
    private void OnJump(InputValue value)
    {
        jumpGetSet = value.isPressed;
    }

    private void OnInteract(InputValue value)
    {
        interactGetSet = value.isPressed;
    }

    private void OnAttackMelee(InputValue value)
    {
        meleeAttackGetSet = value.isPressed;
    }

    private void OnAttackProjectile(InputValue value)
    {
        projectileAttackGetSet = value.isPressed;
    }

    public void OnPause(InputValue value)
    {
        pauseGetSet = value.isPressed;
    }

    public void OnCameraManager(InputValue value)
    {
        cameraManagerGetSet = value.isPressed;
    }
}

    
