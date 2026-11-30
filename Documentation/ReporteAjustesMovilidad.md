# Ajustes posteriores a la prueba de Hito 3

Solicitud del usuario: acelerar la limpieza y permitir saltar y agacharse. Fecha: 25 de octubre de 2026.

## Cambios de comportamiento

- Limpieza de Hito 3 con multiplicador **2** para esponja y trapeador: el frotado elimina el doble de suciedad por segundo. Se mantiene la limpieza localizada, el tamaño del pincel y la necesidad de usar la herramienta adecuada.
- **Espacio** salta desde el suelo, con altura configurada de **1.1 m**. No hay doble salto ni salto automático al mantener la tecla. Chocar con el techo detiene el ascenso.
- **Ctrl izquierdo mantenido** agacha. La cápsula pasa de **1.8 a 1.05 m**, la cámara baja suavemente y los pies mantienen su posición. La velocidad agachado es **2.6 m/s** y Shift no permite correr en esa postura.
- Al soltar Ctrl, el jugador se levanta si cabe. Bajo una mesa o techo bajo permanece agachado hasta llegar a espacio libre. Mientras está agachado no puede saltar.
- Saltar y agacharse funcionan mientras se transporta una silla. Se mantienen las restricciones de herramientas y sprint durante el transporte. Las acciones nuevas se bloquean al liberar el cursor o completar la misión.
- La franja de controles y el tutorial muestran las teclas nuevas. El generador conserva estos ajustes en nuevas copias.

Se conservaron las velocidades de caminar/correr, aceleración, sensibilidad, oscilación de cámara y configuración de herramientas existentes. Las escenas de Hitos 1 y 2 conservan sus archivos; al compartir FirstPersonController también reciben las capacidades nuevas. La limpieza acelerada se configura en la escena Hito 3.

## Archivos

Creado `Assets/_Project/Scripts/Player/CharacterStance.cs` con su .meta para administrar altura, centro, cámara y comprobación de espacio superior.

Creado `Assets/_Project/Tests/PlayMode/PlayerMobilityTests.cs` con su .meta: nueve pruebas de movimiento y limpieza con el jugador real de la misión.

Modificados:

- `Assets/_Project/Scripts/Player/PrototypeInput.cs`: entradas Espacio y Ctrl izquierdo.
- `Assets/_Project/Scripts/Player/FirstPersonController.cs`: salto, integración de postura, velocidad agachado y contacto superior.
- `Assets/_Project/Scripts/Missions/MissionTutorial.cs`: instrucciones de movilidad.
- `Assets/_Project/Editor/MissionSceneGenerator.cs`: multiplicador de limpieza 2 en nuevas copias.
- `Assets/_Project/Editor/MissionHudBuilder.cs`: controles en dos líneas.
- `Assets/_Project/Scenes/Hito3_LaPedaDelViernes.unity`: multiplicador 2 y texto de controles; se conserva el resto de la distribución y referencias.
- `AGENTS.md`, `README.md`, `Documentation/Hito3.md`, `Documentation/ReporteHito3.md` y este reporte: alcance, controles y seguimiento.

No se cambiaron paquetes, configuraciones URP, ProjectSettings, acciones de la plantilla ni metadatos existentes. El código C# nuevo y modificado no contiene comentarios. No se añadieron animaciones de manos o personajes.

## Pruebas reales

Unity **6000.6.0f1**, URP **17.6.0**, Input System **1.20.0**. Ejecución en la copia aislada de verificación para conservar abierto el Editor del usuario, con los Assets propios sincronizados desde el proyecto.

