# Corrección completa de sillas del nivel 2 · Hito 4B.5

**Ampliación posterior autorizada:** el usuario ajustó la escala a 1.4 y pidió más sillas y apilado. La entrega vigente contiene 24 sillas, con 20 en cuatro pilas de cinco y una presentación mayor al cargar. Consultar [ApiladoSillasNivel2.md](ApiladoSillasNivel2.md). Este documento conserva el registro de sustitución del modelo; sus cifras iniciales de cuatro objetivos y escala 1 son históricas.

Fecha: 26 de octubre de 2026.

## Resultado

La escena oficial **`Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity`**, cargada por `Contrato02.asset` desde SinRastro, contiene **cuatro objetivos de muebles válidos**, todos como instancias de **`SillaPlasticoMexicana_Transportable.prefab`**, con el FBX de Meshy aportado por el usuario. Las cuatro siluetas utilizan el mismo modelo.

**En la versión jugable del contrato 2 ya no aparece ninguna silla del modelo viejo:** se retiran tanto las representaciones procedurales anteriores como el apilado decorativo, la silla de azotea y sus triángulos incorporados a las mallas agrupadas. Las escenas históricas se conservan para comparación y no son la escena que carga el contrato 2.

## Causa del problema anterior

La sustitución anterior fue incompleta. Se revisaron los cuatro componentes CarryableFurniture y sus destinos, pero quedaron fuera las otras sillas del escenario:

1. Las cuatro transportables utilizaban el prefab procedural `SillaMonobloque.prefab`, cuyo aspecto fue rechazado por el usuario.
2. `QuintaPartyBuilder.cs` todavía creaba **cinco sillas apiladas decorativas** en el patio y **una silla decorativa en la azotea**, mediante `CarnitaGeometry.Chair`, construido con cubos.
3. Esas seis sillas ya estaban incorporadas a `GeneratedQuinta/PlasticoMarfil.asset` y `GeneratedQuinta/RojoFiesta.asset`. Sus renderers originales se habían desactivado al agruparlos. Borrar solamente los objetos originales no bastaba para retirar la geometría visible.
4. La primera herramienta solo buscaba objetivos transportables y sus pruebas no cubrían todas las sillas decorativas ni los lotes de geometría. El generador podía reintroducir las seis antiguas.

La inspección de la ventana que estaba en Play Mode mostró el apilado junto a la bocina. `Contrato02.asset` sí apuntaba a la quinta revisada; la causa observada no era una escena de campaña equivocada ni un duplicado del contador de muebles.

## Sustitución realizada

- Se importa **`Assets/_Project/Art/Models/Sillas/Meshy/Meshy_AI_White_Plastic_Patio_Chair_20261026_generate.fbx`**, conservando sus bytes. Es el archivo suministrado por el usuario; no se sustituye por geometría propia.
- Se configura su importación con índices **UInt32**, sin generación de colliders, animaciones ni materiales automáticos. Así se conserva su geometría en una sola malla y se evita la división anterior en cinco partes por índices de 16 bits.
- Se crean un prefab visual y un prefab transportable. El transportable contiene un CarryableFurniture, un BoxCollider y el modelo visual. Las siluetas instancian únicamente el visual, sin componentes de misión o colisión.
- Se convierten los cuatro objetos originales en instancias reales del prefab transportable, conservando los componentes, sus fileID, los identificadores `carnita-silla-1` a `carnita-silla-4`, enlaces al controlador, destinos y referencias del contador.
- Se eliminan las seis sillas decorativas antiguas y el collider invisible de su apilado. No se colocan modelos nuevos encima de los anteriores.
- Se reconstruyen los dos lotes afectados desde las superficies originales restantes. Se eliminan **792 vértices y 396 triángulos por material**, **1,584 vértices y 792 triángulos en total**, correspondientes a las seis sillas cúbicas antiguas. Los assets conservan sus GUID.
- La escena ya no depende de `SillaMonobloque.prefab` ni de `Art/Furniture/SillaMonobloque.asset`. Esos recursos quedan como históricos, sin uso visual en el contrato 2.

## Dimensiones, orientación y material

| Parámetro | Resultado |
| --- | --- |
| Ancho | 0.56 m |
| Altura total | 0.82 m |
| Profundidad | 0.55 m |
| Asiento | Aproximadamente 0.44 m; la superficie curva medida varía entre 0.43 y 0.45 m. |
| Escala del objetivo | 1, 1, 1; las conversiones de unidades se realizan dentro del prefab visual. |
| Frente | +Z local; se conservan las rotaciones de cada objetivo y destino. |
| Pivote | Base del modelo, centrado en X/Z. |
| Apoyo | Ajustado al piso visible de cada ubicación, con margen de 1 mm. |
| Material | `PlasticoMarfilMeshy.mat`, URP/Lit, marfil, metálico 0, suavidad 0.32. |
| Colisión | Un BoxCollider por silla, 0.56 × 0.82 × 0.55 m, centro Y = 0.41 m. |

