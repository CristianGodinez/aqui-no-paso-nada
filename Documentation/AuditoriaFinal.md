# Auditoría de Aquí No Pasó Nada

30 de noviembre de 2026 · Unity 6000.6.0f1 · Windows

## Alcance y resultado

Se revisaron PantallaInicio, SinRastro y los tres contratos oficiales. La revisión combinó pruebas automáticas del proyecto, nuevas regresiones de usabilidad, comprobaciones de referencias y metadatos, capturas renderizadas y una validación de desarrollo de Windows. No se generó una entrega final ni se modificó el perfil personal del jugador. Las pruebas usaron una copia aislada del proyecto y partidas temporales.

Esta auditoría comprueba comportamientos concretos. No certifica la ausencia absoluta de errores ni sustituye una prueba de una persona que juegue por primera vez en el equipo donde se presentará.

## Correcciones

| Problema reproducido | Comportamiento corregido |
| --- | --- |
| SinRastro y la pausa se recortaban en 4:3 y en ultrapanorámico | El Canvas conserva la interfaz completa en 1280×720, 1920×1080, 1440×1080 y 2560×1080. |
| Una empresa nueva entraba a Administrar partida y no tenía vuelta directa | «Volver a SinRastro» funciona aunque todavía no exista un archivo de empresa; volver no crea ni borra datos. |
| Nueva partida podía abandonar la primera sesión sin confirmación cuando solo había un checkpoint | Administrar partida pide confirmación también durante esa primera sesión. |
| Escape no cerraba Ayuda | Cierra primero la ayuda o la confirmación; en pausa conserva el juego detenido hasta salir del menú. |
| Un comando histórico de corrección de sillas volvía a ajustar sus raíces | El comando conserva las instancias oficiales existentes y sus poses. |
| El vocho decorativo exterior del departamento añadió un collider al fondo | Se retiró esa física ajena al área jugable y el generador conserva la corrección. |
| Las miniaturas mostraban textos y decoración ya retirados | Las tres imágenes de contrato se capturaron de las escenas actuales, sin HUD ni herramientas delante. Se conservaron sus GUID y enlaces. |
| Algunas sillas y siluetas de la quinta quedaban separadas del suelo visible | Se ajustan juntos el modelo y su collider; el destino usa su propio ajuste. Las raíces, IDs y posiciones de checkpoints permanecen. La restauración aplica la presentación correspondiente a su estado. |
| Quedaban datos de decoración eliminada dentro de lotes estáticos desactivados | Se limpiaron cuatro mallas obsoletas de quinta y XV. Sus renderers ya estaban deshabilitados; se evita conservar o reactivar esa geometría antigua. La comprobación compara vértices con las fuentes actuales, excluyendo restos recogibles y mallas de generación directa. |

## Pruebas

| Ejecución | Total | Pasaron | Fallaron | Omitidas/Explícitas | Duración |
| --- | ---: | ---: | ---: | ---: | ---: |
| Inicial, Editor | 185 | 176 | 9 | 0 | 119.1 s |
| Inicial, Play Mode completo | 239 | 217 | 15 | 7 | 907.5 s |
| Final, Editor completo | 185 | 185 | 0 | 0 | 115.6 s |
| Regresión amplia de jugabilidad e interfaz | 226 | 214 | 5 | 7 | 390.5 s |
| Repetición tras corregir fixtures de prueba | 9 | 9 | 0 | 0 | 25.8 s |

Resultado más reciente por caso: **404 pasaron, 7 se omitieron y 0 fallos quedaron sin resolver**, sobre 411 casos distintos de la verificación final. `AuditResults.json` identifica la ejecución que respalda cada resultado. El XML de la ronda amplia conserva sus fallos originales; el XML de repetición registra su corrección. No se sobrescribieron esos fallos con resultados inventados.

La ejecución inicial incluyó todas las pruebas de Play Mode. La regresión final incluye campaña, limpieza, transporte, colocación, guía, resaltado, salto/agachado, pausa, opciones, checkpoints, interfaz, título y audio de contacto/finalización. No repite los clips largos de demostración del trapeador que ya pasaron en la ejecución inicial.

La compilación de desarrollo Windows terminó correctamente. El ejecutable pasó las dos verificaciones con perfiles temporales, nuevo y existente, y ambos procesos salieron con código 0. Comprueban título, Jugar, SinRastro, entrada a misión, recogida, guardado, pausa, Continuar, restauración, saldo/mejoras, opciones y salida mediante el botón real. No constituyen una partida humana completa de los tres contratos dentro del ejecutable.

El registro Windows contiene avisos de URP por shaders opcionales de profundidad de campo y proyección Panini eliminados de la compilación. Se comprobó que profundidad de campo está en modo Off, Panini tiene distancia 0 y el perfil del título usa Bloom, Tonemapping, Vignette y ColorAdjustments. No se cambiaron ajustes URP para ocultar esos avisos; no se observaron excepciones de ejecución en las dos verificaciones.

Se comprobó completar cada contrato, cobrar una sola vez, desbloquear los siguientes, comprar y conservar mejoras, repetir sin otro pago, restaurar máscaras parciales y muebles, y proteger datos incompatibles o futuros. Las pruebas de campaña usan aproximaciones y acciones reales de interacción, pero también posiciones preparadas y barridos automatizados: no equivalen a un recorrido humano completo sin ayuda.

