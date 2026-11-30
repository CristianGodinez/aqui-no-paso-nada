# Hito 5A — La Desvelada y exterior del departamento

Actualización posterior: la sustitución completa solicitada por el usuario está documentada en [CorreccionBotellasEIconos.md](CorreccionBotellasEIconos.md). Las escenas oficiales ahora contienen 19 de 19 botellas con La Desvelada. Los conteos de nueve sustituciones de este reporte describen la primera entrega histórica.

Entrega del 15 de noviembre de 2026. Unity 6000.6.0f1, URP 17.6.0 e Input System 1.20.0. Se integra la caguama aportada y el entorno exterior del departamento oficial. La revisión artística personal sigue pendiente.

## Resultado en los contratos

Se sustituyen tres botellas existentes por contrato, nueve en total, mediante el prefab reutilizable `Assets/_Project/Prefabs/Party/LaDesvelada_Visual.prefab`. Hay presentaciones de pie y tiradas. Las demás botellas conservan su representación anterior, conforme al alcance de sustituir algunas.

| Escena oficial | Residuos | Manchas | Muebles | La Desvelada |
|---|---:|---:|---:|---:|
| Hito3_5_LaPedaDelViernes.unity | 16 | 7 | 2 | 3 |
| Hito4B_RevisionQuinta.unity | 28 | 12 | 24 | 3 |
| Hito4C_LosXVDeLaDestruccion.unity | 143 | 19 | 88 | 3 |

Cada sustitución conserva el objeto raíz, su identificador, `TrashPickup`, contador, posición, rotación, escala y restos vinculados. Solo añade el hijo visual y desactiva los renderers anteriores de cuerpo, cuello, etiqueta y tapa de esa botella. El inventario anterior verificó que esas piezas no formaban parte de un lote estático combinado. No queda una segunda botella antigua visible en las nueve sustituciones. El prefab histórico `BotellaPrototipo` permanece intacto.

La interacción mediante E recoge el grupo original y hace desaparecer tanto la caguama como sus restos. R resalta la malla nueva con el sistema compartido, sin modificar sus materiales originales. Se mantiene el registro único de cada objetivo.

## Modelo, materiales y escala

Se usa el FBX entregado dentro de `Assets/_Project/Art/Models/Botellas/LaDesvelada/Meshy_AI_Caguama_Mega_Beer_Bottle_20261115_texture_fbx/Meshy_AI_Caguama_Mega_Beer_Bottle_20261115_texture_fbx/`, junto con sus cuatro mapas PNG. Se conservan los archivos fuente y el ZIP. La etiqueta amarilla original lleva impreso «Caguama Mega»; no se sustituyó ni se repintó para cambiar ese nombre.

La altura del prefab de pie es **0.35 m**, con la base en Y = 0 y el centro horizontal corregido en el hijo visual. El instalador compensa la escala del padre sin alterar el objetivo. Las botellas tiradas llevan la etiqueta hacia arriba; el mínimo de la malla queda 0.002 m sobre la superficie detectada, tanto en suelo como sobre mesas.

La textura de color contiene vidrio y etiqueta juntos. Para ajustar el vidrio sin teñir el papel se genera **una malla compartida con dos submallas**, usando exactamente las posiciones, normales, UV y triángulos del modelo importado. Solo cambia la asignación de triángulos a materiales; no hay remodelado, simplificación ni geometría añadida. La prueba de Editor compara estos datos con el FBX. Las nueve instancias comparten esta malla y los materiales.

- `LaDesvelada_AmbarURP.mat`: etiqueta, textura original, color base blanco, URP/Lit.
- `LaDesvelada_VidrioAmbar.mat`: vidrio marrón ámbar oscuro, sin mapa de color global, URP/Lit, brillo ajustado independientemente. Se conserva el normal map. Es una representación opaca estilizada del vidrio; no se introduce refracción.
- `LaDesvelada_MetallicSmoothness.png`: mapa técnico derivado de roughness/metallic. Los mapas fuente no se editan.

Hay un BoxCollider sencillo en el prefab visual para abarcar la presentación tirada. Los colliders originales del objetivo permanecen. El prefab visual no añade scripts de juego.

