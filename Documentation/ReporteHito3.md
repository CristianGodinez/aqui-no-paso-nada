# Reporte de cambios — Hito 3

Fecha: 25 de octubre de 2026. Estado: implementado, comprobado automáticamente y pendiente de aprobación manual del usuario.

Actualización posterior: el usuario indicó que la misión se ve bien y solicitó limpieza más rápida, salto y agacharse. Los cambios y la nueva ejecución de pruebas se documentan en [ReporteAjustesMovilidad.md](ReporteAjustesMovilidad.md). Los resultados de este reporte corresponden a la entrega inicial de Hito 3.

## Conservación del proyecto

Antes de implementar se guardó el Hito 2 aprobado, incluidos sus ajustes de detección, en el commit local `454e520` (`Hito 2 estable: limpieza y deteccion validadas manualmente`). No hay remoto configurado ni publicación en GitHub. Los cambios del Hito 3 quedan disponibles para revisión en el árbol de trabajo.

Se consultaron la referencia del proyecto, las solicitudes de Hitos 2 y 3 y `Documentation/GDD_Aqui_No_Paso_Nada_v0_5.docx`. Se verificaron Unity 6000.6.0f1, URP 17.6.0, Input System 1.20.0 y uGUI/TextMeshPro 2.6.0 en los archivos locales.

Se preservaron SampleScene, Hito1_Prototipo y Hito2_Limpieza, sus metadatos, las acciones de entrada de la plantilla, Packages y ProjectSettings. La nueva escena hereda los valores aprobados del jugador: caminar 5.08, correr 7.1, aceleración 21.6, sensibilidad 0.1 y oscilación vertical/lateral 0.075/0.036. Solo se restringe el sprint mientras se carga un mueble; no se cambian velocidades ni controles.

## Comportamiento entregado

- Departamento provisional con sala, cocina/comedor y entrada, materiales URP y decoración de fiesta.
- 16 residuos: cuatro botellas, cinco latas, tres vasos y cuatro cajas de comida.
- Siete manchas: cuatro en superficies y tres en el suelo, reutilizando limpieza localizada, esponja y trapeador.
- Dos sillas transportables con E, representación frente a cámara, silueta de destino, colocación automática y cancelación que restaura su pose original.
- Transporte exclusivo: bloquea correr, usar/cambiar herramientas y recoger basura. Colliders desactivados y capa Ignore Raycast durante el transporte. Línea de visión y volumen del destino comprueban paredes y ocupación.
- Progreso con pesos 40/40/20 y objetivos registrados por instancia. Finalización exacta de todos los conteos; no se termina por redondeo.
- HUD, Tab para objetivos, tutorial por acciones, dirección/distancia del destino y tres mensajes de Beto.
- Resultados con 100 %, conteos, mensaje y pago teórico de $350. Botones para reiniciar y abrir un inicio provisional seguro. Reiniciar restaura todos los objetivos.

## Archivos creados

Las rutas siguientes parten de la raíz del proyecto. Todos los assets y carpetas nuevos bajo Assets tienen su archivo .meta.

| Grupo | Archivos |
| --- | --- |
| Escena | `Assets/_Project/Scenes/Hito3_LaPedaDelViernes.unity` |
| Datos | `Assets/_Project/ScriptableObjects/Missions/LaPedaDelViernes.asset` |
| Transporte | `Assets/_Project/Scripts/Furniture/CarryableFurniture.cs`, `FurnitureCarryController.cs`, `FurnitureCounter.cs`, `FurniturePlacementFeedback.cs` |
| Permisos | `Assets/_Project/Scripts/Player/PlayerActivityState.cs` |
| Misión | `Assets/_Project/Scripts/Missions/MissionDefinition.cs`, `MissionManager.cs`, `MissionProgress.cs`, `MissionNotifications.cs`, `MissionTutorial.cs`, `MissionSession.cs` |
| Interfaz | `Assets/_Project/Scripts/UI/MissionHud.cs`, `MissionHudView.cs` |
| Editor | `Assets/_Project/Editor/MissionSceneGenerator.cs`, `MissionWorldBuilder.cs`, `MissionFurnitureBuilder.cs`, `MissionHudBuilder.cs` |
| Materiales | `Assets/_Project/Materials/MissionH3/`: CajasComida, CocinaMarfil, DestinoSillas, FiestaRosa, Latas, Madera, ParedCrema, PisoCocina, PisoTerracota, SillasPlastico, SofaTurquesa y Vasos, todos .mat |
| Pruebas | `Assets/_Project/Tests/Editor/MissionProgressTests.cs`, `MissionSceneTests.cs`; `Assets/_Project/Tests/PlayMode/MissionGameplayTests.cs` |
| Documentación | `Documentation/ReferenciaHito3.md`, `Hito3.md`, este reporte y evidencias `Documentation/Verification/Hito3*` |

