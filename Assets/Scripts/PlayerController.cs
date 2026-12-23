using UnityEngine;
using Unity.Cinemachine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{   
    
    [SerializeField] private CharacterController _characterController;
    [SerializeField] private CinemachineCamera _cinemachineCamera;
    [SerializeField] private PlayerCondition playerCondition;
    
    [Header("Sounds manager")]
    private AudioSource audioSrc;
    [SerializeField] private AudioClip footstepSound;
    [SerializeField] private AudioClip footstepSprint;
    private float _footstepTimer;
    private float _interval;
    [SerializeField] private float _walkStepInterval = 0.35f;
    [SerializeField] private float _runStepInterval = 0.3f;



    [Header("Player movement settings: ")]
    public float currentSpeed;
    [SerializeField] private bool isMoving; //индикатор движения игрока
    [SerializeField] private float _walkSpeed = 5f;
    [SerializeField] private float _sprintSpeed = 7f;
    [SerializeField] private bool isSprinting;
    private Vector2 _moveInput;
    private bool _isGrounded;
    private Vector3 VerticalMovement;
    private Vector3 HorizontalMovement;
    private CharacterController characterController;

    [Header("Gravity: ")]
    private float _verticalVelocity;
    [SerializeField] private float _gravity = -12f;
    //[SerialieField] private float _jumpForce = 3f;
    [SerializeField] private float initialFallVelocity = -2f;



    public bool IsSprinting{
        get{return isSprinting;}
    }

    public bool IsMoving
    {
        get{return isMoving;}
    }

    public void Awake(){
        LockCursor();
        audioSrc = GetComponent<AudioSource>();
        characterController = GetComponent<CharacterController>();
    }

    public void LockCursor(){
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    public void UnLockCursor(){
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    private Vector3 GetForward(){
        Vector3 forward = _cinemachineCamera.transform.forward; 
        forward.y = 0;

        return forward.normalized;  
    }

    private Vector3 GetRight(){
        Vector3 right = _cinemachineCamera.transform.right;
        right.y = 0;

        return right.normalized;
    }


     public void OnMove(InputValue value){
        _moveInput = value.Get<Vector2>();


    }

    public void OnSprint(InputValue value){
        if(value.Get<float>() > 0.5f && playerCondition.CurrentOxygen > 5f){ 
            currentSpeed = _sprintSpeed;
            isSprinting = true;
            
        }
        else{
            currentSpeed = _walkSpeed;
            isSprinting = false;
        }
    }  

    public void Start(){
        currentSpeed = _walkSpeed;
    }

    public void WorldGravity(){
        if (_isGrounded && _verticalVelocity < 0){
            _verticalVelocity = initialFallVelocity;
        }
        _verticalVelocity += _gravity * Time.deltaTime;
    }
    

    public void Update(){
       
        _isGrounded = _characterController.isGrounded;
        WorldGravity();
        if(playerCondition.CurrentOxygen <= 0){
            currentSpeed = _walkSpeed;
            isSprinting = false;
        }

        HorizontalMovement = (GetForward() * _moveInput.y + GetRight() * _moveInput.x) * currentSpeed;
        VerticalMovement = _verticalVelocity * Vector3.up;
        _characterController.Move((VerticalMovement + HorizontalMovement) * Time.deltaTime);
        
        isMoving = characterController.velocity.sqrMagnitude > 0.01f; //квадрат скорости если больше 0.01 то игрок находится в движении

        //ВЫВОД ЗВУКА
        
        if (isMoving && _isGrounded && currentSpeed >= _walkSpeed)
        {      
            _footstepTimer += Time.deltaTime;
            _interval = isSprinting ? _runStepInterval : _walkStepInterval;
            if (_footstepTimer >= _interval)
            {
                audioSrc.PlayOneShot(footstepSound);
                _footstepTimer = 0f;

            }
        }

        else
            {
                _footstepTimer = 0f;
            }
    }
}
