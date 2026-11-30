# Hito 5C — Presentación FPS sin manos

> Ajuste vigente del trapeador: [EncuadreTrapeadorInferior.md](EncuadreTrapeadorInferior.md). Ahora entra por el borde inferior al 75–80 % del ancho y usa una longitud FPS constante. Las referencias de este documento a adaptar su longitud o a un anclaje fuera del lateral derecho corresponden al encuadre anterior. La bolsa y la esponja conservan esta presentación.

15 de noviembre de 2026. Unity 6000.6.0f1, URP 17.6.0 e Input System 1.20.0. Esta revisión sustituye la presentación con manos de `CorreccionTrapeadorYSombra.md`. El alcance termina en Hito 5C.

## Resultado y recursos

**Ninguna de las tres herramientas crea manos, brazos, dedos o mangas FPS.** `MissionPolish` conserva su integración, pero `ToolGripPresentation` instancia únicamente los modelos de herramientas. Se retiró también la generación de manos de la herramienta de Editor. El prefab, la clase y los metadatos históricos de manos se conservan sin uso en ejecución. `handModel` queda oculto en el Inspector para evitar que se confunda con una opción activa.

La sombra usa el cuerpo anatómico existente y sus herramientas independientes en `ShadowsOnly`. Conserva su agarre, solape de articulaciones, orientación vertical y seguimiento horizontal del jugador. Todas las representaciones FPS tienen sombras desactivadas. No se modificaron la geometría corporal ni su prefab en esta revisión.

- **Bolsa:** se sustituyen visualmente la esfera y el cuello cerrados por `Resources/Tools/BolsaAbiertaFPS.prefab`. Su malla compartida tiene boca sin tapa, borde, pliegues, pared interior y fondo; dos materiales URP/Lit separan exterior e interior. La cámara ve la boca y parte de la cavidad desde el borde inferior derecho; el cuerpo sale del encuadre. Cerca de paredes o superficies se aproxima y escala conjuntamente para conservar el tamaño aparente y evitar que el escenario oculte la abertura. Se reutiliza la reacción confirmada existente de 0.22 s con un tirón de 1.5 cm y una rotación pequeña. No se añade bloqueo a E ni una confirmación por cada elemento de una cadena. No hace falta aportar un recurso para que funcione; un FBX artístico de bolsa negra abierta con pliegues podría sustituir el prefab más adelante. La bolsa de la sombra conserva su representación de agarre independiente.
- **Esponja:** descansa baja, entra desde ese borde al recibir `ToolCleaningController.ContactChanged`, orienta su cara según la normal física y frota 2.5 cm lateralmente y 1.5 cm longitudinalmente a 4.2 Hz. El semigrosor de 3.5 cm sitúa su cara inferior sobre el impacto real. La entrada y retirada se interpolan. No se modifica el raycast ni la posición del pincel.
- **Trapeador:** se conserva el mango y el algodón ya creados. El cabezal mantiene el apoyo físico al limpiar, mientras el extremo cercano del mango se calcula fuera del borde inferior derecho, también al mirar hacia abajo o aproximarse a una pared. El mango conecta esos dos extremos y acompaña el barrido como una pieza. En reposo queda bajo y recogido en pantalla. La representación FPS adapta su longitud visible al encuadre; el trapeador corporal de sombra conserva los 1.8 m. Cerca de los pies se reduce el recorrido; junto a obstáculos se reduce el barrido y el tamaño visual del algodón. La unión del mango se calcula con esa misma escala para que nunca quede suspendida sobre el cabezal. El ritmo base sigue siendo 1.15 Hz, con amplitud máxima longitudinal de 14 cm y lateral de 6 cm.

Se reutilizan todos los audios, canales de Opciones, partículas y eventos de confirmación. Las compras, las mejoras equipadas en el HUD, los contadores, el transporte con E, las pilas y el guardado no cambian.

## Configuración

Seleccionar `Assets/_Project/Resources/Tools/RespuestaHerramientas.asset`:

| Campo | Valor | Función |
|---|---|---|
| `openBagModel` | `BolsaAbiertaFPS.prefab` | Referencia sustituible por otro modelo abierto |
| `bagViewport` | (0.98, 0.26, 0.70) | Boca cerca del borde derecho |
| `bagMouthNormal` | (-0.78, 0.52, -0.34) | Apertura hacia la cámara |
| `spongeViewport` | (0.62, 0.20, 0.65) | Reposo bajo |
| `mopIdleViewport` | (0.74, 0.24, 0.95) | Cabezal bajo en reposo |
| `mopOutsideViewport` | (1.10, 0.06, 0.50) | Extremo cercano fuera del borde derecho; mantener X > 1 |
| `spongeStroke` | (0.025, 0, 0.015) m | Recorrido visual corto |

En los campos `Viewport`, X/Y son proporciones de pantalla y Z es profundidad en metros desde la cámara. No alteran el alcance de interacción o limpieza. `contactResponse`, `returnResponse`, `equipDuration` y `pickupDuration` conservan la configuración existente.

El prefab ya viene conectado. Para recuperar únicamente un recurso ausente: `Aqui No Paso Nada > Hito 5C > Crear bolsa abierta FPS ausente`. El generador reutiliza recursos existentes y respeta una referencia personalizada; no reconstruye escenas ni sobrescribe prefabs. También está integrado en la preparación general de recursos del hito.

## Archivos de esta revisión

Modificados, bajo `Assets/_Project/`:

- `Scripts/Tools/ToolGripPresentation.cs`: elimina instanciación y activación de anatomía FPS; conserva proxies de sombra.
- `Scripts/Tools/ToolViewMotion.cs`: reposos por encuadre, frotado corto y reacción discreta de bolsa.
- `Scripts/Tools/ToolResponseSettings.cs` y `Resources/Tools/RespuestaHerramientas.asset`: referencia de bolsa y encuadres configurables.
- `Scripts/Tools/MopGripModel.cs`: unión del mango coherente con la escala del algodón.
- `Editor/Hito5CGripAssets.cs` y `Editor/Hito5CAssets.cs`: recursos reproducibles sin volver a crear manos.
- `Tests/Editor/GripGeometryTests.cs`: sustituye el requisito de manos por recursos actuales y verifica la unión en cuatro escalas; conserva la anatomía de sombra.
- `Tests/PlayMode/Hito5CSensationTests.cs`, `.Capture.cs` y `.Grip.cs`: retorno al reposo, pruebas independientes de sombra, ausencia de manos y mango fuera de cuadro.

Creados con sus `.meta`:

- `Scripts/Tools/MopFirstPersonPose.cs`.
- `Editor/Hito5CFpsAssets.cs`.
- `Tests/Editor/OpenBagGeometryTests.cs`.
- `Tests/PlayMode/Hito5CSensationTests.Framing.cs`.
- `Resources/Tools/BolsaAbiertaFPS.prefab`.
- `Art/Tools/Hito5C/BolsaAbiertaFPS.asset`, `BolsaExteriorFPS.mat` y `BolsaInteriorFPS.mat`.

Documentación: `AGENTS.md`, este informe, `ReporteHito5C_SensacionDeLimpieza.md`, aviso histórico en `CorreccionTrapeadorYSombra.md` y evidencia en `Documentation/Verification/Hito5CFps/`.

## Comprobaciones ejecutadas

