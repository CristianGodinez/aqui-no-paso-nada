# Pantalla principal cinematográfica — Aquí No Pasó Nada

Fecha: 29 de noviembre de 2026. Unity 6000.6.0f1, URP. Implementación pendiente de la prueba y aprobación visual del usuario. No es la build final de entrega.

Revisión posterior solicitada por el usuario: se retiraron el botón y el panel Créditos. El ambiente de fondo conserva únicamente los cantos de aves y silencios; se eliminó la brisa continua. Salir ocupa el lugar anterior de Créditos. Los sonidos de navegación y sus ajustes de volumen se conservan.

## Presentación

La aplicación comienza en `Assets/_Project/Scenes/PantallaInicio.unity`. La quinta aparece después de la carnita: block gris, terraza, mesas, sillas blancas desacomodadas, Vocho azul, asador, hieleras, botellas, latas, botanas, árboles y viviendas con tinacos. La composición es independiente de las misiones y reutiliza sus materiales y modelos.

El logotipo ocupa dos líneas, **AQUÍ NO / PASÓ NADA**, en crema y amarillo, con subrayado inclinado, destello de limpieza y el lema exacto «Tú no viste nada. Tú solo limpias.». Los controles tienen áreas amplias y contraste sobre un degradado oscuro. El encuadre usa luz cálida, cielo procedural, niebla tenue y un perfil de color exclusivo del título.

## Navegación y conservación de datos

- **Jugar:** abre directamente SinRastro y omite su antigua bienvenida. No llama a `NewGame`, no restablece perfiles y no escribe el archivo de empresa al entrar.
- **Continuar:** consulta los checkpoints del perfil sin escribirlos. Valida versión, contrato, firma del escenario, identificadores, máscaras, muebles y jugador. Un pendiente válido abre su misión; varios llevan a SinRastro para elegir; ninguno deja la acción deshabilitada con «Sin misión pendiente». Los checkpoints terminados o incompatibles no se ofrecen.
- Se admite un primer contrato guardado en el perfil histórico `legacy` aunque todavía no exista un archivo de empresa. Si el archivo de empresa es ilegible y no hay respaldo válido, no se elige automáticamente un checkpoint de otro perfil.
- **Opciones:** comparte `GameOptionsService`, `GameOptions` y el formulario de SinRastro mediante `SinRastroOptionsForm`. Conserva volumen general, música, efectos, sensibilidad y pantalla completa/ventana. No añade resolución porque la configuración vigente no la contempla.
- **Salir:** desvanece la presentación y llama a `Application.Quit` en Windows. En el Editor termina Play Mode; las pruebas usan el hook seguro de salida existente.

SinRastro conserva Contratos, Tiendita, Mensajes, Mi empresa, mejoras y guardado. No se cambia la lógica económica ni el formato de los checkpoints. Escape en una misión sigue abriendo SinRastro con pausa. Los botones existentes de Guardar y salir / Guardar y volver conservan sus destinos.

El manifiesto `Resources/UI/PantallaInicio.asset` permite comprobar los checkpoints sin cargar los tres escenarios. Debe actualizarse al cambiar IDs, poses o configuración de objetivos oficiales. Su firma se obtiene del mismo `MissionCheckpointWorld` utilizado por el guardado, y las pruebas comparan el manifiesto con cada escena.

## Animación y audio

El título entra suavemente y los botones aparecen escalonados en menos de un segundo. Cualquier tecla o clic acelera la entrada. Hover y selección cambian escala, color y subrayado; la navegación usa un fundido de 0.24 segundos y reduce el ambiente antes de cambiar de escena. Cámara, tres árboles y luces de guirnalda tienen movimientos/variaciones discretos.

Se generaron cuatro WAV originales con código del proyecto: `PatioAlAtardecer.wav` (40 segundos, estéreo: únicamente pájaros ocasionales), `Navegar.wav`, `Elegir.wav` y `Confirmar.wav`. La revisión posterior elimina el ruido de viento del WAV conservando su GUID y los cantos existentes. No se incorporó música comercial. El ambiente se conecta al canal Música y las confirmaciones al canal Efectos; ambos respetan el volumen general. Hover admite como máximo una reproducción cada 150 ms y usa una sola fuente de efectos. Los sonidos de las herramientas y objetivos no se modifican.

## Recursos y archivos

