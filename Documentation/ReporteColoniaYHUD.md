# Revisión de colonia y HUD

Entrega del 21 de noviembre de 2026 sobre Unity 6000.6.0f1, URP 17.6.0 e Input System 1.20.0. Se trabajó sobre los cambios existentes del usuario. No se cambiaron paquetes, configuraciones URP, balance, controles ni formato de guardado.

## Escenas y dirección visual

Se actualizaron exclusivamente las tres escenas oficiales de campaña:

| Contrato | Escena | Objetivos conservados: basura / manchas / muebles |
|---|---|---|
| La peda del viernes | `Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity` | 16 / 7 / 2 |
| La carnita se salió de control | `Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity` | 28 / 12 / 24 |
| Los XV de la destrucción | `Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity` | 143 / 19 / 88 |

**Quinta.** Bardas de block gris con paso de 40 × 20 cm, hiladas alternadas, juntas de mortero claro, variación entre piezas, castillos y remates. Se conservaron las dos fotografías de referencia en `Documentation/References/Block`. Cada tramo usa una malla modular agrupada. Se reemplazó la representación del coche anterior por el Vocho; el estacionamiento final es `(0, 0.014, -7.2)`, giro Y de 130°. La cámara inicial mira hacia la cochera, sin alterar el punto de aparición ni las poses de los objetivos. Se comprobaron solapes y acceso a objetivos antes y después de acomodar sillas. El número 24 y las llaves del banco permanecen.

La cochera y los pasos tienen firme gris; la terraza, cerámica sencilla; el jardín conserva su pasto delimitado y árboles de sombra. Se sustituyó la fila de arbustos iguales por tamaños distintos. Se mantienen los vecinos, azoteas, tinacos y poste existentes. Se añadió rampa visual de banqueta, lavadero de cemento mate con ranuras y soportes, caja junto a la hielera y dos blocks sueltos en servicio. La luz de la quinta se neutralizó ligeramente para distinguir el block gris del aplanado crema; conserva dirección, intensidad y sombras.

**Departamento.** Se conservó íntegramente la distribución jugable. Se cambiaron acabados de piso y paredes a beige/crema, juntas, cortinas con pliegues y protección de herrería en la ventana principal. Se añadió una fachada vecina cercana con azotea y tinaco, manteniendo el exterior continuo anterior. El ventilador está junto al sofá: plástico crema, rejilla abierta, aspas azules y botonera de la textura. Garrafón y trapo acompañan la tarja. No se añadió el lavadero de cemento al departamento: no hay un espacio de servicio que lo justifique sin invadir la planta; su tarja sigue en uso.

**Salón.** Fachada y acabados sencillos, herrería oscura y piso cerámico económico conservando el arreglo previo del suelo sin solape. Letrero «Las Bugambilias» sobre tablero sólido delante de la marquesina, recepción de Marisol y señal de servicio. Caja de refrescos junto a cocina. Se conservaron mesas redondas, manteles, sillas con moños, globos, XV, pastel, DJ y los pasos entre zonas. No se convirtieron sillas ni se añadieron tareas.

## Modelos y recursos

Fuentes: `Assets/_Project/Art/Models/Colonia/{Botanas,Block,Ventilador,CajaRefrescos,Lavadero,Vocho}`. Los 22 archivos fuente encontrados en los seis ZIP se conservaron exactamente; comprobación por hash en [SourceFiles.json](Verification/ColoniaHud/SourceFiles.json).

| Prefab en `Assets/_Project/Prefabs/Colonia` | Triángulos fuente → preparados | Dimensión aplicada |
|---|---:|---|
| `Botanas.prefab` | 901,540 → 32,000 | 0.25 m de alto de pie |
| `Block.prefab` | 29,996 → 2,000 | 0.40 m de ancho |
| `Ventilador.prefab` | 473,646 → 14,000 | 1.35 m de alto |
| `CajaRefrescos.prefab` | 10,818 → 10,818 | 0.42 m de alto |
| `Lavadero.prefab` | 53,360 → 16,000 | 1.40 m de ancho |
| `Vocho.prefab` | 479,832 → 42,000 | 4.05 m de largo |

