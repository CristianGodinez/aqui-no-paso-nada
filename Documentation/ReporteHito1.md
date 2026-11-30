# Reporte de cambios — Hito 1

Fecha: 25 de octubre de 2026. Proyecto: Aquí No Pasó Nada.

## Entrega

Se implementó el prototipo inicial y se generó una escena de Unity real, con habitación, movimiento FPS, cámara con mouse, interacción con E, botella recogible y contador. El alcance se limita al Hito 1.

Se inicializó un repositorio Git local y se creó un .gitignore para Unity. No se crearon commits ni se configuró un remoto. Los archivos quedan disponibles para revisión antes del primer commit.

La implementación utiliza Unity 6000.6.0f1, URP 17.6.0, Input System 1.20.0 y uGUI/TextMeshPro 2.6.0 ya presentes. No se añadieron paquetes externos.

## Archivos creados

En la raíz:

- .gitignore
- AGENTS.md
- README.md

Documentación:

- Documentation/ReferenciaProyecto.md: copia de las instrucciones adjuntas.
- Documentation/Hito1.md: inspección, arquitectura, decisiones, configuración y pruebas manuales.
- Documentation/ReporteHito1.md: este reporte.
- Documentation/Verification/EditMode.xml: resultados de Unity Test Framework.
- Documentation/Verification/PlayMode.xml: resultados de Unity Test Framework.
- Documentation/Verification/StaticChecks.json: comprobaciones estáticas y preservación de originales.

Código de juego:

- Assets/_Project/Scripts/Player/PrototypeInput.cs
- Assets/_Project/Scripts/Player/CursorCapture.cs
- Assets/_Project/Scripts/Player/IPlayerControlState.cs
- Assets/_Project/Scripts/Player/FirstPersonController.cs
- Assets/_Project/Scripts/Interaction/IInteractable.cs
- Assets/_Project/Scripts/Interaction/PlayerInteractor.cs
- Assets/_Project/Scripts/Cleaning/TrashPickup.cs
- Assets/_Project/Scripts/Cleaning/TrashCounter.cs
- Assets/_Project/Scripts/UI/PrototypeHud.cs

Herramientas y pruebas:

- Assets/_Project/Editor/PrototypeSceneGenerator.cs
- Assets/_Project/Editor/PrototypeHudBuilder.cs
- Assets/_Project/Editor/PrototypeTextResources.cs
- Assets/_Project/Tests/Editor/PrototypeSceneTests.cs
- Assets/_Project/Tests/PlayMode/PrototypeGameplayTests.cs
- Cuatro archivos .asmdef para juego, Editor, EditModeTests y PlayModeTests.

Assets:

- Assets/_Project/Scenes/Hito1_Prototipo.unity
- Assets/_Project/Prefabs/BotellaPrototipo.prefab
- Assets/_Project/Materials/Prototype/Botella.mat
- Assets/_Project/Materials/Prototype/Etiqueta.mat
- Assets/_Project/Materials/Prototype/Mesa.mat
- Assets/_Project/Materials/Prototype/Pared.mat
- Assets/_Project/Materials/Prototype/Suelo.mat
- Assets/TextMesh Pro y su contenido esencial importado del paquete uGUI instalado, incluidas fuentes, shaders, ajustes y licencias.
- .meta para todos los assets y las carpetas nuevas.

Se preparó la estructura acordada de Assets/_Project. Las carpetas para sistemas posteriores se dejan sin implementación.

## Archivos originales modificados

Ninguno. Se compararon mediante SHA-256 los 69 archivos que existían inicialmente en Assets, Packages y ProjectSettings: los 69 conservan su contenido.

Se preservaron SampleScene, sus metadatos, las acciones de entrada de la plantilla, los paquetes, los ajustes URP, los niveles de calidad y EditorBuildSettings. El prototipo tiene una escena independiente y no sustituye la escena de arranque de las compilaciones existentes.

## Funciones disponibles

- WASD con aceleración y movimiento diagonal normalizado; Shift izquierdo para correr.
- CharacterController con gravedad y colisiones contra suelo, paredes y mesa.
- Cámara con sensibilidad configurable, giro horizontal y límite vertical.
- Cursor bloqueado durante control; Escape libera el cursor y suspende movimiento/cámara/interacción; clic dentro de Game lo recupera.
- Raycast desde la cámara con alcance configurable, inicialmente 2.5 metros.
- Indicación contextual [E] Recoger botella.
- El primer collider bloquea el raycast: no se recoge a través de obstáculos incluidos en la máscara.
- Recogida de una botella, desactivación del objeto, actualización 0/1 → 1/1 y mensaje de finalización.
- Prevención de conteo duplicado y rechazo de residuos no registrados.
- HUD Canvas/TextMeshPro actualizado mediante eventos.
- Generador de Editor que abre la escena existente sin sobrescribirla y permite generar copias con nombre único.
- Inicialización y reconstrucción de progreso compatibles con las opciones originales de Play sin recarga de escena/dominio.

## Comprobaciones realmente ejecutadas

