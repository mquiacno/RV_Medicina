using UnityEngine;
using UnityEngine.SceneManagement;

public class NavegacionCasos : MonoBehaviour
{
    public void CargarEscena(string nombreEscena)
    {
        if (string.IsNullOrEmpty(nombreEscena)) return;

        SceneManager.LoadScene(nombreEscena);
    }

    public void CargarCaso1()
    {
        CargarEscena("Caso1");
    }

    public void CargarCaso2()
    {
        CargarEscena("Caso2");
    }

    public void VolverAlMenu()
    {
        CargarEscena("MenuScene");
    }
}
