using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))] //Es para que solo salga el componente de charactercontroller cada vez que lo arrastres, no se puede borrar del sistema porque es necesario para el controller

public class PlayerController : MonoBehaviour
{   [Header("Reference")] 
    [Tooltip("Main camera transform (the camera, that contains the cinemachine brain)")]
    [SerializeField] private Transform cameraTransform;

    [Tooltip("Reference to the 3D model element")]
    [SerializeField] private Transform modelTransform;

    [Header("Movement setting")]
    [SerializeField] private float rotationSpeed = 15.0f;
    [SerializeField] private float walkSpeed = 3.0f;

    [Header("Physics Values")]
    [SerializeField] private float gravity = -9.8f;

    private PlayerInputActions playerInputActions;
    private CharacterController characterController;

    private Vector2 moveInput;
    private bool isAiming = false;

    #region Unity callbacks

    private void Awake()
    {
        playerInputActions = new PlayerInputActions();
        characterController = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        // 1.I must enable the input actions to start receiving input events
        playerInputActions.Enable();

        // 2.I have to subscribe to the move actions

        //2.1 On performed
        playerInputActions.Player.Move.performed += OnMovePerformed;

        //2.2 On canceled
        playerInputActions.Player.Move.canceled += OnMoveCanceled;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        HandleMovementAndRotation();
        CheckAimState();
        ApplyGravity();
    }

    private void OnDesable()
    {
         playerInputActions.Player.Move.performed -= OnMovePerformed;
         playerInputActions.Player.Move.canceled -= OnMoveCanceled;
         playerInputActions.Player.Disable();
    }

    #endregion

    private void OnMovePerformed(InputAction.CallbackContext context)
    {
        Debug.Log(context.ReadValue<Vector2>());
        moveInput = context.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext context) //Es el contexto de la interaccion
    {
        moveInput = Vector2.zero;
    }

    #region Custom functionality

    /// <summary>
    /// 
    /// </summary>

    private void HandleMovementAndRotation()
    { 
        Vector3 inputDir = new Vector3(moveInput.x, 0f, moveInput.y).normalized;
        // TODO Apply aiming

        if (isAiming)
        {
            //1.Alignthe model with the camera´s foward.
            AlignModeWithCamera();
            
            //2.Move the character in the direction of the input, relative to the camera´s orientation.
            if (inputDir.magnitude >= 0.1f)
            {
                Vector3 moveDirection = CalculateCameraRelativeDirection(inputDir);
                characterController.Move(moveDirection * Time.deltaTime * walkSpeed);
            }
            
        } else {

        //Free movement
        if (inputDir.magnitude >= 0.1f) 
        {  // 1.Calculate the camera-relative movement direction
            Vector3 moveDirection = CalculateCameraRelativeDirection(inputDir);
            
            //2.Rotate the visual model towards the direction of movement
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            modelTransform.rotation = Quaternion.Slerp(
                modelTransform.rotation, 
                targetRotation, 
                Time.deltaTime * rotationSpeed
                );

            characterController.Move(moveDirection * Time.deltaTime * walkSpeed);
        }

        }

    }

    private void CheckAimState()
    {

        if (Mouse.current != null)
        {
            isAiming = Mouse.current.rightButton.isPressed;
        }

        if (Gamepad.current != null)
        {
            isAiming = isAiming = Gamepad.current.rightTrigger.isPressed;
        }

    }

    private void AlignModeWithCamera() 
    {
       Vector3 camForward = cameraTransform.forward;
       camForward.y = 0f;

       if (camForward.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation (camForward);
            modelTransform.rotation = Quaternion.Slerp(
                modelTransform.rotation,
                targetRotation,
                Time.deltaTime * rotationSpeed 
            );
        }
    }

    private Vector3 CalculateCameraRelativeDirection(Vector3 inputDir)
    { 
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;

        camForward.y = 0f;
        camRight.y = 0f;

        camForward.Normalize();
        camRight.Normalize();

        return (camForward * inputDir.z + camRight * inputDir.x).normalized;

    } 

    private void ApplyGravity()
    {
        //TODO Vector3 que se llame VerticalVelocity / Update poner ApplyGravity / if (characterController.IsGrounded && verticalVelocity.y < 0) otra linea 0.f
        Debug.Log ("Character grounded: " + characterController.isGrounded);

        if (characterController.isGrounded)
        {
            //Do not fall, we are grounded

        } else {
            //Apply gravity to our character

        }
    }

    #endregion 
}
