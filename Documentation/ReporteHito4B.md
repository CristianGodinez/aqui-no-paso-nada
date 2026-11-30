# Hito 4B — La carnita se salió de control

Seguimiento Hito 4B.5: el usuario probó la funcionalidad general, pero NO aprobó el escenario espacial o artísticamente. Esta entrega se conserva como referencia histórica. La revisión de campaña está en ReporteHito4B_5.md; el plan vigente tiene tres niveles obligatorios, según PlanCampanaTresNiveles.md.

Fecha: 25 de octubre de 2026. **Implementado y comprobado automáticamente; pendiente de la prueba personal del usuario.** La autorización de esta entrega confirmó Hito 4A y el balance de la esponja. No se implementó Hito 5 ni un tercer contrato.

## Base estable y conservación

Antes de modificar el proyecto se creó el commit local **`fc9bc5b`**, `Hito 4A estable: SinRastro, economia, guardado y esponja aprobados`. Incluye Hito 4A y su balance aprobado, con sus evidencias. El trabajo de Hito 4B queda disponible para revisar en el directorio de trabajo.

Se consultaron AGENTS.md, las referencias y reportes anteriores y el GDD v0.5. Se verificaron Unity **6000.6.0f1**, URP **17.6.0**, Input System **1.20.0** y uGUI/TextMeshPro **2.6.0**. No se añadieron paquetes.

La auditoría compara 474 archivos previos. Conserva todas las escenas anteriores, SampleScene, sus metadatos y GUID, las acciones de entrada, las herramientas normales, ambas mejoras y las configuraciones URP originales. En ProjectSettings solo se agrega el patio a las escenas de compilación, manteniendo SinRastro primero y las entradas anteriores.

La esponja reforzada conserva **velocidad ×1.75 y radio ×1.10**; el trapeador profesional conserva **velocidad ×1.25 y radio ×1**. No cambiaron los precios $250/$400, la resistencia de las manchas ni el multiplicador base de limpieza 2.

## Escena y distribución

Escena nueva: **`Assets/_Project/Scenes/Hito4B_LaCarnita.unity`**. Sus datos independientes están en **`Assets/_Project/ScriptableObjects/Missions/LaCarnita.asset`**.

El patio mide aproximadamente **13.6 × 12 m**, frente a 8.8 × 9.2 m del departamento revisado. Tiene un recorrido central abierto y cuatro zonas conectadas, sin una pared interior que obligue a recorrer pasillos largos.

| Zona | Ambientación y actividad | Residuos | Manchas |
| --- | --- | --- | --- |
| Patio principal, izquierda | Mesa con camino coral, hielera azul, bote, banco de entrada y sillas desacomodadas | 8 | 2 de mesa y 2 de suelo |
| Asador, derecha | Asador de ladrillo con carbón y parrilla, mesa de preparación, utensilios y tanque desconectado | 7 | 2 de superficie y 2 de suelo |
| Terraza, fondo izquierdo | Techo de lámina sobre pilares, mesa de bebidas, hielera roja, cajas y torre de platos | 7 | 1 de mesa y 1 de suelo |
| Servicio, fondo derecho | Gabinetes, cubierta, fregadero con grifo y almacenamiento | 6 | 1 de cubierta y 1 de suelo |
| **Total** | | **28** | **12: seis de esponja y seis de trapeador** |

Hay **4 sillas de plástico transportables**, con respaldo de lamas, asiento y patas. Dos se devuelven a la mesa principal y dos a la mesa de terraza. Los destinos mantienen la circulación y utilizan las siluetas y el transporte guiado existentes.

Los residuos incluyen botellas con cuello y etiqueta, latas con anilla, vasos con borde, platos con salsa y restos de tortilla/carne/limón. Se agrupan por actividad, en mesas, preparación y derrames cercanos. Los cinco tipos tienen geometría reconocible.

La paleta usa terracota, arena, verde, marfil y acentos de fiesta. Hay luz exterior provisional cálida, tres tendidos de papel picado y un inflable de flamingo que nadie sabe quién llevó. Los carteles recuerdan no invitar a los primos, no alimentar al tío y que las pinzas no son basura. Son recursos provisionales construidos con geometría de Unity y materiales URP, sin modelos externos.

![Vista general del patio](Verification/Hito4B_VistaGeneral.png)

## Objetivos, extras y mensajes

Los **44 objetivos obligatorios** son exactamente 28 residuos, 12 manchas y 4 muebles. Se reutilizan los pesos **40 % basura / 40 % manchas / 20 % muebles**. Los contadores enteros determinan el final; los extras no influyen en el porcentaje.

