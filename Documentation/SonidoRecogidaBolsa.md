# Sustitución del sonido de recogida de la bolsa

22 de noviembre de 2026.

Se importó el MP3 aportado por el usuario, sin recortarlo ni modificar sus bytes, como `Assets/_Project/Audio/Hito5C/BolsaRecoger_Usuario.mp3`. Reemplaza el campo `pickup` de `Assets/_Project/Resources/Tools/RespuestaHerramientas.asset`, conservando el GUID y el resto de los parámetros del recurso.

La reproducción usa `PickupFeedback` y la confirmación de recogida existentes. Una recogida individual o en cadena produce una sola reacción y un solo sonido; la cadena conserva su aviso con el total. No se modificaron alcance, ritmo, contadores, mejoras, escenas ni checkpoints. El archivo WAV anterior se conserva como recurso histórico y ya no está asignado a esta acción. Los sonidos de limpieza, muebles y compras permanecen.

El volumen base sigue en `pickupVolume = 0.5` y se aplica el volumen de efectos/general de Opciones. Abrir la pausa detiene la acción; continuar o cargar un checkpoint no reproduce recogidas pasadas. `Hito5CAssets` prefiere este MP3 al preparar una configuración nueva ausente.

Prueba automática específica desde SinRastro en los tres contratos con perfiles temporales: clip importado con muestras no silenciosas, E y una confirmación, reproducción activa, volumen de efectos, detención al pausar y silencio al continuar/cargar. Resultado: `Documentation/Verification/PickupAudio/Play.xml` y un JSON por contrato. La prueba comprueba importación y reproducción en Unity; el volumen percibido debe valorarse jugando con los altavoces o auriculares habituales.

Para probarlo, vuelve a abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity`, entra en Play y recoge basura con E usando la bolsa. Puedes ajustar el nivel desde Opciones > Efectos. Para sustituirlo después, cambia `Pickup` en `RespuestaHerramientas.asset`.

Archivos: MP3 y su .meta nuevos; referencia de `RespuestaHerramientas.asset`; preferencia del generador `Hito5CAssets.cs`; prueba `Hito5CSensationTests.PickupAudio.cs` y su .meta; esta nota, evidencias y regla de AGENTS.md. C# sin comentarios; metadatos anteriores conservados.
