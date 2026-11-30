# Hito 3.5 — revisión del escenario de La peda del viernes

Fecha: 25 de octubre de 2026. Las mecánicas de Hito 3 fueron aprobadas manualmente por el usuario. Esta entrega revisa distribución y apariencia del mismo contrato; su valoración visual y comodidad final quedan pendientes de la prueba del usuario. No inicia Hito 4.

## Escena entregada y conservación

La revisión ya está generada en **`Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity`**. Se creó como copia independiente de Hito 3 para cumplir la instrucción de no sobrescribir escenas anteriores. `Hito3_LaPedaDelViernes.unity` sigue disponible para comparar y conserva sus bytes y GUID, igual que SampleScene, Hitos 1 y 2 y todos los metadatos existentes.

Se conservaron **16 residuos, 7 manchas y 2 sillas transportables**, sus identificadores y sus registros en los contadores. No cambió ningún script de juego. Se mantienen movimiento, salto, agacharse, interacción, detección tolerante, limpieza localizada con multiplicador 2, transporte, objetivos, tutorial, mensajes, resultados, pago de referencia y reinicio.

Verificado en los archivos locales: Unity **6000.6.0f1**, URP **17.6.0**, Input System **1.20.0** y uGUI/TextMeshPro **2.6.0**. No se añadieron paquetes ni se modificaron ProjectSettings, Packages o configuraciones URP.

## Nuevo layout

La planta pasa de unos 12 × 12 m a **8.8 × 9.2 m**. Se reduce el espacio vacío y se elimina la pared central larga que separaba las zonas en dos mitades. Un recorrido central comunica la entrada, sala, comedor y acceso a la cocina.

- **Entrada:** acceso breve con puerta enmarcada, filtro lateral, consola para llaves y cartas. Permite ver el desorden de la sala y el comedor desde el inicio.
- **Sala a la izquierda:** sofá junto a ventana, tapete que delimita la zona, mesa de centro y mueble de televisión al fondo. El mobiliario organiza la reunión y deja libre su costado hacia la circulación central.
- **Rincón de estudio:** escritorio con laptop cerrada, libros y corcho de pendientes cerca de la entrada. Da contexto a la vida de estudiante y evita que esa esquina sea un vacío sin función.
- **Comedor a la derecha:** mesa próxima a cocina y refrigerador. Los dos destinos de las sillas están alrededor de esa mesa, donde tiene sentido devolverlas.
- **Cocina semiabierta al fondo:** muebles laterales y posteriores en L, barra corta, tarja, grifo, parrilla y refrigerador. El piso de loseta salvia y marfil diferencia la zona sin levantar otra habitación cerrada.

La circulación se comprobó antes y después de acomodar las sillas. El barrido de accesibilidad parte de la entrada, considera una cápsula de jugador y busca posiciones desde las que enfocar cada objetivo a menos de 2.5 m. También comprueba que existen aproximaciones a los destinos de las sillas.

## Distribución del desastre

Se conservaron cuatro botellas, cinco latas, tres vasos y cuatro cajas. Las cajas ahora tienen forma y gráfica de pizza; latas y vasos incorporan tapas, bandas y bordes para reconocerlos mejor.

La basura se agrupa alrededor de las actividades de la fiesta: bebidas y pizza en sofá y mesa de centro, una lata frente al televisor, comida y botella en comedor, restos en barra/parrilla y pequeños rastros junto a entrada y escritorio. La distribución evita llenar el recorrido central con objetos solo para alcanzar una cuota.

Las **cuatro manchas de superficies** corresponden a mesa de centro, comedor, barra y encimera lateral. Las **tres del suelo** quedan frente a la sala, cerca del comedor y dentro de la cocina. Sus tamaños se ajustaron a los muebles nuevos para que no sobresalgan sobre superficies inexistentes. La resistencia, herramientas, umbral de completado y lógica de limpieza siguen iguales.

Una silla quedó junto al frente de la sala y otra cerca del recibidor derecho. Las siluetas conducen al comedor. No se añadieron muebles transportables adicionales ni objetos de basura decorativos idénticos que no puedan recogerse.

## Identidad visual y detalles ambientales

