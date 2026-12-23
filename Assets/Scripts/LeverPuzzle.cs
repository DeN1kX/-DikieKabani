
using UnityEngine;
using UnityEngine.Events;

public class LeverPuzzle : MonoBehaviour
{
    [SerializeField] private int[] correctSequence = { 3, 1, 2 };
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip activationSound;
    [SerializeField] private AudioClip wrongSound;

    private bool[] soundPlayed = new bool[4];

    private int currentStep = 0;
    private bool isSolved = false;

    [SerializeField] private UnityEvent onPuzzleSolved;

    public void PressLever(int leverNumber)
    {
        if (isSolved)
            return;

        if (leverNumber == correctSequence[currentStep])
        {

            if (!soundPlayed[leverNumber])
            {
                audioSource.PlayOneShot(activationSound);
                soundPlayed[leverNumber] = true;
            }

            currentStep++;

            if (currentStep >= correctSequence.Length)
            {
                SolvePuzzle();
            }
        }
        else
        {
            currentStep = 0;

            audioSource.PlayOneShot(wrongSound);
        }
    }

    private void SolvePuzzle()
    {
        isSolved = true;
        onPuzzleSolved?.Invoke();
    }
}
