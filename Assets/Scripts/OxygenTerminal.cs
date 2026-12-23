using UnityEngine;

public class OxygenTerminal : MonoBehaviour, IInteractable
{
    [SerializeField] private PlayerCondition playerCondition;
    private AudioSource audioSrc;
    [SerializeField] private AudioClip soundRefill;

    public void Awake()
    {
        audioSrc = GetComponent<AudioSource>();
    }

    public void Interact()
    {
        if (playerCondition != null)
        {
            playerCondition.RefillOxygen();
            audioSrc.PlayOneShot(soundRefill);
            Debug.Log("Кислород робит");
        }
    }
}
