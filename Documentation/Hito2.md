# Hito 2 — integración de limpieza

Estado: implementación preparada para validación manual; no se considera aprobado el hito sin la prueba del usuario.

## Referencias y alcance

Se consultaron las instrucciones específicas de Documentation/ReferenciaHito2.md, la documentación anterior y el GDD v0.5 disponible en Documentation/GDD_Aqui_No_Paso_Nada_v0_5.docx. El sistema sigue sus secciones 5.3, 5.4, 5.6, 7.2, 7.3 y 8.2: overlays, herramienta compatible, progreso local, conteo al terminar y feedback audiovisual.

El commit 24917f7 conserva el Hito 1 aprobado y los valores ajustados por el usuario. Hito2_Limpieza.unity nace de una copia de esa escena; conserva caminar a 5.08 m/s, correr a 7.1 m/s y amplitudes de cámara de 0.075 m vertical y 0.036 m lateral. El controlador de movimiento no se modifica.

No se implementan muebles, contratos, tienda, economía, guardado, SinRastro ni niveles de campaña. Los contadores son del prototipo y no calculan aún el porcentaje ponderado de una misión.

Las animaciones de frotado de esponja, vaivén de trapeador, cambio de herramienta y recogida breve se mantienen pendientes para Hito 5 — Pulido, según el plan original y la confirmación del usuario. Este ajuste no adelanta su implementación.

## Arquitectura

| Componente | Responsabilidad |
| --- | --- |
| ToolDefinition | ScriptableObject: tipo, nombre, velocidad, radio de cepillo y clips de audio |
| ToolInventory | Selección con 1/2/3, representación visible y multiplicador configurable de velocidad |
| TrashBagInteractionGate | Filtro opcional del interactor: requiere bolsa para recoger basura en Hito 2 |
| DirtMask | Densidad por píxel, patrón irregular, borrado circular y progreso por suciedad retirada |
| CleanableStain | Identificador, superficie, herramienta, resistencia, máscara runtime y finalización |
| StainCounter | Registro explícito de manchas, reconstrucción de estado y prevención de conteos repetidos |
| ToolCleaningController | Raycast continuo, alcance, compatibilidad, clic sostenido y eventos de contacto |
| CleaningFeedback | Audio de herramienta, partículas en contacto y confirmación de finalización |
| CleaningHud | Herramienta, contexto, barra individual, basura, manchas y resultado local |
| CleaningSceneGenerator | Copia de escena aprobada y creación de datos, materiales, herramientas, HUD y efectos |
| CleaningHudBuilder | Reutiliza utilidades de layout del HUD anterior |
| PrototypeCleaningAudio | Generación reproducible de audio PCM provisional propio |

Se amplía PrototypeInput con acciones de herramientas y se añade un filtro opcional a PlayerInteractor. Si no hay filtro, el Hito 1 mantiene su comportamiento anterior. No se modifica su escena ni su prefab de botella. No hay búsquedas globales en Update; las búsquedas del generador y las pruebas se ejecutan fuera del bucle de juego.

CameraTargeting comparte la selección por cámara entre interacción y limpieza: prioriza el centro y admite ocho muestras cercanas con tolerancia configurable, inicialmente 12 píxeles de referencia a 1080p. Los impactos conservan UV y bloqueo por obstáculos. El alcance de acción sigue en 2.5 m; un margen adicional solo permite avisar que hay que acercarse. La mira es verde para una acción disponible, ámbar para proximidad/herramienta y blanca sin objetivo. Si la zona de contacto ya está limpia se avisa que hay que barrer la suciedad restante. Véase Documentation/AjusteDeteccion.md para las pruebas y parámetros.

## Máscara y efecto localizado

Cada mancha usa una malla Quad con MeshCollider y UV de 0 a 1. El impacto del raycast aporta la coordenada UV, como especifica [RaycastHit.textureCoord de Unity](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/RaycastHit-textureCoord.html). DirtMask mantiene densidad en float y un búfer RGBA32 de 128 × 128 píxeles. El alpha es la suciedad restante; el color se define en un material URP/Unlit transparente.

El cepillo transforma la distancia UV a distancia sobre los ejes locales de la mancha, usando su escala. Solo reduce la densidad de píxeles dentro del radio de contacto. La reducción es proporcional a deltaTime × velocidad de herramienta × multiplicador / resistencia, con caída suave dentro del círculo. Mesa y suelo ejecutan la misma lógica; cambian categoría, herramienta, sonido, tamaño y patrón.

