# Colocación manual y caída física de muebles

Fecha: 27 de octubre de 2026. Ajuste solicitado durante Hito 4C.5; no inicia Hito 5.

El 28 de octubre se corrigieron bloqueos falsos del apuntado y la consulta de posiciones físicas anteriores, conservando los controles y parámetros. Consultar [la corrección de detección](C:/Proyectos/AquiNoPasoNada/Documentation/CorreccionDeteccionDestinoMuebles.md).

## Comportamiento

- **E al apuntar a un mueble pendiente:** recogerlo y mostrar su destino.
- **Tener la mira cerca de la silueta libre desde hasta 3 metros y pulsar E:** confirmar la colocación. Acercarse por sí solo ya no acomoda el mueble. El HUD muestra `[E] Colocar en su destino` cuando se cumplen distancia, cercanía de la mira, espacio y línea de visión. El rango se mide horizontalmente para mantener la misma comodidad en las pilas. Se conserva el acolchado de 0.15 m y se añade un margen de pantalla del 12 % de su altura. Consulta [la colocación asistida vigente](C:/Proyectos/AquiNoPasoNada/Documentation/ColocacionAsistidaMuebles.md); las cifras de pruebas de este reporte corresponden a la entrega anterior.
- **E fuera del destino válido:** soltarlo cerca del jugador, con tamaño de suelo, colliders simples, Rigidbody, gravedad y un pequeño impulso. Se puede volver a recoger después de caer.
- La silueta verde del destino se ve a través de paredes, mesas y otros obstáculos mientras se transporta ese mueble. La visibilidad no elimina las comprobaciones físicas de colocación.
- Soltar no completa el objetivo, no aumenta contadores y no consume capacidad de las pilas. Colocar correctamente suma una sola vez. Los muebles ya colocados permanecen fijos.
- Al volver a recoger se elimina el movimiento físico; el mueble conserva la pose y escala de transporte aprobadas, sin arrastrar velocidad o interpolación del Rigidbody.
- Si no existe espacio seguro cerca del jugador, el mueble permanece en la mano y el HUD solicita separarse de los obstáculos. No se genera dentro de una pared. Si una caída atraviesa excepcionalmente el soporte y desciende cuatro metros, se recupera en el último punto de suelta, sin sumar progreso.

`Cancel()` queda reservado para reinicio o desactivación interna: restaura el último punto de recogida. La tecla E ya no ejecuta esa devolución. Reiniciar la misión recarga sus posiciones iniciales y elimina los cuerpos físicos creados durante la partida. Como antes, no se guardan poses ni objetivos a mitad de misión.

## Configuración

Seleccionar `Assets/_Project/Resources/Furniture/TransporteMuebles.asset` en Project:

| Parámetro | Valor inicial | Uso |
|---|---:|---|
| Placement Distance | 3 m | Rango horizontal desde el jugador al destino |
| Aim Padding | 0.15 m | Margen adicional para apuntar alrededor de la silueta |
| Aim Screen Margin | 0.12 | Margen adicional en pantalla, como fracción de su altura |
| Mass | 4 kg | Masa del mueble soltado |
| Drop Distance | 1.1 m | Separación horizontal mínima; aumenta si el volumen lo necesita |
| Drop Height | 0.65 m | Altura de suelta sobre los pies; se adapta a una cámara baja |
| Drop Lift | 0.35 m | Segundo intento por encima del primero |
| Clearance | 0.05 m | Margen de seguridad del volumen |
| Forward Speed | 0.35 m/s | Impulso horizontal inicial |
| Angular Speed | 0.4 rad/s | Giro inicial suave |
| Linear Damping | 0.25 | Amortiguación de traslación |
| Angular Damping | 1.5 | Amortiguación del giro |
| Recovery Depth | 4 m | Recuperación bajo el soporte |
| Destination Material | DestinoVisible | Silueta compartida visible a través de obstáculos |

La búsqueda comprueba ocho direcciones y dos alturas próximas al jugador, rechaza solapes y trayectorias bloqueadas y exige un soporte debajo. La caída usa detección continua, gravedad y colliders existentes; no añade MeshCollider. El Rigidbody se crea al soltar por primera vez y permanece cinemático después de recoger o colocar.

`DestinoVisible.mat` usa el shader integrado `Hidden/Internal-Colored`, prueba de profundidad `Always`, escritura de profundidad desactivada, doble cara y transparencia verde. Solo sustituye los materiales de la silueta durante el transporte; al terminar se restauran sus materiales y propiedades anteriores. El resaltado temporal con R conserva sus materiales y funcionamiento.

