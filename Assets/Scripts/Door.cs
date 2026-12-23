using System.Collections;
using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private float openHeight = 3f;
    [SerializeField] private float openSpeed = 2f;
    [SerializeField] private AudioSource doorAudio;

    private Vector3 startPosition;
    private Vector3 openPosition;
    private bool isOpen;

    void Start()
    {
        startPosition = transform.position;

        openPosition = startPosition + Vector3.up * openHeight;
    }

    public void OpenDoor()
    {
        isOpen = !isOpen;

        if (doorAudio != null)
            doorAudio.Play();
    }

    public void Update()
    {
        Vector3 targetPosition;
        if(isOpen){
            targetPosition = openPosition;
        }
        else
        {
            targetPosition = startPosition;
        }
        transform.position = Vector3.Lerp(transform.position, targetPosition, openSpeed * Time.deltaTime);
    }
}
