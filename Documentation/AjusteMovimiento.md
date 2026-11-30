# Ajuste de movimiento y cámara — Hito 1

Fecha: 25 de octubre de 2026.

El usuario confirmó que el prototipo superó su prueba manual y solicitó un movimiento un poco más rápido con un efecto visual de cámara al desplazarse.

## Cambios

- Caminar: 3.5 → 4.2 m/s (+20 %).
- Correr: 5.5 → 6.6 m/s (+20 %).
- Aceleración: 18 → 21.6 m/s², conservando aproximadamente el tiempo de aceleración anterior.
- Balanceo vertical y lateral suave, dependiente de la velocidad real y del contacto con el suelo.
- Cadencia más rápida al correr; amplitud máxima limitada a 1.25 veces la de caminar.
- Retorno gradual al reposo al parar, chocar contra un obstáculo o liberar el cursor.
- Parámetros configurables desde el Inspector, incluido un interruptor para desactivar el efecto.

El efecto no altera el giro con mouse, el campo de visión ni los controles. No requiere paquetes, scripts nuevos ni cambios en URP.

## Archivos

Modificados:

- Assets/_Project/Scripts/Player/FirstPersonController.cs
- Assets/_Project/Scenes/Hito1_Prototipo.unity
- Documentation/Hito1.md

Creados:

- Documentation/AjusteMovimiento.md
- Resultados de esta iteración en Documentation/Verification/MovementEditMode.xml y MovementPlayMode.xml.
- Documentation/Verification/MovementStaticChecks.json: preservación de metadatos, configuración y ausencia de comentarios C#.

Se conservan los GUID y .meta existentes. El generador de escenas utiliza los nuevos valores predeterminados del controlador; la escena ya creada también está actualizada.

## Comprobaciones ejecutadas

Unity 6000.6.0f1 compiló la versión actual en una copia temporal local, sin cerrar el Editor del usuario. Se ejecutaron las suites existentes:

- EditMode: 5 pruebas superadas, incluida la repetición de dos sesiones de Play.
- PlayMode: 4 pruebas superadas de movimiento/colisiones, cámara, recogida/HUD y alcance/obstáculos.
- 0 pruebas fallidas; 1 omitida por falta de captura física del cursor en batch.
- Los procesos de ambas suites terminaron con código 0.

Estas pruebas comprueban regresiones de los controles y la interacción; no evalúan visualmente la intensidad del balanceo. No se añadieron pruebas nuevas para este ajuste.

La comprobación por hashes detectó únicamente los dos assets previstos como modificados: FirstPersonController.cs y Hito1_Prototipo.unity. Ningún .meta, archivo de Packages o ProjectSettings cambió. No se incorporaron comentarios en C#. Se verificó que controlador y escena de la copia probada coinciden con la entrega.

La política del entorno bloqueó la eliminación de la copia temporal. Se conserva en Temp/MovementVerification, excluida de Git. Los resultados finales se guardan por separado en Documentation/Verification.

## Probar y ajustar

1. Detén Play Mode, vuelve al Editor y espera la recompilación. No hace falta cerrar Unity Hub.
2. Vuelve a abrir Assets/_Project/Scenes/Hito1_Prototipo.unity para cargar los valores actualizados de la escena.
3. Pulsa Play, camina por la habitación y compara la velocidad con Shift izquierdo.
4. Comprueba que el balanceo aparece al caminar, se acelera al correr y se suaviza al parar o empujar una pared.
5. Apunta a la botella, pulsa E y confirma que el contador continúa funcionando.
6. Para personalizarlo, selecciona Jugador FPS y ajusta First Person Controller. Los valores editados durante Play son temporales; realiza los ajustes definitivos fuera de Play.

La revisión visual del efecto y su intensidad quedan pendientes de la siguiente prueba del usuario. No se generó una compilación Windows.
