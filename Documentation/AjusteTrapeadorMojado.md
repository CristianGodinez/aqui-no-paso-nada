# Hito 5C — Respuesta de algodón mojado al caminar y girar

El usuario aprobó el frotado y pidió reducir el movimiento de las mechas al trasladarse o mover la cámara. El ajuste conserva el encuadre y la animación de limpieza. A petición posterior del usuario, también se engrosó el mango.

## Cambio

Antes, las partículas libres permanecían en coordenadas del mundo mientras el cabezal se movía con el jugador. Eso provocaba tirones y grandes oscilaciones. Ahora, fuera del contacto de limpieza, el conjunto acompaña la mayor parte del movimiento del cabezal y pierde antes la velocidad relativa. Se transportan tanto las posiciones actuales como las anteriores, para evitar que el desplazamiento del jugador se convierta en un impulso artificial del algodón.

Se usa `ToolViewMotion.HasContact` para escoger el perfil. Durante contacto válido no se aplica el transporte adicional ni la nueva amortiguación: la simulación de frotado conserva sus parámetros. La gravedad, el apoyo y las colisiones siguen activos en ambos perfiles; las hebras continúan siendo flexibles.

En `Assets/_Project/Resources/Tools/FibrasTrapeador.asset`, sección «Algodón mojado fuera de la limpieza»:

| Parámetro nuevo | Valor | Efecto |
|---|---|---|
| `carriedMotionFollow` | 0.90 | Acompaña el 90 % del cambio de referencia del cabezal |
| `carriedDamping` | 14 | Apaga rápidamente oscilaciones residuales |
| `carriedMaximumSpeed` | 0.65 m/s | Limita el movimiento relativo de las mechas |

Para limpiar se conservan `damping = 2.2` y `maximumSpeed = 3`, además de todos los parámetros originales de geometría, gravedad, fricción y flexión. Se mantienen las cuatro variantes, incluida industrial, la sombra independiente y los controles.

## Mango más grueso

El diámetro pasa de **2.8 a 3.6 cm**, aproximadamente un 29 % más grueso. La virola azul pasa a unos **4.9 cm** para envolverlo correctamente. La longitud y la posición del cabezal se conservan.

El parámetro compartido está en `Assets/_Project/Resources/Tools/RespuestaHerramientas.asset`, campo `mopHandleDiameter = 0.036`. Se aplica tanto a la vista FPS como a la sombra y a los cuatro niveles de mejora. El prefab conserva el mismo GUID y muestra el grosor nuevo en su vista previa. Para cambiar el valor, salir de Play, editar ese asset y volver a entrar.

## Archivos

Modificados bajo `Assets/_Project/`:

- `Scripts/Tools/MopFiberSettings.cs` y `Resources/Tools/FibrasTrapeador.asset`: tres parámetros de transporte separados del frotado.
- `Scripts/Tools/MopFiberSolver.cs`: transporte coherente de posiciones actuales/anteriores y perfil amortiguado opcional.
- `Scripts/Tools/MopCottonDynamics.cs`: selecciona el perfil por contacto real en vista FPS y sombra.
- `Scripts/Tools/ToolGripPresentation.cs`: referencia explícita a `ToolViewMotion`.
- `Tests/PlayMode/Hito5CSensationTests.cs`: nueva carpeta de evidencia.
- `Scripts/Tools/MopGripModel.cs`, `ToolResponseSettings.cs`, `Resources/Tools/RespuestaHerramientas.asset` y `Resources/Tools/TrapeadorConAgarre.prefab`: diámetro y virola proporcionada, con longitud conservada.
- `Editor/Hito5CFiberAssets.cs`: aplica el grosor compartido en futuras preparaciones del prefab.
- `Tests/PlayMode/Hito5CSensationTests.MopBottom.cs`: comprueba grosor de vista y sombra en todos los niveles.

Creados con sus `.meta`: `Tests/Editor/WetMopResponseTests.cs`, `Tests/PlayMode/Hito5CSensationTests.WetCarry.cs` y `Tests/PlayMode/ShadowCaptureFrame.cs`. Se ajustó también `Hito5CSensationTests.Grip.cs` para tomar las capturas después de que terminen las actualizaciones de pose y agarre.

Actualizados `AGENTS.md`, el reporte principal de Hito 5C y la referencia de algodón físico. No se modificaron `MopFirstPersonPose`, `ToolViewMotion`, mallas fuente, materiales, escenas, balance, raycasts, máscaras ni archivos de guardado. El código C# nuevo/modificado no tiene comentarios.

