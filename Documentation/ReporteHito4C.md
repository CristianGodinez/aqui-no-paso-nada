# Hito 4C — Los XV de la destrucción

Entrega del 26 de octubre de 2026. **El usuario aprobó funcionalmente Hito 4C tras la corrección del piso. La revisión activa Hito 4C.5 añade caos y resaltado y requiere su propia prueba personal. Hito 5 no se inicia.** Consultar [el reporte de Hito 4C.5](C:/Proyectos/AquiNoPasoNada/Documentation/ReporteHito4C_5_CaosYResaltado.md).

Corrección posterior del suelo: eliminada la superficie de concreto coplanar bajo la loseta, también en el generador y la malla agrupada. Consultar [Corrección del piso](C:/Proyectos/AquiNoPasoNada/Documentation/CorreccionPisoHito4C.md) para pruebas y capturas actualizadas. Las capturas iniciales de esta entrega se conservan como evidencia histórica.

## Escenario y escala

La escena oficial nueva es `Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity`. El contrato 3 la carga desde SinRastro. El salón Las Bugambilias tiene una distribución independiente de la quinta y del departamento.

| Elemento | Dimensiones y disposición |
| --- | --- |
| Recinto principal | 32 × 27 m, 864 m²; altura libre aproximada de 6.16 m |
| Propiedad | Base continua de 43 × 39 m, con bardas y frente de estacionamiento |
| Jardín lateral | 8 × 24 m, con dos conexiones amplias al salón |
| Pista central | 8 × 8 m, piso y cenefa diferenciados |
| Escenario | 11 × 4.8 m, elevado 0.45 m |
| Acceso al escenario | Rampa de 3 m de ancho y 3 m de recorrido horizontal, unos 8.53°; escalones laterales de 0.15 m |
| Banquetes | Seis mesas redondas, unos 2.2 m de diámetro, tablero a 0.76 m |
| Silla de banquete | Collider de 0.56 × 1.04 × 0.58 m; asiento cercano a 0.48 m; escala 1 |
| Contexto exterior | Terreno de 400 × 400 m, calle, banquetas, vecinos, árboles, cielo y niebla |

Las seis zonas se leen mediante su mobiliario y arquitectura:

- **Recepción:** puertas dobles abiertas, marquesina, carteles con caballete, libro de invitados, mesa de regalos y arco de globos. Desde la entrada se ve el escenario al fondo.
- **Banquetes:** mesas con manteles modelados con caída y pliegues, sillas con funda blanca y moño rosa, centros florales, platos y vasos. Hay 42 sillas estáticas y seis transportables; las siluetas de destino ocupan los seis asientos reservados de las mesas.
- **Pista:** espacio central libre, confeti, derrames, bebidas, globos caídos, equipo de DJ y bocinas.
- **Escenario:** tarima baja accesible caminando, letras XV, Valentina, cortinas plegadas, pastel de tres pisos, flores y arco para fotografías.
- **Cocina y servicio:** acceso lateral, barra de pase, preparación, charolas, fregadero, grifo, refrigerador con puertas y manijas, sartén, cuchara, repisa y contenedor.
- **Jardín:** terraza social conectada al salón, mesas auxiliares, árboles, jardineras y pérgola con postes y luces.

El frente tiene estacionamiento marcado, dos coches estilizados, fachada identificada y acceso peatonal. La colonia simplificada da contexto sin ampliar el juego a un mundo abierto. La cámara ve hasta 130 m; la niebla termina a 110 m y el terreno queda más allá de ese alcance incluso desde los extremos jugables.

## Objetivos

| Zona | Residuos | Manchas |
| --- | ---: | ---: |
| Recepción | 6 | 2 |
| Banquetes | 14 | 5 |
| Pista | 8 | 4 |
| Escenario | 5 | 2 |
| Cocina | 6 | 3 |
| Jardín | 3 | 2 |
| Total | **42** | **18** |

Las manchas se dividen en nueve superficies para esponja y nueve suelos para trapeador. Mantienen las máscaras localizadas y el balance de herramientas existente. Una primera pasada corta no completa una mancha: sigue siendo necesario recorrer su superficie.

Los seis muebles son sillas de banquete con destinos individuales e identificadores `xv-silla-01` a `xv-silla-06`. Conservan transporte guiado, cancelación mediante E, colisión simple, siluetas y conteo único. No hay FurnitureStack ni otra tarea de apilar 24 sillas. La presentación al cargar usa multiplicador visual 0.78 y una pose configurada solamente en esta escena.