| Extra | Ubicación | Bono |
| --- | --- | --- |
| Llaves del automóvil | Banco de entrada | $50 |
| Celular de Toño | Mesa de bebidas de la terraza | $50 |
| Cartera | Hielera azul del patio | $50 |
| Pinzas del asador | Mesa de preparación | $50 |
| Bocina portátil | Cubierta de servicio | $50 |

Los objetos personales tienen modelos distintos, marca dorada EXTRA, nombres e indicación contextual. Sus identificadores siguen siendo `extra-1` a `extra-5`, que ya existían en la ficha de contrato 2. El HUD muestra los cinco nombres y pistas de ubicación configuradas para este contrato. Al finalizar los obligatorios se cierra su recogida, también en la API de bonificaciones.

Toño envía un mensaje al entrar, otro al alcanzar el 50 % y uno al terminar. Los mensajes no bloquean el control. SinRastro añade solicitud, agradecimiento y cierre de Doña Chayo; Mi empresa muestra **2/2** y el cierre de campaña. Se conserva su diseño visual. La bandeja ajusta el tamaño del texto dentro de su panel cuando contiene los siete mensajes para evitar que invadan los botones.

## SinRastro, economía y compatibilidad

Se actualiza el asset existente **Contrato02**, conservando su GUID, identificador `contrato-02`, requisito `contrato-01`, pago base **$850** y cinco bonos. La ficha ya carga el patio y deja de mostrar Próximamente. Sigue bloqueada en una partida nueva hasta completar el primer contrato.

**No hace falta iniciar una partida nueva.** La normalización existente del guardado habilita el contrato para los perfiles anteriores que completaron el primero. Se probaron archivos de versiones 1 y 2; el formato actual continúa siendo **versión 2**. No cambiaron JsonCampaignStore, CampaignSave, CampaignSaveRules ni CampaignProgress.

El pago es **$850 + $50 por extra**, hasta **$1,100**. La primera finalización guarda un cobro pendiente y fija sus extras. Cobrar lo liquida una vez; salir antes de cobrar permite recuperarlo desde la ficha del contrato al continuar. Repetir permite practicar, con **$0 de base y $0 de nuevos bonos**.

Las mejoras compradas se aplican en ambos escenarios por el mismo puente de campaña. La campaña sigue iniciando en SinRastro; el departamento aprobado no se reescribe.

![Contrato 2 disponible](Verification/Hito4B_Contratos.png)

## Arquitectura y archivos

No hay scripts de juego exclusivos del patio. Movimiento, interacción por raycast, herramientas, máscara localizada, efectos, contadores, transporte, progreso, mensajes, reinicio, pago y guardado se reutilizan. Los nuevos scripts son herramientas de Editor o pruebas.

| Archivos creados bajo `Assets/_Project/` | Responsabilidad |
| --- | --- |
| `Editor/CarnitaSceneGenerator.cs` | Crear o abrir la escena independiente; conserva escenas existentes y consulta cambios sin guardar. |
| `Editor/CarnitaWorldBuilder.cs` | Zonas, circulación, decoración y luz provisional del patio. |
| `Editor/CarnitaGeometry.cs` | Paleta URP y construcción de mesas, hieleras, sillas y carteles. |
| `Editor/CarnitaPropBuilder.cs` | Geometría de los cinco residuos y los cinco objetos personales. |
| `Editor/CarnitaObjectivesBuilder.cs` | Distribución explícita de objetivos y referencias de sus contadores. |
| `Editor/CarnitaCampaignBuilder.cs` | Integración del contrato existente, catálogo, mensajes y entrada de compilación. |
| `Scenes/Hito4B_LaCarnita.unity` | Escenario entregado, listo para abrir. |
| `ScriptableObjects/Missions/LaCarnita.asset` | Misión, mensajes, pago de referencia, pesos y tutorial inicial desactivado. |
| `Materials/Carnita/` | Doce materiales provisionales URP. |
| `Tests/Editor/CarnitaSceneTests.cs` | Conteos, referencias, accesibilidad, circulación y conservación al abrir. |
| `Tests/Editor/SecondContractEconomyTests.cs` | Pagos $850/$900/$1,100, duplicados y compatibilidad de perfiles. |
| `Tests/PlayMode/CarnitaCampaignTests.cs` | Ciclo completo, herramientas, extras, reinicio, cobro, repetición, regreso y medición del pincel. |

Todos los assets y scripts nuevos incluyen sus `.meta`.

