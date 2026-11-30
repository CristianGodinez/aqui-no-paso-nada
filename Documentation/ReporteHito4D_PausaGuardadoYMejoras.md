# Hito 4D — Pausa, guardado de misiones y mejoras

Entrega implementada para validación personal, 28 de octubre de 2026. No inicia el Hito 5 ni da por aprobado el Hito 4D. Unity 6000.6.0f1, URP 17.6.0, Input System 1.20.0.

## Experiencia implementada

Escape abre SinRastro en cualquiera de los tres contratos. Se congelan tiempo de juego, físicas, limpieza, movimiento, cámara y el reloj de R; la interfaz conserva sus transiciones y el cursor. Se puede continuar, consultar contratos/mensajes/empresa, comprar mejoras, ajustar opciones, guardar, reiniciar mediante confirmación, guardar y volver o guardar y salir. El menú conserva el mueble cargado y consume la entrada al continuar para evitar acciones involuntarias.

El centro inicial y el menú de misión usan `SinRastroShell`, `SinRastroApp` y la misma `CampaignSession`. Solo cambia la presentación de acciones. La Tiendita siempre es consultable; las tarjetas muestran nivel, beneficio actual/siguiente, precio y disponibilidad. Elegir abre la comparación; cancelar conserva saldo y equipo. Solo confirmar llama a la operación económica, que comprueba requisitos, saldo, compra previa y precio antes de guardar. Los efectos y la presentación del HUD se actualizan por eventos sin reiniciar el nivel.

La empresa muestra reputación, niveles de equipo, mensajes, contratos e historial de cobros. Las opciones guardan sensibilidad, volumen general/efectos/música y pantalla completa de Windows. El audio provisional reutiliza el sonido de finalización disponible; la música tiene canal preparado y no se añade una banda sonora.

## Checkpoints y seguridad

La empresa mantiene JSON versión 2. Se añade un `profileId`; los perfiles anteriores usan `legacy`. Nueva partida crea otro identificador y conserva los archivos antiguos separados. Las compras antiguas `esponja-reforzada` y `trapeador-profesional` mantienen sus identificadores, GUID y efectos.

Cada contrato guarda un checkpoint versión 1 en `<archivo-empresa>-missions/<profileId>/<contrato>.json`. Incluye posición/orientación/cámara/agachado/herramienta, residuos recogidos, extras, todas las manchas y todos los muebles, estado de misión y resultados. Los importes y pagos permanecen en la empresa, separados de las repeticiones.

Las manchas guardan las densidades originales como bytes de `float`, comprimidos mediante Deflate y Base64. No se reconstruyen a partir de un porcentaje. Se validan tamaño, resolución, valores y progreso antes de cambiar el mundo; se reproduce el mismo patrón de suciedad y textura. La máscara no cambia materiales ni reglas de herramienta.

Los muebles guardan estado pendiente/cargado/soltado/colocado, pose, escala del suelo, destino, pose previa y velocidades/sueño del Rigidbody. Al restaurar se congela la inicialización, se aplican los estados sin emitir recogidas o colocaciones nuevas, se reconstruyen pilas y contadores, después se recupera el jugador y al final el mueble en mano. Se mantienen las escalas aprobadas y los huecos de las cuatro pilas.

Se añaden identificadores persistentes a los residuos de las tres escenas oficiales. Las cuatro botellas de prefab del nivel 1 requieren overrides en `PrefabInstance.m_Modifications`; añadir un campo a un componente stripped no produce el override de Unity. El instalador corrige esto y evita el fallo de IDs sin regenerar geometría ni decoración. La huella del checkpoint contempla escena, identificadores, poses originales y configuración de manchas/pilas. Una escena incompatible abre recuperación/reinicio protegido.

Los checkpoints y opciones usan sobre con SHA-256, archivo temporal, vaciado del stream, sustitución atómica y respaldo `.bak`; los dañados se conservan. Un formato posterior no se sobrescribe automáticamente. Recuperar respaldo y reiniciar son acciones explícitas. La empresa sigue usando su escritura atómica existente; las operaciones económicas solo se confirman en memoria tras escribir correctamente.