El confeti está agrupado con los ocho residuos de la pista. Desaparece al recoger esos residuos; no añade objetivos ni queda como suciedad decorativa después del 100 %. Las flores, platos y decoraciones que pertenecen al montaje del evento permanecen.

## Extras, economía y guardado

Los cinco objetos opcionales tienen geometría propia reconocible:

| Extra | Identificador | Ubicación |
| --- | --- | --- |
| Tiara de Valentina | tiara | Borde de la mesa de regalos |
| Zapato perdido | zapato | Junto a la mesa del pastel |
| USB del fotógrafo | usb-fotografo | Mesa del DJ |
| Micrófono del maestro de ceremonias | microfono | Mesa del DJ |
| Ramo extraviado | ramo | Mesa de recuerdos del jardín |

Marisol es la tía de Valentina y organizadora del evento. Necesita devolver el salón impecable antes de la inspección. La introducción y el mensaje al 50 % mantienen el humor mexicano; al terminar responde Marisol y se desbloquea el cierre persistente de Doña Chayo.

El pago del contrato 3 es **$1,600 + cinco extras de $100 = máximo $2,100**. Los extras no influyen en el progreso obligatorio 40/40/20. Hay que recuperarlos antes de completar todos los obligatorios. Repetir no paga de nuevo ni permite añadir extras al primer cobro.

`Contrato03.asset` configura Base Reward, Bonus Reward, Maximum Bonuses, requisito y escena. Se añadió `ContractDefinition.BonusReward`, con valor predeterminado 50 para mantener las partidas y contratos anteriores. En el contrato 3 vale 100; el cálculo, el HUD y las indicaciones de los extras leen ese dato. Los contratos 1 y 2 conservan sus $50 por extra.

No se cambió el esquema JSON: sigue en **versión 2**. Las partidas con el contrato 2 completado desbloquean el tercero al cargar, conservando dinero, compras, pagos y cobros pendientes. Las operaciones siguen confirmándose en memoria después de guardar correctamente. No se utilizaron perfiles reales del jugador en las pruebas.

## SinRastro y cierre

Se registra el contrato 3 después del de Toño. La nueva partida lo muestra bloqueado; completar el segundo lo habilita. Las listas de contratos y mensajes admiten desplazamiento para añadir contenido manteniendo la apariencia de SinRastro y el tamaño de sus fichas.

El flujo probado es SinRastro → contrato 3 → salón → resultados → cobrar → volver a SinRastro. Al regresar con los tres contratos terminados se abre Mi empresa, con **3/3**, reputación conseguida y felicitación de Doña Chayo. La sección Mensajes conserva los textos anteriores y añade el encargo y agradecimiento de Marisol y el cierre de campaña. Se conserva también la frase aprobada de «experto nacional» del mensaje posterior a Toño.

No se añadieron cinemáticas, personajes animados, una sede 3D ni otra campaña posterior al cierre.

## Recursos y arquitectura técnica

La silla de banquete usa un mesh original de funda y respaldo curvo, con moño y pequeños pies. El prefab reutilizable es `Assets/_Project/Prefabs/Furniture/SillaBanqueteXV.prefab`; cada instancia de objetivo añade su CarryableFurniture con referencias explícitas. No utiliza el FBX de plástico de Meshy.

Los manteles, cortinas y coches tienen mallas propias simplificadas. Los demás elementos combinan geometría integrada de Unity con materiales URP/Lit compartidos en `Assets/_Project/Materials/LosXV`. No se importaron recursos externos ni se modificaron los modelos originales del usuario.

La construcción se realiza en Editor. `EnvironmentMeshBaker` agrupa el entorno por material; el confeti se agrupa por residuo para retirarlo correctamente. No hay generación del salón durante Play Mode, nuevos managers de misión ni colliders de alta resolución para el mobiliario.

Se reutilizan FPS, Input System, CharacterController, PlayerShadow, interacción, herramientas, limpieza, transporte, contadores, progreso, tutorial, notificaciones, campaña, economía y guardado. No se modifican movimiento, saltar/agacharse, sensibilidad, balance de esponja ni trapeador.

## Archivos creados y modificados

Creados:

