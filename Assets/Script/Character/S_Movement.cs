using System;
using UnityEngine;

public class S_Movement : MonoBehaviour
{
    private S_PlayerInput _playerInput;
    private Rigidbody _rigidbody;
    
    [SerializeField] public GameObject playerCamera;
    
    [Header("Camera Movement")]
    [SerializeField] public float mouseSensibilityAxisX = 1.0f;
    [SerializeField] public float mouseSensibilityAxisY = 1.0f;
    private Transform _playerCameraOrientation;
    private float xRotation;
    private float yRotation;
    
    
    [Header("Ground Check")]
    [SerializeField] public float playerHeight;
    [SerializeField] public LayerMask groundLayer;
    private bool isGrounded;
    
    
    [Header("Character Movement")]
    [SerializeField] public float characterSpeed = 100.0f;
    [SerializeField] public float groundDrag = 1.0f;
    [SerializeField] public float maxSprintSpeedMultiplier = 1.2f;
    private float currentSprintSpeedMultiplier = 1.0f;
    
    
    [SerializeField] public float jumpForce = 1.0f;
    [SerializeField] public float jumpCooldown = 0.25f;
    [SerializeField] public float airMultiplier = 0.4f;
    private bool readyToJump = true;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        _playerInput = GetComponent<S_PlayerInput>();
        _rigidbody = GetComponent<Rigidbody>();
        _rigidbody.freezeRotation = true;
    }

    // Update is called once per frame
    private void Update()
    {
        Look();
        CheckGrounded();
    }

    private void CheckGrounded()
    {
        isGrounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, groundLayer);
        if (isGrounded)
        {
            Movement();
            _rigidbody.linearDamping = groundDrag;
            return;
        }
        _rigidbody.linearDamping = 0.0f;
    }

    private void Look()
    {
        float mouseX = _playerInput.look.x * mouseSensibilityAxisX * Time.deltaTime;
        float mouseY = _playerInput.look.y * mouseSensibilityAxisY * Time.deltaTime;
        
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -75f, 75f);
        yRotation += mouseX;
        
        playerCamera.transform.rotation = Quaternion.Euler(xRotation, yRotation, 0.0f);
        transform.localRotation = Quaternion.Euler(0.0f, yRotation, 0.0f);
    }
    
    private void Movement()
    {
        float moveX = _playerInput.movement.x * characterSpeed * Time.deltaTime;
        float moveY = _playerInput.movement.y * characterSpeed *  Time.deltaTime;
        
        Vector3 movementDirection = new Vector3(moveX, 0.0f, moveY);
        
        _rigidbody.AddForce(transform.TransformDirection(movementDirection.normalized * characterSpeed * currentSprintSpeedMultiplier), ForceMode.Force);
    }
    
    public void Sprint(bool isSprinting)
    {
        if (isSprinting)
        {
            currentSprintSpeedMultiplier = maxSprintSpeedMultiplier;
            return;
        }
        currentSprintSpeedMultiplier = 1.0f;
    }

    public void Jump()
    {
        if (isGrounded && readyToJump)
        {
            _rigidbody.linearVelocity = new Vector3(_rigidbody.linearVelocity.x, 0.0f, _rigidbody.linearVelocity.z);
        
            _rigidbody.AddForce(transform.up * jumpForce, ForceMode.Impulse);
        
            readyToJump = false;
            Invoke(nameof(ResetJump), jumpCooldown);
        }
    }

    private void ResetJump()
    {
        readyToJump = true;
    }
}