| Prueba | Resultado |
| --- | --- |
| Compilación de juego, Editor y pruebas | Correcta con Unity. |
| Suite Edit Mode completa | **31 aprobadas, 0 fallidas**. Conserva las comprobaciones de escenas, interacción y progreso. |
| Suite Play Mode completa | **30 aprobadas, 0 fallidas, 1 omitida**. Se conservaron las pruebas anteriores y se agregaron nueve casos. |
| Salto | Altura dentro del intervalo esperado, aterrizaje, ausencia de doble salto, tecla mantenida sin repetición y bloqueo por techo. |
| Postura | Reducción real de cápsula/cámara, conservación de los pies, restauración al soltar Ctrl, bloqueo bajo techo y levantarse al salir. |
| Velocidad agachado | Menor que caminar; Shift no la aumenta. |
| Restricciones | Cursor liberado y estado de misión terminada bloquean salto, postura y movimiento. Transporte conserva sus restricciones y permite las dos acciones nuevas. |
| Limpieza | Esponja y trapeador eliminan aproximadamente el doble en la misma zona y tiempo frente al multiplicador 1; herramienta incorrecta no limpia. |
| Integridad | Cero cambios en metadatos existentes, Packages, ProjectSettings, escenas históricas o acciones de la plantilla. Sin assets eliminados, .meta faltantes, GUID duplicados ni comentarios C#. |
| Revisión visual | Capturas de pie y agachado exportadas por Unity con Direct3D11 y revisadas. Controles legibles en dos líneas y cámara más baja en postura agachada. |

Evidencias: [Play Mode](Verification/AjustesMovilidadPlayMode.xml), [Edit Mode](Verification/AjustesMovilidadEditMode.xml) y [auditoría](Verification/AjustesMovilidadAudit.json).

Capturas: [de pie](Verification/AjustesMovilidad_DePie.png) y [agachado](Verification/AjustesMovilidad_Agachado.png). La exportación usa un teclado virtual y adapta temporalmente Canvas/captura de entrada solo en la copia de verificación; no modifica los ajustes del proyecto entregado. El primer intento de captura no recibió Ctrl por el foco del Editor; se repitió con entrada de prueba independiente del foco y terminó con salida 0. Se observó otra vez la excepción interna de `UnityEditor.Search.SearchDatabase` durante el arranque de la copia; no hubo errores de compilación ni excepciones del juego en las suites aprobadas.

La prueba omitida corresponde a captura física del cursor, que Unity batch no reproduce. Las pruebas nuevas usan teclado sintético de Input System y colisiones reales de CharacterController; los casos de movilidad usan un suelo y techos temporales de prueba dentro de la sesión. No sustituyen la evaluación manual de comodidad o ritmo. No se generó una compilación Windows ni se midió la duración total de la misión.

## Cómo probar

1. Detén Play si está activo y espera a que Unity termine de compilar/importar.
2. Abre `Assets/_Project/Scenes/Hito3_LaPedaDelViernes.unity`. Si ya la tenías abierta y Unity pregunta por cambios externos, carga la versión actualizada conservando primero cualquier cambio propio que quieras guardar.
3. Pulsa Play y haz clic en Game. **Espacio** salta; mantenerlo no debe repetir el salto al aterrizar.
4. En una zona libre, mantén **Ctrl izquierdo** para agacharte y suéltalo para recuperar altura. La comprobación de espacio superior se probó con un techo temporal a 1.25 m del suelo en las pruebas automáticas. Las mesas actuales tienen huecos más bajos que la postura agachada; no debes poder atravesarlas.
5. Prueba WASD y Shift de pie y agachado. Se conserva la velocidad de correr aprobada; agachado avanzas más despacio.
6. Usa **2 Esponja** o **3 Trapeador** y limpia con clic sostenido. Debes notar menos tiempo de frotado, aunque todavía necesitas recorrer toda la mancha.
7. Recoge una silla con E y prueba salto/agachado. Shift y herramientas deben permanecer bloqueados durante el transporte. Escape y la pantalla de resultados también deben bloquear las acciones nuevas.

No necesitas regenerar la misión, cerrar Unity Hub ni dar permisos adicionales. Para afinar valores, selecciona el jugador en Hierarchy y modifica FirstPersonController o ToolInventory fuera de Play; los cambios hechos solo en Play se pierden al detenerlo.

El siguiente paso es probar la sensación del salto, la comodidad al agacharse y la nueva velocidad de limpieza. Se mantiene pendiente la validación manual de estos ajustes; no se amplió el alcance a Hito 4.