Mallas, materiales URP/Lit y texturas de superficie compartidos en `Assets/_Project/Art/Colonia`. La escala y orientación se aplican en hijos del prefab, con el mínimo vertical de la malla en el apoyo. Colliders simples en los modelos que lo necesitan; no hay MeshCollider complejo. El ventilador es estático. Se verificó visualmente que la reducción conserve la rejilla y la lectura de las aspas azules.

La caja mantiene posiciones, UV y 10,818 triángulos; se separaron índices de vidrio en una segunda submalla. La selección conserva superficies rojas y la banda de etiquetas con el material original; el material adicional de vidrio usa gris verdoso `(0.58, 0.64, 0.60)` y brillo suave. No se tiñó toda la textura. Véase [CajaMateriales.json](Verification/ColoniaHud/CajaMateriales.json).

Se integraron **tres bolsas de papas por contrato**, nueve en total, con poses variadas. Se sustituyeron hijos visuales de grupos de basura existentes, conservando raíces, IDs, colliders originales, distribución y registro del contador. En XV se conservaron los restos de confeti vinculados: al recoger el grupo desaparece todo. No aumentaron los conteos. Las latas Meshy de 0.20 m y las caguamas La Desvelada de 0.45 m permanecen intactas.

La preparación de mallas usó simplificación con UV mediante herramientas locales, sin añadir paquetes a Unity. Procedimiento en [README_Colonia.md](Tools/README_Colonia.md) y [OptimizeColonia.py](Tools/OptimizeColonia.py). Las fotografías del usuario se usaron como referencia de construcción del block; las superficies repetibles se generaron técnicamente en C#.

## HUD y SinRastro

- Un bloque compacto arriba a la izquierda: nombre en altas/bajas, porcentaje real y barra fina verde. Se retiró la tarjeta duplicada de porcentaje.
- Herramienta activa con icono y nombre abajo a la izquierda, libre la esquina de la bolsa. Selector 1/2/3 durante 1.6 segundos al cambiar; conserva el nombre de la mejora equipada.
- Indicación breve junto a la mira: recoger, colocar, soltar o limpiar según la acción real. Una sola barra local durante el contacto válido; no aparece solo por apuntar a una mancha.
- Tab contiene categorías, pesos del progreso, extras, pistas, repetición sin pago, controles y detalles de R, incluidas las pocas tareas pendientes.
- R y recarga compactos. Mensajes temporales arriba a la derecha; duración según longitud y congelada al pausar. Las ayudas no compiten con el mensaje, la interacción o una confirmación breve.
- Historial de mensajes de la **misión activa** en la pestaña Mensajes de SinRastro. El registro histórico de campaña anterior se conserva. Los nuevos avisos locales no se persistieron entre reinicios: no se cambió el esquema de guardado.
- Controles completos en `Esc > Partida > Ayuda y controles`, también accesibles desde el inicio. Se conservaron las acciones anteriores de pausa, opciones, guardado, reinicio, salida, contratos y tienda con confirmación.

La presentación compacta se activa en las tres escenas oficiales. Las escenas históricas conservan su configuración anterior.

## Verificación ejecutada

Se usó una copia aislada del proyecto con la misma versión de Unity, renderizado DX11 y los mismos Assets, Packages y ProjectSettings. No se cerró el Editor del usuario ni Unity Hub. Todas las pruebas de campaña utilizaron perfiles temporales; no se usó el perfil personal.

Antes de integrar el arte se creó un checkpoint temporal por contrato con una bolsa objetivo recogida, otra pendiente, una mancha parcial y un mueble colocado. Se conservaron los manifiestos y se probaron clones de esos perfiles después de los cambios. En cada contrato se comprobó:

1. Huella idéntica a la anterior, mismos IDs y conteos; residuo recogido ausente, densidad exacta de la máscara parcial y mueble realmente colocado.
2. Saldo y mejora de esponja conservados.
3. R reconoce la bolsa pendiente. E recoge cada bolsa restante, aumenta el contador una vez y desactiva todo el grupo. Guardar y volver desde SinRastro mantiene ausentes las tres bolsas.
4. Recogida y colocación con E de un mueble por contrato; en quinta, silla destinada a una pila. Estado colocado conservado tras cargar.
5. Limpieza real con esponja a 1080p y 720p, barra solo durante contacto y pausa/reanudación sin continuar limpiando automáticamente.
6. Apertura/cierre de ayuda en pausa y comprobación de que los textos de Tab caben en sus áreas.
7. Recogida con E de las llaves de la quinta y acercamientos a modelos de servicio, ventilador y ventana.