La malla aportada es densa. Se conserva por decisión del usuario; no se presenta esta entrega como una optimización de rendimiento. Antes de extenderla a todas las botellas conviene medir el coste en la compilación Windows.

## Exterior desde las vistas existentes

La escena del departamento incorpora `Assets/_Project/Prefabs/Environment/ColoniaDepartamento.prefab`: calle, banquetas, fachadas cercanas de colores, abarrotes, herrería, tinacos, postes/cables, un automóvil, árboles, macetas, patio vecino y tendedero. Reutiliza materiales y recursos geométricos de la quinta. Un terreno de 320 m y volúmenes lejanos cierran las vistas; no se ve el borde del suelo en los encuadres comprobados.

Las ventanas anteriores tenían paneles opacos y paredes completas por detrás. Se conserva cada pared y su Transform, pero su MeshFilter usa ahora una malla con el hueco visual de la ventana. Los BoxCollider originales siguen cerrando el límite jugable. Los paneles usan vidrio URP transparente nuevo; marcos, alféizares, mobiliario interior y puerta de entrada mantienen sus posiciones.

Las capturas usan las ventanas de sala y cocina y la vista desde la entrada. Las vistas cercanas desde el sofá y la cubierta de cocina comprueban además el suelo exterior desde apoyos de aproximadamente 0.54 m y 1.02 m, inferiores al salto configurado de 1.1 m. La instrumentación verifica espacio libre para la cápsula; coloca al jugador mediante APIs, sin simular un recorrido humano completo hasta esos apoyos.

El exterior no tiene colliders, objetivos ni luces nuevas. Se conservan luces interiores, exposición y configuración URP. Se revisaron las capturas con luz real de cada nivel: las manchas, la basura y las siluetas mantienen su lectura. La comodidad y la preferencia de color/brillo requieren revisión personal.

## Checkpoint anterior y compatibilidad con Hito 4D

Antes de instalar el arte se crearon **tres checkpoints reales**, uno por contrato, en perfiles temporales. Cada uno contiene una botella recogida, otra pendiente, una mancha parcialmente limpiada y un mueble colocado. El registro anterior está en [CheckpointBefore.xml](Verification/Hito5A/CheckpointBefore.xml), capturado a las 07:51 UTC; [CheckpointOriginalEvidence.json](Verification/Hito5A/CheckpointOriginalEvidence.json) registra sus huellas, fecha de guardado, hashes, IDs y conteos sin publicar la máscara completa.

Después de integrar el arte se cargaron esos mismos archivos anteriores desde SinRastro. Se comprobó:

- La huella del escenario coincide exactamente, con la validación original activada.
- La botella recogida sigue inactiva y sin renderers visibles; la pendiente sigue presente y recogible.
- El mueble está colocado en el mundo y el contador marca uno.
- Cada densidad `float` de la máscara parcial coincide exactamente con el archivo anterior. La comparación del porcentaje serializado admite únicamente 0.000001 de tolerancia por el redondeo JSON.
- Se conservan $1,000 del perfil temporal, la compra antigua de esponja y la prohibición de cobrar otra vez el primer contrato.
- R solo considera pendiente la botella pendiente; recogerla actualiza el contador y la oculta completa.

Los manifiestos temporales vuelven a señalar los archivos originales de las 07:51 UTC, identificados por el XML anterior y sus hashes. La prueba de captura inicial está marcada explícita y bloquea tanto sobrescrituras como capturas en escenas que ya tengan el arte. En una copia sin esos perfiles previos, la prueba específica anterior/posterior se omite con explicación; no inventa un checkpoint anterior después de integrar el arte.

No se tocaron perfiles personales. No se cambió código de guardado, su validación, compras, cobros, máscaras ni pilas. La auditoría contra el estado al comenzar verifica que los componentes de juego originales serializados y las poses originales permanecen intactos. Se retiraron cambios de serialización ajenos que Unity añadía al guardar las escenas.

## Comprobaciones ejecutadas

