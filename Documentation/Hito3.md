# Hito 3 — configuración y arquitectura

La misión es `Assets/_Project/Scenes/Hito3_LaPedaDelViernes.unity`. Se creó a partir de una copia de la escena aprobada del Hito 2 y reutiliza movimiento, herramientas, limpieza por máscara, selección tolerante de objetivos, audio y HUD base. Tras la prueba del usuario se añadieron salto y agacharse al controlador compartido y se aceleró la limpieza de Hito 3. Las escenas anteriores se conservan.

## Ajustes de movilidad y limpieza

Espacio salta desde el suelo con altura configurada de 1.1 m. Mantener Espacio no repite el salto al aterrizar y pulsarlo en el aire no provoca un segundo salto. El contacto superior cancela la velocidad ascendente.

Ctrl izquierdo mantenido reduce la cápsula de 1.8 a 1.05 m y baja la cámara en la misma diferencia mediante una transición suave. El centro se ajusta para mantener los pies sobre el suelo. La velocidad agachado es 2.6 m/s y Shift no la aumenta. Al soltar Ctrl, una consulta de cápsula comprueba obstáculos antes de recuperar la altura. Si no cabe, permanece agachado y se levanta automáticamente al llegar a espacio libre. No se salta estando agachado.

`CharacterStance` administra postura y espacio superior; `FirstPersonController` integra el salto y conserva velocidades, aceleración, sensibilidad y oscilación aprobadas. Las entradas nuevas se crean en PrototypeInput sin modificar el asset de acciones de la plantilla. El estado de captura existente bloquea estas acciones cuando se libera el cursor o termina la misión. Se permite saltar y agacharse transportando una silla; siguen bloqueados correr y usar herramientas.

El `ToolInventory` del jugador de Hito 3 tiene `Cleaning Speed Multiplier = 2`. Duplica la cantidad eliminada por segundo de frotado en esponja y trapeador, manteniendo el radio de pincel, la necesidad de recorrer la mancha y la herramienta correcta. El generador aplica ese valor al crear nuevas misiones de Hito 3. Las escenas históricas de Hitos 1 y 2 no se reescribieron.

Estos ajustes se pueden afinar en el Inspector del jugador: Jump Height, Crouched Height, Crouch Speed, Stance Smoothness y Standing Obstruction Mask en FirstPersonController; Cleaning Speed Multiplier en ToolInventory. Guardar ajustes fuera de Play permite conservarlos. Detalle de pruebas e instrucciones en [ReporteAjustesMovilidad.md](ReporteAjustesMovilidad.md).

## Datos y objetivos

`MissionDefinition` guarda identificador, título, cliente, descripción, ruta, pago teórico, pesos, tutorial habilitado y tres mensajes. El asset de esta misión es `Assets/_Project/ScriptableObjects/Missions/LaPedaDelViernes.asset`. El pago es una cifra de presentación y no altera saldo ni archivos.

`MissionManager` tiene referencias explícitas a `TrashCounter`, `StainCounter`, `FurnitureCounter` y `PlayerActivityState`. Se suscribe a sus eventos; no descubre objetivos mediante búsquedas en Update. Los registros de cada categoría se configuran con las instancias reales de la escena. Los contadores usan conjuntos para evitar registros y completados duplicados.

`MissionProgress` calcula una fracción ponderada con los conteos completos. El peso inicial es basura 0.4, manchas 0.4 y muebles 0.2. Una mancha parcialmente limpia no cuenta como objetivo terminado. Las categorías vacías se excluyen y los pesos restantes se normalizan; si todos los pesos activos son cero, se distribuyen por igual. Una misión sin objetivos no se termina automáticamente.

El porcentaje visible se redondea hacia abajo y se limita a 99 mientras falte cualquier objetivo. El 100 y el evento de finalización requieren igualdad exacta de los conteos enteros. Este comportamiento se prueba también con cantidades diferentes y valores cercanos al 100.

## Transporte

`CarryableFurniture` guarda identidad, destino, volumen de colocación y estado. Al recogerlo conserva posición, rotación, escala, padre, capas y estados de los colliders. Se vincula temporalmente a la cámara y reduce su representación visual. Sus colliders se desactivan y sus piezas pasan a Ignore Raycast. La silueta verde muestra el destino y no tiene colliders.