- `Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity` y su meta.
- `Assets/_Project/ScriptableObjects/Missions/LosXVDeLaDestruccion.asset` y `Campaign/Contrato03.asset`, con sus metas.
- `Assets/_Project/Prefabs/Furniture/SillaBanqueteXV.prefab` y su meta.
- `Assets/_Project/Art/LosXV/`: 41 assets de mesh, incluidos mobiliario, coches, cortina, entorno agrupado, grupos de confeti y base exterior sin solape, con sus metadatos.
- `Assets/_Project/Materials/LosXV/`: 12 materiales compartidos y sus metadatos.
- Herramientas `XvSceneGenerator.cs`, `XvCampaignBuilder.cs`, `XvWorldBuilder.cs`, `XvGeometry.cs`, `XvFurnitureAssets.cs` y `XvObjectivesBuilder.cs`, bajo `Assets/_Project/Editor`, con metas.
- `Assets/_Project/Scripts/UI/SinRastroContractList.cs`, con meta.
- Pruebas `ThirdContractEconomyTests.cs`, `XvSceneTests.cs` y `XvCampaignTests.cs`, en sus ensamblados separados y con metas.
- `Documentation/ReferenciaHito4C.md`, este reporte y evidencia `Documentation/Verification/Hito4C*`.

Modificados:

- `ContractDefinition.cs`, `CampaignProgress.cs`, `BonusObjectives.cs`, `BonusPickup.cs` y `CampaignMissionBridge.cs`: importe configurable de los extras y presentación correspondiente.
- `SinRastroApp.cs`: tercer contrato, requisito correcto, listas desplazables y cierre 3/3.
- `CampaignAssetsBuilder.cs`: catálogo nuevo compatible con el tercer contrato.
- `CatalogoSinRastro.asset`: referencia del contrato 3 y mensajes.
- `ProjectSettings/EditorBuildSettings.asset`: incorporación de la escena nueva.
- `SecondContractEconomyTests.cs`: actualiza la expectativa de un tercer contrato todavía inexistente y verifica su desbloqueo.
- `AGENTS.md`, `README.md` y `Documentation/PlanCampanaTresNiveles.md`: alcance, flujo e instrucciones vigentes.

Se conserva la escena del departamento, ambas escenas del patio/quinta, los FBX de Meshy, las 24 sillas y sus cuatro pilas, sus escalas, PlayerShadow, sus prefabs/materiales, Input System, Packages y configuraciones URP. No se creó un commit que declarara estable/aprobado el estado visual de Hito 4B.5, cuya aprobación espacial completa no constaba; se conservaron sus cambios y una comparación de hashes previa a esta entrega.

## Pruebas ejecutadas

Entorno: Unity 6000.6.0f1, URP 17.6.0, Input System 1.20.0; copia aislada en `Logs/Hito4CVerification`, perfiles temporales.

| Comprobación | Resultado |
| --- | --- |
| Edit Mode | **85 aprobadas, 0 fallidas** |
| Play Mode | **67 aprobadas, 0 fallidas, 1 omitida** |
| Objetivos y destinos | Accesibles por navegación de cápsula y rayos, antes y después de colocar las seis sillas |
| Recorrido FPS | Entrada desde estacionamiento al salón y subida por rampa sin saltar |
| Limpieza | Las 18 manchas se completan mediante barridos de la herramienta real; se comprueba que un toque corto no las completa |
| Misión | 42/42 residuos, 18/18 manchas, 6/6 muebles, cinco extras, pesos 40/40/20 y finalización única |
| Reinicio y cancelación | Restauran sillas, colliders, máscaras, confeti, extras y contadores |
| Economía | Base $1,600, pagos parciales por extras y máximo $2,100; duplicados y repetición rechazados |
| Compatibilidad | Guardados previos versiones 1 y 2; desbloqueo inmediato del tercero tras el segundo; compras y cobros pendientes conservados |
| Cierre | Cobro, regreso, pantalla 3/3, mensajes finales y lectura desde JSON tras recargar |
| Regresión | Niveles anteriores, limpieza, movilidad, las 24 sillas Meshy y cuatro pilas, economía, guardado y sombra |

La prueba omitida es la existente de Escape y captura física del cursor, que el modo batch no puede verificar. Debe comprobarse manualmente en Game.

Las 18 máscaras usan 128 × 128 texeles RGBA32: **1,179,648 bytes de texeles**, aproximadamente 1.125 MiB, sin contar estructuras auxiliares ni duplicados CPU/GPU. En 360 muestras de limpieza de esta ejecución, el coste medio del Tick medido fue **0.492 ms**, máximo **1.669 ms**. Las texturas se reutilizaron. Esta medición de la brocha en pruebas no equivale al tiempo completo de un fotograma.

La revisión visual fue en Play Mode con Direct3D 11. Se entró desde SinRastro con un perfil temporal, se revisaron las zonas desde posiciones de jugador y se generaron las capturas. La vista elevada es técnica y oculta temporalmente el techo solo para mostrar la distribución; el techo permanece en la escena entregada.

