# Sustitución completa de botellas e iconos de Tiendita

15 de noviembre de 2026. Unity 6000.6.0f1, URP 17.6.0, Input System 1.20.0. Corrección acotada de Hitos 5A y 5B.

## Resultado y causa

Las **19 botellas** de las escenas oficiales de campaña usan el modelo Meshy aportado de La Desvelada. No quedan cuerpos, cuellos, tapas o etiquetas del modelo procedural visibles en esas botellas.

El instalador anterior elegía únicamente la primera, segunda y última botella de cada contrato. Esta selección respondía al alcance inicial de sustituir algunas; dejaba diez botellas antiguas. Se retiró el límite, se inventariaron todos los objetivos y se incorporó el mismo prefab visual a los diez restantes.

| Contrato y escena oficial | Antes con Meshy | Ahora con Meshy | Objetivos conservados: basura / manchas / muebles |
|---|---:|---:|---|
| Departamento — Hito3_5_LaPedaDelViernes.unity | 3 de 4 | 4 de 4 | 16 / 7 / 2 |
| Quinta — Hito4B_RevisionQuinta.unity | 3 de 6 | 6 de 6 | 28 / 12 / 24 |
| Salón — Hito4C_LosXVDeLaDestruccion.unity | 3 de 9 | 9 de 9 | 143 / 19 / 88 |

El inventario real del Editor no encontró botellas decorativas fuera de `TrashPickup` ni piezas de botella incluidas en lotes estáticos combinados. Se conserva el inventario anterior en [BeforeSurvey.json](Verification/BotellasIconos/BeforeSurvey.json).

## Integración y conservación

Se reutiliza `Assets/_Project/Prefabs/Party/LaDesvelada_Visual.prefab`, su malla compartida, materiales URP/Lit y etiqueta amarilla original. El prefab de pie conserva **0.35 m** de altura. El vidrio ámbar y la etiqueta mantienen sus materiales separados; los archivos fuente, la geometría y las texturas entregadas no se modifican en esta corrección.

Cada sustitución añade únicamente el hijo visual y desactiva los renderers y las sombras de las piezas antiguas. Las piezas originales permanecen en la jerarquía para conservar la estructura y las referencias. Las nueve presentaciones Meshy anteriores, incluidas las botellas tiradas, mantienen su pose. Las diez nuevas respetan la orientación del objetivo y ajustan solo el hijo para apoyar su base a 0.002 m de la superficie detectada, compensando la escala del padre.

Se conservan los objetos raíz, nombres, IDs, posiciones, rotaciones, escalas, `TrashPickup`, referencias a los contadores, restos vinculados y colliders originales. Recoger la botella sigue retirando todo el grupo. No hay un objetivo adicional por la nueva representación.

El instalador reconoce las botellas por su hijo Meshy, nombre o componentes visuales originales, incluye objetivos inactivos y vuelve a desactivar piezas antiguas si se hubieran reactivado. Una segunda integración no añade duplicados ni marca escenas sin cambios para guardar. La fábrica y los tres generadores oficiales incorporan el mismo modelo en futuras reconstrucciones. No se ejecutó una regeneración completa de niveles, y las escenas históricas y el prefab de prototipo permanecen intactos.

También se actualizaron las tres miniaturas de Contratos mediante renders de las escenas oficiales, manteniendo sus GUID.

## Iconos de Tiendita

Los cinco iconos muestran objetos reconocibles: esponja con poros y base abrasiva, trapeador con mango y fibras, bolsa anudada, guante con dedos y puño, y detector portátil con pantalla. Se dibujan con geometría nativa de UI, siluetas rellenas, detalles en salvia y trazos redondeados; no se incorporan paquetes ni imágenes externas.

Los pictogramas de mejoras usan un área de 46 × 46 unidades de UI dentro de las tarjetas existentes. Comparten implementación en menú inicial y pausa, conservando la selección salvia, el contraste y la composición aprobada. Los iconos de contratos mantienen su representación anterior. No cambian precios, efectos, niveles ni confirmación de compra.

## Archivos de esta corrección

Modificados:

- `Assets/_Project/Editor/LaDesveladaInstaller.cs`: integración completa, preservación de poses e idempotencia.
- `Assets/_Project/Editor/CarnitaPropBuilder.cs`: las botellas nuevas utilizan el prefab oficial.
- `Assets/_Project/Editor/MissionRevisionGenerator.cs`, `QuintaRevisionGenerator.cs` y `XvSceneGenerator.cs`: integración antes del guardado final.
- Las tres escenas oficiales indicadas en la tabla, sin modificar sus `.meta`.
- `Assets/_Project/Resources/UI/SinRastro/Contrato01.png`, `Contrato02.png` y `Contrato03.png`, con sus metadatos originales.
- `Assets/_Project/Scripts/UI/SinRastroIcon.cs` y `SinRastroStyle.cs`: conexión y tamaño de pictogramas.
- `Assets/_Project/Tests/Editor/Hito5AArtTests.cs`: cobertura de las 19 botellas, fábrica y segunda integración sin cambios.
- `Assets/_Project/Tests/PlayMode/Hito5AVisualTests.cs`: recogida de todas las botellas y capturas actuales.
- `Assets/_Project/Tests/PlayMode/SinRastroDesignTests.cs`: carpeta de evidencia de esta revisión.
- `AGENTS.md`, `Documentation/ReporteHito5A_DesveladaYExterior.md` y `Documentation/CorreccionVisualHito5B.md`: decisión vigente y referencias al cambio.

Creados:

