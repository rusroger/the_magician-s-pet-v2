using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class menuPausa : MonoBehaviour
{
    public GameObject pauseUI;

    public AudioSource musica;

    private bool isPaused = false;

    public void Awake()
    {
        musica.Play();
    }
    void Update()
    {

        musica.loop = true;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) { 

            Resume();
            musica.Play();

            }
            else { 

            Pause();
            musica.Pause();
             }
        }



    }

    public void Resume()
    {
        pauseUI.SetActive(false);
        Time.timeScale = 1f;
        isPaused = false;
    }

    public void Pause()
    {
        pauseUI.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }
}
