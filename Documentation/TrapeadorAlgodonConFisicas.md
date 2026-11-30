# Hito 5C — Trapeador de algodón con físicas

> Respuesta vigente al caminar y girar: [AjusteTrapeadorMojado.md](AjusteTrapeadorMojado.md). Se conserva este modelo y la física aprobada de limpieza; fuera del contacto se usa un perfil más amortiguado de algodón mojado.

Implementado directamente en Unity 6000.6.0f1 con URP 17.6.0. No hace falta aportar otro FBX para esta versión estilizada. La referencia del usuario guía la forma del algodón, la madera y la unión azul; la geometría, materiales y veta son propios, generados con C#.

## Resultado

El prefab reutilizable `Assets/_Project/Resources/Tools/TrapeadorConAgarre.prefab` conserva su GUID y ahora tiene madera con veta, virola azul, dos vueltas de algodón en el nudo y un cabezal denso con 48 haces. Cada haz dibuja tres cordones, para un total de 144 cordones visibles. La malla dinámica tiene 12,240 vértices y 23,040 triángulos por representación.

Las mechas llevan una simulación por partículas con restricciones de longitud y flexión. La gravedad las hace colgar al levantar el trapeador; la inercia y el rozamiento hacen que se retrasen y se doblen al cambiar de dirección sobre el piso. Las colisiones utilizan los colliders existentes de superficies y mobiliario, con barridos entre posiciones y segmentos para reducir el atravesamiento. La separación entre haces es aproximada. El mango conserva su pose guiada y longitud FPS constante; las mechas no desplazan el raycast ni el pincel de limpieza.

Hay **432 partículas por representación**, incluidas las ancladas al cabezal. La vista FPS y la sombra tienen simulaciones y mallas independientes para apoyar sobre el piso desde sus propias poses. Se actualizan mientras el trapeador está equipado, con paso fijo de 90 Hz y hasta cuatro pasos por frame. No se crea un Rigidbody o collider por cordón. Las colisiones deforman las mechas sin aplicar fuerzas a muebles u objetivos de misión.

El cuerpo sigue en ShadowsOnly y las herramientas FPS siguen sin proyectar sombras. No se crean manos o brazos. Al pausar se congela la simulación; al continuar se descarta la velocidad antigua. Equipar, cambiar de escena o un salto grande de posición reinicia el estado transitorio. La deformación no se incorpora al checkpoint ni cambia su huella.

## Configuración

Seleccionar `Assets/_Project/Resources/Tools/FibrasTrapeador.asset`:

| Campo | Valor de entrega |
|---|---|
| `strands`, `nodes` | 48 haces × 9 nodos |
| `length`, `radius` | 0.32 m y 0.01 m, antes de la escala visual existente |
| `gravity`, `damping` | 9.81 y 2.2 |
| `friction`, `bending` | 0.65 y 0.7 |
| `iterations` | 6 |
| `fixedStep`, `maximumSteps` | 1/90 s y 4 |
| `resetDistance`, `maximumSpeed` | 0.65 m y 3 m/s |

Para variar densidad o nodos, salir de Play y usar `Aqui No Paso Nada > Hito 5C > Actualizar geometría del algodón físico`. Esta acción explícita reconstruye las mallas procedurales conservando sus GUID. `Preparar algodón físico del trapeador` crea lo ausente y reutiliza los recursos existentes. El generador general del trapeador también conecta el modelo nuevo.

Se conserva la configuración de encuadre en `RespuestaHerramientas.asset`: mango desde el borde inferior alrededor del 77 %, sin estirarse según la distancia. Las cuatro variantes comparten el modelo y la simulación; sus mejoras de velocidad y radio siguen usando los datos de campaña. No se modificaron compras, cobros, alcance, E, pilas, manchas, máscaras, audio, SinRastro ni escenas.

## Archivos

Modificados:

- `Scripts/Tools/MopGripModel.cs`: referencias de algodón/virola y unión al mango.
- `Scripts/Tools/ToolGripPresentation.cs`: incorpora la simulación tras crear las dos representaciones.
- `Editor/Hito5CGripAssets.cs`: mantiene los recursos nuevos al preparar el trapeador.
- `Resources/Tools/TrapeadorConAgarre.prefab`: geometría, referencias y materiales; mismo GUID.
- `Tests/PlayMode/Hito5CSensationTests.cs` y `.MopBottom.cs`: nueva carpeta de evidencia y clip.
- `AGENTS.md`, reporte principal de Hito 5C y aviso en `EncuadreTrapeadorInferior.md`.

Creados bajo `Assets/_Project/`, todos con `.meta`:

- `Scripts/Tools/MopFiberSettings.cs`, `MopFiberWorld.cs`, `MopFiberSolver.cs`, `MopFiberMesh.cs` y `MopCottonDynamics.cs`.
- `Editor/Hito5CFiberAssets.cs`.
- `Tests/Editor/MopFiberPhysicsTests.cs` y `Tests/PlayMode/Hito5CSensationTests.Fibers.cs`.
- `Resources/Tools/FibrasTrapeador.asset`.
- `Art/Tools/TrapeadorFisico/`: mallas `AlgodonTrenzado.asset`, `NudoAlgodon.asset`; materiales `AlgodonCrudo.mat`, `MaderaNatural.mat`, `VirolaAzul.mat`; textura `VetaMadera.asset`.