## Archivos modificados

| Archivo | Motivo |
| --- | --- |
| `AGENTS.md` | Registrar Hito 3 activo y conservar la aprobación de Hitos 1 y 2. |
| `README.md` | Instrucciones de la misión y enlaces al reporte. |
| `Editor/AquiNoPasoNada.Editor.asmdef` | Referencia a Input System para crear el módulo de UI. |
| `Editor/CleaningSceneGenerator.cs` | Exponer internamente el constructor existente de manchas para reutilizarlo. |
| `Scripts/Cleaning/StainCounter.cs` | Exponer lista de manchas para tutorial y validación. |
| `Scripts/Cleaning/ToolCleaningController.cs` | Exponer cámara configurada para conectar el estado de actividad. |
| `Scripts/Cleaning/TrashPickup.cs` | Permitir un nombre opcional para residuos distintos. |
| `Scripts/Interaction/PlayerInteractor.cs` | Exponer cámara configurada para el nuevo control de acciones. |
| `Scripts/Player/PrototypeInput.cs` | Acción Tab y consumo de E al cancelar para evitar recogida inmediata. |
| `Scripts/Player/CursorCapture.cs` | Impedir recapturar cursor mientras se muestran resultados. |
| `Scripts/Player/FirstPersonController.cs` | Permiso de sprint y acceso al pivote, conservando valores y movimiento aprobado. |
| `Scripts/Tools/ToolInventory.cs` | Ocultar representación durante transporte/finalización y conservar la herramienta seleccionada. |
| `Scripts/UI/CleaningHud.cs` | Texto contextual de transporte y supresión configurable del resultado del prototipo. |
| `Tests/PlayMode/AquiNoPasoNada.PlayModeTests.asmdef` | Referencia a UI para probar botones. |

Las rutas abreviadas de Editor/Scripts/Tests de esta tabla están bajo `Assets/_Project/`. No se añadieron paquetes externos, comentarios C#, economía ni guardado.

## Arquitectura

Cada contador emite cambios y MissionManager calcula el progreso a partir de sus totales. MissionProgress separa el cálculo y la condición exacta de finalización. El estado de actividad aplica restricciones al control existente. Transporte, interfaz, tutorial, mensajes y sesión tienen responsabilidades separadas y referencias explícitas. El detalle de configuración y las decisiones están en [Hito3.md](Hito3.md).

## Comprobaciones ejecutadas

Se ejecutó Unity real 6000.6.0f1 en una copia aislada dentro de `Temp/Hito2Verification`, con los mismos Assets, Packages y ProjectSettings. Así se conservó abierto el Editor del usuario. La escena se generó y guardó mediante la herramienta de Editor y se copió al proyecto con sus assets y metadatos. La copia no es una segunda entrega ni debe abrirse para jugar.

| Comprobación | Resultado |
| --- | --- |
| Compilación de ensamblados de juego, Editor y pruebas con Unity | Correcta. |
| Generación de escena mediante `MissionSceneGenerator.GenerateForBatch` | Correcta, 16 residuos, 7 manchas y 2 muebles. |
| Edit Mode | 31 aprobadas, 0 fallidas. Incluye las 20 anteriores y 11 casos nuevos. |
| Play Mode | 21 aprobadas, 0 fallidas, 1 omitida. Incluye las pruebas anteriores y ocho nuevas de misión. |
| Accesibilidad | Recorrido de cuadrícula desde la entrada con cápsula y raycast: los 25 objetivos tienen al menos un punto alcanzable desde el que se pueden enfocar a menos de 2.5 m. |
| Transporte | E recoge/cancela sin recoger de nuevo en el mismo frame; destino propio, exclusividad, no sprint, no limpieza/basura/cambio de herramienta, paredes y ocupación, ausencia de doble conteo. |
| Misión | Pesos, cantidades variables, categorías vacías, ausencia de redondeo prematuro, finalización única, mensajes, Tab, tutorial y resultados. |
| Reinicio | Recarga limpia después de completar y durante transporte; restaura contadores, colliders y permisos. El botón de resultados se activa mediante ratón sintético con Input System y EventSystem. |
| Render | Capturas de entrada, departamento, transporte y resultados mediante Unity con Direct3D11; revisadas visualmente. |
| Integridad | Comparación SHA-256 contra el estado previo: ninguna escena anterior, archivo .meta existente, archivo de Packages o ProjectSettings cambió; no se eliminó ningún archivo. Assets propios coinciden con la copia probada. Cero metadatos faltantes, GUID duplicados o comentarios C#. |