Se usó una paleta compartida de yeso cálido, verde petróleo, madera miel, tapiz oliva y acentos coral/mostaza. Las paredes tienen lambrín, cenefa y algunos zoclos. El tapete separa la sala; las losetas distinguen la cocina. Ventanas, cortinas, un techo provisional y lámparas dan límites interiores más legibles que el recinto abierto anterior.

El sofá tiene asientos y respaldo separados, cojín torcido y brazos. La cocina incorpora frentes, tiradores, tarja, grifo y quemadores. Todos siguen siendo modelos de geometría básica.

El papel picado, libros apilados, laptop, notas de renta y llaves ayudan a identificar el lugar. El letrero **«ERA GRUPO DE ESTUDIO»**, la televisión **«SIN SEÑAL / NI RECUERDOS»** y el aviso del refrigerador **«NO ABRIR / YA PAGA RENTA»**, junto con una chancla arriba, aportan humor ambiental sin crear sistemas narrativos nuevos.

Se ajustó la luz de la copia y se añadieron dos luces provisionales de ambiente. El techo no proyecta sombra para sostener esta iluminación de trabajo; las ventanas son representaciones opacas sencillas. No hay horneado final, postprocesado nuevo ni una propuesta de iluminación definitiva.

## Evaluación del rediseño

| Aspecto | Mejora observada y evidencia | Validación pendiente |
| --- | --- | --- |
| Claridad espacial | Entrada con vista a ambas áreas; sala, comedor y cocina tienen muebles ancla. La planta permite leer su relación sin pared divisoria larga. | Si el usuario comprende el recorrido al entrar por primera vez. |
| Legibilidad de objetivos | Restos agrupados por uso, pizza/latas/vasos más reconocibles y manchas sobre encimeras claras. Las pruebas alcanzaron los 25 objetivos. | Visibilidad a distintos tamaños de Game y facilidad de descubrir el último residuo. |
| Sensación de lugar real | Puerta, ventanas, techo, estudio, televisión, cocina equipada y detalles cotidianos dan función a las esquinas. | La credibilidad y personalidad del departamento son una valoración del usuario. |
| Coherencia visual | Materiales compartidos, pisos diferenciados y acentos controlados, revisados en capturas reales de Unity. | Preferencias de color, escala aparente y densidad de decoración. |
| Comodidad al trabajar | Rutas conectadas con sillas fuera de lugar y ya acomodadas; interacción de los 16 residuos, barrido de las siete manchas y colocación de ambas sillas aprobados automáticamente. | Sensación del transporte y limpieza por zonas durante una partida normal. |

Imágenes exportadas por Unity y revisadas:

- [Entrada con HUD](Verification/Hito3_5_Entrada.png).
- [Sala y detalles](Verification/Hito3_5_Sala.png).
- [Cocina](Verification/Hito3_5_Cocina.png).
- [Vista de distribución](Verification/Hito3_5_Distribucion.png).
- [Planta](Verification/Hito3_5_Planta.png).
- [Resultados al 100 %](Verification/Hito3_5_Resultados.png).

Las vistas de planta/distribución ocultan temporalmente el techo, el HUD y la herramienta solo durante la exportación. Las otras vistas de detalle también ocultan el HUD para inspeccionar el escenario. La escena entregada conserva el techo y la interfaz normal. Las imágenes iniciales anteriores siguen en `Documentation/Verification/Hito3_Entrada.png` y `Hito3_Departamento.png` para comparación.

## Archivos creados

Todas las rutas de Assets parten de la raíz del proyecto e incluyen sus .meta correspondientes.

| Grupo | Archivos |
| --- | --- |
| Escena | `Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity` |
| Datos de la copia | `Assets/_Project/ScriptableObjects/Missions/LaPedaDelViernes_Revision.asset` |
| Generador | `Assets/_Project/Editor/MissionRevisionGenerator.cs` |
| Geometría y materiales | `Assets/_Project/Editor/RevisionGeometry.cs` |
| Distribución y mobiliario | `Assets/_Project/Editor/ApartmentRevisionBuilder.cs` |
| Ambientación | `Assets/_Project/Editor/PartySetDressingBuilder.cs` |
| Ubicación y representación de objetivos | `Assets/_Project/Editor/RevisedObjectivesBuilder.cs` |
| Pruebas | `Assets/_Project/Tests/Editor/RevisionSceneTests.cs`, `Assets/_Project/Tests/PlayMode/RevisionCleaningTests.cs` |
| Materiales | `Assets/_Project/Materials/MissionH3_5/`, 18 materiales URP independientes |
| Documentación | `Documentation/ReferenciaHito3_5.md`, este reporte, seis PNG y resultados/auditoría `Documentation/Verification/Hito3_5*` |