Resultados XML y revisión visual final en `Documentation/Verification/ColoniaHud`:

| Ejecución | Resultado | Evidencia |
|---|---:|---|
| Registro de las vistas y checkpoints previos a integrar el arte | 1/1 Play Mode | [Before.xml](Verification/ColoniaHud/Before.xml) |
| Prefabs, materiales, conteos, ausencia de solapes, acceso a todos los objetivos de quinta, suelo del salón, latas y letreros | 26/26 Editor | [EditorFinal.xml](Verification/ColoniaHud/EditorFinal.xml) |
| Pausa 30, checkpoints 9, SinRastro/compras 6, resaltado 4, latas 1 e integración nueva 1 | 51/51 Play Mode | [PlayFinal.xml](Verification/ColoniaHud/PlayFinal.xml) |
| Repetición final de la integración/HUD y reconstrucción de la vista anterior de recepción | 2/2 Play Mode | [VisualFinal.xml](Verification/ColoniaHud/VisualFinal.xml) |
| Contacto real, pausa, herramientas, recogida, colocación y checkpoint parcial; trapeador en reposo junto a mesas, en los tres contratos | 6/6 Play Mode | [Tools.xml](Verification/ColoniaHud/Tools.xml) |

Son 59 ejecuciones correctas en las tres últimas suites de Play Mode; una repite la revisión de integración tras los últimos ajustes del letrero y la barra. No se presentan como 59 casos diferentes. Se revisaron las capturas finales a 720p/1080p: reposo, limpieza y Tab, más modelos y arquitectura. Los fallos intermedios localizaron el solape de una silla con una posición inicial del coche; esa posición se corrigió y se repitió la comprobación de acceso completa. Los resultados finales de la tabla están todos aprobados.

La auditoría [Audit.json](Verification/ColoniaHud/Audit.json) compara con la fotografía de archivos anterior: no se eliminaron objetos originales, no cambió ningún .meta anterior, IDs, poses de objetivos, recursos de balance, prefabs históricos, Packages ni ProjectSettings. Los dos transforms originales con cambio de pose son exclusivamente el cuerpo/cámara inicial de la quinta. Se actualizaron en su sitio 17 mallas agrupadas anteriores para retirar las superficies visuales sustituidas; sus GUID se conservan. El código C# creado/modificado no contiene comentarios.

## Capturas

Galería con comparativas y HUD: [Comparacion.html](Verification/ColoniaHud/Comparacion.html).

| Vista, misma cámara antes/después | Antes | Después |
|---|---|---|
| Quinta desde portón | [Antes](Verification/ColoniaHud/contrato-02_Entrada_Antes.png) | [Después](Verification/ColoniaHud/contrato-02_Entrada_Despues.png) |
| Quinta desde asador hacia barda | [Antes](Verification/ColoniaHud/contrato-02_Barda_Antes.png) | [Después](Verification/ColoniaHud/contrato-02_Barda_Despues.png) |
| Departamento desde entrada hacia sala | [Antes](Verification/ColoniaHud/contrato-01_Entrada_Antes.png) | [Después](Verification/ColoniaHud/contrato-01_Entrada_Despues.png) |
| Salón desde acceso hacia pista | [Antes](Verification/ColoniaHud/contrato-03_Entrada_Antes.png) | [Después](Verification/ColoniaHud/contrato-03_Entrada_Despues.png) |
| Salón desde recepción hacia pista | [Antes reconstruido](Verification/ColoniaHud/Salon_RecepcionHaciaPista_Antes.png) | [Después](Verification/ColoniaHud/Salon_RecepcionHaciaPista.png) |

Las primeras cuatro parejas se registraron antes de editar y se repitieron con posición, rotación y FOV idénticos. La pareja interior de recepción se reconstruyó después desde el archivo original conservado: se recombinaron sus fuentes geométricas únicamente en memoria para recuperar los lotes anteriores, sin escribir assets compartidos. Se identifica por separado para no presentarla como una captura previa a la intervención. Algunas diferencias de objetos recogidos/colocados pertenecen al checkpoint temporal de la prueba.

