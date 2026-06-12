using UnityEngine;
using UnityEngine.SceneManagement;

public class winController : MonoBehaviour
{
    public void Jugar()
    {
        SceneManager.LoadScene("Lvl1");
    }

    public void Salir()
    {
        Application.Quit();
    }
}