`FurnitureCarryController` solo permite una instancia. E inicia mediante `IInteractable`; E durante el transporte consume la pulsación y cancela, de modo que no vuelve a recoger el mismo objeto en ese frame. Cancelar restaura la pose inicial. Se usa parenting y colocación guiada; no hay rigidbodies ni manipulación física libre.

La colocación requiere distancia máxima configurable de 1 m entre jugador y destino, línea libre entre cámara y volumen del destino y un OverlapBox sin obstáculos. El volumen excluye el suelo mediante un pequeño margen, pero incluye jugador y otros muebles. Un destino ocupado, un muro intermedio o una consulta saturada impiden colocar. La silla se cuenta una sola vez y deja de ser interactuable cuando queda acomodada.

`PlayerActivityState` centraliza los permisos de movimiento, interacción, herramientas y finalización. Envuelve el estado de captura existente y restringe los componentes mediante `IPlayerControlState`; no hay dependencia mutua entre misión y transporte. Durante el transporte bloquea sprint, cambio/uso de herramientas y recogida. Oculta la herramienta sin cambiar su selección. Al terminar la misión bloquea acciones, libera el cursor y evita volver a capturarlo desde el clic de un botón.

`FurniturePlacementFeedback` reutiliza el sonido de confirmación y el material de partículas existentes. Son recursos provisionales.

## Interfaz y sesión

`MissionHud` conecta las vistas mediante `MissionHudView`. Conserva el HUD de herramientas y limpieza del Hito 2 y agrega porcentaje, muebles, objetivos con Tab, dirección/distancia al destino, mensajes, tutorial y resultados. Se suprime el texto de habitación terminada del prototipo para que no aparezca antes de acomodar las sillas.

`MissionTutorial` avanza por acciones y recuerda acciones adelantadas: caminar, recoger basura, seleccionar esponja, completar mancha de superficie, completar una del suelo, transportar y consultar Tab. No bloquea la partida. `MissionNotifications` muestra introducción, comentario al alcanzar el 50 % y despedida; cada mensaje intermedio se emite una vez por sesión. El protagonista no tiene diálogo.

Al terminar se muestran conteos, 100 %, mensaje de Beto y $350 de referencia. Un EventSystem con InputSystemUIInputModule atiende los botones. La pantalla de inicio provisional mantiene el juego bloqueado y permite repetir o volver a resultados. No carga una escena inexistente.

`MissionSession.Restart` cancela cualquier transporte antes de recargar la escena actual. En Editor usa la ruta de la escena para permitir probar sin modificar Build Profiles. Para una compilación futura será necesario incluir la escena en la lista del perfil; no se cambiaron ProjectSettings para esta entrega.

## Construcción de escena

`MissionSceneGenerator` crea/abre o genera una copia con nombre único. Pide a Unity resolver escenas con cambios sin guardar antes de abrir otra. Se niega a generar durante Play. La generación copia Hito 2 a la ruta nueva antes de sustituir la habitación y sus objetivos.

`MissionWorldBuilder` crea sala, recibidor y cocina/comedor con primitivas y materiales URP. `MissionFurnitureBuilder` construye las dos sillas y siluetas. `MissionHudBuilder` adapta el HUD y crea los paneles y botones. Los materiales existentes se reutilizan y no se reescriben al crear otra copia.

Para otro nivel, se pueden configurar los componentes de misión con sus propios contadores y su propio MissionDefinition. Los generadores de geometría y distribución de esta entrega son específicos de La peda del viernes; no limitan el sistema de progreso a sus cantidades.

## Decisiones y pendientes

- La solicitud de Hito 3 prevalece sobre la regla inicial que limitaba el proyecto al Hito 1. AGENTS.md registra el hito activo y la aprobación manual de 1 y 2.
- La finalización es automática al completar todos los objetivos, conforme a la solicitud actual. No se requiere interactuar con una salida.
- Escape conserva el comportamiento aprobado de liberar cursor y detener el control. No se añadió un menú de pausa completo.
- No hay temporizador obligatorio. La duración objetivo de 8–10 minutos necesita una partida manual medida antes de ajustar resistencia o distribución.
- Animaciones, arte definitivo, sonido final y pulido quedan para Hito 5. Economía, guardado, tienda, SinRastro completo y segundo escenario quedan fuera de esta entrega.
- La misión se entrega para prueba manual. Su aprobación requiere confirmación del usuario.
