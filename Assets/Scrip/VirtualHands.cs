using UnityEngine;

// Manos virtuales fijas a la camara: DESACTIVADAS.
// Ahora las manos/controladores los mueve el XR Device Simulator,
// para poder agarrar objetos con XRI.
public class VirtualHands : MonoBehaviour
{
    void OnEnable()
    {
        Debug.LogWarning("VirtualHands esta desactivado. Usa XR Device Simulator para agarrar.", this);
        enabled = false;
    }
}
