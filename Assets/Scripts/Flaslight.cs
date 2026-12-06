
using UnityEngine;
using UnityEngine.InputSystem;

public class Flashlight : MonoBehaviour
{

    [SerializeField] private Light flashlight;
    [SerializeField] private float flashlightMaxEnergy = 100f;
    [SerializeField] private float currentFlashlightEnergy;
    [SerializeField] private InputActionReference inputAction;

    public void Awake(){
        currentFlashlightEnergy = flashlightMaxEnergy;
        flashlight.enabled = !flashlight.enabled;
    }

    public void OnEnable(){
        inputAction.action.performed += OnFlashlight;
    }

     public void OnDisable(){
        inputAction.action.performed -= OnFlashlight;
    }

    public void OnFlashlight(InputAction.CallbackContext ctx){

        Debug.Log("Кнопка фонарик нажата!");
        flashlight.enabled = !flashlight.enabled;
        
    
    }

    public void DepletedEnergy(){
        currentFlashlightEnergy -= 1f;
    }
}