El búfer se sube a la Texture2D con SetPixels32 y Apply solo cuando cambia, como requiere la [API de textura de Unity](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Texture2D.SetPixels32.html). MaterialPropertyBlock asigna la máscara por instancia sin duplicar materiales por fotograma. No hay shaders personalizados, RenderTextures de limpieza ni cambios en el renderer URP; se usa la transparencia del [shader Unlit incluido en URP](https://docs.unity3d.com/6000.0/Documentation/Manual/urp/unlit-shader.html).

Para estas dos manchas se eligió una máscara en CPU por su sencillez, compatibilidad con los materiales existentes y posibilidad de probar la lógica sin dispositivo gráfico. Su coste crece con la resolución y la cantidad de manchas activas. Para escenarios más grandes conviene medir rendimiento y evaluar pincel GPU sobre RenderTexture; no se necesita esa complejidad para este prototipo.

El porcentaje individual se obtiene de la suma de densidad retirada, no del tiempo de clic. Mantener clic sobre una zona que ya está limpia no borra el resto de la mancha. El jugador debe barrerla con la mira. Al retirar el 98.5 % se elimina el pequeño residuo final, se ocultan renderer/collider y se emite Completed una vez. El contador general suma únicamente manchas completadas.

## Datos y configuración

Herramientas en Assets/_Project/ScriptableObjects/Tools:

| Herramienta | Velocidad | Radio de contacto |
| --- | --- | --- |
| Bolsa | Sin limpieza de manchas | Recogida con E |
| Esponja | 1.0 | 0.20 m |
| Trapeador | 1.15 | 0.29 m |

Los datos se pueden editar sin cambiar código. ToolInventory expone Cleaning Speed Multiplier; ToolDefinition expone Cleaning Speed por herramienta. Sirven como puntos de extensión para mejoras futuras, sin implementar compras ni progresión en esta entrega.

En cada CleanableStain se pueden ajustar Identifier, Surface, Required Tool, Resistance, Mask Resolution, Pattern Seed y Completion Threshold. En ToolCleaningController se ajustan cámara, distancia de limpieza y máscara de capas. Se ignoran triggers; los obstáculos físicos bloquean el primer impacto. Las representaciones FPS de las herramientas están en Ignore Raycast y no tienen colliders.

Para añadir una mancha: duplica una existente en la escena, asigna identificador único, cambia tamaño/posición/patrón y herramienta requerida, y añade la nueva referencia a StainCounter. Las dimensiones actuales se calculan para Quads planos con UV de 0 a 1; una malla curva o con UV complejas requiere adaptar la conversión de radio.

## Audio y partículas

El generador crea tres WAV mono PCM de 22.05 kHz, mediante C#: frotado de esponja, frotado de trapeador y confirmación. Son sonidos sintéticos provisionales, sin archivos externos. Los clips pueden reemplazarse desde ToolDefinition. CleaningFeedback expone dos AudioSource y un ParticleSystem para ajustar volumen, mezcla y partículas.

El sonido de frotado y las partículas aparecen cuando el contacto retira suciedad y se detienen al soltar, perder alcance, apuntar a otro lugar, elegir una herramienta incompatible o liberar el cursor. La confirmación usa PlayOneShot. Las partículas son discretas; no simulan fluidos.

## Generación segura

Aqui No Paso Nada > Hito 2 > Crear o abrir limpieza abre la escena existente sin sobrescribirla. Si falta, abre la escena aprobada y guarda inmediatamente una copia con la ruta del Hito 2 antes de modificarla. Crear una copia nueva utiliza un nombre único. Se consulta el diálogo de cambios sin guardar antes de cambiar de escena y se impide generar durante Play.

Los materiales, clips y definiciones ya existentes se reutilizan. Así los ajustes posteriores del Inspector no se reemplazan silenciosamente. ProjectSettings, paquetes, SampleScene y EditorBuildSettings se conservan. Para una futura build hay que incluir Hito2_Limpieza en un perfil de compilación.

## Prueba manual de aceptación

1. Fuera de Play, espera la recompilación y abre Assets/_Project/Scenes/Hito2_Limpieza.unity.
2. Pulsa Play y haz clic en Game. Comprueba que el movimiento y el balanceo conservan tus ajustes.
3. Con 1/2/3 cambia entre bolsa, esponja y trapeador. Verifica nombre y representación en pantalla.
4. Apunta a la botella con esponja: E debe rechazar la recogida. Con bolsa y E debe desaparecer y sumar 1/1.
5. Apunta a la mancha de la mesa con trapeador: debe indicar que requiere esponja y no avanzar.
6. Con esponja, acércate a menos de 2.5 m. Mantén clic y mueve la mira lentamente por la mancha: la zona tocada debe revelar la madera. El resto debe conservar suciedad.
7. Suelta clic, mira fuera y aléjate: cada interrupción debe detener el avance. Prueba también Escape y clic para continuar.
8. Barre toda la mancha hasta que desaparezca. Debe sumar 1/2 una sola vez y reproducir confirmación.
9. Rodea la mesa por la derecha, selecciona trapeador y limpia la mancha del suelo. Debe sumar 2/2 sin permitir que la esponja la limpie.
10. Comprueba audio, partículas, legibilidad de textos/barra y que las herramientas no tapen la mira.
11. Detén Play y vuelve a entrar: la botella y las dos manchas deben comenzar en su estado inicial.

La percepción del efecto, el ritmo de limpieza, la intensidad del sonido y la lectura del HUD deben validarse jugando. El hito permanece pendiente de esa aprobación.