El autosave ocurre cada 55 segundos de juego y tras objetivos significativos con espera de 1.5 segundos. El pincel solo marca cambios; no guarda cada pasada. Se captura el estado en el hilo principal y se comprime/escribe en una tarea de fondo, con un solo escritor. El guardado manual y las transiciones esperan al escritor. Finalización y cobro guardan el checkpoint. La UI muestra Guardando, Partida guardada o un error persistente; ante fallo no se cambia de contrato ni se sale del juego.

## Balance configurable

Los valores de cada fila son finales respecto de la herramienta base, sin multiplicar niveles previos. Los assets están en `Assets/_Project/ScriptableObjects/Campaign/`; `Hito4DUpgradeAssets` registra los quince sin regenerar escenas ni sobrescribir los niveles nuevos ya configurados.

| Rama / nivel | Precio | Efectos finales |
|---|---:|---|
| Esponja reforzada 1 | $250 | Velocidad ×1.75, radio ×1.10 |
| Microfibra 2 | $200 | Velocidad ×2.10, radio ×1.18 |
| Premium 3 | $250 | Velocidad ×2.50, radio ×1.28 |
| Trapeador profesional 1 | $400 | Velocidad ×1.25, radio ×1 |
| Industrial 2 | $200 | Velocidad ×1.55, radio ×1.12 |
| Alto rendimiento 3 | $250 | Velocidad ×1.90, radio ×1.25 |
| Bolsa reforzada 1 | $75 | Alcance 3 m, un grupo |
| Bolsa grande 2 | $125 | Alcance 3.15 m, hasta dos grupos, radio de cadena 0.9 m |
| Bolsa industrial 3 | $200 | Alcance 3.3 m, hasta tres grupos, radio de cadena 1.2 m |
| Guantes resistentes 1 | $100 | Colocación 3.1 m, margen 0.13, paso al cargar ×1.04 |
| Guantes profesionales 2 | $150 | Colocación 3.25 m, margen 0.15, paso ×1.08 |
| Guantes industriales 3 | $200 | Colocación 3.5 m, margen 0.18, paso ×1.12 |
| Detector afinado 1 | $100 | Duración 4 s, recarga 8 s, alcance 70 m |
| Detector avanzado 2 | $125 | Duración 5 s, recarga 7 s, alcance 85 m |
| Detector profesional 3 | $175 | Duración 6 s, recarga 6 s, alcance 100 m |

Total: $2,800. Ingresos base: $2,800; máximos: $3,700. La esponja y el trapeador nivel 1 conservan el requisito de completar el primer contrato. Las otras ramas permiten elegir especialidad desde el principio cuando existe saldo. Todos los niveles exigen el anterior. Ninguna mejora es necesaria para terminar.

La bolsa consulta su lista de objetivos cacheada al recoger, sin búsquedas globales por fotograma. Cada candidato debe estar cercano al primer grupo, delante de la cámara, dentro del alcance y con raycast directo sin obstáculos. No recoge extras ni decoración. El feedback breve informa de los grupos retirados. Los guantes conservan E, caída física, comprobación de espacio y visibilidad; el transporte sigue sin sprint. R conserva sus colores, profundidad y estados pendientes, y muestra duración/recarga/alcance efectivos.

## Verificación

| Comprobación ejecutada | Resultado | Evidencia |
|---|---|---|
| Suite completa EditMode | 115 superadas, cero fallos | `Verification/Hito4D/EditMode.xml` |
| Suite completa PlayMode | 155 superadas, cero fallos, una omitida | `Verification/Hito4D/PlayModeFinal.xml` |
| Repetición final de pausa/mejoras/opciones/recuperación | 30/30 superadas tras los ajustes visuales | `Verification/Hito4D/PauseFinal.xml` |
| Progresión y simulación económica | 10/10, incluidas compras en tres órdenes y campaña con/sin extras | `Verification/Hito4D/UpgradesStage3.xml` |
| Restauración real de los tres escenarios | 9/9, incluyendo máscaras exactas y mueble cargado/soltado | `Verification/Hito4D/WorldStage1Automatic.xml` |
| Windows 64 bits | Compilación y tres procesos consecutivos comprobados | `Verification/Hito4D/WindowsBuild.json`, `WindowsIntegration.json` |
| Integridad del proyecto | Sin cambios de GUID previos, paquetes o URP, sin metas ausentes ni comentarios C# | `Verification/Hito4D/Audit.json`, `SceneIds.json` |