## Pruebas reales

| Prueba | Resultado | Evidencia |
|---|---|---|
| Física, perfiles y grosor de Editor | **6/6**, cero fallos | [EditorFinal.xml](Verification/TrapeadorMojado/EditorFinal.xml) |
| Movimiento, limpieza, pausa, variantes, sombra y checkpoints | **24/24**, cero fallos | [PlayMode.xml](Verification/TrapeadorMojado/PlayMode.xml) |
| Repetición final con mango grueso: movimiento, contacto, pausa, sombra y cuatro variantes | **12/12**, cero fallos | [PlayModeCierre.xml](Verification/TrapeadorMojado/PlayModeCierre.xml) |
| Comprobación de sombras y recogida/apilado con mango grueso | **6/6**, cero fallos | [SombrasFinal.xml](Verification/TrapeadorMojado/SombrasFinal.xml) |
| Matriz de tres contratos × cuatro variantes × tres contactos | 36 combinaciones incluidas en Play Mode | [Audit.json](Verification/TrapeadorMojado/Audit.json) |
| Preservación | Diez escenas, metadatos y archivos de animación aprobados conservados; origen idéntico a la copia probada | [Audit.json](Verification/TrapeadorMojado/Audit.json) |

Los 12 casos finales repiten un subconjunto de los 24 de regresión después de engrosar el mango; no son 12 casos únicos adicionales.

En una prueba controlada con marcha y giro oscilante, la desviación máxima media de las puntas respecto al reposo pasó de **0.2849 m a 0.0413 m**, aproximadamente un **85 % menos**. Es una medida del ensayo, no un porcentaje universal para cualquier movimiento. Otra prueba varía los tres parámetros nuevos hasta extremos y comprueba que, en modo de limpieza, las posiciones resultan exactamente iguales a las de la simulación original.

En Play Mode se usan W y eventos reales del Mouse a través de Input System con el CharacterController activo. En la quinta se recorrieron 2.54 m y se alcanzaron giros de unos 20 grados. Se verificó la entrada al perfil de limpieza mediante contacto real, además de máscara local, pausa, recogida múltiple, pilas, E, las cuatro mejoras, sombra y carga de checkpoints anteriores al arte. Se utilizaron perfiles temporales en `Logs/Hito4CVerification`; no se tocó la partida personal ni se cerró su Unity.

## Clip y reproducción

[Clip de 1080p con HUD y audio](Verification/TrapeadorMojado/Mojado1080.mp4), 240 frames a 30 fps, ocho segundos. Primero cámara y caminata; después contacto y limpieza; al final vuelta al reposo. [Datos de audio/vídeo](Verification/TrapeadorMojado/Media.json) y [movimiento real medido](Verification/TrapeadorMojado/contrato-02_CaminarYGirar.json).

Para probar personalmente:

1. Salir de Play, esperar la importación y entrar desde `Assets/_Project/Scenes/Hito4A_SinRastro.unity`.
2. Equipar el trapeador con 3, caminar y mover la cámara a ambos lados y arriba/abajo. El algodón debe acompañar el mango como una masa más compacta, sin el latigazo anterior.
3. Frotar una mancha: el comportamiento de limpieza aprobado debe mantenerse.
4. Soltar, girar y volver a caminar; comprobar la caída amortiguada. Repetir Esc durante una pasada y continuar sin clic.

Las primeras repeticiones con mango grueso fallaron en la medición de continuidad de sombras: la captura podía congelar una pose entre actualizaciones y el filtro de contraste omitía la penumbra tenue del mango. Una comparación de diámetros en una pose completa confirmó la continuidad. Se añadió un sincronizador de prueba al final de LateUpdate y el filtro de diferencia RGB pasó de más de 10 a al menos 3, con una comprobación adicional que descarta una máscara excesiva de ruido de fondo. Se conserva la exigencia de más del 97 % de píxeles conectados. No se modificaron luces, materiales ni la sombra del juego. `PlayModeFinal.xml` y `PlayModeEntrega.xml` conservan los intentos fallidos; `SombrasFinal.xml` y `PlayModeCierre.xml` documentan las repeticiones corregidas.

Las pruebas son automatizadas en Play Mode. Queda valorar personalmente si esta amortiguación transmite el peso deseado. No se hizo una compilación nueva de Windows ni una medición de FPS de esa compilación.