| Grupo | Archivos |
| --- | --- |
| Escena inicial | `Assets/_Project/Scenes/PantallaInicio.unity` y su `.meta` |
| Presentación | `Scripts/UI/TitleScreen.cs`, `TitleScreen.View.cs`, `TitleButtonMotion.cs`, `TitleAmbientMotion.cs`, `TitleScrim.cs`, `TitleSpark.cs` |
| Continuación | `Scripts/UI/TitleContinuation.cs`, `TitlePresentationSettings.cs` |
| Opciones compartidas | Nuevo `SinRastroOptionsForm.cs`; ajustes pequeños en `SinRastroApp.Shell.cs` y `SinRastroShell.Dialogs.cs` |
| Recursos de título | `Resources/UI/PantallaInicio.asset`, `PantallaInicioLuz.asset`, `CieloPatio.mat`, `Audio/Title/`, `Art/Title/` |
| Preparación de Editor | `Editor/TitleSceneBuilder.cs`, `TitleSoundAssets.cs`, `TitleMeshAssets.cs`, `TitleValidationShaderStripper.cs`; referencia a Core Runtime en el ensamblado Editor para el perfil de volumen |
| Verificación | `Tests/PlayMode/TitleScreenTests.cs`, `Tests/Editor/TitleSceneTests.cs`, `Scripts/TitleBuildSmoke.cs`; actualización de dos expectativas históricas del primer índice de build y ajuste de la preparación de una prueba de recogida en cadena |
| Integración | `ProjectSettings/EditorBuildSettings.asset`, `AGENTS.md`, `README.md`, este reporte y `Documentation/Verification/TitleScreen/` |

Todas las rutas parciales de la tabla son relativas a `Assets/_Project` salvo las dos últimas filas cuando indican `ProjectSettings`, `AGENTS.md` o `Documentation`. Cada recurso nuevo bajo Assets tiene su `.meta`; se conservan los GUID existentes.

Se reutilizan el Vocho y acabados de Colonia, silla Meshy oficial, árbol Meshy, La Desvelada, latas, botanas y lotes de geometría de la quinta. Las versiones de fondo de los modelos más densos se guardan en `Art/Title`, con materiales y UV derivados del original. El código de reducción se ejecuta en Editor; no añade trabajo al menú durante la partida ni sustituye los modelos originales. La tipografía existente es Liberation Sans, cuya licencia SIL Open Font License está incluida en el proyecto.

## Pruebas y rendimiento

La revisión de aves y retirada de Créditos se verificó con **8/8 pruebas de Play Mode** adicionales. El análisis del WAV encontró **73,616 muestras audibles dentro de los cantos y cero muestras audibles fuera de ellos**; el GUID del clip se conservó. Las capturas actuales ya muestran las cuatro acciones. Evidencia: `BirdsMenu.xml` y `BirdsAudioAudit.json`.

Las pruebas se ejecutaron realmente en una copia aislada del proyecto, con perfiles temporales. El perfil personal no se utilizó.

| Comprobación | Resultado |
| --- | --- |
| Play Mode: título, mouse, navegación, opciones, audio, checkpoints, pausa y regresiones en los tres contratos | **47/47**, 102.34 s |
| Editor: escena inicial, manifiestos de los tres niveles, campaña, pagos, mejoras y almacenamiento seguro | **53/53**, 25.83 s |
| Capturas y áreas de botones | 1280 × 720, 1920 × 1080, 1440 × 1080 (4:3) y 2560 × 1080 (ultrapanorámico), sin botones recortados |
| Consultar Continuar / entrar con Jugar | Comparaciones de bytes confirman que no reescriben la empresa ni los checkpoints |
| Empresa existente | Conserva saldo de $1,000, pagos históricos y mejoras; no duplica pagos |
| Instalación sin datos | Título operativo, Continuar deshabilitado y acceso directo a SinRastro sin crear ni restablecer una empresa automáticamente |
| Opciones y audio | Servicio recargado desde disco, sensibilidad y volúmenes conservados; canales Música/Efectos y límite de hover verificados |
| Geometría de presentación | **57 renderers, 880,761 triángulos, 0 colliders, 0 Rigidbody y 0 MissionManager** |

En la primera ronda de regresión se detectó que una prueba histórica de recogida utilizaba anclas visuales de los modelos junto a colliders sintéticos situados en otro punto. Se normalizó únicamente la preparación de esa prueba. No se modificó la mecánica de recogida. La ronda completa posterior terminó con los 47 casos aprobados.

La composición inicial tenía 5,062,091 triángulos. Seleccionar utilería y generar versiones reducidas exclusivas del fondo disminuyó la geometría aproximadamente un **82.6 %**. En la muestra inicial de 100 fotogramas a 1080p del Editor batch, con AMD Radeon(TM) Graphics, se registraron 34.42 ms de media, 35.83 ms de mediana y 47.74 ms de máximo. En la revisión posterior, la muestra de Editor registró 19.59 ms de media, 19.50 ms de mediana y 23.01 ms de máximo. Son mediciones de desarrollo con otros editores abiertos; no separan CPU/GPU ni sustituyen una prueba en el hardware objetivo.