Las cifras de suites parciales están incluidas en las suites completas; no se deben sumar como pruebas distintas. La prueba antigua omitida es `EscapeBlocksMovementAndInteractionUntilClick`, que requiere captura nativa real del cursor y se omite expresamente en batch. Las pruebas nuevas de Escape y pausa sí se ejecutaron en los tres niveles. El bloqueo efectivo del cursor en una ventana interactiva requiere comprobación personal.

La primera regresión encontró expectativas antiguas de compra inmediata y repetición sin confirmación; se actualizaron los recorridos de mouse para pulsar también Confirmar. La prueba de sombras inicializa el renderizador antes de consultar ShadowCaster. Las capturas permitieron detectar y corregir anclajes del relleno de sliders y un solape de texto de guantes; no se cambiaron geometría, materiales ni configuración URP.

Medición del autosave en los tres contratos, respectivamente: captura del hilo principal 0.125 / 0.226 / 0.746 ms; compresión y escritura de fondo 38.053 / 55.680 / 78.370 ms. Son muestras de prueba, no una garantía de rendimiento en todo equipo ni un benchmark de FPS. Una escritura manual completa del salón se midió anteriormente alrededor de 51 ms. No se crea otra textura/malla/material al refrescar el HUD.

### Integración Windows

Ejecutable: `Builds/Hito4D_Prueba/AquiNoPasoNada.exe`. Producto de verificación separado: `AquiNoPasoNada_Hito4D_Verificacion`. Ejecutarlo normalmente usa un perfil de prueba independiente del proyecto original. Conservar toda su carpeta, incluida `AquiNoPasoNada_Data` y sus DLL. Los scripts instrumentados de verificación se mantienen bajo `Logs` y se copiaron solo al proyecto aislado para compilar; no se incorporaron a los scripts del proyecto fuente.

1. Primer proceso: perfil temporal con $1,200 procedentes de los dos contratos anteriores; salón con 70 grupos recogidos, 12 manchas completas y otra parcial, 35 muebles colocados, una silla soltada con Rigidbody, otra cargada y un extra. Cancela y confirma compras, guarda opciones y compra esponja nivel 1 y bolsa nivel 3: saldo $550. Guardar y salir cierra realmente el proceso.
2. Segundo proceso: verifica igualdad de las densidades de la mancha, los objetos reales, extras, silla cargada, pose de la silla soltada, opciones y saldo. Compra guantes y detector en pausa y los aplica al continuar. Cambia a la quinta, llena las cuatro pilas, regresa al salón y comprueba 36 muebles; vuelve a la quinta y verifica sus cuatro pilas de cinco. Prueba cadena de tres grupos. Termina 143/19/88 y cobra $2,100 una sola vez. Provoca una escritura fallida al salir desde resultados: permanece en la misión y muestra el error; retira el impedimento y vuelve a SinRastro. Completa las quince compras: saldo $500.
3. Tercer proceso: vuelve a abrir y comprueba 3/3 contratos, quince mejoras, saldo $500 y bloqueo del segundo cobro. Los datos reales finales se recogen en `WindowsIntegration.json`; los campos no aplicables de los informes individuales de cada fase no representan nuevas pruebas.

La prueba usa `Logs/Hito4DBuildProfile/company.json` y namespaces de checkpoint propios. Las suites usan directorios temporales y overrides explícitos. No se utilizan las partidas personales para provocar daños o errores de escritura. El fallo intermedio de la primera ejecución de la fase 2 fue de la instrumentación: se fijaba una altura de cámara en vez de restaurar la original después de preparar una cadena de basura. Se corrigió la instrumentación y se repitieron los tres procesos satisfactoriamente.

La compilación terminó sin errores y con siete advertencias. Hay avisos de APIs de búsqueda obsoletas y de recursos de postprocesado descartados/no utilizados por URP; se conservó la configuración gráfica existente. Los logs del Editor también contienen avisos internos de asignación al cerrar el motor. No se observaron fallos funcionales asociados durante las pruebas; esto no equivale a una validación exhaustiva de todos los efectos gráficos.