Las imágenes `*_GameView_720_*` y `*_GameView_1080_*` son capturas directas de Game View, a 1280 × 720 y 1920 × 1080, en reposo, limpieza y Tab para cada contrato. Las demás son renders de la cámara y Canvas reales durante Play Mode a la resolución indicada. En el controlador automatizado se oculta únicamente la indicación «Cursor liberado» del Editor; el HUD de producción la conserva.

Acercamientos adicionales: [Vocho](Verification/ColoniaHud/Quinta_VochoDesdePorton.png), [lavadero](Verification/ColoniaHud/Quinta_Lavadero.png), [caja](Verification/ColoniaHud/Quinta_CajaRefrescos.png), [ventilador](Verification/ColoniaHud/Departamento_Ventilador.png), [ventana](Verification/ColoniaHud/Departamento_VentanaColonia.png), [letrero](Verification/ColoniaHud/Salon_LasBugambilias.png). Cada contrato tiene además bolsa sin resaltado y resaltada.

## Archivos

- Escenas oficiales indicadas arriba; no se reemplazaron escenas históricas.
- Nuevos recursos fuente/preparados/prefabs en `Art/Models/Colonia`, `Art/Colonia` y `Prefabs/Colonia`, con sus .meta.
- Herramientas de Editor `ColoniaAssetPipeline*`, `ColoniaSurfaceAssets`, `ColoniaBlockWall` y `ColoniaSceneInstaller*`.
- Nuevos `Scripts/UI/CompactMissionHud.cs` y `CompactHudLayout.cs`.
- Ajustes de presentación en `MissionHud`, `CleaningHud`, `ObjectiveHighlightHud`, `MissionFeedback`, `MissionSaveIndicator`, `MissionNotifications` y conexión del panel de extras en `CampaignMissionBridge`.
- Ayuda e historial integrados en `SinRastroApp*`, `SinRastroShell*` y `SinRastroView`.
- Pruebas `ColoniaArtTests`, `ColoniaReviewTests*` y actualización de expectativas visuales de `ObjectiveHighlightPlayTests`; se conservan las comprobaciones de estado real.
- `AGENTS.md`, referencias, documentación, optimizador y evidencias de esta entrega. Inventario de Assets/C# en `Audit.json`.

## Cómo probar desde Unity

1. Sal de Play Mode y deja terminar la importación. Abre `Assets/_Project/Scenes/Hito4A_SinRastro.unity` desde el Project; entra en Play y carga cada contrato desde Contratos. Volver a abrir SinRastro permite cargar las escenas guardadas en disco en lugar de una copia anterior que siguiera abierta en memoria.
2. Para revisar la vista inicial de un contrato sin cambiar tu progreso, usa un perfil de prueba o ejecuta los tests. No hace falta reiniciar tu campaña personal.
3. En quinta, mira la cochera y la barda, rodea el Vocho, recoge las llaves del banco, revisa terraza/lavadero/caja y acomoda una silla en pila.
4. En departamento, revisa desde la entrada la sala, el ventilador junto al sofá y la vista entre cortinas y herrería. En salón, revisa el letrero desde estacionamiento, recepción de Marisol y el paso hacia pista/cocina.
5. Prueba E en bolsas, R antes de recoger, guarda desde Esc, vuelve a SinRastro y continúa. Revisa los residuos ausentes y una mancha que hubieras dejado a medias.
6. Cambia Game View entre 1280 × 720 y 1920 × 1080. Mira sin interactuar, cambia herramientas, limpia, abre Tab y consulta `Esc > Partida > Ayuda y controles`. Los conteos y extras se consultan en Tab.
7. Las pruebas nuevas están en `Window > General > Test Runner`: EditMode `ColoniaArtTests`; PlayMode `ColoniaReviewTests.ReviewColoniaArtHudAndPreviousCheckpoints`. Esta última requiere los manifiestos anteriores de Logs y está pensada para la copia de verificación. No ejecutar el registro «Before» sobre las escenas actuales.

## Límites y revisión personal

No falta ninguno de los seis paquetes aportados. Queda valorar personalmente el aspecto de la colonia, la escala percibida del Vocho y los acabados, y la comodidad del HUD durante una partida libre larga. La evidencia funcional procede de Play Mode automatizado y revisión de capturas, no de una sesión humana completa ni de un benchmark en el equipo final. No se generó una nueva compilación Windows ni clips de esta revisión. No se modificaron las demás etapas artísticas o las mecánicas aprobadas.