| Archivo modificado | Cambio |
| --- | --- |
| `Editor/CampaignAssetsBuilder.cs` | Valores actuales del segundo contrato y mensajes para catálogos nuevos. |
| `ScriptableObjects/Campaign/Contrato02.asset` | Escena jugable y descripción del patio. |
| `ScriptableObjects/Campaign/CatalogoSinRastro.asset` | Solicitud de Toño y mensajes de cierre. |
| `Scripts/Campaign/CampaignMissionBridge.cs` | Pistas opcionales configurables; cierra extras al terminar. |
| `Scripts/Campaign/BonusObjectives.cs` y `BonusPickup.cs` | Impiden recoger extras después del cierre de obligatorios. |
| `Scripts/UI/SinRastroApp.cs` | Estado 2/2, cierre textual y ajuste del texto de mensajes a su panel. |
| `Tests/Editor/CampaignEconomyTests.cs` y `Tests/PlayMode/CampaignFlowTests.cs` | Actualizan la expectativa de contrato 2 disponible; conservan los casos anteriores. |
| `ProjectSettings/EditorBuildSettings.asset` | Añade la escena nueva sin retirar entradas previas. |

Además se actualizan AGENTS.md, README.md y la constancia de aprobación de AjusteBalanceEsponja.md. Se crean ReferenciaHito4B.md, este reporte y las evidencias `Documentation/Verification/Hito4B*`. El [manifiesto de auditoría](Verification/Hito4BAudit.json) enumera los archivos de Assets/Packages/ProjectSettings creados y modificados. No se agregaron comentarios C#.

## Pruebas realmente ejecutadas

Se ejecutó Unity 6000.6.0f1 en una copia aislada del proyecto. Todos los perfiles utilizados son temporales; **no se utilizó ni modificó el guardado real del jugador**.

| Comprobación | Resultado |
| --- | --- |
| Compilación de juego, Editor y pruebas | Sin errores C# en la ejecución final. |
| Suite completa Edit Mode | **63 aprobadas, 0 fallidas**. |
| Suite completa Play Mode | **52 aprobadas, 0 fallidas, 1 omitida**. |
| Accesibilidad | Los 49 objetivos y cuatro destinos tienen aproximaciones conectadas desde la entrada, con cápsula de radio 0.30 m. Se repite después de colocar las sillas. |
| Residuos y extras | Los 28 residuos y los cinco extras se recogen mediante PlayerInteractor desde posiciones despejadas. |
| Limpieza | Las 12 manchas se completan recorriendo su superficie con ToolCleaningController y los assets reales de herramientas. La herramienta incorrecta no avanza. |
| Limpieza localizada | Cinco contactos fijos de 30 segundos simulados por mancha no completan ninguna de las doce. El recorrido posterior sí permite terminarlas. |
| Transporte | Las cuatro sillas se toman mediante interacción, bloquean herramientas y se colocan con el sistema guiado aprobado. |
| Progreso y narrativa | Basura completa = 40 %, más manchas = 80 %, cuatro sillas = 100 %. Extras no suman porcentaje. Se verifican mensajes de entrada, mitad y final. |
| Economía | Base, extras, cobro persistido, pago pendiente tras recargar y rechazo de pagos duplicados. |
| Campaña y mejoras | Continuar perfil anterior, desbloquear y entrar, reiniciar con objetivos intactos, comprar, recargar, aplicar mejoras en ambos niveles, volver a SinRastro y repetir sin dinero adicional. |
| Presentación | Capturas de Unity de todas las zonas, contratos, resultados, cobro, empresa y mensajes. La bandeja completa también tiene una aserción de ausencia de desbordamiento. |
| Regresión | Se mantienen las pruebas anteriores de prototipo, limpieza, movimiento, salto/agacharse, departamento, campaña y guardado. |

Las pruebas trasladan al jugador entre aproximaciones comprobadas y utilizan entrada sintética para la UI. No representan una partida humana completa con WASD. Los casos de economía preparan algunos estados rápidamente; la prueba específica del patio sí limpia las doce manchas con pinceles locales y verifica los cuatro transportes.

La prueba omitida es la prueba anterior `EscapeBlocksMovementAndInteractionUntilClick`, que necesita captura física del cursor. Debe revisarse manualmente en Game.

Evidencias: [Edit Mode](Verification/Hito4BEditMode.xml), [Play Mode](Verification/Hito4BPlayMode.xml), [auditoría](Verification/Hito4BAudit.json) y [medición del pincel](Verification/Hito4BPerformance.json).

## Rendimiento, ajustes resueltos y límites

Las doce máscaras mantienen **128 × 128 píxeles** y sus mismas instancias durante el frotado. Sus texturas RGBA32 ocupan **786,432 bytes, 0.75 MiB en conjunto**. En 360 muestras del método de limpieza, el coste CPU medio fue **0.365 ms** y el máximo **1.421 ms** en este equipo. No se detectó crecimiento de texturas ni problemas evidentes en ese recorrido de prueba.