El recurso compartido se carga al habilitar el controlador, por lo que funciona en las escenas existentes y en las reconstrucciones futuras sin reescribir sus objetos. `FurnitureHandlingAssets.Ensure()` permite crear los recursos si no existen; respeta una configuración ya creada.

## Archivos de esta corrección

Modificados:

- `Assets/_Project/Scripts/Furniture/CarryableFurniture.cs`: congelación física al recoger, suelta y recuperación de escala/colliders.
- `Assets/_Project/Scripts/Furniture/FurnitureCarryController.cs`: E para colocar o soltar, eliminación del encaje automático, validaciones y mensajes.
- `Assets/_Project/Scripts/Missions/MissionTutorial.cs`: tutorial de los nuevos controles.
- `Assets/_Project/Scripts/UI/MissionHud.cs`: actualización del texto de controles serializado en las escenas existentes.
- `Assets/_Project/Editor/MissionHudBuilder.cs`: controles correctos para reconstrucciones futuras.
- `Assets/_Project/Tests/PlayMode/MissionGameplayTests.cs`, `ChairStackGameplayTests.cs` y `CarnitaCampaignTests.cs`: sustitución de expectativas antiguas, suelta/colocación de las 24 Meshy con E y prueba de las cuatro pilas desde el suelo.
- `AGENTS.md`, `README.md`, `Documentation/ApiladoSillasNivel2.md` y `Documentation/CorreccionTodoOrdenableSalon.md`: instrucciones actuales y distinción de las pruebas históricas.

Creados, con sus `.meta` bajo Assets:

- `Scripts/Furniture/FurnitureHandlingSettings.cs`: parámetros compartidos.
- `Scripts/Furniture/FurnitureDestinationVisual.cs`: aplicación/restauración de la silueta.
- `Scripts/Furniture/FurnitureDropPlacement.cs`: búsqueda de espacio para soltar.
- `Scripts/Furniture/FurnitureDropBody.cs`: caída, congelación y recuperación.
- `Editor/FurnitureHandlingAssets.cs`: creación reproducible de recursos.
- `Resources/Furniture/TransporteMuebles.asset` y `DestinoVisible.mat`.
- `Tests/Editor/FurnitureHandlingTests.cs` y `Tests/PlayMode/FurnitureReleaseTests.cs`.
- Este reporte y evidencias en `Documentation/Verification/MueblesE_Fisicas/`.

No se modifican escenas, prefabs, GUID existentes, modelo Meshy, escala 1.4 de la quinta, posiciones de destinos, identificadores, recompensas, compras ni formato de guardado versión 2. Se mantienen los objetivos de los tres contratos: 2, 24 y 88 muebles.

## Comprobaciones

Las verificaciones usan una copia aislada del proyecto, Unity 6000.6.0f1 y perfiles temporales. No escriben en el perfil real del jugador.

- **Editor: 98 aprobadas, cero fallos.** Incluye recurso/material, integridad de escenas, objetivos, navegación y economía existentes. Evidencia: `Verification/MueblesE_Fisicas/EditMode.xml`.
- **Pruebas nuevas: 12 aprobadas, cero fallos**, cuatro casos en cada escena oficial. Comprueban E, caída real durante pasos físicos, escala, nueva recogida mediante entrada simulada, conservación de contador, ausencia de colocación automática, restauración del material, espacio bloqueado, recuperación bajo suelo y reinicio. Evidencia: `Verification/MueblesE_Fisicas/Physics.xml`.

- **Regresión completa Play Mode: 83 aprobadas, cero fallos y una omitida de 84.** Incluye las 12 nuevas, colocación con E de las veinte sillas apilables en orden inverso desde el suelo, suelta/nueva recogida/colocación de las 24 Meshy, obstrucciones, reinicio y cierre de las misiones con pagos, mejoras y recarga del JSON temporal. La omitida requiere captura real del cursor, incompatible con batch. Evidencia: `Verification/MueblesE_Fisicas/PlayMode.xml`.

