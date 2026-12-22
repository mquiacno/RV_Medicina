using UnityEngine;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuManager : MonoBehaviour
{
    public void Iniciar()
    {
        SceneManager.LoadScene("SeleccionCasos");
    }

    public void Salir()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void VolverAlMenu()
    {
        SceneManager.LoadScene("MenuScene");
    }
}
