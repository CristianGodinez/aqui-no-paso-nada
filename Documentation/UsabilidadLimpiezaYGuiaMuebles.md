# Limpieza, colocación y guía de muebles

28 de noviembre de 2026. Proyecto `C:\Proyectos\AquiNoPasoNada`, Unity 6000.6.0f1.

## Resultado

Se atendieron los cinco puntos solicitados: audio repetitivo de limpieza, parpadeo en la unión de pisos de la quinta, color y comodidad de la colocación, retirada de paneles blancos del salón y guía visible al transportar muebles.

### Audio de limpieza

Las definiciones de esponja y trapeador referencian ahora `Audio/Hito5C/FrotarEsponjaOrganico.wav` y `TrapearAlgodonOrganico.wav`, texturas procedurales de fricción de 13.7 y 15.3 segundos. Sustituyen los bucles de aproximadamente un segundo durante el uso de esas herramientas. Se eliminaron las modulaciones tonales cortas y regulares; los nuevos archivos tienen variación lenta y unión suavizada del ciclo.

Cada contacto comienza en una parte distinta del clip, con una variación de tono de hasta aproximadamente 2 %. Los huecos breves de contacto conservan la reproducción durante hasta 40 ms para evitar reiniciar el sonido continuamente al pasar por bordes. Soltar, perder contacto de forma sostenida, completar una mancha o pausar detiene el sonido según corresponda. Pausa y restauración conservan sus restricciones inmediatas.

Se mantienen los tiempos de limpieza, progreso, herramientas, mejoras, volumen de Opciones, sonido de basura y MP3 de finalización aprobados anteriormente. Los WAV anteriores se conservan como recursos históricos.

### Unión de pisos de la quinta

El firme del patio llegaba hasta Z 4.60 y la cerámica empezaba en Z 4.55, con ambas superficies a la misma altura: había una franja coplanar de 5 cm. El firme ahora tiene centro Z 0.025 y profundidad 9.05, conservando su borde inicial y terminando exactamente en Z 4.55. Se reconstruyó la malla agrupada para aplicar también la corrección renderizada.

No se cambiaron colliders del suelo, objetivos, ubicaciones ni materiales para ocultar el defecto. La plantilla de generación usa las mismas medidas corregidas.

### Colocación y colores

La prueba anterior usaba una caja de colocación mayor que la silla Meshy real. Ahora se capturan sus colliders a tamaño completo antes de cargarla y se consultan virtualmente en el destino, conservando sus desplazamientos y orientaciones. Para la silla de la quinta se usa el ancho real de 0.56 × 1.4 m en vez del ancho anterior de 0.72 × 1.4 m.

La mira acepta un margen de 0.25 m y una cercanía en pantalla de 0.18. No hace falta encontrar un punto exacto: si la parte apuntada tiene una obstrucción pequeña, se acepta otra parte visible del mismo destino. Un muro que lo cubre completamente o un objeto que ocupa físicamente el destino siguen impidiendo colocar. Se conservan 3 m horizontales, las mejoras existentes, la confirmación manual con E y la suelta con físicas fuera de un destino válido.

El mismo estado que autoriza colocar gobierna la silueta cada cuadro, después de actualizar la cámara: verde cuando se puede confirmar, roja cuando no. El color se aplica mediante bloques de propiedades y se restaura al terminar; no se modifican los materiales compartidos. La silueta continúa visible a través de obstáculos.

El HUD compacto diferencia «Destino ocupado», «Rodea el obstáculo», «Mira hacia la silueta», «Sigue el rastro azul» y «E Colocar». Antes reducía varios motivos diferentes al aviso genérico de ajustar la mira.

### Rastro azul

Al recoger un mueble aparece una línea azul con flechas que avanzan hacia su destino. Usa consultas del suelo y una búsqueda de rutas a pie que considera el tamaño del jugador, mesas, paredes y muebles. Termina en una posición de aproximación desde la que se ve el destino, dentro del alcance de colocación. No controla al jugador ni añade colliders.

La ruta se conserva mientras se sigue. Se comprueba periódicamente y se vuelve a buscar si cambia el destino, aparece un obstáculo o el jugador se separa del recorrido. Desaparece al colocar, soltar, cancelar o pausar; vuelve al continuar o restaurar un mueble cargado. Las rutas no proponen saltos ni atajos a través de paredes.

La cuadrícula tiene paso de 0.55 m y un límite de 5,000 nodos por búsqueda. En la revisión de los 114 muebles desde las entradas de los niveles se encontraron todas las rutas: máximos de 7, 346 y 1,951 nodos respectivamente. El máximo observado de cálculo y recogida fue 0.94 ms en departamento, 6.31 ms en quinta y 30.60 ms en salón, sobre este equipo y con el Editor ejecutando las pruebas. No se recalcula continuamente una ruta que el jugador ya está siguiendo.

### Paneles del salón

