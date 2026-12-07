using System.Security;
using System.Security.AccessControl;
using UnityEngine;
using UnityEngine.InputSystem;

public class DeathController : MonoBehaviour
{
    [SerializeField] private PlayerCondition playerCondition;
    [SerializeField] private GameObject deathCanvas;
    private bool deathSceneActive = false;

    void Update()
    {
        if (playerCondition.IsDead && !deathSceneActive)
        {   
            Die();
            deathSceneActive = true;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }

    public void Die()
    {
        GetComponent<PlayerController>().enabled = false;
        GetComponent<PlayerInput>().enabled = false;
        deathCanvas.SetActive(true);
    }
}