| Ejecución | Resultado | Evidencia |
|---|---|---|
| Suite completa de Editor | **135 / 135**, cero fallos | [EditMode.xml](Verification/Hito5CFps/EditMode.xml) |
| Regresión de limpieza, pausa, sombras, checkpoints anteriores y SinRastro | **70 / 70**, cero fallos | [PlayModeFinal.xml](Verification/Hito5CFps/PlayModeFinal.xml) |
| Repetición final de presentación después de evitar la oclusión de bolsa | **18 / 18**, cero fallos | [FinalPresentation.xml](Verification/Hito5CFps/FinalPresentation.xml) |
| Continuidad de sombra renderizada | **9 / 9**, 100 % de los píxeles de cada máscara en la silueta principal | JSON de sombras y [Audit.json](Verification/Hito5CFps/Audit.json) |
| Auditoría de los 1,166 archivos originales | Diez escenas y todos los metadatos originales conservados; sin cambios en Packages, ProjectSettings ni sistemas protegidos; copia verificada idéntica a Assets de origen | [Audit.json](Verification/Hito5CFps/Audit.json) |

Los 18 casos finales son una repetición del subconjunto de presentación incluido en la regresión, no 18 casos únicos adicionales. Las nueve mediciones de sombra también están incluidas en esos casos. Se revisaron capturas representativas y fotogramas de los barridos; se generaron 113 PNG de evidencia.

La matriz cubre las tres herramientas, frente/piso/pared, contacto real de esponja y trapeador y reducción del barrido cerca de los pies, en los tres contratos a **1280 × 720 y 1920 × 1080**. La prueba de bolsa comprueba además que una pared no quede entre la cámara y su boca. Se mantienen recogida triple real del salón con una confirmación, pila de cinco sillas en la quinta, E para recoger/colocar, volúmenes, restauración exacta de máscara parcial y mueble, reinicio sin repetir efectos y Esc durante el frotado.

El audio capturado es estéreo a **48 kHz**, con 4.992 s por clip. Esponja y trapeador tienen RMS **0** en el tramo interior de pausa y al continuar sin contacto; el siguiente contacto vuelve a producir señal. [Media.json](Verification/Hito5CFps/Media.json) contiene las medidas.

Los recorridos utilizan Unity real, Play Mode, Input System simulado y perfiles temporales en la copia aislada `Logs/Hito4CVerification`. Se entra por SinRastro y se carga el contrato oficial mediante la sesión de campaña. No se cierra la instancia de Unity del usuario ni se escribe su perfil personal.

Se mantienen las comprobaciones independientes de geometría anatómica y sombra renderizada con la dirección de luz de cada contrato. Las capturas aisladas de sombra utilizan temporalmente una superficie neutra y capas de prueba para medir continuidad sin que las sombras del escenario oculten articulaciones; no sustituyen el piso de la escena oficial. Las capturas normales muestran las escenas reales.

En la primera ejecución de presentación hubo tres fallos de instrumentación del retorno de esponja: la captura cambiaba la proporción de cámara después de medir el reposo. Se fijó 16:9 antes de medir y se conservó el umbral de 1 cm. La revisión de imágenes también detectó una separación visual al reducir el algodón junto a paredes; se corrigió el inicio del mango y se añadieron pruebas específicas. Los resultados finales enlazados corresponden al código corregido.

Una selección inicial de regresión incluyó por error los tres generadores explícitos de checkpoints históricos anteriores al arte. Sus protecciones rechazaron sobrescribir la evidencia ya existente. Se corrigió la selección para ejecutar únicamente la carga de esos checkpoints; la regresión final pasó los 70 casos y no se recrearon los guardados anteriores. `Presentation.xml` y `PlayMode.xml` conservan los intentos iniciales; los archivos finales válidos son los de la tabla.

## Clips y capturas finales

Cada clip contiene 150 fotogramas a 30 fps, HUD a 1280 × 720 y audio nativo del motor, sin añadir sonidos en edición. Se graban en la quinta desde una sesión iniciada en SinRastro. Se oculta solo el aviso de cursor liberado de la ejecución batch. La codificación MP4 utiliza FFmpeg fuera de Assets; no se añadió un paquete al juego.

- [Bolsa: reposo, recogida con E y tirón](Verification/Hito5CFps/Bolsa.mp4).
- [Esponja: entrada, frotado, pausa y nuevo contacto](Verification/Hito5CFps/Esponja.mp4).
- [Trapeador: empujar/recoger, pausa y nuevo contacto](Verification/Hito5CFps/Trapeador.mp4).
- [Medidas de audio y vídeo](Verification/Hito5CFps/Media.json).

