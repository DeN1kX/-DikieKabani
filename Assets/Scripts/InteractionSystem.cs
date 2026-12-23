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
    private AudioSource audioSource;
    [SerializeField] private AudioClip interactSound;
    

    public void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    
    void Update()
    {
        //Debug.DrawRay(transform.position, transform.forward * rayDistance, rayColor);
     
 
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
        if(Physics.Raycast(transform.position, transform.forward, out rayHit, rayDistance, ~LayerMask.GetMask("Player")))
        {   
            Debug.Log("Луч попал в: " + rayHit.collider.name);
            IInteractable interactable = rayHit.collider.GetComponent<IInteractable>();

            if (interactable != null)
            {   
                Debug.Log("Взаимодействие с : " + rayHit.collider.name);
                interactable.Interact();
                audioSource.PlayOneShot(interactSound);
            }
        }
    }
}
