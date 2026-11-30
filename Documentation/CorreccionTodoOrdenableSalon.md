# Hito 4C.5 — Todo el desorden del salón se puede resolver

27 de octubre de 2026. Corrección solicitada tras probar el indicador de tareas restantes. El alcance es el salón oficial del contrato 3; los niveles 1 y 2 conservan sus escenas y mecánicas. No se inicia Hito 5.

## Comportamiento

El contrato ya no contiene sillas desordenadas, vajilla usada, cajas, bolsas, listones arrancados o marcas de fiesta que sean únicamente decoración. Todo ese desorden participa en los objetivos obligatorios y en el resaltado R. Se conservan las mesas, flores, equipo, muebles fijos y adornos que están correctamente colocados.

| Categoría | Objetivos actuales | Acción |
| --- | --- | --- |
| Residuos y vajilla | 143 grupos | Bolsa y E |
| Manchas | 19: diez de esponja y nueve de trapeador | Limpiar recorriendo la superficie |
| Sillas | 88 | E para cargar, transporte guiado y colocación en su silueta |
| Extras | Cinco opcionales | E; bonos existentes de $100 |

Los 143 grupos incluyen los 42 residuos originales y sus restos vinculados, 32 grupos de plato/vaso/pastel de las mesas nuevas, 48 grupos de vajilla/vaso de las mesas originales, cinco conjuntos de cajas y bolsas, catorce listones y dos carteles improvisados. Cada grupo se recoge con una interacción y retira sus piezas juntas.

Las seis sillas originales conservan sus identificadores, posiciones iniciales y destinos. Las otras 82 reciben identificadores `xv-silla-07` a `xv-silla-88`. Las sillas de las mesas tienen posiciones ordenadas alrededor de ellas; las ocho caídas se llevan a una fila de almacenamiento al fondo del jardín. No se añade una nueva mecánica de apilado. Actualización de transporte: E en el destino coloca la silla de pie; E fuera del destino la suelta con físicas cerca del jugador. La silueta se ve a través de obstáculos. Consulta [colocación manual y físicas](C:/Proyectos/AquiNoPasoNada/Documentation/ColocacionManualYFisicaMuebles.md); las comprobaciones históricas de cancelación de este reporte corresponden a la versión anterior.

El hollín de cocina se convirtió en una mancha de esponja. Los carteles improvisados se retiran con E. Se elimina la anterior distinción de «daño permanente» que dejaba suciedad sin resolver. El HUD calcula los nuevos totales desde los contadores reales. La misión solo termina al recoger, limpiar y acomodar todo lo obligatorio.

La economía se conserva: base $1,600, máximo $2,100 con los cinco extras, pago único y JSON versión 2. Una partida que ya cobró el contrato sigue siendo una repetición sin pago adicional. No hace falta reiniciar el guardado.

## Correcciones técnicas

El problema anterior tenía dos partes: los props no tenían componentes de objetivo y su geometría estaba incluida en las mallas estáticas agrupadas. Se separaron todos los objetos que deben moverse o desaparecer y se reconstruyó el entorno estático sin ellos. Así no queda una copia visible cuando se carga una silla o se recoge basura.

Las 82 sillas promovidas usan el prefab reutilizable `SillaBanqueteXV_Acomodable.prefab`, con la misma geometría y dimensiones del modelo de banquete aprobado, un BoxCollider y tres renderers agrupados por material. Reutiliza el cuerpo original y combina los pies y el moño en dos meshes compartidos para reducir el coste de tantas sillas móviles. Las seis instancias originales conservan su prefab.

Las mesas redondas tenían un collider cuadrado que invadía las posiciones diagonales de las sillas. Cada mesa utiliza ahora tres BoxCollider simples que aproximan mejor su planta. Se conserva el collider original como caja central y se añaden dos cajas cruzadas. La cuarta mesa adicional se alejó un metro de la tarima para dejar libres sus ocho asientos. No se cambió el controlador de transporte ni se desactivaron sus comprobaciones de obstáculos.