La versión final del FBX suministrada durante esta corrección contiene **4,123 vértices y 1,616 triángulos**. Se comparte entre instancias y conserva el modelo suministrado; no se hizo remallado ni simplificación por parte de esta implementación. El archivo cambió durante la revisión y las comprobaciones finales se repitieron sobre esa última versión de 54,556 bytes, identificada por su SHA-256 en la auditoría. El acabado definitivo corresponde al Hito 5. No se afirma una tasa de FPS de producción con esta comprobación.

La comprobación de espacio para colocar muebles conserva el volumen aprobado de 0.72 × 1.05 × 0.72 m. Tampoco cambian distancia de colocación, escala de presentación durante el transporte, reglas de E, bloqueos de herramientas/carrera o conteo único.

## Archivos creados y modificados

Nuevos recursos, con sus `.meta`:

- `Assets/_Project/Prefabs/Furniture/SillaPlasticoMexicana_Transportable.prefab`
- `Assets/_Project/Prefabs/Furniture/SillaPlasticoMexicana_Modelo.prefab`
- `Assets/_Project/Materials/Furniture/PlasticoMarfilMeshy.mat`
- `Assets/_Project/Editor/MeshyChairAssets.cs`
- `Assets/_Project/Editor/LevelTwoChairCorrection.cs`
- `Assets/_Project/Editor/ChairFloorPlacement.cs`
- Metadatos del FBX y las carpetas `Art/Models/Sillas/Meshy`.

Modificados:

- `Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity`: sustitución de los cuatro objetivos, siluetas y retirada de decoraciones antiguas.
- `Assets/_Project/Art/GeneratedQuinta/PlasticoMarfil.asset` y `RojoFiesta.asset`: retirada de las sillas incorporadas a los lotes.
- `Assets/_Project/Editor/QuintaPartyBuilder.cs`: deja de generar sillas decorativas antiguas.
- `Assets/_Project/Editor/QuintaRevisionGenerator.cs`: aplica la corrección de Meshy a las reconstrucciones.
- `Assets/_Project/Editor/EnvironmentMeshBaker.cs`: permite reconstruir los materiales afectados sin mezclar el lote de salida con sus entradas; excluye huellas invisibles y compara el resultado antes de reescribirlo.
- `Assets/_Project/Editor/MonoblocChairAssets.cs`: el menú anterior redirige a la corrección actual; no vuelve a crear el modelo rechazado.
- `Assets/_Project/Tests/Editor/MonoblocChairTests.cs`: valida el FBX real, prefab completo, dimensiones, asiento, pies, materiales, referencias, ausencia de modelos anteriores, lotes y repetición segura de la herramienta.
- `Assets/_Project/Tests/PlayMode/CarnitaCampaignTests.cs`: comprueba el origen Meshy de las cuatro sillas al entrar desde SinRastro y mantiene la prueba de transporte, E, colocación y misión.
- `AGENTS.md`, `README.md`, `Documentation/ReporteHito4B_5.md` y `Documentation/CorreccionSillasMonobloque.md`: modelo oficial y registro explícito de la corrección anterior descartada.

No se modifica código de juego, guardado, economía, mejoras, paquetes o configuración del proyecto. Se conservan los 28 residuos, 12 manchas, 4 muebles, 5 extras, $850 base, bonos de $50, guardado versión 2 y las escenas anteriores.

## Generación y prevención de regresiones

El menú **Aqui No Paso Nada > Hito 4B.5 > Corregir todas las sillas del contrato 2 con Meshy** lee la ruta del contrato 2 y valida que sea la quinta oficial. Respeta escenas abiertas con cambios pendientes de guardar, conserva los objetivos y aplica la corrección completa, incluidos los lotes. Una escena ya corregida no se reescribe. El menú de la corrección procedural anterior llama a esta misma implementación.

El prefab visual registra una huella SHA-256 del FBX en sus metadatos. Si se reemplaza el archivo, la herramienta recalcula la normalización desde el modelo recién importado, actualiza el prefab visual conservando su GUID y renueva las siluetas para evitar referencias a los renderers anteriores. No se usa una copia de la malla procedimental como alternativa.

Se ejecutó también una **reconstrucción completa real** en la copia aislada, usando `QuintaRevisionGenerator`: creó cuatro instancias del prefab Meshy, cero sillas decorativas antiguas y ninguna dependencia del prefab rechazado. Después se restauró la copia de la escena ya probada. No se reconstruyó ni sobrescribió ninguna escena histórica del proyecto principal.

## Pruebas ejecutadas realmente

Unity **6000.6.0f1**, URP **17.6.0**, Input System **1.20.0**. Pruebas en `Temp/Hito2Verification`, con los archivos entregados sincronizados y perfiles temporales. No se utiliza el perfil real del jugador.

