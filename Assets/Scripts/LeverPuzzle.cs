using UnityEngine;
using UnityEngine.Events;

public class LeverPuzzle : MonoBehaviour
{
    [SerializeField] private int[] correctSequence = { 3, 1, 2 };
    private int currentStep = 0;
    private bool isSolved = false;

    [SerializeField] private UnityEvent onPuzzleSolved;

    public void PressLever(int leverNumber)
    {
        if (isSolved)
            return;

        if (leverNumber == correctSequence[currentStep])
        {
            currentStep++;

            if (currentStep >= correctSequence.Length)
            {
                SolvePuzzle();
            }
        }
        else
        {
            currentStep = 0;
        }
    }

    private void SolvePuzzle()
    {
        isSolved = true;

        onPuzzleSolved?.Invoke();
    }
}