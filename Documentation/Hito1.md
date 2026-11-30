# Hito 1: configuración e integración

## Inspección inicial

El proyecto contiene Assets, Packages y ProjectSettings. ProjectVersion.txt confirma Unity 6000.6.0f1 (f7f8ed4d1e24). La escena original es Assets/Scenes/SampleScene.unity y sigue incluida en EditorBuildSettings.

Paquetes directos relevantes:

| Paquete | Versión | Uso |
| --- | --- | --- |
| Universal RP | 17.6.0 | Materiales e iluminación |
| Input System | 1.20.0 | Teclado y mouse |
| uGUI | 2.6.0 | Canvas y TextMeshPro |
| Test Framework | 1.8.0 | Pruebas de Editor y Play Mode |
| AI Navigation | 2.0.14 | Existente, sin usar en Hito 1 |
| Timeline | 6.6.0 | Existente, sin usar en Hito 1 |
| Visual Scripting | 1.9.12 | Existente, sin usar en Hito 1 |

También existen las integraciones de Visual Studio, Rider y Unity Version Control. No se cambian versiones ni se añaden paquetes. Los únicos scripts iniciales eran los del tutorial URP.

Input Handling está en Input System (`activeInputHandler: 1`). Los assets PC_RPAsset y Mobile_RPAsset están asignados por nivel de calidad; PC es la calidad predeterminada para Standalone. El campo global vacío de GraphicsSettings no implica ausencia de URP porque existe esa asignación por calidad. Se conservan ambas configuraciones, los renderers y los perfiles Volume.

No se encontró el GDD v0.5 completo. Documentation/ReferenciaProyecto.md conserva las instrucciones proporcionadas; queda pendiente incorporar el GDD para contrastar hitos futuros.

## Organización

Todo el contenido propio está en Assets/_Project. Se preparan Art, Audio, Materials, Prefabs, Scenes, ScriptableObjects, Settings, UI y Scripts con Core, Player, Interaction, Cleaning, Missions, Economy, UI y Saving. Las carpetas reservadas para hitos futuros permanecen vacías. Editor y Tests separan herramientas y verificaciones del ensamblado de juego.

Los .meta de carpetas permiten versionar la estructura aunque algunas no contengan assets. Los assets existentes no se reorganizan ni se renombran.

## Componentes

| Componente | Responsabilidad |
| --- | --- |
| PrototypeInput | Mapa Input System propio con WASD, mouse, Shift, E, Escape y clic; habilitación y liberación de acciones |
| CursorCapture | Capturar/liberar cursor y suspender control al perder foco |
| IPlayerControlState | Separar la autorización de control de la captura física del cursor |
| FirstPersonController | CharacterController, gravedad, aceleración, carrera, yaw y pitch limitado |
| IInteractable | Contrato de interacción reutilizable sin dependencia del tipo de basura |
| PlayerInteractor | Raycast de cámara, primer obstáculo, alcance, indicación contextual e interacción |
| TrashPickup | Recogida única y desactivación de botella |
| TrashCounter | Total de residuos configurados y conteo único, con evento de cambio |
| PrototypeHud | Contador, indicación contextual, resultado y aviso de cursor libre |
| PrototypeSceneGenerator | Habitación, materiales URP, prefab, jugador, referencias y guardado de escena |
| PrototypeHudBuilder | Construcción del Canvas/TextMeshPro |

No hay singleton ni búsquedas globales en Update. Las referencias cruzadas se guardan en la escena. El HUD escucha eventos. La búsqueda de IInteractable ocurre únicamente en el collider alcanzado por el raycast y sus padres.

Se usa un mapa de acciones pequeño creado en C# para no alterar InputSystem_Actions.inputactions. La acción Interact de la plantilla usa Hold; el prototipo necesita una pulsación inmediata de E. Queda pendiente decidir el esquema de reasignación de controles para hitos posteriores.

Escape suspende entrada de movimiento, cámara e interacción; no cambia Time.timeScale ni implementa un menú de pausa completo. Al perder foco se libera el cursor; para recuperarlo hay que hacer clic en Game. La sensibilidad de mouse se aplica a su delta sin multiplicar otra vez por deltaTime.

Tras la primera prueba manual aprobada por el usuario, caminar pasa de 3.5 a 4.2 m/s y correr de 5.5 a 6.6 m/s. La aceleración pasa de 18 a 21.6 m/s² para mantener un tiempo de respuesta similar. Estos valores están aplicados tanto a la escena existente como a los valores predeterminados del controlador para escenas nuevas.