Se utilizó una copia aislada del proyecto bajo `Logs/Hito4CVerification`, con el mismo Unity y Direct3D11 para las capturas. Así se conserva abierto el Editor del usuario. Los assets finales y las tres escenas se trasladaron al proyecto principal; la auditoría comprueba igualdad con la copia verificada y conserva Packages, ProjectSettings, URP, metadatos previos y escenas históricas.

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Captura previa real, tres contratos | 3/3 | [CheckpointBefore.xml](Verification/Hito5A/CheckpointBefore.xml) |
| Play Mode: integración visual, carga anterior, checkpoint y pausa | 45/45 | [PlayModeFinal.xml](Verification/Hito5A/PlayModeFinal.xml) |
| Edit Mode: arte, mejoras, economía del tercer contrato y almacenamiento | 25/25 | [EditModeFinal.xml](Verification/Hito5A/EditModeFinal.xml) |
| Carga de los tres archivos anteriores, comprobación específica | 3/3 | [CheckpointAfterFinal.xml](Verification/Hito5A/CheckpointAfterFinal.xml) |
| Igualdad de geometría, materiales, registros y huecos de ventanas | 5/5 | [ArtFinal.xml](Verification/Hito5A/ArtFinal.xml) |
| Hashes, metadatos, poses, componentes y archivos del proyecto | Correcto | [Audit.json](Verification/Hito5A/Audit.json) |

Las suites repetidas son comprobaciones adicionales de los mismos casos; no representan más casos únicos. Las 45 pruebas de Play Mode incluyen 3 visuales, 3 de compatibilidad anterior, 9 de checkpoints y 30 de pausa. Las capturas y las interacciones se ejecutaron en Play Mode desde la escena inicial de SinRastro, con perfiles temporales y llamadas a las APIs reales de juego. No equivalen a una partida humana completa ni a una nueva compilación Windows. No se ejecutó un build en esta entrega.

## Capturas de la entrega

Son renders reales de Play Mode a 1600 × 900. «Vista de juego» conserva el FOV del jugador; «detalle» usa FOV de 40° solo para inspeccionar la etiqueta. Esa ampliación no modifica la cámara de juego. Se oculta el HUD en capturas artísticas y el aviso de cursor liberado del modo batch; las de R conservan el HUD.

| Contrato | De pie, vista de juego | De pie, detalle | Tirada, vista de juego | Tirada, detalle | R |
|---|---|---|---|---|---|
| Departamento | [Captura](Verification/Hito5A/contrato-01_01_DesveladaDePie.png) | [Detalle](Verification/Hito5A/contrato-01_02_DesveladaDetalle.png) | [Captura](Verification/Hito5A/contrato-01_03_DesveladaTirada.png) | [Detalle](Verification/Hito5A/contrato-01_05_DesveladaTiradaDetalle.png) | [Resaltada](Verification/Hito5A/contrato-01_04_DesveladaResaltada.png) |
| Quinta | [Captura](Verification/Hito5A/contrato-02_01_DesveladaDePie.png) | [Detalle](Verification/Hito5A/contrato-02_02_DesveladaDetalle.png) | [Captura](Verification/Hito5A/contrato-02_03_DesveladaTirada.png) | [Detalle](Verification/Hito5A/contrato-02_05_DesveladaTiradaDetalle.png) | [Resaltada](Verification/Hito5A/contrato-02_04_DesveladaResaltada.png) |
| Salón | [Captura](Verification/Hito5A/contrato-03_01_DesveladaDePie.png) | [Detalle](Verification/Hito5A/contrato-03_02_DesveladaDetalle.png) | [Captura](Verification/Hito5A/contrato-03_03_DesveladaTirada.png) | [Detalle](Verification/Hito5A/contrato-03_05_DesveladaTiradaDetalle.png) | [Resaltada](Verification/Hito5A/contrato-03_04_DesveladaResaltada.png) |

