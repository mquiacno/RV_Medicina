using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class EnfermeraBienvenida : MonoBehaviour
{
    [Header("Bienvenida")]
    public AudioClip clip;
    [Range(0f, 1f)] public float volumen = 1f;
    [Tooltip("Distancia minima de movimiento para disparar el audio")]
    public float movimientoMinimo = 0.1f;

    [Header("Idle (cuerpo)")]
    [Tooltip("Amplitud vertical de la respiracion en unidades del mundo")]
    public float amplitudRespiracion = 0.008f;
    public float velocidadRespiracion = 1.6f;
    public float velocidadBalanceo = 0.8f;

    [Header("Postura al hablar (cuerpo)")]
    public float amplitudBalanceoHabla = 2.2f;
    public float inclinacionHabla = 4f;
    public float cabeceoHabla = 3f;
    public float reboteHabla = 0.012f;
    public float velocidadHabla = 5.2f;
    public float transicionHabla = 0.35f;

    [Header("Gesto de brazos (malla)")]
    [Tooltip("Velocidad del movimiento de la mano al hablar")]
    public float velocidadGesto = 2.6f;

    [Header("Colision")]
    public float radioColision = 0.35f;
    public float alturaColision = 1.75f;

    // --- Audio / jugador / postura corporal ---
    AudioSource source;
    Transform rig;
    Transform camara;
    Vector3 posInicialRig;
    Vector3 posInicialCamara;
    Vector3 posicionBase;
    Quaternion rotacionBase;
    bool reproducido;
    float mezclaHabla;

    // --- Deformacion de la malla (reposo con brazos abajo y gesto al hablar) ---
    struct PoseBrazo
    {
        public float bajar;       // grados que se baja el brazo desde la pose A
        public float adelantar;   // grados que se lleva el brazo hacia adelante
        public float codo;        // grados de flexion del codo

        public PoseBrazo(float bajar, float adelantar, float codo)
        {
            this.bajar = bajar;
            this.adelantar = adelantar;
            this.codo = codo;
        }
    }

    const float AlturaCanonica = 1.1464818716f;
    // Pivotes medidos sobre la malla original (coordenadas canonicas: x lateral, y arriba, z frente)
    static readonly Vector3 Hombro = new Vector3(0.168f, 0.835f, -0.015f);
    static readonly Vector3 Codo = new Vector3(0.275f, 0.730f, -0.002f);
    static readonly Vector3 Muneca = new Vector3(0.375f, 0.635f, 0.025f);

    static readonly PoseBrazo PoseReposo = new PoseBrazo(36f, 4f, 9f);
    static readonly PoseBrazo PoseHablarApoyado = new PoseBrazo(36f, 4f, 10f);
    static readonly PoseBrazo PoseHablarA = new PoseBrazo(26f, 16f, 64f);
    static readonly PoseBrazo PoseHablarB = new PoseBrazo(24f, 22f, 84f);

    const float IntervaloMalla = 0.02f;

    MeshFilter meshFilter;
    Mesh malla;
    Vector3[] verticesBase;
    Vector3[] verticesTrabajo;
    Vector3[] normalesBase;
    Vector3[] normalesTrabajo;
    bool actualizarNormales;

    int[] armIndices;
    Vector3[] posReposo, posHablaA, posHablaB;
    Vector3[] nrmReposo, nrmHablaA, nrmHablaB;

    bool mallaLista;
    float lastWR = 1f, lastWA = 0f, lastWB = 0f;
    float ultimaActualizacionMalla;

    // Ejes detectados de la malla
    int lateralAxis, upAxis, depthAxis;
    float escalaCanonica;
    float lateralOffset;
    float upMinRaw, upMaxRaw;
    bool upInvertido;
    float frenteSigno;

    void Awake()
    {
        posicionBase = transform.localPosition;
        rotacionBase = transform.localRotation;

        // La postura se anima moviendo el transform, asi que cualquier Rigidbody
        // que tenga la enfermera debe quedar cinematico y sin gravedad.
        Rigidbody cuerpo = GetComponent<Rigidbody>();
        if (cuerpo != null)
        {
            cuerpo.isKinematic = true;
            cuerpo.useGravity = false;
        }
    }

    void Start()
    {
        CrearVoz();
        CrearColision();
        BuscarJugador();
        PrepararMalla();

        Debug.Log("[EnfermeraBienvenida] Lista. Esperando movimiento para dar la bienvenida.", this);
    }

    void CrearColision()
    {
        GameObject colision = new GameObject("EnfermeraColision");
        colision.transform.position = transform.position;
        colision.transform.rotation = Quaternion.Euler(0f, transform.eulerAngles.y, 0f);
        colision.transform.localScale = Vector3.one;

        CapsuleCollider capsula = colision.AddComponent<CapsuleCollider>();
        capsula.direction = 1;
        capsula.radius = radioColision;
        capsula.height = Mathf.Max(alturaColision, radioColision * 2f + 0.01f);
        capsula.center = new Vector3(0f, capsula.height * 0.5f, 0f);
        capsula.isTrigger = false;
    }

    void CrearVoz()
    {
        source = GetComponentInChildren<AudioSource>();
        if (source == null)
        {
            GameObject voz = new GameObject("EnfermeraVoz");
            voz.transform.SetParent(transform, false);
            voz.transform.position = transform.position + Vector3.up * 1.35f;
            source = voz.AddComponent<AudioSource>();
        }

        source.playOnAwake = false;
        source.loop = false;
        source.clip = clip;
        source.spatialBlend = 1f;
        source.volume = 1f;
        source.minDistance = 1.5f;
        source.maxDistance = 40f;
        source.rolloffMode = AudioRolloffMode.Linear;
        source.dopplerLevel = 0f;
        source.reverbZoneMix = 0f;
        source.spread = 0f;
    }

    void BuscarJugador()
    {
        var cc = FindAnyObjectByType<CharacterController>();
        if (cc != null) rig = cc.transform;
        if (Camera.main != null) camara = Camera.main.transform;
        if (rig == null) rig = camara;

        if (rig != null) posInicialRig = rig.position;
        if (camara != null) posInicialCamara = camara.position;
    }

    void Update()
    {
        bool hablando = reproducido && source != null && source.isPlaying;
        mezclaHabla = Mathf.MoveTowards(mezclaHabla, hablando ? 1f : 0f, Time.deltaTime / Mathf.Max(0.01f, transicionHabla));

        AplicarPostura();
        ActualizarMallaHabla();

        if (reproducido || clip == null) return;

        if (SeMovio())
        {
            reproducido = true;
            source.PlayOneShot(clip, Mathf.Clamp01(volumen));
            Debug.Log("[EnfermeraBienvenida] Movimiento detectado: reproduciendo bienvenida.", this);
        }
    }

    // ------------------------------------------------------------------
    // Postura corporal (inclinacion / cabeceo / respiracion)
    // ------------------------------------------------------------------
    void AplicarPostura()
    {
        float t = Time.time;
        float w = Mathf.SmoothStep(0f, 1f, mezclaHabla);

        float respiracion = Mathf.Sin(t * velocidadRespiracion);
        float alturaIdle = respiracion * amplitudRespiracion;
        // En reposo el cuerpo queda quieto (solo respiracion), sin balanceo lateral.
        float yawIdle = 0f;
        float rollIdle = 0f;

        float ritmo = t * velocidadHabla;
        float alturaHabla = Mathf.Abs(Mathf.Sin(ritmo)) * reboteHabla;
        float yawHabla = Mathf.Sin(t * velocidadBalanceo * 2.2f) * amplitudBalanceoHabla;
        float rollHabla = Mathf.Sin(t * velocidadBalanceo * 1.4f) * (amplitudBalanceoHabla * 0.5f);
        float pitchHabla = inclinacionHabla + Mathf.Sin(ritmo * 1.7f) * cabeceoHabla;

        float altura = Mathf.Lerp(alturaIdle, alturaHabla, w);
        float yaw = Mathf.Lerp(yawIdle, yawHabla, w);
        float roll = Mathf.Lerp(rollIdle, rollHabla, w);
        float pitch = Mathf.Lerp(0f, pitchHabla, w);

        transform.localPosition = posicionBase + Vector3.up * altura;
        transform.localRotation = rotacionBase * Quaternion.Euler(pitch, yaw, roll);
    }

    bool SeMovio()
    {
        if (rig != null)
        {
            Vector3 d = rig.position - posInicialRig;
            d.y = 0f;
            if (d.magnitude >= movimientoMinimo) return true;
        }

        if (camara != null)
        {
            Vector3 d = camara.position - posInicialCamara;
            d.y = 0f;
            if (d.magnitude >= movimientoMinimo) return true;
        }

        return false;
    }

    // ------------------------------------------------------------------
    // Malla: brazos abajo en reposo y gesto con la mano al hablar
    // ------------------------------------------------------------------
    void PrepararMalla()
    {
        MeshFilter[] filtros = GetComponentsInChildren<MeshFilter>(true);
        MeshFilter mejor = null;
        int maxVerts = 1000;
        foreach (MeshFilter f in filtros)
        {
            if (f == null || f.sharedMesh == null) continue;
            int vc = f.sharedMesh.vertexCount;
            if (vc > maxVerts)
            {
                maxVerts = vc;
                mejor = f;
            }
        }

        if (mejor == null)
        {
            Debug.LogWarning("[EnfermeraBienvenida] No se encontro la malla de la enfermera; se omite la postura de brazos.", this);
            return;
        }

        if (!mejor.sharedMesh.isReadable)
        {
            Debug.LogWarning("[EnfermeraBienvenida] La malla no es legible. Activa Read/Write en Assets/Model/nurse/source/nuse.fbx.", this);
            return;
        }

        meshFilter = mejor;
        malla = meshFilter.mesh;
        malla.MarkDynamic();

        verticesBase = malla.vertices;
        if (verticesBase == null || verticesBase.Length == 0)
        {
            Debug.LogWarning("[EnfermeraBienvenida] La malla no tiene vertices.", this);
            return;
        }

        normalesBase = malla.normals;
        actualizarNormales = normalesBase != null && normalesBase.Length == verticesBase.Length;

        verticesTrabajo = (Vector3[])verticesBase.Clone();
        normalesTrabajo = actualizarNormales ? (Vector3[])normalesBase.Clone() : new Vector3[0];

        DetectarEjes();
        CalcularPivotes();

        Bounds union = malla.bounds;

        int n = verticesBase.Length;
        List<int> indices = new List<int>(n / 8);
        List<float> wArms = new List<float>(n / 8);
        List<float> wFores = new List<float>(n / 8);
        List<float> lados = new List<float>(n / 8);

        for (int i = 0; i < n; i++)
        {
            Vector3 c = RawACanonico(verticesBase[i]);
            if (c.y < 0.50f || c.y > 0.93f) continue;

            for (int s = 0; s < 2; s++)
            {
                float side = s == 0 ? 1f : -1f;
                Vector3 q = new Vector3(side * c.x, c.y, c.z);
                if (q.x < 0.12f) continue;

                Vector3 relS = q - Hombro;
                float projS = Vector3.Dot(relS, d1);
                float wAlong = SmoothStep(-0.02f, 0.045f, projS);
                if (wAlong <= 0f) continue;

                float dist = Mathf.Min(DistSegmento(q, Hombro, Codo), DistSegmento(q, Codo, Muneca));
                float wRad = 1f - SmoothStep(0.045f, 0.07f, dist);
                float wArm = wAlong * wRad;
                if (wArm <= 0.0005f) continue;

                float projE = Vector3.Dot(q - Codo, d2);
                float wFore = SmoothStep(-0.022f, 0.022f, projE);

                indices.Add(i);
                wArms.Add(wArm);
                wFores.Add(wFore);
                lados.Add(side);
            }
        }

        int m = indices.Count;
        armIndices = indices.ToArray();
        posReposo = new Vector3[m];
        posHablaA = new Vector3[m];
        posHablaB = new Vector3[m];
        nrmReposo = new Vector3[m];
        nrmHablaA = new Vector3[m];
        nrmHablaB = new Vector3[m];

        for (int j = 0; j < m; j++)
        {
            int idx = armIndices[j];
            float side = lados[j];
            float wArm = wArms[j];
            float wFore = wFores[j];

            Vector3 cBase = RawACanonico(verticesBase[idx]);
            Vector3 q = new Vector3(side * cBase.x, cBase.y, cBase.z);
            Vector3 nBase = actualizarNormales ? RawACanonicoDireccion(normalesBase[idx]) : Vector3.up;
            Vector3 nQ = new Vector3(side * nBase.x, nBase.y, nBase.z);

            for (int p = 0; p < 3; p++)
            {
                PoseBrazo pb = PosePara(p, side);
                Vector3 rawPos;
                Vector3 rawNrm;
                EvaluarPunto(q, nQ, wArm, wFore, side, pb, out rawPos, out rawNrm);

                if (p == 0) { posReposo[j] = rawPos; nrmReposo[j] = rawNrm; union.Encapsulate(rawPos); }
                else if (p == 1) { posHablaA[j] = rawPos; nrmHablaA[j] = rawNrm; union.Encapsulate(rawPos); }
                else { posHablaB[j] = rawPos; nrmHablaB[j] = rawNrm; union.Encapsulate(rawPos); }
            }
        }

        malla.bounds = union;
        mallaLista = true;

        AplicarPesosMalla(1f, 0f, 0f);
        lastWR = 1f; lastWA = 0f; lastWB = 0f;
        ultimaActualizacionMalla = Time.unscaledTime;

        Debug.Log("[EnfermeraBienvenida] Malla preparada. Vertices con postura: " + m, this);
    }

    Vector3 d1;
    Vector3 d2;

    void CalcularPivotes()
    {
        d1 = (Codo - Hombro).normalized;
        d2 = (Muneca - Codo).normalized;
    }

    PoseBrazo PosePara(int pose, float side)
    {
        if (pose == 0) return PoseReposo;
        if (side > 0f) return pose == 1 ? PoseHablarA : PoseHablarB;
        return PoseHablarApoyado;
    }

    void EvaluarPunto(Vector3 q, Vector3 nQ, float wArm, float wFore, float side, PoseBrazo pb, out Vector3 rawPos, out Vector3 rawNrm)
    {
        float lowerRad = pb.bajar * Mathf.Deg2Rad;
        float flexRad = pb.adelantar * Mathf.Deg2Rad;
        float elbowRad = pb.codo * Mathf.Deg2Rad;

        // Brazo: bajar en el plano frontal y luego llevar adelante desde el hombro
        Vector3 upper = Hombro + RotarAdelante(RotarBajar(q - Hombro, lowerRad), flexRad);
        Vector3 codoPose = Hombro + RotarAdelante(RotarBajar(Codo - Hombro, lowerRad), flexRad);
        Vector3 lowerPos = codoPose + RotarAdelante(upper - codoPose, elbowRad);
        Vector3 armPos = Vector3.Lerp(upper, lowerPos, wFore);
        Vector3 qOut = Vector3.Lerp(q, armPos, wArm);

        Vector3 cOut = new Vector3(side * qOut.x, qOut.y, qOut.z);
        rawPos = CanonicoARaw(cOut);

        // Normal: misma rotacion (sin traslacion)
        Vector3 nUpper = RotarAdelante(RotarBajar(nQ, lowerRad), flexRad);
        Vector3 nLower = RotarAdelante(nUpper, elbowRad);
        Vector3 nArm = Vector3.Lerp(nUpper, nLower, wFore);
        Vector3 nBlend = Vector3.Lerp(nQ, nArm, wArm);
        Vector3 cN = new Vector3(side * nBlend.x, nBlend.y, nBlend.z);
        rawNrm = CanonicoDireccionARaw(cN).normalized;
    }

    static Vector3 RotarBajar(Vector3 v, float angulo)
    {
        // Rotacion en el plano lateral-arriba (x, y): baja el brazo desde la pose A
        float c = Mathf.Cos(angulo);
        float s = Mathf.Sin(angulo);
        return new Vector3(v.x * c + v.y * s, -v.x * s + v.y * c, v.z);
    }

    static Vector3 RotarAdelante(Vector3 v, float angulo)
    {
        // Rotacion en el plano arriba-frente (y, z): lleva el brazo/antebrazo hacia adelante
        float c = Mathf.Cos(angulo);
        float s = Mathf.Sin(angulo);
        return new Vector3(v.x, v.y * c + v.z * s, -v.y * s + v.z * c);
    }

    static float SmoothStep(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static float DistSegmento(Vector3 p, Vector3 a, Vector3 b)
    {
        Vector3 ab = b - a;
        float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / Vector3.Dot(ab, ab));
        return Vector3.Distance(p, a + t * ab);
    }

    void ActualizarMallaHabla()
    {
        if (!mallaLista) return;

        float w = Mathf.SmoothStep(0f, 1f, mezclaHabla);
        float osc = 0.5f + 0.5f * Mathf.Sin(Time.time * velocidadGesto);
        osc = Mathf.SmoothStep(0f, 1f, osc);

        float wr = 1f - w;
        float wa = w * osc;
        float wb = w * (1f - osc);

        if (Mathf.Abs(wr - lastWR) + Mathf.Abs(wa - lastWA) + Mathf.Abs(wb - lastWB) < 0.0005f) return;
        if (Time.unscaledTime - ultimaActualizacionMalla < IntervaloMalla) return;

        AplicarPesosMalla(wr, wa, wb);
        lastWR = wr; lastWA = wa; lastWB = wb;
        ultimaActualizacionMalla = Time.unscaledTime;
    }

    void AplicarPesosMalla(float wr, float wa, float wb)
    {
        if (!mallaLista && armIndices == null) return;

        for (int j = 0; j < armIndices.Length; j++)
        {
            int idx = armIndices[j];
            verticesTrabajo[idx] = posReposo[j] * wr + posHablaA[j] * wa + posHablaB[j] * wb;

            if (actualizarNormales)
            {
                Vector3 n = nrmReposo[j] * wr + nrmHablaA[j] * wa + nrmHablaB[j] * wb;
                float sq = n.x * n.x + n.y * n.y + n.z * n.z;
                normalesTrabajo[idx] = sq > 1e-8f ? n / Mathf.Sqrt(sq) : Vector3.up;
            }
        }

        malla.SetVertices(verticesTrabajo);
        if (actualizarNormales) malla.SetNormals(normalesTrabajo);
    }

    // ------------------------------------------------------------------
    // Conversion entre coordenadas de la malla y coordenadas canonicas
    // ------------------------------------------------------------------
    void DetectarEjes()
    {
        Vector3 min = verticesBase[0];
        Vector3 max = verticesBase[0];
        for (int i = 1; i < verticesBase.Length; i++)
        {
            Vector3 v = verticesBase[i];
            min = Vector3.Min(min, v);
            max = Vector3.Max(max, v);
        }

        Vector3 ext = max - min;
        if (ext.x >= ext.y && ext.x >= ext.z)
        {
            upAxis = 0;
            if (ext.y >= ext.z) { lateralAxis = 1; depthAxis = 2; }
            else { lateralAxis = 2; depthAxis = 1; }
        }
        else if (ext.y >= ext.x && ext.y >= ext.z)
        {
            upAxis = 1;
            if (ext.x >= ext.z) { lateralAxis = 0; depthAxis = 2; }
            else { lateralAxis = 2; depthAxis = 0; }
        }
        else
        {
            upAxis = 2;
            if (ext.x >= ext.y) { lateralAxis = 0; depthAxis = 1; }
            else { lateralAxis = 1; depthAxis = 0; }
        }

        upMinRaw = min[upAxis];
        upMaxRaw = max[upAxis];
        float extUp = upMaxRaw - upMinRaw;
        escalaCanonica = AlturaCanonica / Mathf.Max(0.00001f, extUp);
        lateralOffset = 0.5f * (min[lateralAxis] + max[lateralAxis]);

        // Los pies son mas anchos que la cabeza: sirve para saber si el eje "arriba" esta invertido
        float cut = extUp * 0.1f;
        float bottomMin = float.MaxValue, bottomMax = float.MinValue;
        float topMin = float.MaxValue, topMax = float.MinValue;
        for (int i = 0; i < verticesBase.Length; i++)
        {
            Vector3 v = verticesBase[i];
            float u = v[upAxis];
            float lat = v[lateralAxis];
            if (u <= upMinRaw + cut)
            {
                if (lat < bottomMin) bottomMin = lat;
                if (lat > bottomMax) bottomMax = lat;
            }
            if (u >= upMaxRaw - cut)
            {
                if (lat < topMin) topMin = lat;
                if (lat > topMax) topMax = lat;
            }
        }
        float anchoAbajo = bottomMax - bottomMin;
        float anchoArriba = topMax - topMin;
        upInvertido = anchoArriba > anchoAbajo * 1.05f;

        // Los pies apuntan hacia adelante: el lado del pie que mas sobresale es el frente
        float depthMid = 0.5f * (min[depthAxis] + max[depthAxis]);
        float maxFrente = float.MinValue, minFrente = float.MaxValue;
        for (int i = 0; i < verticesBase.Length; i++)
        {
            Vector3 v = verticesBase[i];
            float alturaCanonica = upInvertido
                ? (upMaxRaw - v[upAxis]) * escalaCanonica
                : (v[upAxis] - upMinRaw) * escalaCanonica;
            if (alturaCanonica > AlturaCanonica * 0.12f) continue;

            float d = v[depthAxis] - depthMid;
            if (d > maxFrente) maxFrente = d;
            if (d < minFrente) minFrente = d;
        }
        frenteSigno = Mathf.Abs(maxFrente) >= Mathf.Abs(minFrente) ? 1f : -1f;
    }

    Vector3 RawACanonico(Vector3 raw)
    {
        float x = (raw[lateralAxis] - lateralOffset) * escalaCanonica;
        float y = upInvertido
            ? (upMaxRaw - raw[upAxis]) * escalaCanonica
            : (raw[upAxis] - upMinRaw) * escalaCanonica;
        float z = frenteSigno * raw[depthAxis] * escalaCanonica;
        return new Vector3(x, y, z);
    }

    Vector3 RawACanonicoDireccion(Vector3 raw)
    {
        float x = raw[lateralAxis] * escalaCanonica;
        float y = (upInvertido ? -raw[upAxis] : raw[upAxis]) * escalaCanonica;
        float z = frenteSigno * raw[depthAxis] * escalaCanonica;
        return new Vector3(x, y, z);
    }

    Vector3 CanonicoARaw(Vector3 c)
    {
        Vector3 raw = Vector3.zero;
        raw[lateralAxis] = c.x / escalaCanonica + lateralOffset;
        raw[upAxis] = upInvertido ? upMaxRaw - c.y / escalaCanonica : upMinRaw + c.y / escalaCanonica;
        raw[depthAxis] = c.z * frenteSigno / escalaCanonica;
        return raw;
    }

    Vector3 CanonicoDireccionARaw(Vector3 c)
    {
        Vector3 raw = Vector3.zero;
        raw[lateralAxis] = c.x / escalaCanonica;
        raw[upAxis] = (upInvertido ? -c.y : c.y) / escalaCanonica;
        raw[depthAxis] = c.z * frenteSigno / escalaCanonica;
        return raw;
    }

    void OnDisable()
    {
        transform.localPosition = posicionBase;
        transform.localRotation = rotacionBase;
    }
}