La cámara incorpora un balanceo leve al desplazarse sobre el suelo: hasta 2.5 cm verticales y 1.2 cm laterales al caminar, con mayor cadencia e intensidad moderada al correr. Se calcula con la velocidad real del CharacterController para que no siga oscilando al empujar una pared. Al detenerse o liberar el cursor vuelve suavemente a su posición de reposo; al deshabilitar el controlador se restaura inmediatamente la posición inicial. No modifica el giro de mouse ni el campo de visión. Camera Bobbing Enabled permite desactivarlo; amplitudes, frecuencia y suavidad están expuestas en el Inspector.

La plantilla tiene desactivadas la recarga de dominio y escena al entrar en Play. Se conservan esas opciones. Las referencias de componentes se inicializan en OnEnable y el contador reconstruye sus conjuntos a partir del estado de las botellas. El estado de recogida es un campo serializado para que Unity restaure el estado inicial de escena entre sesiones. Esto atiende al comportamiento de [Play Mode sin recarga de escena documentado por Unity](https://docs.unity.com/en-us/engine/6000.5/manual/scripting/compilation-and-code-reload/code-reloading-editor/scene-reloading).

## Escena y assets

Escena: Assets/_Project/Scenes/Hito1_Prototipo.unity. Habitación de 10 × 10 metros, suelo, cuatro paredes, mesa con patas, luz direccional, jugador FPS, botella y HUD. Se usa geometría temporal y cinco materiales URP/Lit opacos.

Prefab: Assets/_Project/Prefabs/BotellaPrototipo.prefab. El collider está en la raíz; sus cilindros visuales no tienen colliders adicionales. El contador se asigna en la instancia de la escena para no guardar referencias de escena dentro del prefab.

El generador abre la escena existente sin sobrescribirla. **Crear una copia nueva** guarda otra escena con nombre único; reutiliza los materiales y el prefab ya presentes. Antes de cambiar de escena consulta los cambios sin guardar usando el diálogo nativo de Unity. Se deshabilita la generación durante Play Mode.

Los recursos de TextMeshPro proceden de TMP Essential Resources.unitypackage, incluido en el paquete uGUI ya instalado. Se incorporan shaders, fuentes, licencia y ajustes a Assets/TextMesh Pro; no se requiere descargar nada ni usar fuentes del sistema.

SampleScene y EditorBuildSettings se conservan. Para crear una compilación jugable más adelante hay que incluir Hito1_Prototipo en un perfil de compilación, o pasar su ruta explícitamente a BuildPipeline. Esta entrega no cambia la escena de arranque de las compilaciones existentes.

## Configuración desde el Inspector

- Jugador FPS / FirstPersonController: velocidad al caminar/correr, aceleración, sensibilidad, límite vertical, gravedad y balanceo de cámara. Desmarca Camera Bobbing Enabled para quitar el efecto sin cambiar el movimiento.
- Jugador FPS / PlayerInteractor: cámara, alcance (2.5 m) y máscara de colisiones. Mantener los obstáculos en la máscara para impedir recoger a través de paredes. Los triggers se ignoran.
- Progreso del prototipo / TrashCounter: lista de residuos de la escena. El total elimina referencias nulas y duplicadas.
- Botella / TrashPickup: nombre contextual y contador. Para añadir más residuos, asignar el contador y añadir cada instancia a su lista.
- HUD Hito 1 / PrototypeHud: referencias a los sistemas y textos.

No hay sonido, partículas, animación de recogida, misiones, economía ni guardado; se reservan para sus hitos. La confirmación inicial es visual mediante desaparición, contador y mensaje.

## Pruebas reproducibles desde Unity

1. Abre **Window > General > Test Runner**.
2. En **EditMode**, ejecuta el ensamblado AquiNoPasoNada.EditModeTests.
3. En **PlayMode**, ejecuta AquiNoPasoNada.PlayModeTests. Las pruebas cargan la escena de prototipo y simulan un teclado/mouse aislados; guarda cualquier escena con cambios antes de ejecutarlas.
4. Repite manualmente la secuencia de README y comprueba el aspecto del HUD con la resolución que usarás en Windows.

Las pruebas de lógica de Play Mode usan InputTestFixture, descargan la escena antes de restaurar el sistema de entrada y sustituyen únicamente la comprobación física del cursor por su estado solicitado mediante IPlayerControlState. La prueba específica de captura real se omite si Unity no permite bloquear el cursor, como sucede en batch. Esto permite probar movimiento, cámara, raycast, E y HUD sin afirmar que se validó el cursor del sistema operativo. Una prueba de Editor entra y sale dos veces de Play con las opciones originales para comprobar el reinicio del contador.

Validación manual recomendada: caminar en las cuatro direcciones, correr, no atravesar mesa/paredes ni caer por el suelo, limitar mirada vertical, E fuera de alcance, E mirando una pared, recoger una vez, repetir E sin superar 1/1, Escape, clic para continuar, cambio de aplicación y repetir una sesión de Play. Evaluar sensibilidad y movimiento a distintas tasas de fotogramas.