Se retiraron `Cartel de bienvenida`, `Cartel de recepción` y sus cuatro `Caballete` de soporte. Sus objetos históricos quedan inactivos y también se eliminaron sus representaciones de las mallas agrupadas blanca y dorada. Mesas, sillas y objetivos conservan su función.

## Archivos

Código de ejecución modificado:

- `Scripts/Cleaning/CleaningFeedback.cs`.
- `Scripts/Furniture/FurnitureCarryController.cs`, `FurnitureDestinationVisual.cs` y `FurnitureHandlingSettings.cs`.
- `Scripts/UI/CleaningHud.cs`.

Código nuevo de ejecución:

- `Scripts/Furniture/FurniturePlacementClearance.cs`.
- `Scripts/Furniture/FurnitureWalkableRoute.cs`.
- `Scripts/Furniture/FurnitureGuidanceTrail.cs`.

Recursos: dos WAV nuevos y `Materials/Furniture/RastroMuebles.mat`, con sus metadatos; referencias de bucle en las definiciones de esponja/trapeador; configuración de `Resources/Furniture/TransporteMuebles.asset`; dos escenas y tres mallas agrupadas modificadas.

Editor: nuevos `UsabilityAudioAssets.cs` y `UsabilityRevision.cs`; ajustes de `PresentationCleanup.cs`, `ColoniaSceneInstaller.Quinta.cs` y `CleaningSceneGenerator.cs` para conservar las correcciones al preparar recursos o generar contenido. Los comandos batch se limitan a la copia aislada.

Pruebas nuevas: `Tests/Editor/UsabilityRevisionTests.cs`, `Tests/PlayMode/FurnitureReleaseTests.Guidance.cs` y `Hito5CSensationTests.CleaningAudio.cs`. `FurnitureReleaseTests.cs` permite compartir su fixture y actualiza el caso de obstrucción parcial para reflejar la asistencia solicitada. El C# creado o modificado no contiene comentarios.

## Verificación

Se usó `Logs/Hito4CVerification`, perfiles temporales e input simulado. El Editor del usuario y su partida personal permanecieron abiertos y sin intervención de las pruebas.

| Grupo | Resultado | Evidencia en `Verification/UsabilityRevision` |
|---|---|---|
| Recursos, pisos, paneles, colliders reales, rutas alrededor de paredes y escenas previas | 22/22 Edit Mode | `EditorFinal.xml` |
| Transporte, colocación, pausa, físicas, checkpoints, audio y finalización | 75/75 Play Mode | `PlayFinal.xml` |
| Verificación final del rastro, colores y rutas para todos los muebles | 9/9 Play Mode | `AllDestinationsFinal.xml` |

Las nueve últimas pruebas repiten seis casos de colores/rastro y añaden tres recorridos por todos los muebles de cada nivel. La cobertura total es de 78 casos distintos de Play Mode y 22 de Editor; no se cuentan las repeticiones como casos nuevos. Las últimas comprobaciones se ejecutaron después de ampliar la búsqueda del rastro y conservar las rutas válidas.

Se comprobaron los 2 destinos del departamento, 24 de la quinta y 88 del salón desde sus entradas, además de pausa, suelta, colocación y restauración. Hay capturas de siluetas rojas y verdes, rastro, unión de pisos y recepción sin paneles.

La auditoría `WorldAudit.json` compara los datos serializados anteriores y posteriores: 5,728 transforms y 629 componentes de juego conservados. Solo cambia el transform del firme corregido; ningún componente serializado de juego cambia. Se mantienen identificadores, destinos, poses, contadores, balance, precios y formatos de guardado. Los colliders reales se consultan sin modificarlos. No se cambiaron Packages, ProjectSettings ni escenas históricas; las tres mallas actualizadas solo están referenciadas por escenas oficiales. Los metadatos existentes se conservan.

Los recursos integrados y sus hashes se registran en `IntegratedAssets.json`. El audio se verificó mediante importación, muestras y reproducción real en Unity; la valoración de timbre y volumen percibido puede revisarse con los altavoces o auriculares habituales.

## Probar

1. Detén Play, espera a que termine la importación/compilación y abre `Assets/_Project/Scenes/Hito4A_SinRastro.unity`.
2. Entra en la quinta y limpia con esponja/trapeador. Revisa la unión del firme y la cerámica al mover la cámara.
3. Recoge una silla: sigue las flechas azules hasta el destino. Apunta hacia la silueta desde el alcance habitual. Verde permite colocar con E; rojo muestra el motivo que falta resolver.
4. Prueba un destino ocupado, aparta el obstáculo y confirma que cambian color y aviso. También puedes soltar con E fuera de un destino válido.
5. Pausa o coloca/suelta el mueble para comprobar que desaparece el rastro. En el salón ya no están los dos paneles blancos con patas.

No hace falta regenerar escenas ni iniciar una partida nueva. Si conservas una escena abierta desde antes de la integración, vuelve a cargarla después de conservar cualquier edición propia pendiente. El siguiente paso es probar la comodidad del apuntado y el timbre de limpieza en la partida habitual.