Esta medición corresponde al pincel y no incluye el coste completo de renderizado, UI o subida de textura de cada fotograma. No es una garantía de FPS ni reemplaza medir una partida en el equipo de destino. No se hizo una build Windows.

La revisión corrigió una mancha parcialmente bajo el inflable, amplió el paso junto a este para circular con las sillas colocadas, separó carteles y evitó el desbordamiento de la bandeja de mensajes. La copia de verificación requirió restaurar recursos TMP y archivos de caché de paquetes desde los recursos locales de las mismas versiones; no se cambiaron los paquetes del proyecto. Durante la exportación se observó una excepción interna de `UnityEditor.Search`, ajena a los scripts del juego; las capturas y pruebas finales se completaron.

Las capturas usan un perfil aislado. Para exportarlas se adapta temporalmente el Canvas a la cámara y se preparan estados de resultados; esas adaptaciones y los scripts auxiliares de captura no forman parte de las escenas entregadas. La vista elevada es una toma de inspección, no una mecánica de vuelo.

La **duración objetivo de 12–15 minutos**, comodidad, claridad y valoración visual siguen pendientes de jugar personalmente. Los modelos, luz, sonidos y representación de herramientas son provisionales. Las animaciones y el pulido final continúan reservados para Hito 5.

## Cómo abrir y verificar en Unity

1. Detén Play, guarda cualquier escena propia con cambios y espera la importación/compilación.
2. Abre **Assets > _Project > Scenes > Hito4A_SinRastro**. Pulsa Play, haz clic en Game y elige **Continuar** para conservar tu partida aprobada.
3. En Contratos, comprueba que Beto sigue funcionando y Toño está **Disponible** si completaste el primer contrato. Si no lo completaste, termina Beto primero. Un cobro pendiente se recupera desde su ficha.
4. Acepta **La carnita se salió de control**. Confirma contadores **0/28**, **0/12**, **0/4** y la lista separada **0/5 extras**.
5. Usa WASD/mouse, Shift, Espacio y Ctrl como antes. **1** equipa bolsa; apunta y pulsa **E** para basura y extras. Recorre las cuatro zonas y comprueba que puedes rodear mesas, asador, hieleras y sillas.
6. Con **2**, verifica **ESPONJA REFORZADA** si la posees. Mantén clic sobre un punto de una mancha de mesa: debe quedar suciedad alrededor. Barre la superficie hasta terminarla. Repite con **3** en el suelo; el trapeador conserva su comportamiento aprobado.
7. Recupera las llaves del banco, el celular de la terraza, la cartera de la hielera azul, las pinzas de preparación y la bocina de servicio **antes de terminar los obligatorios**. No deben alterar el porcentaje general.
8. Pulsa E sobre cada silla y sigue su silueta. Las dos de la mesa principal y las dos de la terraza deben poder colocarse sin ocupar tú el destino. Mientras cargas, no puedes correr ni limpiar; **E** cancela.
9. Con **Tab**, revisa pesos y contadores. Comprueba los mensajes de Toño, y que terminar solo basura, manchas o muebles no cierre prematuramente el contrato.
10. Al completar todo, confirma **28/28, 12/12, 4/4 y 100 %**. Cobra: sin extras son **$850**; con los cinco, **$1,100**. Regresa a SinRastro y comprueba saldo, mensajes y cierre **2/2**.
11. Detén y vuelve a iniciar Play desde SinRastro. Continúa: saldo y mejoras deben persistir. Repite el contrato; debe indicar **sin pago** y no volver a dar dinero. Para revisar un cobro pendiente, termina una primera entrega y sal antes de cobrar; al continuar podrás cobrarla una vez desde la ficha.
12. Prueba **Reiniciar misión**: los 28 residuos, 12 manchas, cuatro sillas y cinco extras deben volver a su estado inicial, conservando empresa y compras. Comprueba Escape/clic para liberar y recuperar el cursor.
13. Juega una vuelta normal midiendo su duración de forma externa y revisando la fluidez con las doce manchas presentes. No hay temporizador obligatorio.

Para inspección directa, abre **Assets > _Project > Scenes > Hito4B_LaCarnita** o **Aqui No Paso Nada > Hito 4B > Crear o abrir La carnita**. El menú abre la escena existente sin regenerarla. La apertura directa permite probar los obligatorios; para las mejoras, extras, cobros y guardado debes entrar desde SinRastro.

Para volver a ejecutar las pruebas: **Window > General > Test Runner**, ejecuta las suites EditMode y PlayMode. Los fixtures de campaña crean sus propios perfiles temporales.

El siguiente paso es la prueba personal del segundo contrato y sus observaciones de recorrido, duración y claridad. **Hito 4B no se declara aprobado hasta esa prueba.**
