using UnityEngine;
using UnityEngine.SceneManagement;

public class muerteController : MonoBehaviour
{
    public void BackToMenu()
    {
        SceneManager.LoadScene("Menu");
    }
}
