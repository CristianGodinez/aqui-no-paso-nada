# Reporte de cambios — Hito 2: sistema de limpieza

Fecha: 25 de octubre de 2026.

**Estado: el usuario probó la limpieza e indicó una mejora de detección. La corrección está implementada y probada automáticamente, pendiente de comprobar su comodidad en Game. El Hito 2 todavía no se declara aprobado.**

## Preparación y conservación del Hito 1

Se creó el commit local **24917f73e001a5173d2ced72c6ca308098c2b1f6**, «Hito 1 estable: prototipo FPS validado manualmente», antes de modificar sistemas. Incluye los archivos pertinentes de Unity y documentación; no contiene Library, Temp, Logs, UserSettings ni archivos de IDE generados.

Se revisaron los documentos anteriores, las instrucciones específicas de esta entrega y el GDD v0.5 que está ahora disponible en Documentation/GDD_Aqui_No_Paso_Nada_v0_5.docx. El GDD fue aportado por el usuario; no se alteró su contenido. La escena del Hito 2 se creó como copia de la escena aprobada y conserva los valores que el usuario guardó: caminar 5.08 m/s, correr 7.1 m/s, balanceo vertical 0.075 m y lateral 0.036 m.

No se modificaron Hito1_Prototipo.unity, FirstPersonController.cs, SampleScene, los .meta existentes, ProjectSettings, Packages ni la configuración URP. Se conserva Unity 6000.6.0f1, URP 17.6.0 e Input System 1.20.0.

Se consultaron las herramientas del plugin GitHub. El repositorio local no tiene remoto configurado; no se publicó código ni se creó una PR. Los cambios del Hito 2 permanecen disponibles para revisión y prueba antes de aprobar el hito.

## Comportamiento implementado

- Tres herramientas configuradas mediante ScriptableObjects y seleccionables con 1, 2 y 3.
- Bolsa de basura: recoge mediante E usando el sistema anterior. En Hito 2 se exige tener la bolsa equipada; las otras herramientas muestran la indicación correspondiente.
- Esponja: limpia la mancha sobre la mesa.
- Trapeador: limpia la mancha del suelo con el mismo componente y algoritmo.
- Clic izquierdo sostenido: aplica limpieza solo con herramienta compatible, dentro del alcance y sin un obstáculo delante.
- Borrado gradual y localizado: la zona que toca el cepillo pierde suciedad mientras el resto permanece sin limpiar.
- Interrumpir clic, cambiar a una herramienta incompatible, perder el objetivo o liberar el cursor detiene la limpieza.
- HUD: herramienta seleccionada, indicación contextual, porcentaje y barra de la mancha enfocada, contador de manchas completas y contador de basura conservado.
- Una mancha cuenta una sola vez, al terminar; no se suman porcentajes parciales al contador de objetivos completos.
- Audio provisional de frotado, partículas discretas en contacto y confirmación al completar una mancha.
- Representaciones FPS provisionales de bolsa, esponja y trapeador, sin colliders y en Ignore Raycast.
- Generador de Editor para abrir la escena existente o crear copias sin sobrescribir escenas anteriores.

## Explicación técnica

Cada mancha es un Quad con MeshCollider y material URP/Unlit transparente. El raycast proporciona UV y un cepillo circular reduce una máscara de densidad de 128 × 128 píxeles. El avance depende de deltaTime, velocidad de herramienta, multiplicador y resistencia. La distancia del cepillo se calcula en metros sobre los ejes del Quad, para que el radio sea coherente con su tamaño.

La máscara conserva valores float para calcular progreso y un búfer RGBA32 para la imagen. Al cambiar se actualiza una Texture2D; MaterialPropertyBlock aplica la textura por instancia. Se usa el shader de URP ya instalado, sin shaders personalizados ni paquetes nuevos. La suciedad se elimina por contacto en lugar de desvanecer toda la mancha de manera uniforme.

El progreso es la proporción de densidad retirada. Al alcanzar el 98.5 % se borra el pequeño residuo final y se desactivan renderer y collider. El evento Completed se emite una vez y StainCounter mantiene un registro explícito sin duplicados. Las opciones originales de entrada a Play sin recarga de escena/dominio se conservan, y se probó la restauración del estado entre sesiones.

Se eligió máscara en CPU por el tamaño del prototipo y la facilidad para probar la lógica sin gráficos. La investigación de las API, las fuentes oficiales de Unity, las responsabilidades de cada componente y los parámetros de Inspector están documentados en [Hito2.md](Hito2.md).

## Archivos creados

Código de juego:

- Assets/_Project/Scripts/Tools/ToolKind.cs
- Assets/_Project/Scripts/Tools/ToolDefinition.cs
- Assets/_Project/Scripts/Tools/ToolInventory.cs
- Assets/_Project/Scripts/Tools/TrashBagInteractionGate.cs
- Assets/_Project/Scripts/Cleaning/DirtMask.cs
- Assets/_Project/Scripts/Cleaning/CleanableStain.cs
- Assets/_Project/Scripts/Cleaning/StainCounter.cs
- Assets/_Project/Scripts/Cleaning/ToolCleaningController.cs
- Assets/_Project/Scripts/Cleaning/CleaningFeedback.cs
- Assets/_Project/Scripts/UI/CleaningHud.cs

Editor y pruebas:

- Assets/_Project/Editor/CleaningSceneGenerator.cs
- Assets/_Project/Editor/CleaningHudBuilder.cs
- Assets/_Project/Editor/PrototypeCleaningAudio.cs
- Assets/_Project/Tests/Editor/CleaningSystemTests.cs
- Assets/_Project/Tests/PlayMode/CleaningGameplayTests.cs

Assets:

- Assets/_Project/Scenes/Hito2_Limpieza.unity
- Assets/_Project/ScriptableObjects/Tools/TrashBag.asset
- Assets/_Project/ScriptableObjects/Tools/Sponge.asset
- Assets/_Project/ScriptableObjects/Tools/Mop.asset
- Assets/_Project/Materials/Cleaning/ManchaMesa.mat
- Assets/_Project/Materials/Cleaning/ManchaSuelo.mat
- Assets/_Project/Materials/Cleaning/Bolsa.mat
- Assets/_Project/Materials/Cleaning/Esponja.mat
- Assets/_Project/Materials/Cleaning/Mango.mat
- Assets/_Project/Materials/Cleaning/Trapeador.mat
- Assets/_Project/Materials/Cleaning/Contacto.mat
- Assets/_Project/Materials/Cleaning/ManchaPreview.png
- Assets/_Project/Audio/Prototype/FrotarEsponja.wav
- Assets/_Project/Audio/Prototype/FrotarTrapeador.wav
- Assets/_Project/Audio/Prototype/ManchaLimpia.wav
- .meta para todos los archivos y carpetas nuevos.

Documentación y evidencia:

- Documentation/ReferenciaHito2.md: instrucciones adjuntas de esta entrega.
- Documentation/Hito2.md: arquitectura, integración, investigación y configuración.
- Documentation/ReporteHito2.md: este reporte.
- Documentation/Verification/Hito2EditMode.xml
- Documentation/Verification/Hito2PlayMode.xml
- Documentation/Verification/Hito2StaticChecks.json
- Documentation/Verification/Hito2_Mesa_Antes.png
- Documentation/Verification/Hito2_Mesa_Despues.png

## Archivos modificados

| Archivo | Cambio |
| --- | --- |
| AGENTS.md | Alcance activo Hito 2, referencias al GDD e instrucciones de preservación y aceptación manual |
| README.md | Pasos rápidos para probar Hito 2, conservando los de Hito 1 |
| PrototypeInput.cs | Acciones adicionales para 1/2/3 y clic sostenido |
| PlayerInteractor.cs | Filtro opcional de interacción; sin filtro conserva el comportamiento anterior |
| PrototypeHudBuilder.cs | Dos utilidades de construcción pasan a ser internas para reutilizarlas en el HUD nuevo |

Las pruebas anteriores se conservaron sin modificaciones. No se añadieron comentarios al código C#.

## Pruebas y resultados reales

Unity se ejecutó sobre una copia local en Temp/Hito2Verification para no cerrar ni interferir con el Editor del usuario. La escena y assets generados se incorporaron al proyecto principal. Se comparó por hash todo Assets/_Project: la entrega coincide con la copia probada, incluidos los materiales normalizados por el importador URP.

| Comprobación | Resultado final |
| --- | --- |
| Compilación de juego, Editor y pruebas con Unity 6000.6.0f1 | Correcta |
| Generación de Hito2_Limpieza.unity | Correcta; proceso terminó con código 0 |
| Suites EditMode | 16 pruebas superadas, 0 fallidas |
| Suites PlayMode | 9 pruebas superadas, 0 fallidas, 1 omitida |
| Render de mesa con Direct3D 11, antes/después del cepillo | Generado e inspeccionado; se ve el borrado localizado |
| Hito 1, controlador, SampleScene, paquetes y ProjectSettings conservados | Comprobado |
| Metadatos existentes modificados | Ninguno |
| Assets nuevos sin .meta / GUID duplicados | Ninguno |
| Comentarios en los 29 archivos C# propios | Ninguno |
| git diff --check | Sin errores |

**Total: 25 pruebas superadas, 0 fallidas y 1 omitida.** Se ejecutaron las pruebas nuevas y las anteriores. Los procesos de las suites terminaron con código 0.

Estos resultados corresponden a la entrega inicial. La corrección posterior de detección suma **33 pruebas superadas, 0 fallidas y 1 omitida**; sus cambios y resultados se detallan en [AjusteDeteccion.md](AjusteDeteccion.md).