- [Sala desde el suelo](Verification/Hito5A/Exterior_01_VentanaSala.png).
- [Calle desde el sofá](Verification/Hito5A/Exterior_02_DesdeSofa.png).
- [Ventana de cocina](Verification/Hito5A/Exterior_03_VentanaCocina.png).
- [Vista desde la entrada](Verification/Hito5A/Exterior_04_DesdeAcceso.png).
- [Patio desde la cubierta de cocina](Verification/Hito5A/Exterior_05_DesdeCubierta.png).

## Archivos de esta entrega

El inventario exacto, con todos los metadatos nuevos, está en `Verification/Hito5A/Audit.json`. La comparación toma el estado al comenzar esta tarea, conservando el trabajo previo del usuario.

**Existentes modificados:** las tres escenas oficiales de la tabla y `AGENTS.md`, para registrar la autorización acotada de Hito 5A. No se cambia ningún C# de juego existente.

**Nuevos de Editor:** `Assets/_Project/Editor/ApartmentExteriorBuilder.cs`, `ApartmentExteriorInstaller.cs`, `LaDesveladaAssets.cs`, `LaDesveladaInstaller.cs` y `LaDesveladaSurfaceFinish.cs`.

**Nuevos prefabs:** `Assets/_Project/Prefabs/Environment/ColoniaDepartamento.prefab` y `Assets/_Project/Prefabs/Party/LaDesvelada_Visual.prefab`.

**Nuevos recursos generados:** `Assets/_Project/Art/Environment/Departamento/` contiene las dos mallas de pared y el material de ventana; `Assets/_Project/Art/LaDesvelada/` contiene la malla compartida con dos submallas, los dos materiales y el mapa PBR derivado. Se añaden los .meta de carpetas y recursos nuevos, incluidos los archivos aportados por el usuario. Los bytes del FBX, PNG y ZIP fuente no cambian.

**Nuevas pruebas:** `Assets/_Project/Tests/Editor/Hito5AArtTests.cs`, `Assets/_Project/Tests/PlayMode/Hito5ACompatibilityTests.cs` y `Hito5AVisualTests.cs`.

**Documentación:** este reporte, `AGENTS.md` y `Documentation/Verification/Hito5A/` con resultados, auditoría y veinte capturas finales.

Las herramientas se encuentran en `Aqui No Paso Nada > Hito 5A`. Detectan las integraciones existentes y las conservan sin duplicarlas. No hace falta ejecutarlas para jugar esta entrega. No reconstruir las escenas históricas para probarla. Ningún C# nuevo incluye comentarios.

## Cómo abrir y probar personalmente

1. En Unity, esperar a que termine la importación/compilación. Si la escena oficial estaba abierta al actualizarse desde disco, recargarla para ver la versión actual, conservando antes cualquier cambio propio sin guardar. No hace falta cerrar Unity Hub.
2. Abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity` y pulsar Play. Entrar al departamento desde Contratos. Usar la partida existente mediante Continuar; no crear una nueva partida personal solo para probar compatibilidad.
3. Revisar la botella de la mesa de sala y las tiradas del departamento. Comparar la altura con vasos y muebles, observar la etiqueta desde ambos lados y comprobar apoyo en suelo/mesa. Seleccionar la bolsa con 1, pulsar R y recoger una con E: debe desaparecer completa y sumar una sola vez.
4. Mirar por la ventana detrás del sofá y por la de cocina. Acercarse y, si se desea, saltar sobre los apoyos existentes para observar calle y patio. Comprobar profundidad, vegetación y ausencia de bordes visibles, así como lectura de manchas y destinos dentro del departamento.
5. Dejar una mancha a medias y colocar un mueble. Pulsar Escape, Guardar y volver a SinRastro; Continuar misión. Comprobar el patrón real de suciedad, el mueble y las botellas recogidas/pendientes, además de los contadores.
6. Entrar a quinta y salón cuando estén desbloqueados. Revisar sus botellas nuevas junto a las mesas y en el suelo; probar R y E. Confirmar que las compras y el saldo conservan el comportamiento aprobado.

El siguiente paso es la validación personal de reconocimiento, escala y aspecto del vidrio bajo las tres luces, y de las vistas exteriores al moverse libremente. El rediseño de SinRastro, sombra, animaciones y audio quedan para sus propias etapas.
