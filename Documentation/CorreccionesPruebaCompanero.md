# Correcciones tras la prueba de un compañero

3 de diciembre de 2026 · versión 0.1.1 · Unity 6000.6.0f1, URP e Input System existentes.

## Cambios

### Música

Se conserva el WAV aportado sin alteraciones en `Assets/_Project/Resources/Audio/FlowerbedFields.wav`. Unity lo importa como Vorbis en streaming, sin cargar toda la pista descomprimida. `BackgroundMusic` mantiene una sola fuente 2D en bucle dentro de la sesión persistente: empieza en SinRastro y continúa entre los tres contratos. Su volumen base es **0.16**, multiplicado por Música y por el volumen general; por eso el fondo comienza bajo incluso con las opciones anteriores al máximo.

El título conserva sus aves. Al pausar, la música puede seguir sonando en Opciones mientras los efectos de las acciones permanecen detenidos. El deslizador Música permite bajarla hasta cero; el botón **Silenciar** guarda inmediatamente ese valor usando el servicio de opciones existente. Se comprueba su persistencia sin alterar efectos, mejoras ni empresa.

### Los dos residuos invisibles de XV

La inspección inicial encontró **143 grupos accesibles por raycast, pero solamente 141 con representación visible**. Los grupos `xv-residuo-142 · cartel improvisado` y `xv-residuo-143 · cartel improvisado` seguían registrados y tenían collider. La retirada de textos decorativos había ocultado sus únicos renderers TextMeshPro. Por ello no se veían ni producían el resaltado habitual. No estaban debajo del mapa.

Identificadores conservados:

- `contrato-03-residuo-5c0774289b6844f3ba38d6beb63441e6`.
- `contrato-03-residuo-b497087416ab4b4182819e89ae7f22b9`.

Ahora ambos muestran un papel plegado crema sin texto, mediante el prefab compartido `CartelUsado_Visual`. Se conservan las raíces, poses e IDs, y solo se añaden el hijo visual, su ancla y el ajuste del BoxCollider al papel. Recogerlo elimina el objetivo completo una sola vez. `PresentationCleanup` mantiene esta representación en futuras preparaciones: ya no deja objetivos sin arte al retirar textos.

La auditoría posterior revisa los **143/143** con arte activo y una aproximación desde suelo bajo o tarima, sin requerir mejoras de alcance. Las pruebas de interacción usan posiciones preparadas y el input E real; no equivalen a un recorrido humano continuo por todas las rutas.

### Encontrar lo último, narración y guardado

R mantiene duración, recarga y alcance. Cuando quedan dos o menos objetivos de una categoría, añade indicadores de dirección y distancia que se ven sobre obstáculos; las flechas de borde permiten orientar la cámara. Desaparecen al terminar el pulso, pausar o recoger el objetivo. El resaltado sigue consultando tareas reales pendientes.

Los mensajes de clientes aparecen centrados abajo como subtítulos, conservando texto, duración e historial de Mensajes. No tapan la mira ni el panel de herramienta de la esquina.

Se corrigió una repetición de guardados: al terminar una escritura con progreso más reciente, el vencimiento anterior podía quedar en el pasado y provocar otra escritura inmediatamente. Ahora se reprograma a **1.5 segundos**; siguen vigentes el autosave de 55 segundos, eventos importantes y guardado explícito. Los avisos de éxito duran 1.8 segundos y se espacian al menos 15 segundos; los errores continúan visibles. No se desactiva el guardado ni la validación de checkpoints.

## Archivos

Nuevos, con sus .meta:

- `Scripts/Player/BackgroundMusic.cs`, `Scripts/UI/ObjectiveLocatorHud.cs`.
- `Resources/Audio/FlowerbedFields.wav` y metadata de carpeta.
- `Prefabs/Party/CartelUsado_Visual.prefab`.
- `Art/FiestaRevision/PapelPlegado.asset` y `PapelUsado.mat`.
- `Editor/PlaytestArtAssets.cs`, `PlaytestTrashAudit.cs`.
- `Tests/Editor/PlaytestRevisionTests.cs`, `Tests/PlayMode/PlaytestRevisionPlayTests.cs`.

Modificados bajo `Assets/_Project`:

- `Scenes/Hito4C_LosXVDeLaDestruccion.unity`.
- `Editor/PresentationCleanup.cs`.
- `Scripts/Campaign/CampaignSession.cs`, `Scripts/Missions/ObjectiveHighlighter.cs`.
- `Scripts/Saving/MissionCheckpointRuntime.cs`.
- `Scripts/UI/CompactHudLayout.cs`, `CompactMissionHud.cs`, `MissionSaveIndicator.cs`, `SinRastroShell.Dialogs.cs`.
- `Scripts/TitleBuildSmoke.cs`: comprobación de música en la build de desarrollo; este verificador queda excluido de la distribución de producción.

