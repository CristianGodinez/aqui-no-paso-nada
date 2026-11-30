# Corrección de detección del destino de muebles

28 de octubre de 2026. Ajuste de Hito 4C.5, compartido por los tres niveles.

Actualización de comodidad posterior: el alcance vigente es de **3 metros** y se acepta la **mira cercana** a la silueta, conservando las correcciones de física y visibilidad de este reporte. Consultar [colocación asistida](C:/Proyectos/AquiNoPasoNada/Documentation/ColocacionAsistidaMuebles.md).

## Causas comprobadas

La selección aceptaba la mira sobre el volumen de la silueta, pero después trazaba la comprobación de visibilidad hacia el **centro** del mueble. Eran dos trayectorias distintas: un objeto próximo podía bloquear la segunda aunque el respaldo apuntado estuviera libre. También podía ocurrir lo contrario: una mira obstruida se aceptaba porque el centro estaba despejado.

Además, el proyecto tiene `Auto Sync Transforms` desactivado. La consulta de colocación no sincronizaba las transformaciones con la física: después de mover un obstáculo podía conservar su posición física anterior hasta el siguiente paso de simulación. El mensaje se refrescaba cada 0.1 segundos y la tecla E se procesaba en Update, mientras la cámara y el HUD podían comprobarse en otros momentos del cuadro.

Se reprodujeron los dos primeros problemas con obstáculos temporales en las tres escenas oficiales: **las seis pruebas fallaron con la versión anterior**, antes de copiar la corrección a la copia de verificación. Evidencia: `Verification/DeteccionMuebles/Before.xml`. Estas son reproducciones controladas del defecto de código, sin modificar ni guardar los escenarios.

## Corrección

- La visibilidad se comprueba hacia la parte de la silueta que está apuntando el jugador. Ya no se desvía al centro del mueble.
- Se conserva el margen de apuntado de 0.15 m. Cuando la mira toca solo ese margen, se comprueba el punto más próximo dentro del volumen real del destino, evitando extender la colocación al espacio circundante.
- Se sincroniza la física antes de comprobar la visibilidad y ocupación. No se activa la sincronización global ni se cambia ProjectSettings.
- E y la actualización del indicador se procesan en LateUpdate, después del movimiento de la cámara. Mientras se transporta un mueble, el indicador se evalúa cada cuadro y solo emite cambios de texto cuando cambia su estado. El aviso de falta de espacio para soltar conserva su breve tiempo de lectura.
- El volumen de destino sigue comprobándose completo: paredes, otros muebles, objetos y la cápsula del jugador pueden impedir la colocación si realmente lo ocupan. Las sillas ya colocadas de la misma pila siguen siendo la excepción necesaria para apilar.

Se conservan **E para confirmar**, **2.5 m horizontales**, la silueta visible a través de obstáculos, las escalas aprobadas, caída física al soltar fuera del destino, nueva recogida, contadores, pagos y guardado versión 2. No se regeneran escenas ni se cambian posiciones, destinos, modelos o identificadores.

## Archivos

Modificados bajo Assets:

- `Assets/_Project/Scripts/Furniture/FurnitureCarryController.cs`: punto de visibilidad correcto, sincronización y fase de evaluación.
- `Assets/_Project/Tests/PlayMode/FurnitureReleaseTests.cs`: regresiones de apuntado libre/obstruido, física desactualizada, indicador estable con cámara fija y prueba con el controlador FPS activo.

Documentación actualizada: `AGENTS.md`, `README.md`, `Documentation/RangoColocacionMuebles.md`, `Documentation/ColocacionManualYFisicaMuebles.md` y este reporte. No se añaden assets ni se modifican metadatos existentes.

## Comprobaciones ejecutadas

Unity 6000.6.0f1, URP 17.6.0 e Input System 1.20.0. Se utiliza una copia aislada y perfiles temporales, con entradas de teclado simuladas.

- **Regresión completa Play Mode: 104 aprobadas, cero fallos y una omitida de 105.** Incluye colocación desde 2.49 m, límites, margen de apuntado, las 24 Meshy, cuatro pilas, 88 muebles de XV, suelta/recogida, reinicio, limpieza, pagos únicos, compras y recarga del JSON. La omitida requiere captura real del cursor. Evidencia: `Verification/DeteccionMuebles/PlayMode.xml`.

- **Prueba específica final: 36 aprobadas, cero fallos.** Incluye las 33 de transporte presentes en la regresión y tres casos adicionales con el controlador FPS activo, sin entrada de ratón: comprueba durante treinta muestras que el indicador permite colocar y que E confirma en cada nivel. También comprueba el texto del indicador mientras la cámara permanece completamente fija. Evidencia: `Verification/DeteccionMuebles/Furniture.xml`. La captura del cursor sigue simulada, como corresponde a una ejecución batch.
- **Auditoría aprobada:** solo dos archivos existentes bajo Assets modificados; ninguno añadido o eliminado. Se conservan escenas, prefabs, metadatos, GUID, recursos compartidos, Packages y ProjectSettings. Cero comentarios C# añadidos, GUID duplicados o `.meta` ausentes. La copia verificada coincide con los archivos fuente. Evidencia: `Verification/DeteccionMuebles/Audit.json`.

Las pruebas de cámara fija mantienen posición y orientación constantes durante treinta muestras a lo largo de al menos 1.5 segundos: un respaldo libre debe permitir colocar desde la primera consulta, y un obstáculo sobre la trayectoria apuntada debe seguir rechazándose. No se genera otro ejecutable de Windows en esta revisión. Queda la prueba personal con ratón y captura real del cursor en Game.

## Probar en Unity

1. Detener Play, esperar la importación/compilación y abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity`.
2. Entrar con Play → Continuar a cualquier contrato; no hace falta regenerar escenas ni reiniciar la partida.
3. Recoger una silla y apuntar al respaldo o asiento de su silueta desde hasta 2.5 m. Con el camino y el destino libres, el indicador debe ofrecer **E para colocar sin esperar varios segundos**.
4. Mantener el ratón quieto unos segundos y pulsar E: debe colocar una vez. Probar también al llegar caminando y detenerse frente a la silueta.
5. Repetir con las cinco posiciones de una pila de la quinta y con muebles del departamento y del salón.
6. Comprobar una pared u objeto que tape realmente la mira: debe bloquear. Si el jugador está dentro de la silueta, apartarse antes de colocar. E sin destino válido sigue soltando con físicas cuando hay espacio seguro.

Siguiente paso: confirmar la comodidad del apuntado en la partida personal. Hito 5 permanece pendiente.