### Capturas revisadas

Las once imágenes se generaron renderizando la aplicación real a 1280 × 720 con Direct3D11 y se revisaron visualmente. Las listas de contratos y empresa permiten desplazarse para ver su contenido inferior. La captura de mundo oculta únicamente el aviso de cursor de la ejecución batch; no acredita una captura real del mouse.

- [Pausa](Verification/Hito4D/Windows_01_Pausa.png)
- [Opciones](Verification/Hito4D/Windows_02_Opciones.png)
- [Guardado correcto](Verification/Hito4D/Windows_03_Guardado.png)
- [Continuar desde SinRastro](Verification/Hito4D/Windows_04_ContinuarDesdeSinRastro.png)
- [Misión restaurada](Verification/Hito4D/Windows_05_MisionRestaurada.png)
- [Tiendita completa](Verification/Hito4D/Windows_06_Tiendita.png)
- [Confirmación de compra](Verification/Hito4D/Windows_07_ConfirmarCompra.png)
- [Cinco ramas al máximo](Verification/Hito4D/Windows_08_RamasAlMaximo.png)
- [Recogida múltiple](Verification/Hito4D/Windows_09_RecogidaMultiple.png)
- [Contrato completado](Verification/Hito4D/Windows_10_ContratoCompletado.png)
- [Campaña persistente tras reabrir](Verification/Hito4D/Windows_11_CampanaPersistente.png)

La captura de contrato completado incluye el fallo de escritura provocado y el rechazo de un cobro repetido: el 100 % y el pago original permanecen correctos. Después se retira el impedimento, se guarda correctamente y se vuelve al centro de operaciones; la tercera ejecución verifica el estado final. La notificación de compra dura unos segundos y puede superponerse temporalmente a parte del encabezado; su composición definitiva queda para Hito 5.

Las pruebas preparan estados mediante APIs para alcanzar casos grandes de forma reproducible. Eso no equivale a una partida humana completa. La comodidad visual, percepción de progreso y satisfacción requieren la validación personal del usuario.

## Prueba manual desde Unity

