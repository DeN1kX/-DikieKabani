// using UnityEngine;

// public class MouseLook : MonoBehaviour
// {   

//     [SerializeField] private float mouseSensativity = 1f;
//     private float mouseX;
//     private float mouseY;
//     private Transform cameraTransform;
//     private Rigidbody playerRigidbody;
//     private float verticalAngle;  
//     private float horizontalAngle;      
//     [SerializeField] private Transform body;

//     public void LockCursor(){
//         Cursor.visible = false;
//         Cursor.lockState = CursorLockMode.Locked;
//     }

//      public void UnLockCursor(){
//         Cursor.visible = true;
//         Cursor.lockState = CursorLockMode.None;
//     }

//     void Awake()
//     {   
//         //body = GetComponentInChildren<Transform>; 
//         Camera camera = GetComponentInChildren<Camera>();
//         cameraTransform = camera.transform;
//         //playerRigidbody = GetComponent<Rigidbody>();
//     }

//     void Start(){
//         LockCursor();
        
//     }
    
//     void Update()
//     {
//         mouseX = Input.GetAxis("Mouse X") * mouseSensativity;
//         mouseY = Input.GetAxis("Mouse Y") * mouseSensativity;
//         verticalAngle -= mouseY;
//         //horizontalAngle += mouseX;
//         body.transform(0, mouseX, 0);

        
//         verticalAngle = Mathf.Clamp(verticalAngle, -80, 80);
//         cameraTransform.localRotation = Quaternion.Euler(verticalAngle, 0, 0);

//         //cameraTransform.localRotation = Quaternion.Euler(verticalAngle, horizontalAngle, 0);

//         if (Input.GetKeyDown(KeyCode.Escape)){
//             if (Cursor.lockState == CursorLockMode.Locked){
//                 UnLockCursor();
//                 Debug.Log(Cursor.lockState);
//             }   
//             else {
//                 LockCursor();
//                 Debug.Log(Cursor.lockState);
//             }
            
//         }
//     }

//     void FixedUpdate(){
//         // Quaternion turn = Quaternion.Euler(0f, horizontalAngle, 0f);
//         // playerRigidbody.MoveRotation(playerRigidbody.rotation * turn);
//         // horizontalAngle = 0;
//     }
// }
