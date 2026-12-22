using UnityEngine;

// Movimiento heredado con mando: DESACTIVADO.
// El movimiento con teclado y raton lo hace el XR Device Simulator.
// El componente se deja desactivado en las escenas para NO interferir.
[RequireComponent(typeof(CharacterController))]
public class GamepadMove : MonoBehaviour
{
    void OnEnable()
    {
        Debug.LogWarning("GamepadMove esta desactivado. Usa XR Device Simulator (WASD + raton).", this);
        enabled = false;
    }
}
