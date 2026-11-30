# Hito 4C — Corrección del piso

26 de octubre de 2026. Se corrigió el solape visual del salón oficial del contrato 3, sin iniciar Hito 5.

## Causa y solución

`Base continua del recinto` y `Suelo principal 32 x 27` tenían sus caras superiores en Y = 0. El concreto y la loseta competían por los mismos píxeles, produciendo parches grises que cambiaban con el ángulo de cámara. Ambas superficies estaban además incluidas en las mallas agrupadas; desactivar únicamente los renderers originales no quitaba el defecto.

La base exterior utiliza ahora una malla de cuatro franjas con un hueco de 32 × 27 m para el salón. Son 16 vértices y ocho triángulos. Se reconstruyó la malla agrupada del concreto conservando su GUID. La loseta sigue en su altura original; se conservaron las juntas, la pista de baile y todas las posiciones del mobiliario, manchas y destinos. Los BoxCollider originales y las alturas físicas no cambiaron.

## Archivos

- Modificado: `Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity`. Únicamente cambia la referencia de malla de la base exterior; conserva GUID `52b7873f16aa4574b820aeb1cba99139`.
- Modificado: `Assets/_Project/Art/LosXV/EntornoAgrupado/Concreto.asset`.
- Creado: `Assets/_Project/Art/LosXV/BaseExteriorSinSolape.asset` y su `.meta`.
- Creado: `Assets/_Project/Editor/XvFloorCorrection.cs` y su `.meta`. Corrige la escena existente sin regenerar el nivel completo y permite repetir la operación sin reescribir archivos ya correctos.
- Modificado: `Assets/_Project/Editor/XvWorldBuilder.cs`. Las futuras generaciones usan la misma base sin solape.
- Creado: `Assets/_Project/Tests/Editor/XvFloorTests.cs` y su `.meta`.
- Actualizado: `Documentation/ReporteHito4C.md`. Evidencia de esta corrección: `Documentation/Verification/FloorFix*`.

No se modificaron materiales, texturas, paquetes, URP, código de juego, economía, guardado, escenas anteriores ni metadatos existentes. Los archivos C# nuevos y modificados no contienen comentarios.

## Comprobaciones ejecutadas

Unity 6000.6.0f1, URP 17.6.0 e Input System 1.20.0. Todas las pruebas se ejecutaron en una copia aislada en `Logs/Hito4CVerification`; las pruebas de campaña usaron perfiles temporales.

- **7 pruebas EditMode aprobadas**, incluidas tres nuevas del piso: cero área coplanar de concreto sobre los 864 m² del salón, alturas/colliders originales conservados y corrección idempotente. El control negativo reproduce la antigua base cúbica y detecta los 864 m² de solape. Las otras cuatro comprueban objetivos, conectividad, acceso después de colocar las sillas y conservación de la escena por el generador.
- **5 pruebas PlayMode aprobadas**: recorrido de campaña desde SinRastro, interacción con los 42 residuos y cinco extras, limpieza progresiva de las 18 manchas, transporte de seis sillas, finalización, cobro, retorno, recarga del guardado, reinicio/cancelación, movimiento y rendimiento de máscaras.
- **Revisión gráfica real en Play Mode con Direct3D11**: tres parejas de capturas antes/después, desde el salón, una cámara baja y la cocina. Se revisaron las imágenes posteriores: desaparecieron los parches grises del solape. Las capturas usan render de cámara a 1920 × 1080.
- **Compilación Windows actualizada y ejecutada** en `Builds/Hito4C_Prueba/AquiNoPasoNada.exe`: Succeeded, cero errores y tres avisos de Unity. La prueba automatizada volvió a cargar el contrato desde SinRastro, transportó las seis sillas, completó/cobró $2,100, regresó a Mi empresa 3/3 y comprobó saldo $3,100 y guardado versión 2 en un perfil sintético. Terminó con código 0. El ejecutable conserva el nombre de producto de pruebas y su perfil independiente; la automatización usó `Logs/FloorFixBuildSmoke/campaign.json`.
- **Auditoría de archivos aprobada**: tres archivos existentes de Assets modificados y seis nuevos incluyendo `.meta`; ningún metadato existente, escena anterior, configuración ni código de juego cambió. La copia verificada coincide con los archivos finales del proyecto.

Resultados: `FloorFixEditMode.xml`, `FloorFixPlayMode.xml`, `FloorFixVisualDespues.json`, `FloorFixWindowsBuild.json`, `FloorFixWindowsSmoke.json` y `FloorFixAudit.json`. La comprobación automática y las capturas no sustituyen la validación personal del usuario en su equipo. La muestra estática del ejecutable incluye render y lectura de GPU: media 23.385 ms, P95 28.495 ms; no es una medida de FPS de una partida normal ni una comparación controlada de rendimiento.

![Salón después de la corrección](C:/Proyectos/AquiNoPasoNada/Documentation/Verification/FloorFix_01_SalonDespues.png)

![Vista baja del suelo corregido](C:/Proyectos/AquiNoPasoNada/Documentation/Verification/FloorFix_02_BajoDespues.png)

## Cómo probar en Unity

1. Detén Play Mode y deja que Unity importe los archivos. No hace falta cerrar Unity Hub.
2. Abre `Assets/_Project/Scenes/Hito4A_SinRastro.unity` y entra en Play Mode.
3. Continúa la partida, abre Contratos, desplázate hasta Marisol e inicia **Los XV de la destrucción**. Requiere haber completado el contrato 2.
4. Camina por recepción, banquetes, pista y cocina mirando el piso en distintos ángulos; mantén Ctrl izquierdo para revisar desde abajo. La loseta debe verse continua, sin parches grises ni parpadeos. La pista conserva su color y borde propios.
5. Cruza la entrada y las puertas del jardín, sube la rampa y comprueba que el apoyo y las interacciones siguen normales.

La escena oficial ya está corregida. Para reaplicar expresamente la reparación en el Editor existe **Aqui No Paso Nada → Hito 4C → Corregir solape del piso del salón**. Respeta los cambios sin guardar y abre la escena oficial; no hace falta regenerar todo el escenario.

Siguiente paso: validar personalmente el piso durante una partida normal del contrato 3. Hito 5 permanece pendiente.