Las capturas de resultados preparan el estado final para documentarlo. La prueba principal de Play Mode verifica por separado la interacción mediante rayos, los barridos localizados y el transporte real. No se presenta esa revisión automatizada como una sesión manual del usuario.

Resultados detallados: `Hito4CEditMode.xml`, `Hito4CPlayMode.xml`, `Hito4CMasksPerformance.json`, `Hito4CVisualReview.json` y `Hito4CAudit.json`, en Documentation/Verification.

La auditoría final compara 667 archivos previos del proyecto: **10 archivos existentes modificados de forma intencional y 144 archivos de Assets nuevos**, incluidos metadatos. No hay archivos eliminados, escenas anteriores modificadas, metadatos existentes alterados, GUID duplicados, metadatos faltantes ni comentarios en el C# de esta entrega. La copia de verificación y los assets entregados coinciden. Las actualizaciones automáticas de perfiles/cachés URP realizadas por Unity al compilar en la copia aislada se descartaron y no se transfirieron al proyecto principal. Se conserva también el GUID con el que se creó la escena nueva en la carpeta de trabajo.

### Compilación de prueba para Windows

La compilación de esta ruta se actualizó después para incluir la corrección del piso y se volvió a ejecutar correctamente. La evidencia vigente del ejecutable es `FloorFixWindowsBuild.json` y `FloorFixWindowsSmoke.json`; las métricas y capturas `Hito4C*` descritas a continuación corresponden a la entrega anterior. La automatización de la nueva ejecución usa `Logs/FloorFixBuildSmoke/campaign.json`. Consultar el reporte de corrección enlazado al principio.

Se generó y ejecutó una **build Development para Windows de 64 bits con Mono**:

`C:/Proyectos/AquiNoPasoNada/Builds/Hito4C_Prueba/AquiNoPasoNada.exe`

Resultado de compilación: **Succeeded, 0 errores y 3 avisos de Unity**. El log incluye avisos de su rasterizador auxiliar de lightmaps. No se cambiaron los paquetes ni las configuraciones originales para resolverlos.

La prueba del ejecutable comenzó en SinRastro con un perfil sintético que ya había completado los contratos 1 y 2. Cargó el tercero, comprobó sus 42/18/6/5 objetivos, conservó la sombra, recuperó los extras, transportó las seis sillas y preparó el estado final de las manchas. Cobró $2,100 una sola vez, regresó a Mi empresa 3/3 y comprobó desde JSON saldo $3,100, ambas mejoras, pago único, mensaje final y guardado versión 2. Terminó con código 0.

Para comprobar los gráficos de forma independiente de la ventana oculta se renderizó explícitamente la cámara con Direct3D 11 hacia una RenderTexture de 1280 × 720, con lectura desde GPU. Las imágenes nativas del ejecutable se inspeccionaron y muestran correctamente el salón, los resultados y el cierre de campaña.

En la muestra estática de 300 fotogramas, después de 60 de calentamiento y con límite de 60 FPS, el bucle promedió **16.686 ms**, con P95 **16.672 ms** y máximo **18.851 ms**. El renderizado con lectura de GPU promedió **12.549 ms**, P95 **13.457 ms**. Es una prueba automatizada de esa vista, con captura y sincronización de GPU; no equivale a un recorrido humano completo ni garantiza el mismo rendimiento en otros equipos. La ejecución inicial en modo batch produjo capturas negras y se descartó como evidencia gráfica.

La build está instrumentada solo para esta prueba técnica y tiene nombre de producto independiente, `AquiNoPasoNada_Hito4C_Prueba`, para no compartir el perfil normal de Unity. La automatización utiliza únicamente `Logs/Hito4CBuildSmoke/campaign.json`. Abrirla sin el argumento de prueba utiliza su propio perfil local, no el guardado habitual del proyecto. El código de esa instrumentación está en la copia aislada y no se añadió al código de juego entregado.

No se considera una build final. El proyecto principal conserva su nombre de producto y configuraciones originales. Evidencia: `Hito4CWindowsBuild.json`, `Hito4CWindowsSmoke.json`, `Hito4C_WindowsResultados.png` y `Hito4C_WindowsCierre.png`.

## Capturas

Todas están bajo `Documentation/Verification`:

