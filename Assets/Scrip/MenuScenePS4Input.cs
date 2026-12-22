using UnityEngine;

// Input de menu con mando PS4: DESACTIVADO.
// Los menus usan el Input System por defecto (teclado y raton).
public class MenuScenePS4Input : MonoBehaviour
{
    void OnEnable()
    {
        Debug.LogWarning("MenuScenePS4Input esta desactivado. Usa teclado y raton.", this);
        enabled = false;
    }
}