También `ProjectSettings/ProjectSettings.asset` cambia únicamente la versión a 0.1.1; `README.md`, `.gitignore`, `AGENTS.md` y este reporte registran entrega y evidencia. No se incluyen los cambios locales anteriores del atlas TMP ni la prueba local `FurnitureReleaseTests.Stationary.cs` en el commit de esta corrección.

## Comprobaciones realizadas

| Verificación | Resultado | Evidencia |
| --- | --- | --- |
| Editor: arte visible, alcance base, WAV/streaming, reprogramación del guardado y regresiones de XV | 13/13 | `EditorFinal.xml` |
| Play Mode: campaña de XV completa, recogida E de los 143, guardado/recarga, música, opciones, pausa, título y resaltado | 58/58 | `Play.xml` |
| Repetición de los dos casos nuevos con auditoría desde suelo y capturas válidas | 2/2 | `CaptureFinal.xml` |
| Windows de desarrollo, perfil temporal nuevo y existente | 2 procesos con salida 0 | `Windows-fresh.txt`, `Windows-existing.txt` |
| Windows de distribución, BuildOptions.None | Succeeded | `WindowsBuild.txt` |

Los dos casos repetidos forman parte de los 58, no se cuentan como pruebas adicionales distintas. El verificador Windows comprueba inicio, SinRastro, entrada a misión, fuente musical baja, opciones, pausa, checkpoint, restauración, saldo/mejoras y salida. La distribución no incluye ese verificador de desarrollo.

Los perfiles de todas las pruebas son temporales. Se conserva el esquema JSON, las huellas basadas en raíces y los conteos 16/7/2, 28/12/24 y 143/19/88 de basura/manchas/muebles. Las escenas históricas, GUID anteriores, economía, balance y recursos de herramientas se conservan. `Verification/PlaytestFixes/Audit.json` contrasta assets y datos anteriores; `TrashAuditBefore.json` y `TrashAudit.json` muestran la causa y la revisión posterior.

Capturas a 1280 × 720 del escenario real y su HUD, obtenidas mediante render explícito de la cámara durante Play Mode automatizado: [subtítulos](Verification/PlaytestFixes/Salon_Subtitulos.png), [Opciones](Verification/PlaytestFixes/OpcionesMusica.png), [últimos residuos](Verification/PlaytestFixes/UltimosResiduos.png). La captura directa del backbuffer batch devolvió negro y se sustituyó por este render; no se presenta aquella imagen como evidencia válida.

## Cómo probar

1. En Unity, esperar a que termine la importación y abrir `Assets/_Project/Scenes/PantallaInicio.unity`. Conservar cualquier edición propia sin guardar antes de recargar una escena.
2. Pulsar Play → Jugar → SinRastro. La música debe ser un fondo bajo. Entrar a Opciones, bajar Música, aplicar y guardar; también puede usarse Silenciar. Salir y volver para comprobar la preferencia.
3. Entrar en un contrato, pulsar Esc durante una limpieza y continuar. El menú conserva música y controles de volumen; los efectos de limpieza responden al contacto actual.
4. En XV, usar R al quedar uno o dos pendientes: mirar hacia la señal o seguir la flecha de borde y su distancia. Los dos antiguos carteles son papeles plegados en las paredes del salón y servicio, cerca del escenario/cocina.
5. Recogerlos con E, guardar y continuar. La ausencia de los recogidos y el resto del progreso deben mantenerse. No hace falta empezar una partida nueva.

## Distribución

Código en la rama `main` de [GitHub](https://github.com/CristianGodinez/aqui-no-paso-nada). La rama local `master` conserva el historial anterior.

[Descarga Windows v0.1.1](https://github.com/CristianGodinez/aqui-no-paso-nada/releases/tag/v0.1.1). Extraer todo el ZIP y ejecutar `AquiNoPasoNada.exe`. El producto y su ubicación de guardado permanecen iguales; se pueden conservar las partidas de v0.1.0.

Paquete: 211 archivos, 122,398,246 bytes, CRC comprobado. SHA-256: `b8f687158690cf42ae8ba58c242425fbf2c3fd9286748bfee592dc2f0c448884`. Incluye los JSON de arranque de Unity necesarios; no contiene perfiles, cachés, logs, símbolos .pdb/.mdb ni la carpeta de respaldo de compilación. La copia de pruebas conserva el nombre aislado `AquiNoPasoNada_Auditoria` después de compilar. Las escenas y código de producción corresponden a lo comprobado; la captura de evidencia modifica únicamente la presentación temporal del Canvas del test.

## Límites

El cierre inesperado que reportó el compañero no incluye su registro ni un volcado. Las pruebas de esta revisión no reproducen ese fallo; la corrección de guardado evita la repetición identificada, pero no permite atribuirle aquel cierre sin evidencia. Si vuelve a ocurrir, conservar `Player.log` inmediatamente después del fallo y anotar nivel y última acción.

Queda la valoración humana del volumen con los auriculares habituales, la comodidad de las pistas en una partida continua y el rendimiento del ejecutable en el equipo del compañero. La entrega es una actualización para pruebas y no sustituye una aprobación visual ni la entrega académica final.
