# Hito 4C.5 — Caos del salón y resaltado de objetivos

**Actualización del 27 de octubre:** el usuario pidió que todo el desorden pudiera resolverse. Las sillas y residuos antes decorativos son ahora objetivos reales. Los conteos y la decisión de mantener desorden decorativo que se describen abajo son históricos y quedan sustituidos por [la corrección de todo el desorden](C:/Proyectos/AquiNoPasoNada/Documentation/CorreccionTodoOrdenableSalon.md).

26 de octubre de 2026. Implementado sobre el proyecto actual. El usuario aprobó funcionalmente Hito 4C; esta ampliación queda para su prueba personal. Hito 5 permanece pendiente.

## Cambios del salón

Se modificó la escena oficial del tercer contrato, `Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity`, conservando su GUID, seis zonas, dimensiones y piso corregido.

- Las mesas redondas de banquete pasan de seis a **diez**. Se añadieron cuatro con manteles, centros florales, platos, rebanadas de pastel y vasos tumbados.
- Se añadieron **cuarenta sillas decorativas**: 32 alrededor de las nuevas mesas, con separación y orientación irregulares, y ocho caídas de lado o hacia atrás. Las 42 decorativas anteriores se desacomodaron. Hay **88 sillas visibles en total: 82 decorativas y seis transportables**. Las caídas apoyan su geometría en Y = 0.012 m, sin quedar suspendidas.
- Cada uno de los **42 residuos originales** incorpora un grupo adicional de nueve elementos: servilletas arrugadas, envolturas de botana, vasos aplastados, migas/pastel y un plato o globo tronado. Son **378 piezas adicionales**, construidas con cuatro prefabs reutilizables y tres materiales compartidos. Desaparecen junto con su residuo al recogerlo.
- Se añadieron quince cajas de proveedor con solapas abiertas, 25 bolsas de adornos desmontados y catorce listones arrancados junto a los muros. Son escenografía sin interacción individual.
- Las **18 manchas originales** reciben variantes de salsa/comida, vómito y grasa/bebida. Los nueve derrames de suelo tienen un tamaño un 35 % mayor en ambos ejes de su superficie. Conservan identificadores, herramientas, resistencia y limpieza localizada; es necesario recorrer la mancha.
- Se añadió un rayón «NO ERA PIROTECNIA / ERA EL TÍO» y una marca chamuscada en la cocina. El letrero «LO QUEMADO NO SALE TALLANDO» identifica el daño permanente de pared como parte del escenario.

Los objetivos obligatorios siguen siendo exactamente **42 residuos, 18 manchas y seis muebles**, más los **cinco extras**. Se conservan posiciones e identificadores de los objetivos y sus destinos, pago base $1,600, bonos de $100 y máximo $2,100. Las sillas adicionales no crean objetivos de transporte ni de apilado.

## Cómo se distinguen las tareas

La decoración no implementa la interfaz de objetivo y nunca se resalta. El HUD explica que R revela únicamente tareas pendientes. Los restos adicionales asociados a basura sí comparten su resaltado amarillo y desaparecen con ella, para que la limpieza produzca un cambio visual claro. No se añadieron colliders a esos restos ni a las cajas, bolsas, listones o marcas de pared.

Las mesas nuevas y las sillas usan BoxCollider. La navegación y la visibilidad de los 71 objetivos del salón se verifican antes y después de colocar los seis muebles. La circulación principal, rampa, accesos al jardín y aproximación a objetivos siguen libres.

## Resaltado compartido

**Control: R. Duración: 3 segundos. Recarga: 8 segundos desde cada activación**, incluidos los tres segundos de efecto. Pulsar repetidamente durante la recarga no reinicia ni prolonga el pulso. Se requiere el control de juego capturado; no se activa desde SinRastro ni al finalizar una misión. Funciona mientras se transporta un mueble.

| Categoría | Color | Estado necesario |
| --- | --- | --- |
| Basura | Amarillo | Activa y aún no recogida |
| Manchas | Cian | Activas y aún sin completar |
| Muebles | Naranja | Activos y aún sin colocar |
| Extras | Magenta | Activos, pendientes y todavía recogibles |

Se usa una superposición de material URP/Unlit con pulso suave, más un rombo flotante que facilita la lectura a distancia. El alcance es de 60 m. Respeta la profundidad de la escena; no es una visión a través de paredes. Las manchas usan su textura de máscara real: las partes ya limpiadas no vuelven a colorearse. Un objetivo que se completa durante el pulso deja de dibujarse.

