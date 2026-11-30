# Corrección de utilería de fiesta

Revisión terminada el 22 de noviembre de 2026 sobre Unity 6000.6.0f1, URP 17.6.0 e Input System 1.20.0.

## Cambios

| Modelo compartido | Antes | Ahora |
|---|---:|---:|
| Bolsa de Doritos | 0.25 m de altura, algunas de pie y en el piso | 0.45 m de largo, todas acostadas sobre mesas |
| Lata Meshy | 0.20 m de altura | 0.30 m de altura de pie, +50 % |
| Caguama La Desvelada | 0.45 m de altura | 0.65 m de altura de pie, aproximadamente +44 % |

Se conservaron las mallas, las texturas, las etiquetas y los GUID de los tres prefabs. Los nuevos tamaños se aplicaron a las 34 latas y 19 caguamas de campaña, incluidas las poses acostadas. El apoyo se recalculó desde los vértices del modelo. Los colliders de los objetivos se ajustaron a su representación visible, sin ampliar el alcance de E.

Las nueve bolsas conservan sus raíces e identificadores anteriores: tres por contrato. Su representación se colocó acostada en zonas libres de mesas, sin invadir otros residuos o extras. En el departamento se usan la mesa de centro y el comedor; en quinta, las mesas plegables y de terraza; en salón, mesas redondas de banquete. Algunas bolsas pueden cubrir suciedad: recogerlas permite limpiar la superficie que ocultaban.

La posición histórica de las raíces no se movió. Se añadió una referencia de representación `interactionAnchor` a las bolsas para que la recogida en cadena y la distancia de resaltado usen el lugar visible del paquete. Los demás objetivos conservan el comportamiento anterior cuando esta referencia está vacía. El collider original se centra sobre la bolsa; E no apunta al antiguo lugar del piso. El guardado sigue identificando el mismo grupo y oculta todo al restaurar su estado recogido.

Se retiraron de las escenas jugables el papel picado y sus cordones, el inflable rosa, los árboles de copas esféricas, los arbustos esféricos de la jardinera y los arreglos florales de primitivas. Se reconstruyeron los lotes afectados para que no quedaran copias visibles. Los colliders del inflable y de los árboles retirados están desactivados. Se conservan los recursos históricos y sus ubicaciones inactivas para preparar el reemplazo artístico. La iluminación, arquitectura, manteles, globos, sillas y el resto de las mecánicas permanecen.

Los dos mensajes de Toño en la definición oficial de quinta dejaron de mencionar el inflable retirado. No se modificaron pagos, bonos, desbloqueos ni textos de la escena histórica.

## Mesas de XV

Se sustituyó la representación de los **80 grupos existentes de vajilla**. Se conservan los IDs, el registro del contador y el grupo completo de recogida.

- Plato modelado por perfil de revolución, con borde fino y cavidad.
- Vaso de plástico transparente con paredes, base e interior abierto, de pie o tumbado según el conjunto.
- Rebanada triangular con borde curvo y textura de capas de crema/bizcocho, en los 32 grupos que tenían pastel.

Las mallas y materiales se comparten mediante `Assets/_Project/Prefabs/Party/VajillaBanquete_Visual.prefab` y `PlatoPastelYVaso_Visual.prefab`. Los antiguos cilindros y cubos están apagados, incluidas sus sombras. Los materiales nuevos son URP/Lit; la vajilla no usa MeshCollider. Al recoger un grupo desaparecen plato, vaso y rebanada juntos.

Esta vajilla es una mejora de la malla procedural, no un nuevo modelo Meshy. Para igualar el detalle de los modelos aportados, se pueden sustituir sus hijos visuales con recursos específicos. Faltan modelos de árbol y centro floral: especificaciones en [ModelosPendientesRealismo.md](ModelosPendientesRealismo.md).

## Archivos principales

- Tres escenas oficiales: `Hito3_5_LaPedaDelViernes.unity`, `Hito4B_RevisionQuinta.unity`, `Hito4C_LosXVDeLaDestruccion.unity`.
- Prefabs existentes: `Prefabs/Colonia/Botanas.prefab`, `Prefabs/Party/LataModeloEspecial_Visual.prefab` y `Prefabs/Party/LaDesvelada_Visual.prefab`, manteniendo sus GUID.
- Dos prefabs nuevos de vajilla y recursos compartidos en `Assets/_Project/Art/FiestaRevision`.
- Editor: `PartyPropRevision*`, `PartyTablewareAssets`, tamaños de `LataMeshyAssets`, `LaDesveladaAssets` y `ColoniaAssetPipeline.Build`; integración en `ColoniaSceneInstaller`.
- Generadores `PartySetDressingBuilder`, `QuintaPartyBuilder`, `QuintaGeometry` y `XvGeometry` para no volver a crear las decoraciones retiradas.
- Runtime: posición de representación en `TrashPickup`, uso de esa posición en `TrashChainPickup` y `ObjectiveHighlightView`. No cambia el radio, máximo ni visibilidad exigida por la mejora.
- `LaCarnita_Quinta.asset`: únicamente introducción y mensaje de cierre.
- Pruebas nuevas y expectativas actualizadas de tamaño; las pruebas de acceso a manchas consideran la superficie visible y no exigen apuntar exactamente al centro del decal.

