# RV Medicina — controles con teclado y ratón

Se quitaron los controles de mando (gamepad) y giroscopio:

- `GamepadMove`, `GyroLook`, `VirtualHands` y `MenuScenePS4Input` quedaron **desactivados** en las escenas.
- `NavegacionMando` ahora solo usa **ESC** para volver al menú.
- Se activó el **XR Device Simulator** del XR Interaction Toolkit para todas las escenas.

## Controles

| Acción | Tecla / ratón |
|---|---|
| Moverse (XR Origin / cámara) | `W` `A` `S` `D` |
| Subir / bajar | `Q` / `E` |
| Mirar (girar la cabeza) | Mover el **ratón** |
| Agarrar / soltar | `G` (grip) o **clic izquierdo** (trigger) |
| Botones del controlador simulado | `B`, `N`, `M`, `1`–`9` |
| Alternar foco entre dispositivos | `Tab` |
| Volver al menú | `ESC` |

El simulador se crea automáticamente al entrar en cualquier escena, también en builds.

## Cambios principales

- `Assets/XRI/Settings/Resources/XRDeviceSimulatorSettings.asset`
  - Auto-instantiate: activado
  - Solo editor: desactivado (funciona en compilaciones)
  - Simulador clásico: activado
- Escenas `Caso1`, `Caso2` y `SampleScene`: componentes de mando/giroscopio desactivados.
- Scripts limpios para no usar `Gamepad` ni `AttitudeSensor`.

Si el ratón queda bloqueado, pulsa `\` para alternar el cursor lock del simulador.

Copia de seguridad de los archivos originales en `_Recovery/KeyboardMouse_20261221_102140`.
