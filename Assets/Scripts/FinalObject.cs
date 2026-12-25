using UnityEngine;

public class FinalObject : MonoBehaviour, IInteractable
{
    [SerializeField] private GameEnding gameEnding;
    public void Interact()
    {
        gameEnding.StartEnding();
    }
}
