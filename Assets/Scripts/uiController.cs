using UnityEngine;
using UnityEngine.UI;

public class uiController : MonoBehaviour
{
    public Image[] lifeImages;
    public Sprite lifeFull;
    public Sprite lifeEmpty;

    public void UpdateLives(int currentLives)
    {
        for (int i = 0; i < lifeImages.Length; i++)
        {
            if (i < currentLives)
                lifeImages[i].sprite = lifeFull;
            else
                lifeImages[i].sprite = lifeEmpty;
        }
    }
}