- `Assets/_Project/Scripts/UI/SinRastroUpgradeGlyphs.cs` y su `.meta`.
- Este reporte y la evidencia en `Documentation/Verification/BotellasIconos/`.

El inventario preciso de cambios respecto al comienzo de esta tarea está en [Audit.json](Verification/BotellasIconos/Audit.json). El proyecto ya contenía cambios de entregas anteriores; no se atribuyen a esta corrección.

## Comprobaciones ejecutadas

Se usó Unity real en la copia aislada `Logs/Hito4CVerification`, con perfiles temporales y `SavePathOverride`. La instancia personal de Unity y Unity Hub no se cerraron. Tras comprobar el resultado se incorporaron los cuerpos de las escenas y miniaturas verificadas al proyecto principal. La auditoría compara todos los archivos originales de Assets, Packages y ProjectSettings con la copia probada, además de los dos archivos nuevos de código/metadatos.

| Comprobación | Resultado |
|---|---|
| Play Mode: botellas, SinRastro, pausa, campaña, checkpoints y compatibilidad anterior | **74 / 74** |
| Edit Mode: arte, generación de botellas, mejoras, economía y almacenamiento | **26 / 26** |
| Regeneración de miniaturas desde escenas oficiales | **1 / 1** |

Resultados: [PlayModeFinal.xml](Verification/BotellasIconos/PlayModeFinal.xml), [EditMode.xml](Verification/BotellasIconos/EditMode.xml), [Previews.xml](Verification/BotellasIconos/Previews.xml).

Las pruebas de botellas entran a cada contrato desde SinRastro y comprueban las 4, 6 y 9 instancias en ejecución. Desde posiciones físicamente accesibles, orientan la cámara y llaman a la misma acción `PlayerInteractor.TryInteract` utilizada por E. Las 19 se recogen, desaparecen completas y suman exactamente una unidad al contador. Se activa el sistema compartido de R y se captura el resaltado de la malla Meshy. Es automatización en Play Mode, no una partida manual con teclado y ratón.

Se cargaron los tres checkpoints temporales reales creados antes de la integración artística inicial: huella idéntica, botella recogida ausente, otra pendiente recogible, máscara parcial de mancha exacta, mueble colocado, mejora de esponja y saldo conservados; se mantiene la protección contra pagos duplicados. No se recrearon los checkpoints anteriores ni se desactivó su validación. No se utilizaron las partidas personales.

La revisión de SinRastro cubrió inicio y pausa a **1280 × 720 y 1920 × 1080**, Guantes, Detector, contrato bloqueado, nombres largos, confirmación, cancelación, compra, saldo insuficiente y cambio de contrato con progreso guardado. Se revisaron capturas de los iconos y de botellas antes representadas con el modelo antiguo.

La auditoría de escenas verifica que ningún componente anterior se elimina; los componentes de juego, colliders y poses originales permanecen iguales. Solo cambian renderers antiguos, referencias de hijos visuales y overrides de presentación. Se conservaron todos los `.meta` existentes, sin GUID duplicados ni metadatos faltantes. Modelos fuente, materiales, mallas, lógica de guardado/economía, escenas históricas, Packages y ProjectSettings permanecen iguales respecto al inicio. No se introdujeron comentarios C#.

## Capturas de Play Mode

![Tiendita con los cinco iconos nuevos y Guantes seleccionado](Verification/BotellasIconos/1280x720_Inicio_Tiendita.png)

![Tiendita durante la pausa](Verification/BotellasIconos/1280x720_Pausa_Tiendita.png)

![Una de las botellas antes antiguas, ahora con Meshy en la quinta](Verification/BotellasIconos/contrato-02_07_BotellaSustituidaDetalle.png)

![Botella sustituida en una mesa del salón, con interacción disponible](Verification/BotellasIconos/contrato-03_06_BotellaAntesAntigua.png)

Más evidencia: [botella tirada](Verification/BotellasIconos/contrato-02_05_DesveladaTiradaDetalle.png), [resaltado](Verification/BotellasIconos/contrato-02_04_DesveladaResaltada.png), [Tiendita a 1080p](Verification/BotellasIconos/1920x1080_Inicio_Tiendita.png) y [diálogo de compra](Verification/BotellasIconos/1280x720_Inicio_ConfirmarCompra.png).

## Cómo probarlo personalmente

1. Salir de Play Mode y dejar que Unity termine de importar. Si una de las escenas oficiales estaba abierta antes de esta corrección, volver a abrirla desde disco o aceptar su recarga cuando Unity la solicite, para no guardar encima la versión antigua que pudiera seguir en memoria. No hace falta cerrar Unity Hub.
2. Abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity` y pulsar Play.
3. Entrar a Tiendita: revisar los cinco iconos, seleccionar cada rama y abrir/cancelar el diálogo de compra. Cancelar debe conservar el saldo.
4. Entrar a los contratos disponibles. Revisar botellas de suelo, jardín y mesas; deben ser la caguama ámbar con etiqueta amarilla. Una misión sin basura recogida contiene 4, 6 y 9 botellas, respectivamente. En un checkpoint continuado, las ya recogidas deben seguir ausentes.
5. Pulsar R para resaltarlas y E con la bolsa equipada para recogerlas. El grupo completo debe desaparecer y el contador subir una unidad.
6. Pulsar Esc y abrir Tiendita: deben aparecer los mismos iconos con el escenario oscurecido alrededor. Continuar debe restablecer la misión.

Queda para revisión personal la preferencia artística y el uso con ratón/teclado en la instancia abierta. No se generó ni probó una compilación ejecutable de Windows en esta tarea. No se inicia otra etapa del Hito 5.