Materiales: AzulejoSalvia, Carbon, CojinMostaza, Coral, HojaVerde, JuntaLoseta, LataAzul, LibrosAzul, LosetaArena, MaderaMiel, Marfil, MetalMate, PapelMostaza, PapelRosa, Petroleo, TapizOliva, VidrioAzul y YesoCalido, todos .mat.

## Archivos modificados

- `Assets/_Project/Tests/PlayMode/MissionGameplayTests.cs`: ahora ejecuta los ocho casos de misión tanto en la escena original como en la revisión. La posición inicial de la prueba de recoger silla se deriva del propio mueble para admitir ambas distribuciones.
- `AGENTS.md`: registra las mecánicas aprobadas, el alcance Hito 3.5 y la conservación de escenas anteriores.
- `README.md`: acceso a la escena revisada, controles e instrucciones para comparar.

El único archivo de Assets preexistente que cambió durante esta iteración es esa clase de pruebas. El generador parte de una copia, mantiene las referencias a los sistemas aprobados, crea datos propios para la ruta nueva y conserva los assets originales. Sus opciones de abrir y crear copia respetan cambios sin guardar y evitan sobrescrituras silenciosas. Los constructores de geometría son herramientas de Editor; no añaden comportamiento durante la partida.

## Pruebas ejecutadas

Se utilizó Unity real en la copia aislada `Temp/Hito2Verification`, preservando el Editor del usuario. La revisión se generó allí y se trasladaron al proyecto únicamente su escena, materiales y datos nuevos con los mismos metadatos. La auditoría compara los Assets, Packages y ProjectSettings entregados con los de la copia probada.

| Comprobación | Resultado |
| --- | --- |
| Compilación de juego, Editor y pruebas | Correcta con Unity 6000.6.0f1. |
| Generación y guardado | Escena nueva generada con 16 residuos, 7 manchas y 2 sillas. |
| Edit Mode completo | **35 aprobadas, 0 fallidas**: 31 anteriores y cuatro casos de revisión. |
| Play Mode completo | **40 aprobadas, 0 fallidas, 1 omitida**: pruebas anteriores, ocho casos de misión repetidos sobre la revisión y dos casos de recogida/limpieza del nuevo escenario. |
| Accesibilidad | Recorrido de cuadrícula de 0.2 m con cápsula desde la entrada; raycast a los 25 objetivos y aproximación a ambos destinos. |
| Circulación con sillas colocadas | Entrada, estudio, sala, comedor y cocina siguen conectados; los objetivos conservan acceso. |
| Recogida | Los 16 residuos se recogen desde posiciones libres mediante PlayerInteractor, con sus comprobaciones de cámara, distancia y obstrucción. |
| Limpieza | Las siete manchas se completan apuntando y barriendo su superficie mediante ToolCleaningController y la herramienta correcta. No se usa un borrado global para esta prueba. |
| Transporte y misión | E recoge/cancela, colocación propia y automática, bloqueos por paredes/destino ocupado, restricciones al cargar, conteo único, Tab/tutorial/mensajes, finalización al 100 %, botones y reinicio verificados también en Hito 3.5. |
| Conservación | SHA-256 sin cambios en escenas anteriores, scripts de juego, metadatos existentes, acciones de la plantilla, Packages o ProjectSettings. Sin archivos eliminados, GUID duplicados, .meta faltantes ni comentarios C#. |
| Render | Seis capturas con Direct3D11; la exportación también completó la misión y mostró resultados. |

Evidencias: [Edit Mode XML](Verification/Hito3_5EditMode.xml), [Play Mode XML](Verification/Hito3_5PlayMode.xml) y [auditoría](Verification/Hito3_5Audit.json).