La guía de muebles se verificó para los 114 objetivos: 2 del departamento, 24 de la quinta y 88 del salón. Se conservan E manual, 3 m horizontales, los márgenes de apuntado autorizados y la diferencia entre silueta verde disponible y roja bloqueada. Las pruebas cubren obstrucciones parciales, muros completos, ocupación, caída y pausa.

La inspección estructural encontró cero scripts ausentes, referencias rotas, materiales ausentes u obstrucciones de entrada en las cinco escenas revisadas. La revisión de metadatos de `Assets/_Project` encontró cero faltantes o GUID duplicados. Los conteos de objetivos se conservan: departamento 16/7/2; quinta 28/12/24; salón 143/19/88 (basura/manchas/muebles).

## Pruebas antiguas y límites de evidencia

Algunos fallos iniciales eran expectativas anteriores: botella de 0.45 m frente a los 0.65 m aprobados; sonidos limitados a medio segundo frente al MP3 del usuario; rangos de asistencia antiguos; mayúsculas de etiquetas; y un ancla opcional de basura que admite la raíz como alternativa válida. Las verificaciones se actualizaron al comportamiento vigente, conservando las comprobaciones funcionales.

Las pruebas de accesibilidad del departamento ahora comprueban varios puntos de la superficie real de cada mancha, en lugar de exigir ver exactamente el centro del collider. El control de lotes estáticos del salón distingue las fuentes agrupadas de los nuevos modelos independientes. La prueba de contacto de limpieza espera frames de entrada efectivos en vez de depender de 90 ms exactos. La prueba de sombra renderiza a una textura propia para independizarla de los tamaños de Game View anteriores.

Se omiten explícitamente seis comparaciones históricas cuyo perfil temporal anterior ya no existe y una prueba del prototipo que necesita captura real del cursor, ausente en Unity batch. No se fabricaron checkpoints posteriores para presentarlos como evidencia antigua. Las pruebas actuales de guardar, descargar, recargar y validar huellas siguen comprobándose por separado. La captura del ratón en Game y su recuperación tras Escape requieren la comprobación interactiva indicada abajo.

Los cinco fallos de la ronda amplia posterior se cerraron en una repetición específica: la prueba de mejora retira primero los residuos que tapan la superficie; el helper de apuntado admite la herramienta incorrecta cuando esa es precisamente la condición comprobada; y la posición de una silla restaurada se compara con tolerancia de 0.01 mm para la conversión JSON. Se conservaron las comprobaciones de velocidad/radio comprados, ausencia de limpieza con herramienta incorrecta, presentación/collider, caída, restauración y huella exacta de la misión.

## Rendimiento y revisión humana pendiente

La geometría activa almacenada es aproximadamente 3.90 millones de triángulos en el departamento, 5.18 millones en la quinta y 8.30 millones en XV. Las latas y botellas Meshy concentran gran parte de esa carga. Estos conteos no son FPS ni demuestran por sí mismos lentitud. No se reemplazaron los modelos aprobados con versiones simplificadas durante la auditoría.

Antes de presentar, conviene hacer una pasada en el equipo del profesor o uno comparable:

1. Abrir desde PantallaInicio y jugar como usuario nuevo, sin explicación verbal: elegir contrato, recoger, limpiar con ambas herramientas y colocar un mueble siguiendo el rastro.
2. Revisar la transición de piso de la quinta al caminar y girar, los pies de las sillas y las pilas, y el acceso desde estacionamiento al salón.
3. Guardar y salir, volver a abrir y continuar una misión parcial. Comprobar que opciones, saldo y tareas permanecen.
4. Jugar varios minutos a la resolución de presentación y comprobar fluidez, audio, sensibilidad y legibilidad. Las capturas y pruebas del Editor no certifican FPS del ejecutable visible en otro hardware.
5. Dejar compilar e importar recursos antes de la demostración. El resultado de una build de desarrollo no constituye una build final aprobada.

## Archivos y reproducción

Código de producción: `Scripts/UI/SinRastroShell.cs`, `SinRastroApp.cs`, `SinRastroApp.Shell.cs`, `MissionPauseController.cs`; `Scripts/Furniture/CarryableFurniture.cs`, `CarryableFurniture.Persistence.cs`, `CarryableFurniture.GroundPresentation.cs`, `FurniturePlacementClearance.cs`.

Editor: `Editor/LevelTwoChairCorrection.cs`, `PresentationCleanup.cs`, `ProjectGameAudit.cs`. Recursos: escena oficial del departamento, escena oficial de la quinta, las tres imágenes de contrato de `Resources/UI/SinRastro` y las cuatro mallas de `ChangedBatches.json`. Se conservaron los metadatos existentes y se añadió metadata para los archivos nuevos.

Regresiones nuevas: `Tests/PlayMode/GameAuditInterfaceTests.cs` y caída/colocación/recarga de presentación de sillas en `CarnitaCampaignTests.cs`. Se actualizaron las expectativas antiguas y los aislamientos descritos arriba en las pruebas correspondientes. `AGENTS.md` conserva las reglas para evitar que futuros comandos deshagan estas correcciones.

Para probar en Unity: esperar la importación, abrir `Assets/_Project/Scenes/PantallaInicio.unity` y pulsar Play. En `Window > General > Test Runner` ejecutar EditMode y PlayMode sobre una copia con perfiles temporales. Las herramientas batch de `ProjectGameAudit` exigen la copia aislada; no reconstruyen las escenas históricas. Los XML adjuntos contienen los resultados verificables y los nombres de las pruebas.
