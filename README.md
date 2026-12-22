# RV Medicina

Aplicación de **Realidad Virtual (RV)** desarrollada en **Unity** para fines educativos y de simulación médica. El proyecto presenta menús interactivos, una selección de casos y escenarios clínicos con objetos médicos, una enfermera que recibe al usuario con voz en 3D y controles adaptados a **teclado y ratón** mediante el *XR Device Simulator*.

![Unity](https://img.shields.io/badge/Unity-6000.3.24f1-000?logo=unity&logoColor=white)
![URP](https://img.shields.io/badge/URP-17.3.0-2C8EBB)
![XR Interaction Toolkit](https://img.shields.io/badge/XR%20Interaction%20Toolkit-3.3.2-6C4AB6)
![Input System](https://img.shields.io/badge/Input%20System-1.20.0-4B8BBE)
![Plataformas](https://img.shields.io/badge/Plataformas-Windows%20%7C%20Android-2E7D32)

---

## Tabla de contenido

1. [Descripción](#descripción)
2. [Características principales](#características-principales)
3. [Tecnologías](#tecnologías)
4. [Requisitos](#requisitos)
5. [Flujo de la aplicación](#flujo-de-la-aplicación)
6. [Escenas](#escenas)
7. [Controles de teclado y ratón](#controles-de-teclado-y-ratón)
8. [Arquitectura del proyecto](#arquitectura-del-proyecto)
   - [Navegación y menús](#1-navegación-y-menús)
   - [Enfermera de bienvenida](#2-enfermera-de-bienvenida)
   - [Audio de introducción](#3-audio-de-introducción)
   - [Simulador XR y controles](#4-simulador-xr-y-controles)
   - [Entorno, modelos y recursos](#5-entorno-modelos-y-recursos)
9. [Estructura del repositorio](#estructura-del-repositorio)
10. [Puesta en marcha](#puesta-en-marcha)
11. [Solución de problemas](#solución-de-problemas)
12. [Notas técnicas y limitaciones](#notas-técnicas-y-limitaciones)
13. [Equipo](#equipo)

---

## Descripción

**RV Medicina** es una experiencia interactiva orientada al aprendizaje y la simulación en el ámbito médico. El usuario navega desde un menú principal, elige entre distintos casos y recorre un entorno clínico en primera persona.

Aunque el proyecto está construido sobre el **XR Interaction Toolkit** (compatible con visores VR), los controles originales de mando y giroscopio fueron reemplazados por el **XR Device Simulator** en su modo clásico, de modo que la experiencia puede probarse y compilarse usando únicamente **teclado y ratón**, sin necesidad de un visor físico.

En las escenas de caso, una enfermera recibe al usuario: reproduce una locución de bienvenida con audio **3D** cuando el jugador empieza a moverse, gesticula mientras habla y bloquea el paso para evitar que el jugador la atraviese.

---

## Características principales

- **Menú principal y selección de casos** con navegación entre escenas.
- **Controles de teclado y ratón** para desplazarse, mirar y agarrar objetos (WASD + ratón).
- **Escenas de caso (`Caso1` y `Caso2`)** con entorno clínico, objetos médicos interactivos y la enfermera de bienvenida.
- **Enfermera con voz 3D**: la locución proviene de su posición en el mundo, no de un audio global.
- **Postura y gesto por código**: la enfermera permanece quieta en reposo (solo respiración) y, al hablar, se inclina y gesticula con el brazo. La animación se aplica deformando la malla en tiempo real, ya que el modelo no tiene esqueleto.
- **Colisión con la enfermera** para impedir que el jugador la atraviese.
- **Audio de introducción global** (`GuionIntroduccion`) disponible en la escena base `SampleScene`.
- **Pipeline de renderizado URP** con perfiles para PC y móvil, y soporte de compilación a Windows y Android.

---

## Tecnologías

| Componente | Versión / Detalle |
|---|---|
| Motor | Unity **6000.3.24f1** (Unity 6.3 LTS) |
| Renderizado | Universal Render Pipeline (**URP 17.3.0**) |
| Interacción XR | XR Interaction Toolkit **3.3.2** |
| Entrada | Input System **1.20.0** |
| UI | UGUI 2.0.0, TextMesh Pro |
| Navegación | AI Navigation 2.0.14 |
| Lenguaje | C# |

El proyecto usa el **Input System** y su configuración de acciones se encuentra en `Assets/Samples/XR Interaction Toolkit/3.3.2/Starter Assets/XRI Default Input Actions.inputactions`.

---

## Requisitos

- **Unity Hub** con la versión **6000.3.24f1** instalada (o una versión 6000.3 LTS compatible).
- Módulos de compilación según la plataforma objetivo (por ejemplo, *Windows Build Support* o *Android Build Support* con OpenJDK y SDK/NDK).
- No se necesita visor VR para ejecutar el proyecto: el simulador XR se crea automáticamente con teclado y ratón.
- Para consultar el modelo de la enfermera en el Editor no se requiere ninguna herramienta externa; el FBX ya está importado con *Read/Write* activado.

---

## Flujo de la aplicación

```text
┌─────────────┐   INICIAR   ┌─────────────────┐   Caso 1   ┌─────────┐
│  MenuScene  │ ──────────▶ │ SeleccionCasos  │ ─────────▶ │ Caso1   │
│  (menú)     │             │ (selector)      │ ─────────▶ │ Caso2   │
└─────────────┘             └─────────────────┘   Caso 2   └─────────┘
      │                              │                      │
      │ SALIR                        │ ESC                  │ ESC
      ▼                              ▼                      ▼
  Cierra la app                MenuScene              MenuScene
```

1. **`MenuScene`**: el botón **INICIAR** carga `SeleccionCasos`; **SALIR** cierra la aplicación (en el Editor detiene el modo Play).
2. **`SeleccionCasos`**: permite cargar **Caso 1** o **Caso 2**. `ESC` vuelve al menú principal.
3. **`Caso1` / `Caso2`**: escena de simulación. `ESC` vuelve a `MenuScene`.
4. **`SampleScene`**: escena base/heredada con el entorno clínico y el audio de introducción global, sin la enfermera. No forma parte del flujo de menús, pero está incluida en el build.

---

## Escenas

Todas las escenas están registradas en **Build Profiles / Build Settings** (`ProjectSettings/EditorBuildSettings.asset`).

| Escena | Rol | Contenido clave |
|---|---|---|
| `Assets/Scenes/MenuScene.unity` | Menú principal | Logo, botones INICIAR / SALIR, `MenuManager` |
| `Assets/Scenes/SeleccionCasos.unity` | Selector de casos | Botones Caso 1 / Caso 2, `NavegacionCasos`, `NavegacionMando` |
| `Assets/Scenes/Caso1.unity` | Caso clínico 1 | Entorno clínico, XR Origin, objetos médicos interactivos, enfermera con `EnfermeraBienvenida` |
| `Assets/Scenes/Caso2.unity` | Caso clínico 2 | Misma base clínica y enfermera que `Caso1`, en escena independiente para alojar el contenido propio de cada caso |
| `Assets/Scenes/SampleScene.unity` | Escena base / introducción | Entorno clínico, XR Origin y `GuionIntroduccion` activo (sin enfermera) |

En `Caso1` y `Caso2` el objeto antiguo `GuionIntroduccion` está desactivado para evitar que suene un audio global junto con el audio 3D de la enfermera.

---

## Controles de teclado y ratón

El **XR Device Simulator** se instancia automáticamente al entrar en cualquier escena (también en compilaciones) gracias a `Assets/XRI/Settings/Resources/XRDeviceSimulatorSettings.asset`.

| Acción | Entrada |
|---|---|
| Moverse (XR Origin / cámara) | `W` `A` `S` `D` |
| Subir / bajar | `Q` / `E` |
| Mirar / girar la cabeza | Mover el **ratón** |
| Agarrar / soltar | `G` (grip) o **clic izquierdo** (trigger) |
| Botones del controlador simulado | `B`, `N`, `M`, `1`–`9` |
| Alternar foco entre dispositivos | `Tab` |
| Volver al menú | `ESC` |
| Bloquear / liberar el cursor | `\` |

> Documento original de la migración de controles: [`CONTROLES_TECLADO_RATON.md`](CONTROLES_TECLADO_RATON.md).

---

## Arquitectura del proyecto

### 1. Navegación y menús

Scripts ubicados en `Assets/Scrip/`:

| Script | Responsabilidad |
|---|---|
| **`MenuManager.cs`** | `Iniciar()` carga `SeleccionCasos`; `Salir()` cierra la aplicación (`Application.Quit()`) o detiene el modo Play en el Editor; `VolverAlMenu()` carga `MenuScene`. |
| **`NavegacionCasos.cs`** | Métodos para los botones del selector: `CargarEscena(nombre)`, `CargarCaso1()`, `CargarCaso2()` y `VolverAlMenu()`. |
| **`NavegacionMando.cs`** | Detecta `ESC` con el Input System y carga `escenaDestino` (por defecto `MenuScene`), restaurando `Time.timeScale = 1`. Ya no utiliza mando. |
| **`GamepadMove.cs`** | Script heredado de movimiento con gamepad. Queda **desactivado** en las escenas y se autodesactiva con un aviso en consola. |
| **`GyroLook.cs`** | Script heredado de orientación por giroscopio (`AttitudeSensor`). Queda **desactivado**; la cámara la controla el XR Origin con el simulador. |
| **`VirtualHands.cs`** | Script heredado que fijaba manos virtuales a la cámara. **Desactivado**; ahora las manos/controladores los mueve el XR Device Simulator para poder agarrar objetos con XRI. |
| **`MenuScenePS4Input.cs`** | Script heredado de entrada de menú con mando PS4. **Desactivado**; los menús usan el Input System con teclado y ratón. |

Los scripts heredados se conservan en el repositorio como referencia, pero no interfieren porque los componentes están desactivados en las escenas y, además, se desactivan a sí mismos en `OnEnable()`.

### 2. Enfermera de bienvenida

El componente **`EnfermeraBienvenida`** (`Assets/Scrip/EnfermeraBienvenida.cs`) está montado sobre la instancia de la enfermera (`nuse.fbx`) en `Caso1` y `Caso2`, en la misma posición (`x = 2.695`, `y = 0.041`, `z = 3.573`). Concentra cuatro responsabilidades:

#### a) Voz 3D

- Crea (o reutiliza) un hijo llamado **`EnfermeraVoz`** a la altura de la boca de la enfermera (`+1.35 m`).
- Configura un `AudioSource` con `spatialBlend = 1` (totalmente 3D), atenuación **Lineal** entre `1.5 m` y `40 m`, sin Doppler ni reverberación.
- Reproduce el clip de bienvenida (`Assets/Guion_Introduccion/luvvoice.com-20261222-wd1sjj.mp3`) **una sola vez** mediante `PlayOneShot`.

#### b) Activación por movimiento

- En `Start()` guarda la posición inicial del `CharacterController` del jugador (XR Origin) y de la cámara.
- En cada `Update()` compara el desplazamiento **horizontal**; cuando supera `movimientoMinimo` (`0.1 m`), dispara el audio.
- Si no hay `CharacterController`, usa la cámara como referencia.

#### c) Colisión

- En `Start()` crea un objeto independiente **`EnfermeraColision`** con un `CapsuleCollider` estático de radio `0.35 m` y altura `1.75 m`, centrado en la base de la enfermera y alineado con su rotación horizontal.
- La cápsula bloquea al `CharacterController` del jugador para que no pueda atravesar a la enfermera.
- Si la enfermera tiene un `Rigidbody` (por ejemplo, añadido en el Inspector), `Awake()` lo convierte en **cinemático y sin gravedad**, ya que la postura se anima moviendo el `Transform`.

#### d) Postura corporal y gesto al hablar

La malla `nuse.fbx` es un modelo **estático sin esqueleto ni animaciones** (≈ 375 000 vértices). Por eso, la postura se consigue deformando los vértices por código en tiempo real:

- **Detección de ejes:** el script deduce automáticamente qué eje de la malla es lateral, vertical y de profundidad, si el eje vertical está invertido y hacia dónde mira el frente (según la forma de los pies).
- **Pivotes:** hombro, codo y muñeca en coordenadas canónicas del modelo.
- **Pesos:** cada vértice del brazo recibe un peso `wArm` (cercanía al segmento hombro-codo-muñeca, con transición suave) y `wFore` (zona del antebrazo).
- **Poses de brazo** (ángulos en grados: bajar, adelantar, codo):

| Pose | Bajar | Adelantar | Codo | Uso |
|---|---|---|---|---|
| `PoseReposo` | 36° | 4° | 9° | Reposo, ambos brazos |
| `PoseHablarApoyado` | 36° | 4° | 10° | Brazo izquierdo mientras habla |
| `PoseHablarA` | 26° | 16° | 64° | Brazo derecho, gesto A |
| `PoseHablarB` | 24° | 22° | 84° | Brazo derecho, gesto B |

- **En reposo:** la enfermera está quieta, sin balanceo lateral (solo una respiración vertical muy leve).
- **Al hablar:** se inclina ligeramente hacia delante, cabecea y oscila; su brazo derecho alterna suavemente entre `PoseHablarA` y `PoseHablarB` a la velocidad marcada por `velocidadGesto`, mientras el brazo izquierdo permanece apoyado.
- **Al terminar el audio:** todas las mezclas vuelven progresivamente a la pose de reposo (`transicionHabla`).
- **Normales y límites:** se recalculan las normales ponderadas y se amplía el `bounds` de la malla. La malla solo se actualiza cuando cambian los pesos, como máximo cada `0.02 s`.
- **Requisito:** el FBX debe tener activado **Read/Write** (`isReadable: 1` en `nuse.fbx.meta`), ya que Unity debe permitir leer los vértices en tiempo de ejecución.

**Parámetros del Inspector (`EnfermeraBienvenida`)**

| Grupo | Campo | Valor por defecto | Descripción |
|---|---|---|---|
| Bienvenida | `clip` | mp3 de bienvenida | Locución que se reproduce |
| Bienvenida | `volumen` | `1` | Volumen de la locución |
| Bienvenida | `movimientoMinimo` | `0.1` | Desplazamiento horizontal mínimo para disparar el audio |
| Reposo | `amplitudRespiracion` | `0.008` | Amplitud vertical de la respiración (unidades de mundo) |
| Reposo | `velocidadRespiracion` | `1.6` | Velocidad de la respiración |
| Habla | `amplitudBalanceoHabla` | `2.2` | Balanceo lateral durante el habla (grados) |
| Habla | `inclinacionHabla` | `4` | Inclinación hacia delante al hablar (grados) |
| Habla | `cabeceoHabla` | `3` | Cabeceo al hablar (grados) |
| Habla | `reboteHabla` | `0.012` | Rebote vertical al hablar |
| Habla | `velocidadHabla` | `5.2` | Ritmo de las oscilaciones corporales |
| Habla | `transicionHabla` | `0.35` | Duración de la transición reposo ↔ habla (segundos) |
| Gesto | `velocidadGesto` | `2.6` | Velocidad de alternancia entre los gestos de brazo |
| Colisión | `radioColision` | `0.35` | Radio de la cápsula de colisión (metros) |
| Colisión | `alturaColision` | `1.75` | Altura de la cápsula de colisión (metros) |

### 3. Audio de introducción

El script **`GuionIntroduccion.cs`** (`Assets/Scrip/GuionIntroduccion.cs`) implementa una locución global en **2D**:

- Obtiene o crea un `AudioSource` en su propio objeto con `spatialBlend = 0`, sin loop.
- Guarda la posición inicial del jugador y dispara el clip una sola vez cuando el desplazamiento horizontal supera `movimientoMinimo` (`0.10 m`).
- Se encuentra **activo en `SampleScene`** y **desactivado en `Caso1` y `Caso2`**, donde la bienvenida corre a cargo de la enfermera con audio 3D.
- Si se quiere reutilizar como introducción global en otra escena, basta con añadir el componente, asignar el clip y ajustar `volumen` / `movimientoMinimo`.

### 4. Simulador XR y controles

- **`Assets/XRI/Settings/Resources/XRDeviceSimulatorSettings.asset`**
  - `m_AutomaticallyInstantiateSimulatorPrefab: 1` → el simulador se crea automáticamente.
  - `m_AutomaticallyInstantiateInEditorOnly: 0` → funciona también en compilaciones.
  - `m_UseClassic: 1` → usa el simulador clásico de XR Interaction Toolkit.
- **`XR Origin (XR Rig)`** (prefab de los Starter Assets de XRI): contiene la cámara y los controladores; el `TrackedPoseDriver` está activo y el `GyroLook` desactivado.
- **Acciones de entrada:** `XRI Default Input Actions.inputactions`, con los bindings de teclado/ratón del simulador.
- Al ejecutarse, el simulador crea la jerarquía de dispositivos (cabeza, mano izquierda/derecha) que permite mover el XR Origin y agarrar objetos con `G` o clic izquierdo.

### 5. Entorno, modelos y recursos

| Recurso | Ubicación | Descripción |
|---|---|---|
| Entorno clínico | `Assets/Model/Untitled.fbx` | Sala/consultorio utilizado como escenario base en las escenas de caso y en `SampleScene` |
| Enfermera | `Assets/Model/nurse/` | `source/nuse.fbx`, texturas PBR (`texture_pbr_20250901*.png`) y material `texture_pbr_20250901.mat` |
| Objetos médicos interactivos | `Assets/Model 1/` | `kit/First aid kit.fbx`, `Scalpel/Scalpel.fbx`, `Surgical scissors/Mayo+scissor.fbx` |
| Locución de bienvenida | `Assets/Guion_Introduccion/luvvoice.com-20261222-wd1sjj.mp3` | Clip usado por `EnfermeraBienvenida` (y por `GuionIntroduccion` en `SampleScene`) |
| Interfaz | `Assets/Ui/` | Logotipo e imagen de fondo del menú |
| Scripts | `Assets/Scrip/` | Lógica de menús, navegación, audio y enfermera |
| Configuración XRI | `Assets/XRI/Settings/` | Ajustes del simulador y capas de interacción |
| Samples de XRI | `Assets/Samples/XR Interaction Toolkit/3.3.2/Starter Assets/` | Prefab `XR Origin (XR Rig)`, simulador, acciones de entrada |
| Renderizado | `Assets/Settings/` | Perfiles URP (`PC_RPAsset`, `Mobile_RPAsset`, renderers, volumen global) |
| UI y fuentes | `Assets/TextMesh Pro/`, `Assets/Ui/` | Recursos de texto y gráficos |
| Texturas | `Assets/Textures/`, `Assets/texture/` | Texturas auxiliares de materiales |
| Plugins Android | `Assets/Plugins/Android/` | Plantillas Gradle y `gradleTemplate.properties` |

---

## Estructura del repositorio

```text
RVM/
├── Assets/
│   ├── Guion_Introduccion/      # Locución de bienvenida (.mp3)
│   ├── Model/
│   │   ├── Untitled.fbx         # Entorno clínico
│   │   └── nurse/               # Modelo, texturas y material de la enfermera
│   ├── Model 1/                 # Botiquín, bisturí y tijeras quirúrgicas
│   ├── Scenes/                  # MenuScene, SeleccionCasos, Caso1, Caso2, SampleScene
│   ├── Scrip/                   # Scripts C# del proyecto
│   ├── Samples/                 # XRI Starter Assets y Device Simulator
│   ├── Settings/                # Perfiles URP
│   ├── TextMesh Pro/            # Recursos de texto
│   ├── Textures/ · texture/     # Texturas
│   ├── Ui/                      # Logo y fondo del menú
│   └── XRI/                     # Ajustes de XR Interaction Toolkit
├── Packages/
│   └── manifest.json            # Dependencias del proyecto
├── ProjectSettings/             # Configuración de Unity y Build Settings
├── CONTROLES_TECLADO_RATON.md   # Detalle de la migración a teclado y ratón
├── .gitignore                   # Excluye Library, Temp, Logs, _Recovery, etc.
└── README.md
```

> `Library/`, `Temp/`, `Logs/`, `UserSettings/`, `_Recovery/` y los archivos generados por el IDE quedan fuera de Git.

---

## Puesta en marcha

1. Clona el repositorio:

   ```bash
   git clone https://github.com/mquiacno/RV_Medicina.git
   ```

2. Abre **Unity Hub → Add → Add project from disk** y selecciona la carpeta `RVM` (o su contenido).
3. Usa la versión **Unity 6000.3.24f1**. Si falta algún módulo, instálalo desde Unity Hub.
4. Espera a que Unity importe los paquetes y recursos (la primera importación puede tardar varios minutos).
5. Abre `Assets/Scenes/MenuScene.unity` y pulsa **Play**.
6. (Opcional) Genera una compilación desde **File → Build Profiles**; las cinco escenas ya están incluidas en el build.

**Prueba rápida en `Caso1` o `Caso2`:**

1. Abre la escena y pulsa **Play**.
2. En la consola debe aparecer `[EnfermeraBienvenida] Malla preparada. Vertices con postura: <N>`.
3. La enfermera debe estar quieta, con los brazos abajo.
4. Muévete con `WASD`: se activará la locución 3D desde su posición y empezará a inclinarse y gesticular con la mano.
5. Intenta caminar hacia ella: debes detenerte a unos `0.55 m` de su centro (radio de la cápsula + radio del jugador).
6. Al terminar el audio volverá a la postura de reposo. Pulsa `ESC` para volver al menú.

---

## Solución de problemas

| Síntoma | Causa probable | Solución |
|---|---|---|
| La enfermera no mueve los brazos y en consola aparece «La malla no es legible» | El FBX se reimportó sin *Read/Write* | Selecciona `Assets/Model/nurse/source/nuse.fbx`, activa **Read/Write** en el Inspector y pulsa **Apply** (o revisa `isReadable: 1` en `nuse.fbx.meta`) |
| La enfermera no se mueve ni habla | El componente no está presente o está desactivado en la escena | Revisa que el objeto de la enfermera tenga `EnfermeraBienvenida` activo y el `clip` asignado |
| El audio de bienvenida suena dos veces | `GuionIntroduccion` sigue activo en la escena de caso | Desactiva el objeto `GuionIntroduccion` en `Caso1` / `Caso2` |
| El jugador atraviesa a la enfermera | No se creó `EnfermeraColision` o el jugador no usa `CharacterController` | Comprueba en la jerarquía durante Play que exista `EnfermeraColision` con su `CapsuleCollider`; verifica el `CharacterController` del XR Origin |
| La enfermera se hunde o tiembla | Tiene un `Rigidbody` dinámico con gravedad | El script lo pasa a cinemático en `Awake()`; si persiste, elimina el `Rigidbody` o marca **Is Kinematic** y desactiva **Use Gravity** |
| El ratón no gira la cámara | El cursor está bloqueado/desbloqueado en el estado equivocado | Pulsa `\` para alternar el bloqueo del cursor del simulador |
| No se puede volver con `ESC` | El objeto `NavegacionMando` está desactivado o sin `escenaDestino` | Actívalo en la escena y deja `escenaDestino = MenuScene` |
| La consola muestra avisos de `GamepadMove`, `VirtualHands`, etc. | Scripts heredados desactivados | Es el comportamiento esperado; se autodesactivan para no interferir |

---

## Notas técnicas y limitaciones

- **Animación procedural de la enfermera:** al no existir esqueleto ni clips en `nuse.fbx`, el gesto se logra deformando la malla desde C#. No es una animación esqueletal real: las poses y pesos están definidos para el modelo actual y pueden requerir ajustes si se cambia de modelo.
- **Coste de la deformación:** se procesan únicamente los vértices de los brazos y solo cuando cambian los pesos (máximo cada `0.02 s`). La malla original tiene ~375 000 vértices, por lo que el arranque calcula los pesos una sola vez.
- **Controles heredados:** el código de gamepad/giroscopio se conserva pero está desactivado. Para volver a usar un visor VR real habría que reactivar los componentes correspondientes y desactivar la instanciación automática del simulador.
- **`Caso1` y `Caso2`** comparten actualmente el mismo entorno base, props y enfermera; están separados como escenas para incorporar el contenido específico de cada caso.
- **`SampleScene`** se mantiene como escena base con el audio global de introducción; no está conectada al flujo de menús.
- **`_Recovery/`**: copia de seguridad local de archivos originales antes de la migración a teclado/ratón. Está excluida de Git mediante `.gitignore`.

---

## Equipo

- [@mquiacno](https://github.com/mquiacno) — Autor principal
- [@carltofen1](https://github.com/carltofen1) — Autor principal
- [@ALDREZZ2](https://github.com/ALDREZZ2) — Autor principal
