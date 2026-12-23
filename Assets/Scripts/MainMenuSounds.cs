using UnityEngine;

public class MainMenuSounds : MonoBehaviour
{
    [Header("Menu Audio Clips")]
    [SerializeField] private AudioClip mainMenuMusic;
    [SerializeField] private AudioClip buttonClick;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    
    public void Start()
    {
        audioSource.clip = mainMenuMusic;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void PlayButtonClick()
    {
        audioSource.PlayOneShot(buttonClick);
        
    }
}
