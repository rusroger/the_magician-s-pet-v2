using UnityEngine;

public class tamañoCamara : MonoBehaviour
{
    void Start()
    {
        if (Camera.main != null)
        {
            Camera.main.orthographicSize = 2.7f;
        }
    }

}