| Vista | Archivo |
| --- | --- |
| Contrato 3 en SinRastro | Hito4C_01_ContratoSinRastro.png |
| Entrada exterior | Hito4C_02_EntradaExterior.png |
| Fachada y estacionamiento | Hito4C_03_FachadaEstacionamiento.png |
| Banquetes | Hito4C_04_Banquetes.png |
| Pista | Hito4C_05_PistaBaile.png |
| Escenario | Hito4C_06_Escenario.png |
| Cocina | Hito4C_07_Cocina.png |
| Jardín | Hito4C_08_Jardin.png |
| Distribución elevada, techo oculto solo en captura | Hito4C_09_Distribucion.png |
| Transporte de silla de banquete | Hito4C_10_TransporteBanquete.png |
| Resultados y cobro | Hito4C_11_Resultados.png / Hito4C_12_Pago.png |
| Cierre 3/3 y felicitación de Doña Chayo | Hito4C_13_CierreSinRastro.png |
| Resultados del ejecutable Windows | Hito4C_WindowsResultados.png |
| Cierre 3/3 del ejecutable Windows | Hito4C_WindowsCierre.png |

![Distribución técnica del salón con techo oculto para esta captura](C:/Proyectos/AquiNoPasoNada/Documentation/Verification/Hito4C_09_Distribucion.png)

![Banquetes del salón](C:/Proyectos/AquiNoPasoNada/Documentation/Verification/Hito4C_04_Banquetes.png)

![Cierre de campaña en SinRastro](C:/Proyectos/AquiNoPasoNada/Documentation/Verification/Hito4C_13_CierreSinRastro.png)

## Cómo abrir y jugar en Unity

1. Detén Play y espera a que Unity termine de importar y compilar.
2. Abre `Assets/_Project/Scenes/Hito4A_SinRastro.unity` y pulsa Play.
3. Elige **Continuar**. No hace falta reiniciar la partida: si el contrato de Toño ya está completado, el de Marisol estará disponible.
4. En **Contratos**, usa la rueda del mouse o la barra lateral para bajar hasta **Los XV de la destrucción**, y pulsa **Aceptar y comenzar**. Si está bloqueado, completa antes el contrato 2.
5. En Game, conserva los controles: WASD, mouse, Shift, Espacio para saltar y Ctrl izquierdo para agacharse. E recoge residuos/extras o carga/cancela una silla; 1, 2 y 3 seleccionan bolsa, esponja y trapeador; clic limpia; Tab muestra objetivos; Escape libera el cursor.
6. Recorre las seis zonas, retira los 42 residuos y limpia las 18 manchas. Desplaza la herramienta por cada superficie. Lleva las seis sillas a las siluetas correspondientes; se colocan al cumplir distancia y espacio libre.
7. Recupera los cinco extras antes del 100 %. No son necesarios para terminar, pero incrementan el pago hasta $2,100.
8. En resultados, pulsa **Cobrar recompensa** y después **Volver a SinRastro**. Deben aparecer 3/3 y el cierre de Doña Chayo. Puedes revisar Mensajes, comprar o repetir sin otra recompensa.
9. Detén Play, vuelve a entrar por SinRastro y comprueba saldo, compras y contrato 3 completado. Reiniciar una misión restaura sus objetivos sin reiniciar la empresa.

Para revisar solo la geometría, abre directamente `Hito4C_LosXVDeLaDestruccion.unity` o usa **Aqui No Paso Nada > Hito 4C > Crear o abrir Los XV de la destrucción**. El generador abre la escena existente y no la sobrescribe. Entrar directamente no activa el cobro de campaña ni sus extras: para ese flujo, empezar por SinRastro.

Para repetir la validación automática, abrir **Window > General > Test Runner** y ejecutar EditMode y PlayMode. Las clases nuevas son XvSceneTests, ThirdContractEconomyTests y XvCampaignTests. No usar el perfil real para pruebas programáticas.

## Pendientes y límites de la entrega

- Falta la prueba personal de escala, circulación, aspecto e interacciones por parte del usuario. Tampoco se ha medido todavía la duración de una partida humana completa.
- Materiales, flores, globos, cortinas, coches y silla con funda son arte intermedio estilizado. Texturas, desgaste, detalles y materiales finales corresponden a Hito 5.
- La iluminación prioriza legibilidad. El techo no proyecta sombra para mantener visible el interior, con luz ambiental y lámparas de apoyo; la iluminación física/horneada definitiva queda pendiente.
- Se conserva la sombra provisional y la presentación existente de herramientas. Manos y animaciones finales, sonido de fiesta, efectos, presentación final de SinRastro y pantalla de cierre se reservan para Hito 5.
- La validación automatizada no sustituye la prueba de Escape/clic, preferencias de cámara, comodidad ni rendimiento en otros equipos.

Siguiente paso recomendado: jugar el contrato 3 desde el guardado existente, revisar las seis zonas y confirmar escala, lectura del mobiliario, facilidad de limpieza, transporte y cierre de campaña antes de aprobar Hito 4C.