El indicador inferior muestra disponibilidad, recarga en segundos o la leyenda de colores. Cuando quedan una o dos tareas de una categoría muestra «Falta 1 mancha», «Faltan 2 residuos», «Falta 1 mueble» o «Falta 1 extra», según los estados reales. Los extras siguen siendo opcionales y dejan de estar disponibles al cerrar la misión.

### Arquitectura y configuración

`IHighlightObjective` es la interfaz común implementada por los cuatro componentes reales de objetivos. No se buscan objetos por nombre. `ObjectiveHighlightBootstrap` integra un único controlador al cargar una escena que contiene misión y jugador, de forma aditiva; las escenas históricas y las de los niveles 1 y 2 no se reescriben.

`ObjectiveHighlighter` guarda una lista de objetivos y renderers una vez por escena. `HighlightPulse` gestiona duración y recarga. `ObjectiveHighlightView` dibuja usando la cámara FPS y el evento `RenderPipelineManager.beginCameraRendering`, compatible también con renders explícitos de cámara. No cambia materiales, propiedades, colliders ni texturas originales. El material temporal se dibuja después de las manchas transparentes, con `_QueueOffset = 50`, evitando que estas lo oculten. `ObjectiveHighlightHud` presenta el estado sin capturar clics.

La configuración está en **`Assets/_Project/Resources/Objectives/ResaltadoObjetivos.asset`**. Su Inspector permite ajustar duración, recarga, alcance, frecuencia del pulso, umbral de pocas tareas y los cuatro colores. Su material es `ResaltadoTemporal.mat`, en la misma carpeta.

El sistema no añade campos al guardado. Al cargar otra misión comienza con el resaltado disponible. Conserva guardado versión 2, economía, mejoras, SinRastro, progreso 3/3, apilado del nivel 2 y sombra del jugador.

## Archivos creados y modificados

Todos los archivos y carpetas nuevos bajo Assets incluyen `.meta`. Se conservaron los metadatos existentes.

**Código de juego nuevo:**

- `Assets/_Project/Scripts/Missions/IHighlightObjective.cs`
- `Assets/_Project/Scripts/Missions/ObjectiveHighlightSettings.cs`
- `Assets/_Project/Scripts/Missions/HighlightPulse.cs`
- `Assets/_Project/Scripts/Missions/ObjectiveHighlightView.cs`
- `Assets/_Project/Scripts/Missions/ObjectiveHighlighter.cs`
- `Assets/_Project/Scripts/Missions/ObjectiveHighlightBootstrap.cs`
- `Assets/_Project/Scripts/UI/ObjectiveHighlightHud.cs`

**Código de juego modificado:** `PrototypeInput.cs` añade R; `TrashPickup.cs`, `CleanableStain.cs`, `CarryableFurniture.cs` y `BonusPickup.cs` exponen su estado mediante la interfaz. Sus operaciones de interacción y finalización se conservan.

**Editor:** nuevos `ObjectiveHighlightAssets.cs`, `XvDebrisAssets.cs` y `XvChaosDressing.cs`; modificado `XvSceneGenerator.cs` para incluir el mismo dressing en futuras generaciones. El menú **Aqui No Paso Nada → Hito 4C.5 → Aplicar caos y preparar resaltado** respeta escenas sin guardar, abre la escena oficial y evita duplicar el contenido si ya está aplicado.

**Arte:** cuatro prefabs `Assets/_Project/Prefabs/Party/RestosFiestaXV_0.prefab` a `RestosFiestaXV_3.prefab`; diecinueve meshes nuevos entre `Art/LosXV/CaosAgrupado` y `Art/LosXV/RestosFiesta`; tres materiales de manchas nuevos en `Materials/LosXV`, y el material/configuración de resaltado en Resources. Se actualizaron las mallas agrupadas `DoradoChampan.asset`, `FundaBlanca.asset` y `RosaFiestaXV.asset`. El collider invisible del portón se excluyó de la reconstrucción visual; conserva su función física.

**Pruebas:** nuevos `Tests/Editor/ObjectiveHighlightTests.cs`, `Tests/Editor/XvChaosTests.cs` y `Tests/PlayMode/ObjectiveHighlightPlayTests.cs`.