Se conservan los recursos anteriores del cabezal como historial. El código nuevo o modificado no contiene comentarios C#.

## Pruebas ejecutadas

| Verificación final | Resultado | Evidencia |
|---|---|---|
| Física, recursos y geometría de Editor | **16/16**, cero fallos | [EditorEntrega.xml](Verification/TrapeadorFisico/EditorEntrega.xml) |
| Física en misión, pausa, limpieza, variantes, transporte y checkpoints | **21/21**, cero fallos | [PlayModeEntrega.xml](Verification/TrapeadorFisico/PlayModeEntrega.xml) |
| Matriz de encuadre a 1080p | **36 combinaciones**, incluidas en tres fixtures de Play Mode | [Mediciones](Verification/TrapeadorFisico/contrato-02_Encuadre1080.json) |
| Preservación de escenas, metadatos y sistemas | Diez escenas y GUID originales conservados; copia verificada idéntica al origen | [Audit.json](Verification/TrapeadorFisico/Audit.json) |

La física de Editor se verifica dejando caer algodón con el anclaje inmóvil, desplazándolo para medir inercia y apoyándolo contra suelo y obstáculo BoxCollider reales. Se comprueba que las partículas libres quedan fuera de los sólidos y siguen sujetas al cabezal.

En Play Mode se entra por SinRastro con perfiles temporales. Se prueban los tres contratos y cuatro niveles de trapeador: mancha cercana, cerca del límite de 2.5 m y junto a mobiliario. Se comprueban apoyo, sombra, ausencia de anatomía FPS, congelación tras abrir Esc, reposo/silencio al continuar sin clic y reactivación al equipar. Se preservan las pruebas de máscara local, recogida triple del salón con una confirmación, pila de cinco sillas de la quinta, colocación/caída con E, volúmenes, checkpoint parcial exacto y carga de los checkpoints temporales anteriores al arte. No se utiliza el perfil personal.

Los conteos de la tabla no suman las 36 combinaciones como métodos NUnit adicionales. Las nueve comprobaciones de sombra por píxeles están incluidas en Play Mode; se hacen con una superficie neutra temporal conservando la luz del contrato y también se capturan las escenas normales.

Durante la preparación se corrigieron el trenzado de la malla, el volumen del cabezal y la medición del congelado para empezar una vez abierta realmente la pausa. Los archivos con nombres anteriores a `Entrega` describen iteraciones previas; los resultados finales son los enlazados arriba.

## Evidencia

[Clip de algodón físico a 1080p con HUD y audio](Verification/TrapeadorFisico/Trapeador1080.mp4).

270 fotogramas a 30 fps, unos nueve segundos: reposo con algodón colgando, contacto y pasadas en mancha cercana, al límite y junto a mobiliario. La cámara y el audio son los reales de Play Mode; se seleccionan posiciones libres para mostrar el cabezal. El recorrido suelta el clic cuando no encuentra otro punto pendiente accesible desde la postura de grabación. No se ocultan muebles ni se alteran colliders. El clip corresponde al trapeador normal; las mejoras se comprueban en la matriz y las capturas.

- [Algodón apoyado en la quinta](Verification/TrapeadorFisico/contrato-02_AlgodonFisico1080.png).
- [Industrial al límite](Verification/TrapeadorFisico/contrato-02_Nivel2_Caso1_1080.png).
- [Algodón en el salón](Verification/TrapeadorFisico/contrato-03_AlgodonFisico1080.png).
- [Medidas del vídeo y audio nativo](Verification/TrapeadorFisico/Media.json).

## Cómo probarlo personalmente

1. Salir de Play, esperar la importación y abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity`. No regenerar escenas ni borrar la partida.
2. Entrar a un contrato y pulsar 3. Mirar al frente: el algodón debe colgar; mover la mira con suavidad y observar su retraso por inercia.
3. Mirar una mancha de piso y mantener clic. Alternar pasadas cortas hacia delante y atrás: las mechas deben apoyarse, doblarse y arrastrarse, mientras la suciedad desaparece en el contacto habitual.
4. Probar junto a una silla o mesa y comparar con el industrial si está comprado. El cambio físico no añade alcance ni velocidad a las mejoras.
5. Pulsar Esc durante el frotado, soltar el clic y continuar: reposo y silencio hasta otro contacto válido. Cambiar a 1/2 y volver a 3 para comprobar que no quedan impulsos viejos.
6. Guardar una mancha parcial y continuar desde SinRastro; comprobar el patrón del piso y los contadores. El algodón se reconstruye sin reactivar tareas completadas.

Es una versión procedural estilizada inspirada en la foto. La simulación está simplificada para uso FPS y no resuelve un tejido completo o cada fibra microscópica. Quedan por valorar personalmente el acabado, la cantidad de algodón y el tacto durante una partida prolongada. Las pruebas fueron automatizadas en Play Mode; no se afirma una sesión manual con captura nativa del cursor. No se hizo una compilación nueva de Windows ni una medición de FPS de esa compilación.
