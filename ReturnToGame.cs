using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnToGame : MonoBehaviour
{
    [Header("Nombre de la escena del juego")]
    public string gameSceneName = "Juego"; // ← Cambia esto por el nombre exacto de tu escena de juego

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            SceneManager.LoadScene(gameSceneName);
        }
    }
}