El generador y el menú de Hito 4C.5 aplican la misma conversión. La operación es idempotente: no duplica objetivos ni reescribe una escena que ya está corregida. Respeta escenas con cambios sin guardar. El piso mantiene la malla exterior sin solape y todos los assets existentes conservan sus GUID.

## Archivos

- Nuevos: `Assets/_Project/Editor/XvCompleteCleanupBuilder.cs` y `XvOrderableChairAssets.cs`, con sus `.meta`.
- Nuevo prefab: `Assets/_Project/Prefabs/Furniture/SillaBanqueteXV_Acomodable.prefab`, con `.meta`.
- Nuevos meshes compartidos de pies y moño: `Assets/_Project/Art/LosXV/SillaAcomodable/`, con metadatos de archivos y carpeta.
- Modificados: `XvSceneGenerator.cs`, `XvChaosDressing.cs` y `XvCampaignBuilder.cs` para mantener coherentes las reconstrucciones y la descripción del contrato.
- Escena modificada: `Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity`, mismo GUID `52b7873f16aa4574b820aeb1cba99139`.
- Actualizadas las mallas estáticas afectadas bajo `Assets/_Project/Art/LosXV/EntornoAgrupado/` y el texto de `ScriptableObjects/Campaign/Contrato03.asset`.
- Actualizadas las pruebas `XvSceneTests.cs`, `XvChaosTests.cs`, `XvCampaignTests.cs` y `ObjectiveHighlightPlayTests.cs` con los nuevos totales, acceso real, destinos, ausencia de copias estáticas y comprobación de que no queda desorden al terminar.
- Actualizados `AGENTS.md`, `README.md`, `PlanCampanaTresNiveles.md` y la referencia histórica de `ReporteHito4C_5_CaosYResaltado.md`.

No se modifica código de juego, guardado, economía, mejoras, entrada, sombra, paquetes ni configuración URP. No se añaden comentarios C#.

## Comprobaciones

Se utilizan Unity 6000.6.0f1, URP 17.6.0 e Input System 1.20.0. Las pruebas se ejecutan en una copia aislada bajo Logs, con perfiles temporales. No se usa el perfil habitual del jugador.

Resultados finales:

- **97 pruebas EditMode aprobadas**, sin fallos. Verifican los nuevos totales, identificadores y referencias, el acceso a todos los objetivos antes y después de colocar muebles, la ausencia de copias de sillas en las mallas estáticas, destinos sin obstáculos fijos ni otras sillas pendientes, apoyo de las ocho caídas e idempotencia del generador. Se conservan las pruebas del piso sin solape y de economía.
- **71 pruebas PlayMode aprobadas, una omitida y cero fallos**. La omitida requiere captura real del cursor con Escape/clic y se mantiene para validación manual. La prueba completa entra desde SinRastro, usa el interactor real para recoger los 143 grupos y tomar las 88 sillas, coloca las 88, recorre las 19 superficies con la herramienta y comprueba finalización, pago único, retorno a 3/3 y recarga del JSON. Se comprueba que todas las sillas quedan de pie y que desaparecen cajas, bolsas, listones, vasos y platos usados. También se validan cancelación, reinicio, R y los dos niveles anteriores.
- **Nueve capturas de Play Mode revisadas con Direct3D11**, incluido R en los tres niveles: el salón registra 255 objetivos incluyendo extras; los otros dos conservan sus 28 y 69, respectivamente.
- **Build Windows Development de 64 bits generada y ejecutada**: Succeeded, cero errores y tres avisos de Unity. La prueba renderiza R, carga/cancela una silla caída, retira los 143 grupos, coloca las 88 sillas, prepara la limpieza completa, cobra $2,100 y verifica saldo $3,100 desde un perfil sintético que empezó con $1,000. Conserva ambas mejoras, JSON versión 2, pago único y cierre 3/3. Terminó con código 0. La preparación de manchas en el ejecutable utiliza una herramienta de prueba; la limpieza localizada se comprueba en PlayMode.
- **Auditoría aprobada:** quince archivos existentes de Assets modificados y once nuevos incluyendo metadatos. Ningún archivo eliminado, metadato existente modificado, GUID duplicado, metadato faltante, comentario C# o diferencia entre los archivos finales y la copia verificada. No cambiaron las escenas anteriores ni los sistemas aprobados.

