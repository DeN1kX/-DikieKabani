
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{   
    [SerializeField] private PlayerCondition playerCondition;


    public void StartGame()
    {
        SceneManager.LoadScene("Game");
    }

    public void MainMenu()
    {
        SceneManager.LoadScene("Main menu");

    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Закрытие игры");
    }
}
