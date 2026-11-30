# Ajuste de detección y mira — Hito 2

Fecha: 25 de octubre de 2026. Estado: corrección implementada y probada automáticamente; pendiente de comprobar su comodidad jugando.

El usuario confirmó que la limpieza funciona, pero señaló que era difícil encontrar el punto exacto para enfocar manchas y botella. También preguntó por las animaciones; se mantienen para pulido posterior según su indicación.

## Diagnóstico

La selección usaba un único raycast central sin margen de apuntado. Al estar fuera de los 2.5 m, la indicación desaparecía sin explicar que era necesario acercarse. Además, limpiar una zona ya despejada de una mancha no producía avance ni explicaba que aún quedaba suciedad en otra parte.

Se midió también el centro del carácter «+»: la alineación tipográfica anterior dejaba un desplazamiento vertical de aproximadamente 0.4585 unidades del Canvas. Es un desajuste pequeño y no explica por sí solo la dificultad. Se corrigió su alineación geométrica y se añadió una prueba que compara su centro visible con el centro del viewport de cámara.

## Cambios

- CameraTargeting comparte el cálculo de apuntado entre interacción y limpieza. Usa la proyección de cámara mediante ScreenPointToRay.
- Se mantiene la prioridad del rayo central. Si no encuentra un objetivo, se prueban ocho rayos cercanos dentro de un margen de 12 píxeles de referencia a 1080p, escalado con la altura del viewport.
- Cada muestra debe impactar primero al objetivo visible; no se ignoran colliders intermedios ni se atraviesan paredes.
- El impacto conserva su punto, normal y UV reales para que la limpieza localizada siga aplicándose donde toca la herramienta.
- El alcance para ejecutar una acción permanece en 2.5 m. Se consulta una distancia adicional aproximada de 1 m únicamente para mostrar «Acércate».
- La mira aparece blanca sin objetivo, verde con una acción compatible dentro de alcance y ámbar cuando hace falta acercarse o cambiar de herramienta.
- Al mantener clic sobre una zona ya limpia aparece «Zona limpia: mueve la mira hacia la suciedad restante».
- No se modifican movimiento, balanceo, colliders, velocidad de limpieza ni escenas existentes.

Los parámetros Aim Tolerance Pixels y Proximity Hint Distance están expuestos en PlayerInteractor y ToolCleaningController. Poner la tolerancia en 0 recupera el raycast central estricto. Las máscaras de capas existentes se respetan.

CleaningHud resuelve la referencia de la mira existente una sola vez al habilitarse, para actualizar escenas ya creadas sin regenerarlas. El generador asigna esa referencia explícitamente en escenas nuevas.

## Archivos

Creados:

- Assets/_Project/Scripts/Interaction/CameraTargeting.cs y su .meta.
- Assets/_Project/Tests/Editor/CameraTargetingTests.cs y su .meta.
- Documentation/AjusteDeteccion.md.
- Documentation/Verification/DetectionEditMode.xml.
- Documentation/Verification/DetectionPlayMode.xml.
- Documentation/Verification/DetectionStaticChecks.json.

Modificados:

- PlayerInteractor.cs: selección tolerante, aviso de proximidad y estado HasTarget.
- ToolCleaningController.cs: selección compartida, estado de herramienta/alcance y aviso de zona despejada.
- CleaningHud.cs: alineación y color de mira según disponibilidad de acción.
- CleaningHudBuilder.cs: referencia y alineación de la mira en nuevas escenas.
- CleaningGameplayTests.cs: pruebas de proximidad, mira, recogida cerca del borde y zona ya limpia.
- README.md, Documentation/Hito2.md y Documentation/ReporteHito2.md: instrucciones y seguimiento.

## Comprobaciones realmente ejecutadas

Se recompiló y ejecutó Unity 6000.6.0f1 sobre la copia temporal del proyecto, sincronizada con los archivos actuales. No se cerró el Editor del usuario.

- EditMode: **20 pruebas superadas, 0 fallidas**.
- PlayMode: **13 pruebas superadas, 0 fallidas y 1 omitida**.
- Total: **33 pruebas superadas y 1 omitida**. Ambas suites terminaron con código 0.

Las pruebas nuevas verifican selección al apuntar ligeramente junto al borde, prioridad del objetivo central, rechazo fuera del margen/distancia/capas, bloqueo por obstáculos, recogida de la botella con un pequeño desvío, aviso de proximidad sin limpiar fuera de alcance, cambio de color de la mira, alineación visible con la cámara y aviso al frotar una zona ya despejada. Se conservaron y ejecutaron las pruebas anteriores de herramientas, máscaras, reinicio y contadores.

La prueba omitida sigue siendo la captura física del cursor con Escape/clic en batch. La sensación del nuevo margen de apuntado y el comportamiento con mouse real deben comprobarse en Game. No se generó una build Windows ni se añadieron comentarios C#.

## Probar en Unity

1. Detén Play, vuelve al Editor y espera la recompilación; usa Assets > Refresh si hace falta.
2. Abre la escena existente Hito2_Limpieza.unity y pulsa Play. **No hace falta regenerarla**.
3. Con bolsa, apunta al cuerpo o cerca del borde de la botella: la mira debe ponerse verde y permitir E dentro del alcance.
4. Desde más lejos, comprueba el aviso «Acércate»; E y clic no deben ejecutar acciones fuera de los 2.5 m.
5. Con esponja o trapeador, prueba apuntar a diferentes partes de su mancha y a sus bordes. La mira verde indica herramienta compatible y alcance válido.
6. Si frotas un punto ya despejado, sigue el aviso y mueve la mira hacia las zonas aún sucias.
7. Comprueba una herramienta incompatible y un obstáculo: la primera debe indicar cuál corresponde; el segundo debe seguir bloqueando la acción.

## Animaciones

Ya estaban previstas en Documentation/ReferenciaProyecto.md, sección «Hito 5 — Pulido», y en las recomendaciones de Documentation/ReporteHito2.md. El GDD también contempla pequeños movimientos de herramientas sin exigir animaciones corporales complejas.

Se dejan pendientes para esa etapa: frotado de esponja, vaivén del trapeador, cambio de herramienta y recogida breve. No se implementan en esta corrección, conforme a la indicación del usuario. El siguiente paso es validar primero la comodidad de esta detección y mantener el Hito 2 en revisión hasta esa prueba.
