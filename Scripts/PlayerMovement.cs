using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
   private float horizontal;
   private float vertical;
   private Vector3 movementDirection;
   private Vector3 movementDirectionSpeed; 
   private Vector3 movementDirectionCurrentSpeed;
   [SerializeField] private float moveSpeed = 2.5f;
   [SerializeField] private float acceleration = 20f;
   [SerializeField] private float sprintSpeed = 5f;
   private bool isSprinting;
   private Rigidbody playerRigidbody;
   private Transform playerCamera;
   private PlayerCondition pCondition;
   

   public bool IsSprinting{
        get{return isSprinting;}
        set{isSprinting = value;}
   }

    void Awake(){
        playerRigidbody = GetComponent<Rigidbody>();
        Camera camera = GetComponentInChildren<Camera>();
        playerCamera = camera.transform;
        pCondition = GetComponent<PlayerCondition>();
    }

    void Update()
    {
        
        horizontal = Input.GetAxisRaw("Horizontal");
        vertical = Input.GetAxisRaw("Vertical");
        Vector3 cameraForward = playerCamera.forward;
        cameraForward.y = 0;
        Vector3 cameraRight = playerCamera.right;
        cameraRight.y = 0;
        cameraForward = cameraForward.normalized;
        cameraRight = cameraRight.normalized;
        movementDirection = horizontal * cameraRight + vertical * cameraForward;
        movementDirection = movementDirection.normalized;

        if (Input.GetKey(KeyCode.LeftShift) && pCondition.CurrentOxygen > 2.5f){
            isSprinting = true;
            pCondition.DepletedOxygen(5f);
            Debug.Log(isSprinting);
        }
        else{
            isSprinting = false;
            Debug.Log(isSprinting);
        }

        if(Input.GetKeyDown(KeyCode.E)){
            //Interact(); раскоментировать как метод будет готов
        }


    }
    
    void FixedUpdate(){
        if (isSprinting){
            movementDirectionSpeed = new Vector3(movementDirection.x * sprintSpeed, playerRigidbody.linearVelocity.y, movementDirection.z * sprintSpeed);
        }
        else{
            movementDirectionSpeed = new Vector3(movementDirection.x * moveSpeed, playerRigidbody.linearVelocity.y, movementDirection.z * moveSpeed);
        }
        
        
        
        movementDirectionCurrentSpeed = Vector3.MoveTowards(movementDirectionCurrentSpeed, movementDirectionSpeed, acceleration * Time.fixedDeltaTime);
        playerRigidbody.linearVelocity = movementDirectionCurrentSpeed;
    }
}
