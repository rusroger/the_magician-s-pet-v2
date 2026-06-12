using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class plataformaWin : MonoBehaviour
{
    

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            StartCoroutine(LoadSceneWithDelay());
        }
    }

    IEnumerator LoadSceneWithDelay()
    {
        yield return new WaitForSeconds(1f);
        SceneManager.LoadScene("Win");
    }
}
