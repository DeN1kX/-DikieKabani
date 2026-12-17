using UnityEngine;

public class OxygenTerminal : MonoBehaviour, IInteractable
{
    [SerializeField] private PlayerCondition playerCondition;


    public void Interact()
    {
        if (playerCondition != null)
        {
            playerCondition.RefillOxygen(100f);
            Debug.Log("Кислород робит");
        }
    }
}