La prueba omitida exige captura física del cursor en una ventana enfocada; el modo batch no la reproduce. Las demás pruebas usan entrada sintética o estados de captura controlados. Las comprobaciones de recorrido no sustituyen una partida humana: usan posiciones de una cuadrícula y la integración prueba interacción/limpieza desde puntos libres. Los casos de misión completan algunos objetivos directamente para comprobar el estado final y reinicio.

La exportación visual terminó con salida 0. Como en las exportaciones anteriores, Unity emitió una excepción interna del indexador `UnityEditor.Search.SearchDatabase` al arrancar la copia; no procede del juego. No hubo fallos de compilación ni de las suites aprobadas.

## Abrir y probar en Unity

1. Usa **`C:\Proyectos\AquiNoPasoNada`** con **Unity 6000.6.0f1**. Detén Play y espera a que termine la importación/compilación. Guarda cualquier trabajo propio pendiente.
2. En Project abre **Assets > _Project > Scenes > Hito3_5_LaPedaDelViernes**. Ya está creada. También puedes usar **Aqui No Paso Nada > Hito 3.5 > Crear o abrir escenario revisado**.
3. Pulsa **Play** y haz clic en **Game**. La consola debe estar libre de errores de scripts. No hace falta regenerar Hito 3 ni cerrar Unity Hub.
4. Recorre la entrada, estudio, sala, comedor y cocina con **WASD** y mouse. **Shift** corre; **Espacio** salta; **Ctrl izquierdo mantenido** agacha. **Escape** libera el cursor y clic en Game lo recupera.
5. Con **1 Bolsa**, apunta y pulsa **E** para los residuos. Revisa sofá, mesas, escritorio, cocina y rastros junto a entrada/comedor. El total debe seguir en **16**.
6. Con **2 Esponja**, limpia mesa de centro, comedor, barra y encimera. Con **3 Trapeador**, limpia las tres manchas del suelo. Mantén clic y recorre la suciedad. Se conserva el multiplicador **2**.
7. Lleva la silla coral de la sala y la silla petróleo del recibidor derecho hasta sus siluetas en el comedor. **E** inicia/cancela. Acércate a menos de 1 m sin ocupar el destino; la colocación es automática. No debes poder correr ni usar herramientas al cargar.
8. Usa **Tab** para objetivos y comprueba que tutorial, contadores y mensajes siguen funcionando. Recorre otra vez el paso central después de acomodar ambas sillas.
9. Termina **16/16, 7/7 y 2/2**. Comprueba los resultados al **100 %**, el pago de referencia de **$350**, el inicio provisional y el reinicio a **0 %**.
10. Para comparar, detén Play y abre **Hito3_LaPedaDelViernes**, la escena original intacta. Abre una versión a la vez. La escena recomendada para esta revisión es **Hito3_5_LaPedaDelViernes**.
11. Para repetir pruebas abre **Window > General > Test Runner** y ejecuta **Run All** en EditMode y PlayMode, guardando antes cualquier escena propia en edición.

El menú **Hito 3.5 > Crear una copia nueva** construye otra versión con nombre único y datos independientes. Abrir la revisión existente no la regenera ni reescribe sus ajustes.

## Límites y trabajo de Hito 5

Quedan para Hito 5 modelos definitivos, texturas y materiales finales, ventanas/interior exterior más elaborados, iluminación física y horneado final, postprocesado, audio final, animaciones y optimización para distribución. Los props de esta entrega son geometría básica y muchos detalles decorativos no tienen colisión propia; los volúmenes principales sí la tienen. No se añadieron economía, tienda, guardado, SinRastro completo, otro contrato ni sistemas nuevos de gameplay.

No se generó una compilación Windows ni se midieron rendimiento final o duración de una partida. La lista de escenas del perfil de compilación permanece intacta; una build futura necesita incluir la revisión elegida. La duración objetivo de 8–10 minutos no está validada y deberá revisarse con la nueva distribución.

El siguiente paso es una partida manual centrada en si la distribución resulta natural, si se localizan los últimos objetivos sin frustración y si la decoración tiene la identidad esperada. Las pruebas automáticas respaldan la accesibilidad y continuidad de las mecánicas; la aprobación visual de Hito 3.5 corresponde al usuario.