Evidencia automática: [Edit Mode XML](Verification/Hito3EditMode.xml), [Play Mode XML](Verification/Hito3PlayMode.xml) y [auditoría de archivos](Verification/Hito3Audit.json). Imágenes: [entrada](Verification/Hito3_Entrada.png), [departamento](Verification/Hito3_Departamento.png), [transporte](Verification/Hito3_Transporte.png), [resultados](Verification/Hito3_Resultados.png).

La prueba omitida requiere que Windows mantenga el cursor físico bloqueado y enfocado en Game, algo que el modo batch no reproduce. Las pruebas de misión usan un estado de captura controlado y entrada sintética; las de terminación completan objetivos mediante sus API, sin simular una partida humana entera ni medir su duración.

Durante las exportaciones visuales apareció una excepción interna del indexador `UnityEditor.Search.SearchDatabase` al iniciar. No procede de código del juego; ambas exportaciones terminaron con salida 0. Se registra como limitación del entorno del Editor, sin afirmar una sesión gráfica manual libre de incidencias. Las capturas adaptan temporalmente el Canvas a la cámara y ocultan el aviso de cursor liberado solo en la copia de verificación; la escena entregada conserva su Canvas normal.

## Abrir y probar en Unity

1. Usa el proyecto `C:\Proyectos\AquiNoPasoNada` con Unity **6000.6.0f1**. No necesitas cerrar Unity Hub ni conceder permisos adicionales.
2. Espera la importación/compilación y revisa que Console no muestre errores de scripts. Guarda cualquier cambio propio sin guardar en la escena actual.
3. En Project, abre **Assets > _Project > Scenes > Hito3_LaPedaDelViernes**. Ya está creada y configurada. También puedes usar **Aqui No Paso Nada > Hito 3 > Crear o abrir La peda del viernes**.
4. Pulsa **Play** y haz clic en **Game**. Comprueba WASD, mouse y Shift. Escape libera el cursor; clic en Game lo recupera.
5. Usa **1 Bolsa + E** para los 16 residuos; **2 Esponja + clic sostenido** para las cuatro manchas de superficies; **3 Trapeador + clic sostenido** para las tres del suelo. Recorre la suciedad con la mira, como en Hito 2.
6. Acércate a una silla roja y apunta al asiento/respaldo. Pulsa **E** y sigue la silueta verde y su dirección en HUD. Mientras cargas, comprueba que Shift y herramientas no actúan. Pulsa **E** para cancelar una vez y verifica que la silla vuelve al inicio.
7. Recógela otra vez y acércate a su silueta por el pasillo. Se coloca automáticamente a menos de 1 m si hay espacio y línea libre. Acércate desde fuera de la silueta: tu cápsula también bloquea el lugar si estás encima. Repite con la otra silla.
8. Usa **Tab** para abrir/cerrar objetivos. Comprueba tutorial y mensajes de Beto conforme avanzas.
9. Al completar **16/16, 7/7 y 2/2**, comprueba **100 %**, mensaje final y **$350 de referencia**. El jugador debe dejar de moverse y el cursor quedar libre.
10. Prueba **Volver al inicio**, **Ver resultados**, **Repetir contrato** y **Reiniciar misión**. Al repetir deben aparecer todos los objetivos pendientes y el progreso en 0 %.
11. Para repetir las pruebas automáticas abre **Window > General > Test Runner** y ejecuta **Run All** en EditMode y PlayMode. Las pruebas de escena requieren guardar antes cualquier trabajo propio. En batch la prueba del cursor físico se omite por diseño.

No hace falta regenerar escenas anteriores. **Crear una copia nueva** conserva el original y crea otra escena de Hito 3 con nombre único.

## Límites y siguiente paso

Falta una partida manual del usuario para validar comodidad, ritmo, visibilidad al transportar y duración de 8–10 minutos. No se afirma esa duración, ni una compilación Windows distribuible, ni validación humana del audio o de todos los tamaños de ventana. No se modificó la lista de escenas del perfil de compilación; una futura build necesita incluir la escena.

Los modelos, partículas y sonidos son provisionales. Las animaciones de manos, herramientas y personajes permanecen previstas para Hito 5, conforme al acuerdo anterior. No se implementaron economía, saldo persistente, tienda, guardado, SinRastro completo ni otros niveles.

El siguiente paso recomendado es jugar esta misión y registrar tiempo, claridad de las siluetas y cualquier objetivo incómodo de alcanzar. El Hito 3 solo se considerará aprobado después de una prueba manual satisfactoria del usuario; no se inicia Hito 4 en esta entrega.