1. Esperar que Unity termine de importar y compilar. Abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity` y pulsar Play. No hace falta reconstruir escenas ni cerrar Unity Hub.
2. Continuar la partida existente o crear otra mediante su confirmación. Aceptar un contrato desde SinRastro; abrir directamente la escena de misión no activa la sesión de campaña ni sus checkpoints.
3. Recoger basura, limpiar solo una zona de una mancha, colocar un mueble y soltar otro con E fuera de su destino. Volver a cargar una silla.
4. Pulsar Escape. Comprobar que todo queda quieto, explorar mensajes/empresa y abrir Opciones. Cambiar sensibilidad y volumen, aplicar y continuar.
5. Abrir Tiendita; elegir una mejora, cancelar y comprobar el saldo. Elegirla otra vez y confirmar. Continuar y comprobar su beneficio sin reiniciar; las manchas deben seguir limpiándose por zonas.
6. Guardar y volver a SinRastro. Revisar el resumen del contrato y pulsar Continuar misión. Verificar la misma mancha parcial, silla soltada/cargada, extras y contadores.
7. Cambiar del salón a la quinta y regresar. Acomodar parte de una pila, guardar y continuar; completar las cuatro pilas y comprobar cinco sillas por pila.
8. Reiniciar mediante confirmación y comprobar que se resetea la misión, conservando empresa, dinero y compras. Cancelar un reinicio debe conservar todo el trabajo.
9. Completar un contrato, cobrar una vez y volver a SinRastro. Repetirlo debe pagar $0. En el tercer contrato la empresa debe mostrar 3/3 y el cierre de Doña Chayo.
10. En la compilación Windows, Guardar y salir, volver a abrir y continuar. Comprobar opciones, compras y estado del escenario antes de seguir jugando.

No manipular el JSON del perfil personal para probar fallos. Los casos automáticos de archivo dañado/futuro y escritura fallida usan directorios temporales.

## Decisión para Hito 5

SinRastro será una misma aplicación con dos accesos: centro inicial y menú dentro de las misiones. Se conservarán los mismos datos, navegación y presentadores. Hito 5 aportará composición visual definitiva, animaciones, iconos, materiales, identidad sonora y música; no se han iniciado esos trabajos. El siguiente paso es probar personalmente esta entrega y ajustar comodidad/balance según esa prueba.

## Inventario de archivos de esta entrega

Comparación con el estado de trabajo al comenzar el Hito 4D, conservando el trabajo previo. Cada asset nuevo incluye su .meta; los metadatos anteriores no se regeneraron. El detalle verificable está en Verification/Hito4D/Audit.json.

### Archivos existentes modificados

- `Assets/_Project/Editor/CampaignAssetsBuilder.cs`
- `Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity`
- `Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity`
- `Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity`
- `Assets/_Project/ScriptableObjects/Campaign/CatalogoSinRastro.asset`
- `Assets/_Project/ScriptableObjects/Campaign/EsponjaReforzada.asset`
- `Assets/_Project/ScriptableObjects/Campaign/TrapeadorProfesional.asset`
- `Assets/_Project/Scripts/Campaign/BonusObjectives.cs`
- `Assets/_Project/Scripts/Campaign/BonusPickup.cs`
- `Assets/_Project/Scripts/Campaign/CampaignMissionBridge.cs`
- `Assets/_Project/Scripts/Campaign/CampaignProgress.cs`
- `Assets/_Project/Scripts/Campaign/CampaignSaveRules.cs`
- `Assets/_Project/Scripts/Campaign/CampaignSession.cs`
- `Assets/_Project/Scripts/Campaign/UpgradeDefinition.cs`
- `Assets/_Project/Scripts/Cleaning/CleanableStain.cs`
- `Assets/_Project/Scripts/Cleaning/DirtMask.cs`
- `Assets/_Project/Scripts/Cleaning/StainCounter.cs`
- `Assets/_Project/Scripts/Cleaning/TrashCounter.cs`
- `Assets/_Project/Scripts/Cleaning/TrashPickup.cs`
- `Assets/_Project/Scripts/Furniture/CarryableFurniture.cs`
- `Assets/_Project/Scripts/Furniture/FurnitureCarryController.cs`
- `Assets/_Project/Scripts/Furniture/FurnitureCounter.cs`
- `Assets/_Project/Scripts/Furniture/FurnitureDropBody.cs`
- `Assets/_Project/Scripts/Furniture/FurnitureStack.cs`
- `Assets/_Project/Scripts/Interaction/PlayerInteractor.cs`
- `Assets/_Project/Scripts/Missions/HighlightPulse.cs`
- `Assets/_Project/Scripts/Missions/MissionManager.cs`
- `Assets/_Project/Scripts/Missions/MissionSession.cs`
- `Assets/_Project/Scripts/Missions/ObjectiveHighlighter.cs`
- `Assets/_Project/Scripts/Missions/ObjectiveHighlightView.cs`
- `Assets/_Project/Scripts/Player/CharacterStance.cs`
- `Assets/_Project/Scripts/Player/CursorCapture.cs`
- `Assets/_Project/Scripts/Player/FirstPersonController.cs`
- `Assets/_Project/Scripts/Player/PlayerActivityState.cs`
- `Assets/_Project/Scripts/Player/PrototypeInput.cs`
- `Assets/_Project/Scripts/Saving/CampaignSave.cs`
- `Assets/_Project/Scripts/Saving/JsonCampaignStore.cs`
- `Assets/_Project/Scripts/UI/MissionHud.cs`
- `Assets/_Project/Scripts/UI/ObjectiveHighlightHud.cs`
- `Assets/_Project/Scripts/UI/SinRastroApp.cs`
- `Assets/_Project/Scripts/UI/SinRastroView.cs`
- `Assets/_Project/Tests/PlayMode/CampaignFlowTests.cs`
- `Assets/_Project/Tests/PlayMode/CarnitaCampaignTests.cs`
- `Assets/_Project/Tests/PlayMode/PlayerShadowTests.cs`
- `Assets/_Project/Tests/PlayMode/XvCampaignTests.cs`

### Archivos nuevos bajo Assets

- `Assets/_Project/Editor/Hito4DUpgradeAssets.cs`
- `Assets/_Project/Editor/MissionCheckpointIds.cs`
- `Assets/_Project/ScriptableObjects/Campaign/Mejora_bolsa-grande.asset`
- `Assets/_Project/ScriptableObjects/Campaign/Mejora_bolsa-industrial.asset`
- `Assets/_Project/ScriptableObjects/Campaign/Mejora_bolsa-reforzada.asset`
- `Assets/_Project/ScriptableObjects/Campaign/Mejora_detector-afinado.asset`
- `Assets/_Project/ScriptableObjects/Campaign/Mejora_detector-avanzado.asset`
- `Assets/_Project/ScriptableObjects/Campaign/Mejora_detector-profesional.asset`
- `Assets/_Project/ScriptableObjects/Campaign/Mejora_esponja-microfibra.asset`
- `Assets/_Project/ScriptableObjects/Campaign/Mejora_esponja-premium.asset`
- `Assets/_Project/ScriptableObjects/Campaign/Mejora_guantes-industriales.asset`
- `Assets/_Project/ScriptableObjects/Campaign/Mejora_guantes-profesionales.asset`
- `Assets/_Project/ScriptableObjects/Campaign/Mejora_guantes-resistentes.asset`
- `Assets/_Project/ScriptableObjects/Campaign/Mejora_trapeador-industrial.asset`
- `Assets/_Project/ScriptableObjects/Campaign/Mejora_trapeador-rendimiento.asset`
- `Assets/_Project/Scripts/Campaign/MissionGearUpgrades.cs`
- `Assets/_Project/Scripts/Campaign/TrashChainPickup.cs`
- `Assets/_Project/Scripts/Campaign/UpgradeEffects.cs`
- `Assets/_Project/Scripts/Cleaning/CleanableStain.Persistence.cs`
- `Assets/_Project/Scripts/Furniture/CarryableFurniture.Persistence.cs`
- `Assets/_Project/Scripts/Furniture/FurnitureDropBody.Persistence.cs`
- `Assets/_Project/Scripts/Player/AudioVolumeChannel.cs`
- `Assets/_Project/Scripts/Player/FirstPersonController.Persistence.cs`
- `Assets/_Project/Scripts/Saving/AtomicDataFile.cs`
- `Assets/_Project/Scripts/Saving/CheckpointMaskCodec.cs`
- `Assets/_Project/Scripts/Saving/CheckpointRepository.cs`
- `Assets/_Project/Scripts/Saving/GameOptions.cs`
- `Assets/_Project/Scripts/Saving/MissionCheckpoint.cs`
- `Assets/_Project/Scripts/Saving/MissionCheckpointRuntime.cs`
- `Assets/_Project/Scripts/Saving/MissionCheckpointWorld.cs`
- `Assets/_Project/Scripts/UI/AppUi.cs`
- `Assets/_Project/Scripts/UI/MissionFeedback.cs`
- `Assets/_Project/Scripts/UI/MissionPauseController.cs`
- `Assets/_Project/Scripts/UI/MissionSaveIndicator.cs`
- `Assets/_Project/Scripts/UI/SinRastroApp.Shell.cs`
- `Assets/_Project/Scripts/UI/SinRastroShell.cs`
- `Assets/_Project/Scripts/UI/UpgradePresentation.cs`
- `Assets/_Project/Tests/Editor/CheckpointStorageTests.cs`
- `Assets/_Project/Tests/Editor/UpgradeProgressionTests.cs`
- `Assets/_Project/Tests/PlayMode/MissionCheckpointTests.cs`
- `Assets/_Project/Tests/PlayMode/MissionPauseTests.cs`

### Documentación y evidencia

- `AGENTS.md`: reglas persistentes y decisión para Hito 5.
- `Documentation/ReferenciaHito4D.md` y `ReferenciaHito4D_MenuIntegrado.md`: solicitudes incorporadas como referencia.
- `Documentation/ReporteHito4D_PausaGuardadoYMejoras.md`: este reporte.
- `Documentation/Verification/Hito4D/`: resultados XML, auditoría, integración Windows y once capturas.
- `Logs/Hito4DWindowsBuild.cs`, `Hito4DBuildSmoke.cs` y `AuditHito4D.ps1`: instrumentación reproducible local, excluida de Git por ser auxiliar.
