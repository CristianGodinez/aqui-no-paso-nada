# Decoración, vochos y sonido de tarea completada

28 de noviembre de 2026. Proyecto: `C:\Proyectos\AquiNoPasoNada`, Unity 6000.6.0f1.

## Resultado

- Se retiraron 30 textos decorativos tridimensionales de paredes, TV y escenario en los tres contratos oficiales. El letrero «ERA GRUPO DE ESTUDIO» también perdió su soporte. Los elementos históricos permanecen inactivos, con renderers y sombras apagados; HUD, etiquetas de pilas, identificación de extras y rotulación de empaques conservan su función.
- Se retiraron las 13 plantas primitivas en maceta: cinco del departamento y su exterior, seis de la quinta y dos del salón. También se retiraron tierra, bordes, tallos, hojas y colliders. Se reconstruyeron los lotes afectados para evitar geometría o sombras residuales. Los árboles Meshy se conservaron.
- El coche del exterior del departamento y los dos del estacionamiento del salón usan ahora el prefab compartido `Assets/_Project/Prefabs/Colonia/Vocho.prefab`. Se conservaron las raíces y posiciones de esos coches; las representaciones anteriores y sus colliders quedaron inactivos. El vocho y estacionamiento ya aprobados de la quinta no cambiaron. Cada sustitución usa un collider simple.
- Se importó sin modificar los bytes del MP3 aportado como `Assets/_Project/Audio/Hito5C/TareaCompletada_Usuario.mp3`. Su SHA-256 coincide con el archivo de Downloads: `D1410D87B229004EBEE73251C77D111FECAFA303867A3A83CFF33778F8BAF8BC`.

## Sonido

`taskCompleted` de `Assets/_Project/Resources/Tools/RespuestaHerramientas.asset` configura la confirmación de limpieza. `MissionPolish` lo entrega a `CleaningFeedback`, que conserva sus eventos existentes y usa el sonido anterior como alternativa cuando no existe esta configuración. `furniturePlaced` apunta al mismo MP3 para las colocaciones confirmadas.

El sonido se reproduce una vez al completar una mancha o colocar un mueble. Una pasada parcial, recoger basura o cargar un checkpoint no dispara esta confirmación. La pausa detiene las fuentes y continuar no las reinicia. Se conservan el volumen de efectos de Opciones y los canales de volumen existentes.

No se sustituyeron `pickup`, `furnitureImpact` ni los audios históricos de las definiciones de herramientas. Así se conserva también el sonido usado por las confirmaciones de compra.

## Archivos

Se actualizaron las escenas oficiales `Hito3_5_LaPedaDelViernes.unity`, `Hito4B_RevisionQuinta.unity` y `Hito4C_LosXVDeLaDestruccion.unity`, y 15 mallas agrupadas existentes. Se conservaron sus archivos `.meta` y GUID. La lista y los hashes de los recursos integrados están en `Verification/PresentationCleanup/IntegratedAssets.json`.

Código de ejecución modificado: `CleaningFeedback.cs`, `MissionPolish.cs` y `ToolResponseSettings.cs`. Configuración: `RespuestaHerramientas.asset`. Recurso nuevo: MP3 y su `.meta`.

Herramienta nueva: `Editor/PresentationCleanup.cs`. Los generadores de revisión de departamento, quinta y salón, el instalador de colonia y el instalador exterior aplican esta limpieza al terminar su integración. `Hito5CAssets` prefiere el sonido aportado cuando crea recursos ausentes. La herramienta batch se limita a la copia aislada de verificación; no reconstruye escenas automáticamente al abrir Unity.

Pruebas nuevas: `Tests/Editor/PresentationCleanupTests.cs` y `Tests/PlayMode/Hito5CSensationTests.CompletionAudio.cs`. Se actualizó la comprobación anterior de letreros del salón para reflejar su retirada. Todo el C# creado o modificado carece de comentarios.

## Verificación real

Se utilizó la copia aislada `Logs/Hito4CVerification` con perfiles temporales. No se cerró el Editor del usuario ni se utilizó su partida personal.

| Comprobación final | Resultado |
|---|---|
| Recursos, escenas, eliminación de decoración, vochos, colliders, conteos e idempotencia | 15/15 Edit Mode |
| Sonido de limpieza/colocación, sonido original de basura y capturas en los tres contratos | 9/9 Play Mode |

Evidencia: `Verification/PresentationCleanup/EditorFinal.xml` y `PlayFinal.xml`. Cada contrato comprobó limpieza parcial silenciosa, finalización con esponja y trapeador, una sola confirmación, colocación real con E, detención al pausar, silencio al continuar y al restaurar, e importación de un clip con muestras no silenciosas. La prueba de basura confirmó el sonido anterior, su volumen, la pausa y la restauración. Las capturas permitieron revisar la pared/TV y los vochos.

La comparación antes/después conserva los 339 objetivos de basura, manchas y muebles, incluidos sus identificadores, posiciones, rotaciones y escalas: 25 del departamento, 64 de la quinta y 250 del salón. No cambiaron paquetes, URP, controles, balance, economía ni formato de guardado. Las mallas modificadas no están referenciadas por escenas históricas. Los recursos de producción coinciden por hash con los probados y sus metadatos anteriores permanecen intactos.

La comprobación de audio valida importación y reproducción en Unity; el volumen percibido puede revisarse con los altavoces o auriculares habituales.

## Probar en Unity

1. Detén Play si está activo y permite que Unity termine de importar y compilar.
2. Abre `Assets/_Project/Scenes/Hito4A_SinRastro.unity` y entra en Play.
3. Entra a un contrato: las macetas y los textos decorativos ya no aparecen; los coches provisionales usan vochos.
4. Termina de limpiar una mancha o confirma la colocación de un mueble con E para escuchar el nuevo sonido. Recoger basura conserva el audio de la bolsa.

Si el Editor mantiene una escena abierta desde antes de la integración, vuelve a abrirla desde disco después de conservar cualquier edición propia sin guardar. No es necesario ejecutar generadores ni crear una partida nueva para usar estos cambios.