En esponja y trapeador: reposo inicial, contacto desde aproximadamente 1 s, pausa entre 3–3.6 s, reanudación en reposo y nuevo contacto desde 4.1 s. Los WAV de captura también están disponibles en la misma carpeta.

Muestras de la matriz de encuadre:

- [Bolsa a 720p](Verification/Hito5CFps/contrato-02_720_1_Frente.png) y [1080p](Verification/Hito5CFps/contrato-02_1080_1_Frente.png).
- [Esponja en contacto a 720p](Verification/Hito5CFps/contrato-02_720_2_Contacto.png) y [1080p](Verification/Hito5CFps/contrato-02_1080_2_Contacto.png).
- [Trapeador en contacto a 720p](Verification/Hito5CFps/contrato-02_720_3_Contacto.png), [1080p](Verification/Hito5CFps/contrato-02_1080_3_Contacto.png), [junto a una pared](Verification/Hito5CFps/contrato-02_720_3_Pared.png) y [cerca de los pies](Verification/Hito5CFps/contrato-02_720_3_Pies.png).
- [Cadena de tres grupos del salón](Verification/Hito5CFps/contrato-03_08_CadenaTresGrupos.png), [pila de cinco sillas](Verification/Hito5CFps/contrato-02_08_PilaCincoSillas.png) y [sombra trapeando en la quinta](Verification/Hito5CFps/contrato-02_14_SombraTrapeando.png).

La carpeta incluye las mismas vistas frente/piso/pared de las tres herramientas en los tres contratos, a ambas resoluciones.

## Cómo probar en Unity

1. Salir de Play Mode si estaba abierto, esperar la importación y abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity`. No regenerar escenas. Entrar a un contrato disponible.
2. En Game, seleccionar 1280 × 720. Pulsar 1, 2 y 3 mirando al frente, al piso y junto a una pared: no debe aparecer anatomía FPS. La mira y los textos del HUD deben permanecer legibles. Repetir a 1920 × 1080.
3. Con 1, recoger con E. Comprobar boca de bolsa, interior, tirón leve y posibilidad de recoger de nuevo inmediatamente. Con bolsa industrial, recoger grupos próximos del salón y verificar un único aviso con el total.
4. Con 2, mantener clic sobre una mancha que requiera esponja: entra desde abajo, apoya su cara y frota donde se borra la suciedad. Soltar o apartar la mira; debe retirarse por el borde inferior sin seguir sonando.
5. Con 3, completar un ciclo de barrido sobre una mancha de piso. Mirar cerca de los pies y junto a una pared: el cabezal conserva apoyo, el mango conecta el cabezal con el borde inferior derecho y su extremo cercano sigue fuera de pantalla. Recorrer la mancha para terminarla.
6. Pulsar Esc durante la limpieza. Soltar el clic en pausa, continuar y comprobar reposo y silencio. Un nuevo clic con contacto válido debe reactivar la respuesta.
7. Guardar una mancha parcial y un mueble colocado, volver a SinRastro y continuar. Revisar máscara, estado del mueble y contadores; no debe reproducirse una tarea anterior.
8. Bajo el sol de la quinta y la luz del salón, comprobar que el cuerpo conserva su sombra y su pose de agarre, sin otra sombra de las herramientas FPS.

## Límites

Las pruebas son recorridos automatizados en Play Mode; no se presenta una sesión manual con captura nativa del mouse. Las capturas y clips permiten revisar encuadre, movimiento y salida de audio. Queda por valorar personalmente el tamaño aparente, la comodidad del barrido durante una partida prolongada y el aspecto de plástico de la bolsa procedural. No se importó un modelo artístico externo ni se presenta esta bolsa como arte final. No se hizo una compilación nueva de Windows ni medición de FPS.