**Verificación Windows x64 de la versión inicial, anterior al ajuste de aves/Créditos: correcta.** Se construyó una versión de desarrollo y se realizaron cuatro procesos independientes: instalación sin empresa, empresa existente con mejoras, reinicio del primer perfil y reinicio del segundo. Los cuatro finalizaron con **código 0** mediante SALIR. Se verificaron arranque en el título, Jugar sin bienvenida adicional, SinRastro, checkpoint, pausa, Continuar directo, restauración de la recogida, saldo/mejoras y lectura de opciones después de cerrar y volver a abrir el programa. El primer contrato también se puede continuar aunque todavía no exista el archivo de empresa.

En Windows se automatizaron los callbacks de los botones; los clics de mouse sobre las áreas reales de UI se verificaron en Play Mode con Input System. Las capturas de Windows se obtuvieron renderizando cámara y Canvas a una textura porque el proceso de prueba se lanzó con ventana oculta. Se inspeccionó la imagen del ejecutable y no hubo excepciones de ejecución ni errores de shader en esos recorridos.

A 1280 × 720, doce muestras de renderizado con lectura de GPU dieron **27.10 ms de media** en el perfil sin empresa y **29.45 ms** en el existente. Esta medida incluye la lectura de la imagen a CPU; no representa FPS de una ventana visible ni un benchmark de la build final. Las mediciones iniciales del bucle de una ventana oculta sin renderizado se descartaron.

**Integridad:** una comparación amplia revisó 1,624 recursos compartidos. Las cuatro diferencias correspondieron a serialización/cachés de URP y de la fuente fuera de `Assets/_Project` en la copia aislada; no se copiaron al proyecto principal. La auditoría final comprobó **154 archivos de presentación, UI, campaña, guardado, escenas, metadatos e integración: cero diferencias** entre producción y lo verificado. Las escenas originales de los niveles y sus GUID se conservan. La instancia de Unity del usuario permaneció abierta.

Evidencia: `Verification/TitleScreen/PlayFinal.xml`, `EditorFinal.xml`, `Composition.json`, `EditorPerformance.txt`, `Integration.json`, `SourceAudit.json`, `FinalAudit.json` y `Windows_*_Passed.txt` / `Windows_*_RestartPassed.txt`.

## Capturas

- [Menú 1280 × 720](Verification/TitleScreen/GameView_1280x720.png)
- [Menú 1920 × 1080](Verification/TitleScreen/GameView_1920x1080.png)
- [Opciones 720p](Verification/TitleScreen/Opciones_1280x720.png)
- [Continuar con checkpoint válido](Verification/TitleScreen/Continuar_720.png)
- [Relación 4:3](Verification/TitleScreen/GameView_1440x1080.png)
- [Relación ultrapanorámica](Verification/TitleScreen/GameView_2560x1080.png)
- [Renderizado Windows de la versión inicial, anterior al ajuste](Verification/TitleScreen/Windows_fresh_TituloWindows.png)

Las imágenes `GameView_*` son capturas del Game View real. Las imágenes `Titulo_*`, `Opciones_*` y `Continuar_*` usan una captura de cámara con el mismo Canvas para obtener un archivo con dimensiones explícitas.

## Cómo probar en Unity

1. Abrir `C:\Proyectos\AquiNoPasoNada` en Unity 6000.6.0f1 y esperar la importación.
2. Usar **Aqui No Paso Nada > Pantalla de inicio > Abrir escena** y entrar en Play Mode. El Editor reproduce la escena abierta; el ejecutable comienza por la primera escena de Build Profiles.
3. Revisar el logotipo, el encuadre, el ambiente y los botones. Probar Jugar y las secciones habituales de SinRastro.
4. Guardar una misión sin terminar, salir y volver a abrir el título. Continuar debe restaurarla. Si se guardan varias misiones pendientes, debe abrir SinRastro para elegir.
5. Modificar Opciones, aplicar, reiniciar y revisar los valores. En misión, Escape debe seguir pausando y abriendo SinRastro.

La preparación batch del escenario se restringe a `Logs/Hito4CVerification` para no reconstruir escenas de trabajo abiertas ni afectar el perfil real. La compilación utilizada para comprobar Windows está en Logs y es de desarrollo; no constituye una entrega final.

La compilación aislada comprueba que las escenas no tengan lightmaps horneados y, únicamente en esa validación, descarta variantes de shader para lightmaps/APV que no se utilizan. Esto reduce el tiempo de compilación. El filtro permanece desactivado en compilaciones normales y no modifica los recursos ni los ajustes URP del proyecto principal.

## Pendientes

- Prueba personal del usuario y aprobación visual/sonora. No se declara aprobada la pantalla.
- La ambientación entregada es procedural y original. Puede sustituirse por una grabación o instrumental autorizado si el equipo desea otro carácter sonoro.
- El rendimiento medido corresponde a este equipo y a una compilación de desarrollo; falta validación en el hardware objetivo de entrega.