Evidencia en `Documentation/Verification/TodoOrdenable/`: `EditMode.xml`, `PlayMode.xml`, `Gameplay.xml`, `VisualReview.json`, `WindowsBuild.json`, `WindowsSmoke.json`, `Hito4CMasksPerformance.json` y `Audit.json`.

La muestra estática del ejecutable a 1280 × 720, con límite de 60 FPS y lectura de GPU, registró media de **16.672 ms** y P95 de **16.674 ms** sin R sobre 300 fotogramas; con R activo, **17.786 ms** y P95 de **17.829 ms** sobre 100 fotogramas. Incluye render explícito y sincronización de GPU, y no garantiza el rendimiento de un recorrido humano completo. Las máscaras siguen reutilizándose; no se generan máscaras nuevas para resaltar.

El ejecutable de verificación es `C:/Proyectos/AquiNoPasoNada/Builds/TodoOrdenable_Prueba/AquiNoPasoNada.exe`. Usa un nombre de producto y perfil independientes; la automatización usó solo `Logs/TodoOrdenableBuildSmoke/campaign.json`. Para continuar tu partida habitual, utiliza Unity desde SinRastro. Las herramientas temporales de captura y build permanecen en la copia bajo Logs, fuera del código de juego entregado.

![Silla antes caída durante el transporte](C:/Proyectos/AquiNoPasoNada/Documentation/Verification/TodoOrdenable/WindowsSillaCaidaEnMano.png)

![Rincón después de retirar cajas y acomodar la silla](C:/Proyectos/AquiNoPasoNada/Documentation/Verification/TodoOrdenable/WindowsRinconLimpio.png)

![Salón al completar la limpieza](C:/Proyectos/AquiNoPasoNada/Documentation/Verification/TodoOrdenable/WindowsSalonOrdenado.png)

También se capturó la fila de ocho sillas almacenadas en `WindowsFilaSillasOrdenadas.png`. Las partículas verdes de las tomas inmediatamente posteriores a la colocación son el feedback temporal ya existente; no son objetos pendientes.

## Cómo probarlo

1. Detén Play Mode y espera a que Unity importe y compile los cambios.
2. Abre `Assets/_Project/Scenes/Hito4A_SinRastro.unity`, pulsa Play y continúa tu partida.
3. Acepta o repite el contrato de Marisol. Debe mostrar 143 recogibles, 19 manchas y 88 muebles. Los extras siguen siendo cinco.
4. Pulsa R junto a las sillas caídas y las cajas de la captura: ahora deben resaltarse en naranja y amarillo, respectivamente.
5. Con la bolsa, recoge con E una pila de cajas y bolsas, un grupo de vajilla y un listón. Deben desaparecer y aumentar el contador.
6. Carga una silla caída con E: debe presentarse de pie al transportarla y mostrar su destino. Fuera del destino, pulsa E para soltarla con físicas y vuelve a recogerla. Llévala a la zona de almacenamiento del jardín y pulsa E cuando el HUD permita colocar; debe quedar de pie y contarse una sola vez.
7. Acomoda las sillas de las diez mesas. Los asientos diagonales deben aceptar la colocación sin atravesar la mesa. Limpia también el hollín con la esponja.
8. Completa todo y revisa que no queden sillas tiradas, basura, vajilla usada ni manchas. Cobra si es la primera finalización y vuelve a SinRastro; comprueba el guardado y 3/3. Si ya habías cobrado, no debe entregarse otro pago.

El editor dispone de **Aqui No Paso Nada → Hito 4C.5 → Convertir todo el desorden en objetivos** para reaplicar la conversión expresamente. La escena entregada ya está preparada.

La validación personal del aspecto, ritmo y comodidad del recorrido sigue correspondiendo al usuario. Hito 5 queda pendiente.
