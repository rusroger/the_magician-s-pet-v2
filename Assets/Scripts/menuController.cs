using UnityEngine;
using UnityEngine.SceneManagement;

public class menuController : MonoBehaviour
{
    public void PlayGame()
    {
        SceneManager.LoadScene("Lvl1");
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
