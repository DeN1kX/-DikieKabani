using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionSystem : MonoBehaviour
{    
    [SerializeField] private InputActionReference inputAction;

    [Header("Ray settings: ")]
    [SerializeField] private float rayDistance = 1.5f;
    private Color rayColor = Color.red;
    private RaycastHit rayHit;
    private GameObject gameobject;
    
    
    void Update()
    {
        Debug.DrawRay(transform.position, transform.forward * rayDistance, rayColor);
     
 
    }
         
    private void OnEnable(){
        inputAction.action.Enable();
        inputAction.action.performed += OnInteract;
    }

    private void OnDisable(){
        inputAction.action.performed -= OnInteract;
        inputAction.action.Disable();
    }

    
    
     private void OnInteract(InputAction.CallbackContext context){
        Debug.Log("Кнопка нажата!");
        if(Physics.Raycast(transform.position, transform.forward, out rayHit, rayDistance))
        {   
            Debug.Log("Луч попал в: " + rayHit.collider.name);
            IInteractable interactable = rayHit.collider.GetComponent<IInteractable>();
            if (interactable != null)
            {   
                Debug.Log("Взаимодействие с : " + rayHit.collider.name);
                interactable.Interact();
            }
        }
    }
}
