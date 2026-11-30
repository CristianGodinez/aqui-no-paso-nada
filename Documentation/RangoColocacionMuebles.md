# Colocar muebles apuntando desde 2.5 metros

Actualización del 27 de octubre de 2026, dentro de Hito 4C.5.

Este reporte conserva la entrega histórica de 2.5 m. El ajuste vigente del 28 de octubre permite **3 m y mira cercana a la zona**, sin intersección directa obligatoria: consultar [colocación asistida](C:/Proyectos/AquiNoPasoNada/Documentation/ColocacionAsistidaMuebles.md).

Corrección posterior del 28 de octubre: la visibilidad utiliza la parte apuntada de la silueta y sincroniza la física antes de consultar, eliminando bloqueos falsos por otra trayectoria o por posiciones anteriores. Se conservan los valores de rango y margen. Consultar [la corrección de detección y sus pruebas](C:/Proyectos/AquiNoPasoNada/Documentation/CorreccionDeteccionDestinoMuebles.md).

## Resultado

En los tres niveles se puede colocar el mueble cargado **desde hasta 2.5 metros, apuntando a su silueta y pulsando E**. No hace falta acercarse a un metro ni acertar al centro exacto. El apuntado admite 0.15 m adicionales alrededor del volumen de destino, respetando su orientación y el tamaño del mueble en el suelo.

El rango se mide horizontalmente entre los pies del jugador y el destino. Así, las cinco alturas de una pila permiten la misma distancia de colocación. El HUD muestra esa misma distancia y distingue entre apuntado pendiente, destino bloqueado y colocación disponible. Llegar o apuntar sin pulsar E no coloca automáticamente.

Se conservan las comprobaciones de espacio y línea de visión: ver la silueta detrás de una pared sirve para orientarse, pero la pared sigue impidiendo colocar. Pulsar E sin un destino válido mantiene la suelta física anterior y no suma progreso. Se conservan recogida posterior, escalas, pilas, objetivos y guardado.

## Configuración y causa del límite anterior

Seleccionar `Assets/_Project/Resources/Furniture/TransporteMuebles.asset`:

| Campo del Inspector | Valor | Función |
|---|---:|---|
| Placement Distance | 2.5 | Rango horizontal máximo de colocación, en metros |
| Aim Padding | 0.15 | Margen de apuntado alrededor de la silueta, en metros |

El límite anterior provenía del campo `snapDistance = 1` guardado en los controladores de las escenas. Cambiar solo su valor por defecto no habría actualizado las escenas existentes. Ahora el controlador toma el rango del recurso compartido; el campo anterior ya no se utiliza. Los generadores y escenas existentes reciben la configuración nueva sin reconstrucción ni modificación de sus referencias.

## Archivos modificados

- `Assets/_Project/Scripts/Furniture/FurnitureHandlingSettings.cs` y `Resources/Furniture/TransporteMuebles.asset`: rango y margen de apuntado configurables.
- `Assets/_Project/Scripts/Furniture/FurnitureCarryController.cs`: distancia horizontal, selección de la zona con el rayo de cámara, confirmación con E y mensajes.
- `Assets/_Project/Scripts/UI/MissionHud.cs`: distancia coherente con el rango horizontal.
- `Assets/_Project/Scripts/Missions/MissionTutorial.cs`: instrucción de apuntar antes de pulsar E.
- `Assets/_Project/Tests/PlayMode/FurnitureReleaseTests.cs`: doce casos nuevos en las tres escenas oficiales, añadidos a los doce anteriores.
- `Assets/_Project/Tests/Editor/FurnitureHandlingTests.cs`: validación del recurso compartido.
- `Assets/_Project/Tests/PlayMode/MissionGameplayTests.cs`, `ChairStackGameplayTests.cs`, `CarnitaCampaignTests.cs`, `CampaignFlowTests.cs`, `ObjectiveHighlightPlayTests.cs` y `XvCampaignTests.cs`: los ayudantes de colocación ahora apuntan al destino, como exige el control real.
- `AGENTS.md`, `README.md`, `Documentation/ColocacionManualYFisicaMuebles.md`, `Documentation/ApiladoSillasNivel2.md` y este reporte: instrucciones actualizadas.

## Verificación real

Pruebas ejecutadas en una copia aislada con Unity 6000.6.0f1 y perfiles temporales; se conserva el perfil real.

- **24 pruebas específicas Play Mode aprobadas, cero fallos.** Comprueban colocación con E a 2.49 m en cada nivel, rechazo a 2.60 m, rechazo mirando a otro lado, tolerancia al apuntar al borde, paredes, ausencia de colocación automática y la suelta física anterior. Evidencia: `Verification/RangoMuebles25/Furniture.xml`.
- **Dos pruebas de Editor aprobadas, cero fallos:** valores del recurso y silueta visible a través de obstáculos. Evidencia: `Verification/RangoMuebles25/EditMode.xml`.

- **Regresión completa Play Mode: 95 aprobadas, cero fallos y una omitida de 96.** Incluye las 24 específicas, las cuatro pilas, las 24 Meshy, el salón con 88 muebles, reinicio, limpieza, pagos únicos, compras y recarga del guardado temporal. La omitida requiere captura real del cursor en una ventana normal. Evidencia: `Verification/RangoMuebles25/PlayMode.xml`.
- **Auditoría aprobada:** trece archivos existentes bajo Assets modificados, ninguno añadido o eliminado. Escenas, prefabs, metadatos, GUID, Packages, ProjectSettings y configuraciones URP conservados. Cero comentarios C# añadidos y coincidencia exacta con la copia verificada. Evidencia: `Verification/RangoMuebles25/Audit.json`.

Esta revisión se verifica en Editor/Play Mode; no se genera otro ejecutable de Windows. Las entradas de pruebas son simuladas y queda la evaluación personal de comodidad con ratón y teclado.

## Probar en Unity

1. Detener Play y esperar a que Unity termine de importar y compilar. No hace falta regenerar escenas ni cerrar Unity Hub.
2. Abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity`, pulsar Play, Continuar y entrar a un contrato.
3. Recoger una silla con E, situarse a unos 2.4–2.5 m de su silueta y apuntarla. El HUD debe mostrar `[E] Colocar en su destino`; pulsar E para colocar y contarla una sola vez.
4. Repetir mirando a otro lado o desde más de 2.5 m: E debe soltarla con físicas cuando exista espacio seguro, sin completar el objetivo. Volver a recogerla y colocar correctamente.
5. En la quinta, probar los cinco huecos de una pila y completar las cuatro pilas. La silla en el suelo conserva escala 1.4 y la presentación al cargar conserva 0.82.
6. Comprobar que una pared sigue bloqueando la colocación aunque se vea la silueta. Completar el contrato, cobrar y regresar a SinRastro para comprobar el progreso habitual.

Siguiente paso: confirmar personalmente que el rango y el margen de apuntado resultan cómodos. El Hito 5 permanece pendiente.