**Documentación:** este reporte, `ReferenciaHito4C_5.md`, `AGENTS.md`, `README.md`, `PlanCampanaTresNiveles.md`, actualización de estado en `ReporteHito4C.md` y evidencia en `Documentation/Verification/Hito4C5/`. La auditoría incluye el inventario exacto de archivos de Assets, Packages y ProjectSettings.

## Pruebas y evidencia

Las verificaciones usan Unity 6000.6.0f1, URP 17.6.0 e Input System 1.20.0. Se ejecutan en la copia aislada `Logs/Hito4CVerification`; nunca usan el perfil habitual del jugador.

La batería verifica estados pendientes y completados de las cuatro categorías, entrada real de R en los tres contratos, temporización, recarga, bloqueo de controles, máscara parcial, colocación real de muebles, mensajes de pocas tareas y conservación del JSON. Los casos de campaña comprueban recogida de los 42 residuos y cinco extras, limpieza localizada de las 18 manchas, colocación de los seis muebles, finalización, cobro único de $2,100, retorno a Mi empresa 3/3 y recarga del guardado. También se conservan las pruebas de compras, balance de herramientas, apilado y sombra.

La revisión gráfica en Play Mode con Direct3D11 genera nueve capturas a 1920 × 1080: salón sin/con resaltado, mancha resaltada, recarga, banquetes, jardín, distribución y resaltado en los niveles 1 y 2. Se revisaron las imágenes. La captura aérea oculta el techo y la sombra exclusivamente durante esa toma; la escena entregada los conserva.

Resultados finales:

- **95 pruebas EditMode aprobadas**, cero fallos. Incluyen geometría sin solape, acceso a los 71 objetivos antes/después de colocar muebles, colliders y apoyo de sillas caídas, ausencia de tareas decorativas, transparencia de manchas, configuración de colores y cola del material, temporización e idempotencia del dressing.
- **71 pruebas PlayMode aprobadas y una omitida**, cero fallos, sobre 72 casos. La omitida es Escape/clic con captura real del cursor, que Unity batch no ofrece; queda indicada en la prueba manual. Se volvieron a ejecutar las baterías completas después de ajustar la integración gráfica y los materiales.
- **Nueve capturas gráficas verificadas** en Play Mode con Direct3D11, incluidos los tres contratos: 28 objetivos registrados en el nivel 1, 69 en el nivel 2 y 71 en el nivel 3, contando extras.
- **Compilación Windows Development de 64 bits con Mono: Succeeded, cero errores y tres avisos de Unity**, 216,045,336 bytes. Se ejecutó con Direct3D11 y terminó con código 0: cargó el contrato 3 desde SinRastro, verificó 42/18/6/5, activó y renderizó R, retiró los objetivos, transportó las seis sillas, completó/cobró $2,100 y comprobó desde JSON saldo $3,100, ambas mejoras, guardado versión 2 y cierre 3/3. El saldo inicial del perfil sintético era $1,000. La preparación final de manchas en la prueba del ejecutable usa una herramienta de prueba; la limpieza localizada real se comprueba en PlayMode.
- **Auditoría aprobada:** diez archivos existentes de Assets modificados y noventa nuevos, incluidos `.meta`. Cero archivos eliminados, metadatos existentes cambiados, GUID duplicados, metadatos faltantes, comentarios C# o diferencias entre los archivos finales y la copia verificada. Escenas anteriores, guardado, economía, configuraciones, paquetes y URP conservados.

Evidencia: `EditMode.xml`, `PlayMode.xml`, `VisualReview.json`, `WindowsBuild.json`, `WindowsSmoke.json`, `Hito4CMasksPerformance.json` y `Audit.json`, bajo `Documentation/Verification/Hito4C5/`. La instrumentación temporal de captura/build está únicamente en la copia de verificación, no en Assets del proyecto principal.

### Rendimiento observado

Se agruparon los props estáticos por material. Los 378 restos adicionales reutilizan cuatro prefabs con tres renderers cada uno; no se crean al pulsar R. El resaltado reutiliza un material, un rombo y listas de renderers guardadas al cargar la escena. No hay búsquedas globales por frame ni texturas de máscara adicionales.

En el ejecutable, a 1280 × 720 y con límite de 60 FPS, se renderizó una vista fija del salón hacia RenderTexture con lectura de GPU. Después del calentamiento se obtuvieron:

| Muestra | Fotogramas | Bucle medio | P95 del bucle | Render + lectura GPU medios |
| --- | --- | --- | --- | --- |
| Sin R | 300 | 22.553 ms | 29.502 ms | 20.987 ms |
| Con R activo | 100 | 19.437 ms | 19.867 ms | 17.091 ms |

Las muestras se tomaron consecutivamente y el calentamiento/carga del equipo varía. No permiten concluir que R mejore el rendimiento ni equivalen a FPS normales de juego: incluyen captura y sincronización de GPU. No se observó una caída grave durante el efecto. Las 18 máscaras siguen ocupando 1,179,648 bytes, sin recrearse durante los 360 ticks de limpieza de la prueba. Queda pendiente el recorrido manual completo en el equipo del usuario.

### Ejecutable de prueba

`C:/Proyectos/AquiNoPasoNada/Builds/Hito4C5_Prueba/AquiNoPasoNada.exe`

Tiene nombre de producto independiente, `AquiNoPasoNada_Hito4C5_Prueba`, para separar su perfil del habitual. La automatización usó exclusivamente `Logs/Hito4C5BuildSmoke/campaign.json`. Abrirlo normalmente utiliza su propio perfil local; para continuar tu campaña actual, prueba desde Unity con SinRastro. Es una build de verificación, no una entrega final de Hito 5. La compilación anterior de Hito 4C permanece disponible.

![Salón con más desorden](C:/Proyectos/AquiNoPasoNada/Documentation/Verification/Hito4C5/01_CaosSalon.png)

![Resaltado de objetivos pendientes](C:/Proyectos/AquiNoPasoNada/Documentation/Verification/Hito4C5/02_ResaltadoSalon.png)

![Resaltado conservado en la quinta](C:/Proyectos/AquiNoPasoNada/Documentation/Verification/Hito4C5/08_ResaltadoNivel2.png)

## Instrucciones de prueba manual

1. Detén Play Mode y espera la importación y compilación. Abre `Assets/_Project/Scenes/Hito4A_SinRastro.unity`, pulsa Play y continúa tu partida. No hace falta cerrar Unity Hub ni reiniciar el guardado.
2. Entra al contrato de Marisol. Revisa las cuatro mesas nuevas, las sillas desacomodadas y caídas, el clutter de cada zona y el piso sin parpadeos. El HUD debe mostrar 42/18/6 y cinco extras, sin tareas adicionales de muebles.
3. Haz clic en Game para capturar el cursor. Pulsa **R**: comprueba los cuatro colores y los rombos sobre tareas pendientes. La decoración debe conservar su apariencia.
4. Recoge un residuo durante el pulso: debe desaparecer junto a sus restos y dejar de resaltarse. Limpia parte de una mancha: el cian debe respetar su máscara. Termínala y comprueba que desaparece del resaltado. Coloca una silla y recupera un extra para comprobar ambos casos.
5. Espera tres segundos: el efecto debe terminar. Intenta repetir antes de los ocho segundos desde la activación; el HUD debe indicar recarga. Después debe volver a estar disponible.
6. Deja una o dos tareas de cada categoría y revisa los avisos del HUD. Completa el contrato, cobra y vuelve a SinRastro. Comprueba saldo, mejoras y 3/3; las repeticiones no conceden otro pago.
7. Repite R en el departamento y en la quinta. Comprueba el transporte y las cuatro pilas del nivel 2. Verifica Escape/clic en una ventana Game normal; la captura real del cursor no puede validarse en batch.

## Límites y siguiente paso

Esta entrega utiliza superposición de color y rombos; no incorpora un shader de contorno ni arte, animaciones o materiales finales de Hito 5. Los listones dañados, marcas de pared, cajas y sillas decorativas permanecen como escenografía al finalizar; los restos vinculados a basura sí se retiran. Los props pequeños no tienen colisión para evitar bloquear el recorrido.

El resaltado se registra al cargar cada escena y está diseñado para los objetivos fijos actuales. Los objetivos añadidos dinámicamente después de iniciada una misión requerirían ampliar el registro. La medición automatizada con lectura de GPU no equivale a una partida humana completa ni garantiza rendimiento en todos los equipos.

Siguiente paso: probar personalmente el caos visual, la distinción entre decoración y tareas, y la utilidad de R. Hito 5 no se inicia hasta esa prueba.
