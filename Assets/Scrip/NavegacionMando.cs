using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Volver al menu con teclado (ESC). Ya no se usa mando.
public class NavegacionMando : MonoBehaviour
{
    public string escenaDestino = "MenuScene";

    void Update()
    {
        if (string.IsNullOrEmpty(escenaDestino)) return;

        var teclado = Keyboard.current;
        if (teclado == null) return;

        if (teclado.escapeKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(escenaDestino);
        }
    }
}