- **Windows x64 Development generado y ejecutado: Succeeded, cero errores y tres avisos de compilación; ejecución con código 0.** Se entró al contrato 3 desde SinRastro con un perfil sintético separado. La silla cayó de Y=0.685 m a Y=0.0195 m, se volvió a recoger, permaneció en la mano junto al destino y solo se colocó tras confirmar mediante el mismo método que ejecuta E. La prueba completó los 143 grupos, 19 manchas y 88 muebles, cobró $2,100 una sola vez y regresó a SinRastro con saldo $3,100 desde $1,000 iniciales, ambas mejoras, campaña 3/3 y JSON versión 2. La preparación de manchas del ejecutable usa una herramienta de prueba; los barridos localizados se comprueban en Play Mode. Evidencias: `Verification/MueblesE_Fisicas/WindowsBuild.json` y `WindowsSmoke.json`.
- **Revisión visual real de Direct3D11/URP:** se capturó la misma cámara y un muro opaco temporal, primero con el material anterior y después con el nuevo. La primera imagen oculta la silla; la segunda muestra claramente la silueta verde atravesando el muro. También se inspeccionaron la silla suelta sobre el piso y el HUD `[E] Colocar en su destino`. Las capturas usan Camera.Render, RenderTexture de 1280 × 720 y lectura de GPU. El muro existe únicamente en la prueba, sin guardarse en escenas.
- **Auditoría aprobada:** ocho archivos C# existentes modificados y 19 archivos nuevos bajo Assets, incluidos metadatos y recursos. Cero archivos eliminados, escenas o prefabs modificados, metadatos existentes alterados, GUID duplicados, `.meta` ausentes o comentarios C# añadidos. Packages, ProjectSettings y configuraciones URP conservan sus bytes. La copia verificada coincide con el proyecto fuente. El hash del perfil real permaneció idéntico durante la compilación/ejecución. Evidencias: `Verification/MueblesE_Fisicas/Audit.json` y `VisualReview.json`.

La compilación de diagnóstico está en `Builds/MueblesE_Fisicas_Prueba/AquiNoPasoNada.exe`; incluye un arnés automático activado únicamente con `-aqui-hito4c-smoke` y usa otro nombre de producto. Los arneses permanecen en Logs y en la copia aislada; no se incorporan al código fuente del juego. Las mediciones del JSON incluyen renderizado manual y lectura de GPU y no representan un benchmark de una partida normal.

Capturas inspeccionadas:

- [Destino oculto con material anterior](C:/Proyectos/AquiNoPasoNada/Documentation/Verification/MueblesE_Fisicas/DestinoOculto.png).
- [Destino visible a través del mismo muro](C:/Proyectos/AquiNoPasoNada/Documentation/Verification/MueblesE_Fisicas/DestinoAtravesMuro.png).
- [Silla soltada y apoyada en el piso](C:/Proyectos/AquiNoPasoNada/Documentation/Verification/MueblesE_Fisicas/MuebleSoltado.png).
- [Confirmación con E junto a la silueta](C:/Proyectos/AquiNoPasoNada/Documentation/Verification/MueblesE_Fisicas/EParaColocar.png).

## Cómo probar desde Unity

1. Detener Play y esperar a que termine la importación/compilación. No es necesario cerrar Unity Hub ni regenerar escenas.
2. Abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity`, pulsar Play y **Continuar**. Entrar al contrato deseado con el guardado existente.
3. Hacer clic en Game, apuntar a una silla pendiente y pulsar E. Observar la silueta del destino, incluso detrás de una pared o mesa.
4. Situarse hasta a 3 metros del destino sin ocuparlo y dejar la mira cerca de la silueta: el mueble debe seguir en la mano. Cuando aparezca `[E] Colocar en su destino`, pulsar E. Debe acomodarse y sumar exactamente uno. Mirar lejos de la zona debe impedir colocarlo, aunque esté cerca.
5. Recoger otra silla, alejarse de su destino y pulsar E: debe caer cerca del jugador, conservando el tamaño de suelo. Esperar a que choque con el piso; el contador debe conservar su valor.
6. Volver a apuntarla y pulsar E para recogerla. Llevarla a su destino y pulsar E para colocar. Probar también junto a una pared: si no hay hueco seguro, separarse y reintentar.
7. En la quinta, repetir con sillas apilables: soltar no aumenta la pila; colocar con E ocupa el siguiente hueco. Completar las cuatro pilas de cinco y las cuatro sillas individuales.
8. En el salón, probar una silla caída y otra de mesa. Deben colocarse de pie. Comprobar R, limpieza, salto/agachado, reinicio y avance de misión.
9. Terminar los objetivos, cobrar y volver a SinRastro; detener y volver a Continuar para revisar dinero, compras y contratos guardados.

Las entradas de teclado en las pruebas son simuladas. Queda la evaluación personal de comodidad con WASD, ratón y captura de cursor en una ventana Game normal; la captura real del cursor no se valida en batch.
