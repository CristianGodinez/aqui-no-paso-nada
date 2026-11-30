# Preparación de modelos de colonia

Los seis prefabs y sus mallas preparadas ya están integrados. Abrir las escenas oficiales no requiere Python ni instalar paquetes de Unity.

Las fuentes están en `Assets/_Project/Art/Models/Colonia`. Se conservan FBX y texturas byte por byte respecto a los ZIP aportados. Las mallas preparadas, los materiales URP/Lit y los acabados están en `Assets/_Project/Art/Colonia`; los prefabs compartidos en `Assets/_Project/Prefabs/Colonia`.

La preparación técnica se ejecutó en la copia de verificación `Logs/Hito4CVerification`, con Unity 6000.6.0f1. Los métodos de batch verifican esta ruta para impedir ejecuciones accidentales sobre el proyecto abierto del usuario.

1. `ColoniaAssetPipeline.InspectForBatch` exporta posiciones, UV, normales e índices originales a `Logs/ColoniaHud/Meshes/*.bin` y registra el inventario.
2. `OptimizeColonia.py` simplifica las mallas conservando UV y normales. Se usaron Python, NumPy 2.4.6 y PyMeshLab 2025.7.post1, instalados exclusivamente en `Logs/ColoniaHud/PythonTools`. El script está configurado para esta carpeta de proyecto y escribe los archivos `*_Ready.bin`. La caja mantiene sus 10,818 triángulos.
3. `ColoniaAssetPipeline.BuildForBatch` crea los recursos derivados que falten. Reutiliza los existentes; no reemplaza prefabs o mallas editados por el usuario.
4. `ColoniaSceneInstaller.InstallForBatch` integra las tres escenas si todavía no tienen el grupo «Dirección visual de colonia». La opción de menú equivalente es `Aqui No Paso Nada > Arte > Integrar revisión de colonia y HUD`. Pregunta por escenas sin guardar mediante el flujo habitual del Editor y conserva una revisión que ya exista.

`ColoniaSceneInstaller.RefineForBatch` es una operación de mantenimiento de esta entrega para la copia aislada: encuadre inicial/estacionamiento del Vocho, frecuencia de materiales y letrero. No se invoca automáticamente al abrir Unity ni durante una partida.

El estacionamiento considera mobiliario, residuos, colliders y manchas. Los modelos quedan fuera del lote de arquitectura: pueden seleccionarse en `Dirección visual de colonia > Modelos aportados`. El block usa mallas modulares agrupadas, no miles de GameObjects. Los acabados nuevos conservan los colliders de la arquitectura original.

La reducción de geometría es una preparación fuera del juego; no se agregó un paquete ni un simplificador en ejecución. No usar «regenerar» o borrar escenas para instalar estos cambios: ya están guardados en los tres archivos oficiales.

Los tests explícitos `RecordBeforeColoniaArt` y `CaptureOriginalReception` son herramientas de evidencia. El primero requiere una escena anterior sin la revisión y manifiestos inexistentes. El segundo reconstruye en memoria la vista de recepción desde el archivo original conservado en Logs, sin escribir mallas compartidas ni modificar las escenas de producción. No sobrescribir los manifiestos anteriores de compatibilidad.