## Verificación

Las pruebas se ejecutaron en la copia aislada `Logs/Hito4CVerification`, con perfiles temporales. Los Assets de producción coinciden con los probados. No se cerró Unity ni se usó el perfil personal del jugador.

| Comprobación final | Resultado | Evidencia |
|---|---:|---|
| Tamaños, apoyo en mesas, colliders, vajilla, ausencia de decoraciones retiradas, conteos y acceso a la quinta | 34 pruebas de Editor | [EditorFinal2.xml](Verification/PropsRevision/EditorFinal2.xml) |
| Nueva integración y recogida en cadena | 2/2 Play Mode | Incluidas en [PlayFinal2.xml](Verification/PropsRevision/PlayFinal2.xml) |
| Checkpoints por contrato | 9/9 Play Mode | Mismo XML |
| Resaltado y estados reales | 4/4 Play Mode | Mismo XML |
| Todas las latas de campaña, E y ausencia guardada | 1/1 Play Mode | Mismo XML |
| Contacto de herramientas, pausa, máscara parcial y trapeador junto a mesas en los tres contratos | 6/6 Play Mode | Mismo XML |

La suite final de Play Mode pasó **22/22**. Los helpers de prueba ahora buscan una parte sucia visible usando el detector real y aproximaciones físicas dentro del alcance; no exigen limpiar un punto central que puede estar tapado por basura. La comprobación de latas admite buscar alrededor de mesas y sillas sin superar los 2.5 m de interacción. Se conservaron las aserciones de limpieza local, audio, pausa y guardado.

Se comprobó la carga de checkpoints creados antes del rediseño: misma huella, residuo recogido ausente, máscara parcial exacta y mueble colocado. Se probaron las bolsas en su lugar visible con E y R, el conteo único, la ausencia tras guardar/cargar, latas/caguamas grandes, recogida completa de vajilla y una confirmación por cadena de recogida. Se verificó que las copas de árboles no quedaran dentro de los lotes visibles.

Auditoría de los 1,504 archivos anteriores: [Audit.json](Verification/PropsRevision/Audit.json). GUID y fuentes FBX/texturas conservados; sin cambios en escenas históricas, poses y datos de objetivos, Packages, ProjectSettings, economía o recursos de herramientas. Todos los assets nuevos tienen .meta y el C# creado/modificado no contiene comentarios.

Galería: [Galeria.html](Verification/PropsRevision/Galeria.html). Capturas cercanas en los tres contratos, resaltado, latas/caguamas grandes, vista de quinta y vajilla. Los archivos con `GameView` son capturas directas a 1920 × 1080; los demás muestran cámara y Canvas reales de Play Mode. La valoración visual se realizó sobre estas imágenes, no mediante una partida humana completa.

## Cómo probar

1. Fuera de Play Mode, deja terminar la importación y vuelve a abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity`.
2. Entra a cada contrato desde SinRastro. Las bolsas están acostadas sobre las mesas. Revisa etiqueta y tamaño desde la distancia habitual de recogida.
3. Usa R, apunta al paquete sobre la mesa y pulsa E. Debe desaparecer todo el grupo y contar una vez. Guarda, vuelve a SinRastro y continúa: lo recogido debe seguir ausente.
4. Revisa las latas y caguamas de pie y acostadas. La mira debe detectar el modelo grande, sin necesitar apuntar al antiguo volumen pequeño.
5. En quinta comprueba que no se vea el inflable, el papel picado ni los árboles de bolas. No debe quedar una barrera invisible en sus ubicaciones.
6. En XV revisa los vasos abiertos/transparencia, el borde de los platos y las rebanadas. Recoge un conjunto: sus tres elementos desaparecen como un solo residuo.
7. Con la mejora de bolsa, prueba una recogida múltiple. Solo debe incluir grupos cercanos al lugar visible del paquete, dentro del alcance y visibles, con una sola confirmación.

Los tamaños compartidos pueden revisarse en los hijos de los tres prefabs indicados arriba. La herramienta `Aqui No Paso Nada > Arte > Actualizar utilería de fiesta` aplica los valores documentados y recalcula los apoyos/colliders; no es necesario ejecutarla para ver esta entrega, porque las escenas ya se guardaron actualizadas.

## Pendiente artístico

Hay que aportar un árbol de sombra y un arreglo floral con el acabado buscado para recuperar esos elementos. La valoración estética final y el rendimiento en el equipo de destino requieren una partida personal. No se generó una nueva compilación Windows ni se modificó el HUD o SinRastro.