Las pruebas nuevas cubren: herramientas compatibles e incompatibles en ambas superficies, borrado localizado, equivalencia entre 20 y 120 pasos por segundo en un mismo punto, avance gradual, multiplicador de velocidad, entradas inválidas, finalización única, desactivación visual y collider, conservación de valores FPS, reinicio entre sesiones, teclas 1/2/3 y HUD, clic sostenido, soltar clic, mirar fuera, obstáculos, suelo y recogida con bolsa.

En la primera pasada, dos pruebas de integración comprobaron sus resultados antes de terminar el fotograma que procesaba la entrada. Se ajustó la espera del teclado simulado, se repitió PlayMode y todas las comprobaciones finales pasaron. Los XML entregados corresponden a esa última ejecución.

La prueba omitida es la de captura física del cursor con Escape/clic heredada del Hito 1: batch no proporciona captura real disponible. Las pruebas de entrada usan teclado/mouse simulados y un estado de autorización de control, por lo que no sustituyen la prueba con dispositivos reales.

Los renders de evidencia muestran el material en 3D, sin HUD y con una cámara de inspección temporal; no son capturas de una sesión humana de Play. Se conservaron las imágenes [antes](Verification/Hito2_Mesa_Antes.png) y [después](Verification/Hito2_Mesa_Despues.png).

## Limitaciones conocidas

- Pendiente de prueba manual: sensación de frotado, velocidad/radio, claridad del HUD, tamaño de herramientas, volumen y aspecto de partículas.
- No se escuchó el audio mediante una sesión humana. Se generaron y asignaron clips provisionales y la infraestructura se ejercitó en PlayMode.
- No se comprobó la captura real del cursor ni se generó una build Windows.
- La máscara está pensada para Quads planos con UV de 0 a 1. Mallas curvas o UV arbitrarias requieren otra conversión del contacto.
- La limpieza toma muestras de contacto por fotograma. Barridos muy rápidos pueden dejar áreas entre muestras; una mejora posterior sería interpolar trazos.
- La máscara en CPU sube una textura completa cuando cambia. Debe medirse rendimiento antes de escalar a muchas manchas o resoluciones mayores.
- Los modelos, sonidos y partículas son provisionales. No hay simulación de fluidos.
- La copia de verificación se conserva en Temp/Hito2Verification, excluida de Git, con un exportador temporal de renders. No forma parte del código entregable de Assets.
- No hay guardado de limpieza parcial, misiones completas, muebles, economía ni otros sistemas fuera del Hito 2.

## Cómo probar desde Unity

1. Detén Play si está activo. Vuelve al Editor y espera a que importe y compile; usa Assets > Refresh si hace falta. No necesitas cerrar Unity Hub.
2. Abre **Assets/_Project/Scenes/Hito2_Limpieza.unity**.
3. Alternativamente, usa **Aqui No Paso Nada > Hito 2 > Crear o abrir limpieza**. No reemplaza Hito1_Prototipo.
4. Pulsa **Play** y haz clic en **Game** para capturar el cursor.
5. Comprueba **WASD**, mouse y Shift: deben conservar tus ajustes guardados.
6. Pulsa **2** para esponja. Acércate a la mesa y apunta a la mancha junto a la botella.
7. Mantén **clic izquierdo** y barre lentamente las zonas sucias con la mira. Debes ver madera limpia en la zona de contacto y una barra individual de progreso.
8. Suelta el clic: el avance debe parar. Prueba también mirar fuera y usar trapeador sobre la mesa: no debe limpiar y debe indicar que requiere esponja.
9. Cubre toda la mancha hasta terminar: debe desaparecer, sonar la confirmación y sumar **1/2** una sola vez.
10. Rodea la mesa por la derecha, pulsa **3** y limpia la mancha del suelo del mismo modo. Debe sumar **2/2**; esponja no debe servir allí.
11. Pulsa **1**, apunta a la botella y presiona **E**. El contador de basura debe pasar a **1/1**. Con esponja o trapeador debe rechazar la recogida.
12. Comprueba **Escape**, clic para continuar y reinicio de Play. La siguiente sesión debe restaurar la botella y las manchas.

No hace falta instalar paquetes ni cambiar ProjectSettings. Para ajustar el ritmo: edita Cleaning Speed y Brush Radius en los assets de herramientas, y Resistance en cada mancha. Los cambios definitivos deben guardarse fuera de Play.

## Recomendación siguiente

Validar manualmente el Hito 2 antes de comenzar Hito 3. Calibrar primero velocidad/radio y resistencia, después volumen y partículas. Como pulido posterior: interpolación de trazos, animación breve de herramienta, audio definitivo y medición del coste de máscara al aumentar el número de manchas. Si las pruebas manuales son satisfactorias, registrar la aprobación y crear el siguiente commit estable.
