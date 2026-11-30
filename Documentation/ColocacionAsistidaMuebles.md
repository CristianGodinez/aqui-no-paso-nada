# Colocación asistida: mira cercana y alcance de 3 metros

28 de octubre de 2026. Ajuste de comodidad solicitado por el usuario, dentro de Hito 4C.5.

## Comportamiento y configuración

En los tres niveles, basta con **tener la mira cerca de la silueta del destino y pulsar E desde hasta 3 metros horizontales**. No hace falta que el rayo central atraviese la silla. El indicador `[E] Colocar en su destino` confirma cuándo E la acomodará. Acercar la mira o caminar hasta el destino no coloca automáticamente.

La ayuda rodea toda la zona de destino proyectada en pantalla, con un margen adicional inicial del **12 % de la altura de pantalla**. Equivale a unos 86 píxeles a 720p o 130 a 1080p, además del acolchado previo del volumen. Se corrige por relación de aspecto para que la tolerancia horizontal y vertical sean equivalentes. Una zona detrás del jugador o lejos de la mira no se acepta.

Seleccionar `Assets/_Project/Resources/Furniture/TransporteMuebles.asset`:

| Campo | Valor | Función |
|---|---:|---|
| Placement Distance | 3 | Alcance horizontal máximo en metros |
| Aim Screen Margin | 0.12 | Margen adicional de cercanía, como fracción de la altura de pantalla |
| Aim Padding | 0.15 | Acolchado previo del volumen del destino, en metros |

El margen solo facilita seleccionar el destino. Se conserva la consulta de visibilidad hacia un punto dentro del mueble y la comprobación de ocupación completa. Cuando la mira pasa al lado y el punto más próximo queda tapado, la ayuda comprueba otras partes del mismo destino, como el respaldo; no exige que ese borde específico sea visible. Una pared que lo tape completo o un objeto que ocupe el destino sigue bloqueando. Apuntar directamente a una parte obstruida conserva el rechazo de esa trayectoria. E fuera del destino válido conserva la suelta con físicas y la recogida posterior. Las pilas, escalas, identificadores, contadores, pagos y guardado no cambian.

## Archivos

- Nuevo: `Assets/_Project/Scripts/Furniture/FurnitureDestinationAim.cs`, con su `.meta`: cercanía de la mira a la zona proyectada en pantalla, sin crear colliders ni modificar materiales.
- Modificados: `Scripts/Furniture/FurnitureCarryController.cs`, `FurnitureHandlingSettings.cs`, `Resources/Furniture/TransporteMuebles.asset` y `Scripts/Missions/MissionTutorial.cs` bajo `Assets/_Project`: integración, parámetros y mensajes.
- Pruebas modificadas: `Assets/_Project/Tests/PlayMode/FurnitureReleaseTests.cs` y `Tests/Editor/FurnitureHandlingTests.cs`: alcance nuevo, selección sin intersección directa y compatibilidad entre formatos de pantalla.
- Documentación: `AGENTS.md`, `README.md`, los reportes anteriores de colocación, rango y detección, `ApiladoSillasNivel2.md` y este reporte.

No se regeneran escenas ni se modifican prefabs, modelos, destinos o GUID existentes. El recurso compartido actualiza los niveles existentes y sigue siendo el usado por los generadores.

## Pruebas

Las comprobaciones usan Unity 6000.6.0f1 en una copia aislada y perfiles temporales. Los resultados se registran en `Documentation/Verification/ColocacionAsistida/`.

- **Cinco pruebas de Editor aprobadas, cero fallos.** Incluyen los parámetros compartidos, material de destino y cercanía en pantalla en formatos 16:9, 4:3 y 21:9, con rechazo de zonas lejanas o detrás del jugador. Evidencia: `EditMode.xml`.
- La primera regresión detectó un caso real en la quinta: `Mesa plegable principal` ocultaba el punto más próximo al destino, aunque la cercanía en pantalla era válida. La ayuda se corrigió para admitir otra parte visible del mismo destino. Evidencias de diagnóstico: `PlayModeInitial.xml` y `NearDiagnostic.xml`.

- **Regresión final Play Mode: 116 aprobadas, cero fallos y una omitida de 117.** Incluye 45 casos de transporte repartidos entre los tres niveles. Verifica colocación a 2.99 m, rechazo a 3.10 m, E con la mira fuera de la silueta y de su margen previo, rechazo mirando lejos o tras una pared completa, indicador estable con FPS activo y mira cercana, las cuatro pilas y las misiones completas con compras, pago único y recarga del guardado temporal. La omitida requiere captura real del cursor. Evidencia: `PlayMode.xml`.
- **Auditoría aprobada:** seis archivos existentes modificados bajo Assets y un script nuevo con su `.meta`; ninguno eliminado. Escenas, prefabs, modelos, metadatos existentes, GUID, Packages y ProjectSettings conservados. Cero comentarios C# añadidos, GUID duplicados o metadatos ausentes; coincidencia con la copia verificada. Evidencia: `Audit.json`.

Queda la evaluación personal de comodidad con ratón y teclado; las entradas de las pruebas son simuladas. Esta revisión no genera otro ejecutable de Windows.

## Probar en Unity

1. Detener Play y esperar la importación/compilación. Abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity` y entrar con Play → Continuar a un contrato. No hace falta regenerar escenas.
2. Recoger una silla con E y situarse a unos 2.9–3 metros del destino.
3. Dejar la mira ligeramente a un lado, por encima o por debajo de la silueta. Cuando el indicador permita colocar, pulsar E: debe acomodarse y sumar una sola vez.
4. Mirar lejos de la zona o alejarse a más de 3 m: E debe soltar el mueble con físicas si existe espacio seguro, sin sumar progreso. Volver a recogerlo y colocarlo.
5. Probar las cuatro pilas de la quinta y un mueble de los otros dos niveles. Una pared que oculte realmente el destino o un objeto que lo ocupe debe seguir impidiendo la colocación.

Siguiente paso: confirmar personalmente la comodidad del margen. Puede ajustarse con `Aim Screen Margin` sin reconstruir escenarios. Hito 5 permanece pendiente.