Unity estaba abierto sobre el proyecto original. Para evitar interferir con esa sesión, se creó una copia local en Temp/Hito1Verification con Assets, Packages, ProjectSettings y la caché de paquetes existente. Unity se ejecutó sobre ella en batch. La escena, prefab y materiales generados se incorporaron al proyecto original. Se verificó por hash que todos los archivos de Assets/_Project coinciden entre la entrega y la copia probada.

La copia temporal se eliminó al terminar las pruebas; los resultados XML y las comprobaciones estáticas se conservan en Documentation/Verification. Los logs de ejecución permanecen en Logs, excluidos de Git.

| Comprobación final | Resultado |
| --- | --- |
| Compilación C# de juego, herramientas y pruebas con Unity 6000.6.0f1 | Correcta |
| Generación y guardado de la escena de prototipo | Correctos; proceso Unity terminó con código 0 |
| EditMode: escena, componentes y referencias serializadas | Superada |
| EditMode: botella prefab, colliders, fuentes y materiales URP | Superada |
| EditMode: apertura del generador sin sobrescritura | Superada |
| EditMode: conteo único, nulos y residuos no registrados | Superada |
| EditMode: entrar/salir de Play dos veces y restaurar 0/1 | Superada con las opciones originales |
| PlayMode: caminar mediante teclado simulado, chocar con mesa y permanecer sobre suelo | Superada |
| PlayMode: giro con mouse simulado y límite vertical | Superada |
| PlayMode: pulsar E, desaparecer botella, actualizar HUD y evitar duplicados | Superada |
| PlayMode: rechazar distancia y obstáculos; aceptar al retirar el obstáculo | Superada |
| PlayMode: captura física del cursor, Escape y clic | Omitida: Unity batch no ofrece captura física disponible |
| Preservación de los 69 archivos originales | Superada |
| Assets sin .meta / GUID duplicados | Ninguno |
| Comentarios en los 14 archivos C# propios | Ninguno |
| Exclusión Git de Library, Temp, Logs y UserSettings | Comprobada |

Resultado final: **5 pruebas de Editor superadas; 4 pruebas de Play Mode superadas; 1 omitida; 0 fallidas.** Los XML conservan los resultados de la versión final. Las pruebas de lógica de Play usan dispositivos simulados y un estado de autorización de control que evita depender de la captura física del cursor. No equivalen a una prueba humana con teclado y mouse reales.

Los intentos iniciales detectaron una referencia ambigua a PackageInfo y la necesidad de esperar la importación asíncrona de TextMeshPro; se corrigieron. También se corrigió la preparación/limpieza de InputTestFixture antes de la ejecución final. Los primeros intentos de Play dependían de la captura física y no pudieron probar la lógica; esa limitación se separó explícitamente en la suite final.

## Limitaciones y comprobaciones pendientes

- La revisión automática de permisos rechazó el control de la ventana de Unity porque la aplicación no estaba autorizada para control. No se realizó validación visual del Editor ni una sesión humana en Game.
- No se verificaron la captura real del mouse, Escape/clic ni el cambio de foco entre aplicaciones. Deben comprobarse manualmente.
- No se evaluaron composición visual, legibilidad en todas las resoluciones, sensación del movimiento ni rendimiento a distintas tasas de fotogramas.
- No se generó ni probó un ejecutable Windows. La asignación de materiales URP se verificó; esto no confirma el aspecto final del renderizado.
- No se encontró el GDD v0.5 completo; queda pendiente incorporarlo.
- La recogida es instantánea y su feedback es visual. Sonido, partículas, animaciones, manchas, herramientas, muebles, misiones, economía, SinRastro y guardado quedan para sus hitos.

## Abrir y probar desde Unity

1. Abre C:/Proyectos/AquiNoPasoNada con Unity 6000.6.0f1 desde Unity Hub.
2. Espera la importación y compilación. Si Unity ya estaba abierto, vuelve al Editor para que detecte los archivos; usa Assets > Refresh si hace falta.
3. Abre Assets/_Project/Scenes/Hito1_Prototipo.unity. No es necesario construir la escena manualmente.
4. Alternativamente, usa Aqui No Paso Nada > Hito 1 > Crear o abrir prototipo.
5. Pulsa Play. Haz clic dentro de Game si se muestra Cursor liberado.
6. Con WASD acércate a la mesa; usa mouse para apuntar al cuerpo de la botella. Shift izquierdo permite correr.
7. Desde menos de 2.5 metros aparecerá [E] Recoger botella. Pulsa E una vez.
8. Comprueba desaparición, contador 1/1 y mensaje de prototipo completado. Repetir E no debe aumentar el contador.
9. Comprueba Escape y clic para reanudar, luego detén Play y vuelve a entrar: debe iniciar otra vez en 0/1.

No es necesario cambiar Project Settings ni instalar paquetes. Para una futura compilación Windows, añade Hito1_Prototipo a un perfil de compilación; los perfiles y la lista originales se conservaron.

## Siguiente paso recomendado

Realizar la prueba manual anterior y ajustar sensibilidad/velocidad según la experiencia. Después, con el Hito 1 validado visualmente, continuar con Hito 2: manchas y herramientas de limpieza progresiva.
