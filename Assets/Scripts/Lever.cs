using UnityEngine;

public class Lever : MonoBehaviour, IInteractable
{
    [SerializeField] private int leverNumber;
    [SerializeField] private LeverPuzzle puzzle;

    public void Interact()
    {
        if (puzzle == null)
        {
            return;
        }
        puzzle.PressLever(leverNumber);
    }
}