- **Edit Mode: 74 aprobadas, 0 fallidas.** Incluye seis pruebas específicas de Meshy y las regresiones anteriores, acceso por zonas y conservación de objetivos.
- **Play Mode: 54 aprobadas, 0 fallidas, 1 omitida de 55.** La omitida es la prueba existente de captura física del cursor en batch; Escape y clic deben comprobarse manualmente en Game.
- Entrada al contrato 2 desde los botones de SinRastro, con ruta tomada del catálogo. Cada entrada comprueba cuatro sillas, malla del FBX suministrado, un BoxCollider por silla y ausencia de las antiguas.
- Transporte de las cuatro, cancelación mediante E del Input System, recuperación de posiciones/colliders, siluetas, bloqueo de herramientas y carrera, rechazo de destinos ocupados, colocación y conteo único hasta **4/4**.
- Contrato completo: 28 residuos, 12 manchas, 4 muebles y 5 extras; validación de pagos únicos, repetición, compras, cobros pendientes y recarga de guardado. La prueba de limpieza utiliza el interactor y barridos de herramientas.
- Revisión adicional en **Play Mode con D3D11**, entrando desde SinRastro y capturando la escena en ejecución: cuatro sillas nuevas, patio sin apilado, azotea sin silla antigua, transporte, silueta, HUD 4/4, resultados y empresa. Se completó y cobró el contrato por **$1,100**; tras recargar el perfil temporal se conservaron **$1,350** de saldo, el contrato completado y la esponja reforzada, partiendo de $250 después de preparar el contrato 1 y comprar la mejora.
- Auditoría de GUID y hashes: las cuatro componentes originales mantienen sus fileID; no se regeneran metadatos existentes ni se alteran escenas históricas. Sin metadatos faltantes, GUID duplicados o comentarios en C# nuevo/modificado. La comparación de los archivos bajo Assets, Packages y ProjectSettings confirma que la copia de prueba coincide con la entrega.

La revisión de D3D11 es automatizada: se preparó un perfil temporal, se posicionó la cámara para inspección y se invocaron las interacciones del juego. Los resultados visuales se prepararon completando los demás objetivos mediante sus APIs; la suite de Play Mode comprueba además los barridos reales de limpieza. No se presenta como una sesión humana completa caminando con WASD ni como aprobación estética del usuario. No se generó una compilación Windows.

El control de la ventana principal de Unity se detuvo por Escape físico del usuario y no se volvió a usar. Las comprobaciones finales continuaron en la copia aislada. Por ello, una sesión de Play o escena que hubiera quedado abierta en la ventana principal debe cerrarse y abrirse de nuevo para cargar los archivos entregados.

Evidencia:

- [Resultados Edit Mode](Verification/ChairMeshyEditMode.xml), [Play Mode](Verification/ChairMeshyPlayMode.xml).
- [Revisión de Play Mode y persistencia](Verification/ChairMeshyPlayReview.json), [reconstrucción del generador](Verification/ChairMeshyRebuild.json), [auditoría](Verification/ChairMeshyAudit.json).
- [SinRastro](Verification/ChairMeshy_01_SinRastro.png).
- [Silla 1](Verification/ChairMeshy_02_Silla1.png), [silla 2](Verification/ChairMeshy_03_Silla2.png), [silla 3](Verification/ChairMeshy_04_Silla3.png), [silla 4](Verification/ChairMeshy_05_Silla4.png).
- [Patio sin apilado antiguo](Verification/ChairMeshy_06_PatioSinApiladas.png), [azotea sin silla antigua](Verification/ChairMeshy_07_AzoteaSinSillaVieja.png).
- [Transporte](Verification/ChairMeshy_08_Transporte.png), [silueta](Verification/ChairMeshy_09_Silueta.png), [muebles 4/4](Verification/ChairMeshy_10_Muebles4de4.png).
- [Contrato completado](Verification/ChairMeshy_11_ContratoCompleto.png), [empresa y saldo](Verification/ChairMeshy_12_Empresa.png).

## Cómo comprobar la entrega en tu Unity

1. Sal de **Play Mode**. Espera a que finalicen la importación y compilación. Si Unity avisa que la escena cambió en disco, carga la versión actualizada; conserva por separado cualquier cambio personal no guardado.
2. Vuelve a abrir desde Project **`Assets/_Project/Scenes/Hito4A_SinRastro.unity`**. Pulsa Play, **Continuar partida** y abre el contrato de **Toño / La carnita se salió de control**. No hace falta reiniciar tu guardado.
3. Debe cargar `Hito4B_RevisionQuinta`. Revisa las cuatro sillas: todas deben mostrar el modelo Meshy de plástico marfil. Ya no debe existir el apilado junto a la bocina ni la silla decorativa antigua en la azotea.
4. Apunta a cada silla y usa **E** para cargarla; comprueba la silueta con el mismo modelo. Pulsa E para cancelar una vez y comprueba la restauración. Vuelve a cargarla y camina a su destino libre.
5. Coloca las cuatro y comprueba **Muebles acomodados 4/4**. Termina residuos y manchas: debe aparecer el resultado del contrato. Una repetición conserva la regla aprobada de no pagar dos veces.
6. Sal del juego y vuelve a entrar para comprobar el progreso y las compras de tu partida. Para revisar objetos en Editor, el prefab reutilizable está en `Assets/_Project/Prefabs/Furniture/SillaPlasticoMexicana_Transportable.prefab`.

Siguiente paso: validar personalmente el aspecto y la escala del modelo aprobado dentro de la quinta. Esta entrega permanece en Hito 4B.5; no inicia Hito 4C ni Hito 5.
