using UnityEngine;

public class GuionIntroduccion : MonoBehaviour
{
    public AudioClip clip;
    [Tooltip("Distancia minima de movimiento para disparar el audio")]
    public float movimientoMinimo = 0.10f;
    [Range(0f, 1f)] public float volumen = 1f;

    AudioSource source;
    Vector3 posInicialRig;
    Vector3 posInicialCam;
    bool reproducido;
    Transform rig;
    Transform cam;

    void Start()
    {
        source = GetComponent<AudioSource>();
        if (source == null) source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f; // 2D
        source.loop = false;
        source.volume = volumen;
        source.clip = clip;

        var cc = FindAnyObjectByType<CharacterController>();
        if (cc != null) rig = cc.transform;
        if (Camera.main != null) cam = Camera.main.transform;
        if (rig == null) rig = cam;

        if (rig != null) posInicialRig = rig.position;
        if (cam != null) posInicialCam = cam.position;

        Debug.Log("[GuionIntroduccion] Listo. Esperando movimiento para reproducir guion.", this);
    }

    void Update()
    {
        if (reproducido || clip == null) return;

        bool movio = false;
        if (rig != null)
        {
            Vector3 d = rig.position - posInicialRig;
            d.y = 0f;
            if (d.magnitude >= movimientoMinimo) movio = true;
        }
        if (!movio && cam != null)
        {
            Vector3 d = cam.position - posInicialCam;
            d.y = 0f;
            if (d.magnitude >= movimientoMinimo) movio = true;
        }

        if (movio)
        {
            reproducido = true;
            source.volume = volumen;
            source.PlayOneShot(clip, volumen);
            Debug.Log("[GuionIntroduccion] Movimiento detectado: reproduciendo guion.", this);
        }
    }
}
