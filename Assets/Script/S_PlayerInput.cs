using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class S_PlayerInput : MonoBehaviour
{
    private S_Movement _playerMovements;
    private S_Interact _playerInteract;
    private S_Attack _playerAttack;


    public Vector2 look;
    public Vector2 movement;
    public bool sprint = false;
    public bool jump = false;
    public bool interact = false;
    public bool launchAttackMelee = false;
    public bool launchAttackProjectile = false;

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


    private void Start()
    {
        _playerMovements = GetComponent<S_Movement>();
        _playerInteract = GetComponent<S_Interact>();
        _playerAttack = GetComponent<S_Attack>();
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
}

    
