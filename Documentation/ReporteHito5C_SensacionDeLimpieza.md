# Hito 5C — Sensación de limpieza

**Corrección al acercarse a mesas:** [CorreccionRecipientesYTrapeador.md](CorreccionRecipientesYTrapeador.md). La pose de reposo comprueba el volumen del algodón para evitar que penetre o se apoye indebidamente en muebles. Se conserva la limpieza activa del piso, la amortiguación mojada y el mango grueso. El mismo reporte documenta la sustitución de recipientes rojos y el aumento visual de latas/botellas solicitado por el usuario.

**Último ajuste del algodón mojado:** [AjusteTrapeadorMojado.md](AjusteTrapeadorMojado.md). Menos oscilación al caminar o mover la cámara, conservando la animación aprobada al limpiar. Mango aumentado de 2.8 a 3.6 cm. Verificación: 6/6 pruebas de Editor, 24/24 de regresión en Play Mode y 12/12 de repetición final con mango grueso. [Clip de movimiento y limpieza a 1080p](Verification/TrapeadorMojado/Mojado1080.mp4).

**Trapeador vigente con físicas:** [TrapeadorAlgodonConFisicas.md](TrapeadorAlgodonConFisicas.md). Modelo procedural inspirado en la referencia del usuario, con madera, virola azul y algodón denso que cuelga y se deforma por gravedad, inercia y contacto. Se conserva el encuadre inferior. Verificación: **16/16 en Editor y 21/21 en Play Mode**, con perfiles temporales. [Clip de 1080p con HUD y audio](Verification/TrapeadorFisico/Trapeador1080.mp4).

Último ajuste del trapeador: [EncuadreTrapeadorInferior.md](EncuadreTrapeadorInferior.md). Mango de longitud FPS fija que entra por el borde inferior alrededor del 77 % del ancho; aplica a todas las mejoras. [Clip de reposo, contacto y pasadas a 1080p](Verification/TrapeadorInferior/Trapeador1080.mp4). Verificación de este ajuste: 13 pruebas de Editor, 15 de regresión en Play Mode y una matriz de 36 combinaciones entre los tres contratos y cuatro niveles de herramienta; detalles y resultados en el informe enlazado.

**Base de la presentación FPS:** [PresentacionFPS_Hito5C.md](PresentacionFPS_Hito5C.md). Bolsa abierta en el borde inferior derecho, esponja apoyada en el contacto y trapeador diagonal desde fuera de cuadro, sin manos ni brazos FPS. Se mantienen la sombra corporal independiente y su agarre. El documento enlazado contiene los archivos, pruebas, capturas y tres clips de esta corrección.

Verificación de la presentación FPS anterior al ajuste específico del trapeador: **135/135 en Editor**, **70/70 de regresión en Play Mode** y repetición final **18/18** del subconjunto de presentación. Se probaron los tres contratos a 720p y 1080p, mirando al frente, al piso y junto a paredes, con contacto de limpieza, Esc, cadenas, pilas y checkpoints. Los 18 casos son repeticiones de casos incluidos en la regresión. Se conservan diez escenas y todos los GUID originales. Clips con HUD y audio: [Bolsa](Verification/Hito5CFps/Bolsa.mp4), [Esponja](Verification/Hito5CFps/Esponja.mp4), [Trapeador](Verification/Hito5CFps/Trapeador.mp4).

Para probar: salir de Play, esperar la importación, abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity` y entrar a un contrato. No regenerar escenas. Pulsar 1/2/3 y revisar las herramientas a ambas resoluciones; repetir Esc durante un contacto y continuar sin clic. La ejecución fue automatizada en Play Mode con perfiles temporales; queda la valoración personal de comodidad y acabado. El informe vigente enlazado arriba detalla recursos, archivos y pasos.

La corrección anterior de articulaciones se conserva en [CorreccionTrapeadorYSombra.md](CorreccionTrapeadorYSombra.md) como historial. Las cifras y capturas que siguen corresponden a la entrega inicial, no al encuadre vigente.

15 de noviembre de 2026. Unity 6000.6.0f1, URP 17.6.0 e Input System 1.20.0. La entrega termina en Hito 5C.

## Comportamiento implementado

La esponja y el trapeador responden al evento real `ToolCleaningController.ContactChanged`, después de que la limpieza existente haya retirado suciedad. La animación cambia únicamente posición y rotación del hijo visual de la herramienta. La cámara, el raycast, los UV del impacto y el pincel conservan sus valores. Una prueba comprueba que solo cambian las densidades de máscara dentro del área del contacto, aunque la herramienta se mueva.

- **Esponja:** frotado corto de 4.2 ciclos por segundo, con desplazamiento lateral de 3.8 cm y longitudinal de 2.2 cm. La cara de la esponja se orienta sobre la superficie y abarca el punto de contacto. Usa un pequeño giro de muñeca visual. Al soltar, mirar fuera, agotar la suciedad del área o terminar la mancha, cesa el frotado y vuelve suavemente al reposo.
- **Trapeador:** barrido de 1.65 ciclos por segundo, amplitud lateral de 11 cm y longitudinal de 5.5 cm. Su cabeza visual se aproxima al piso en el contacto confirmado y el mango acompaña el barrido. La mira permanece en el HUD. El barrido no arrastra el punto de limpieza.
- **Bolsa:** reacción de 0.22 segundos por acción confirmada. Una recogida de varios grupos produce una sola reacción, un sonido y un aviso con el total. No se bloquea la entrada ni se añade un cooldown a E; otra recogida puede iniciar su reacción inmediatamente.
- **Cambio de herramienta:** entrada corta de 0.20 segundos con descenso/recuperación visual. La selección de 1, 2 y 3 sigue siendo inmediata para la lógica de juego. El nombre de herramienta mejorada y sus beneficios siguen llegando al HUD por los eventos existentes.

La devolución al reposo y la aproximación al contacto usan interpolación temporal. Llevar un mueble, terminar la misión o pausar cancela la respuesta de herramientas. Reanudar no reutiliza un contacto viejo; se necesita la entrada y el contacto que confirme el juego en ese momento.

## Audio y partículas

Se reutilizan los bucles `FrotarEsponja.wav` y `FrotarTrapeador.wav` y la confirmación `ManchaLimpia.wav` de `Assets/_Project/Audio/Prototype/`. La esponja conserva un frotado más rápido y el trapeador un barrido más lento. Se añaden tres sonidos breves de síntesis propia, producidos por C# en `Hito5CAssets`:

| Recurso | Uso |
|---|---|
| `Audio/Hito5C/RecogerBolsa.wav` | Crujido suave de bolsa, una vez por recogida individual o cadena |
| `Audio/Hito5C/SillaAcomodada.wav` | Encaje y confirmación tonal al colocar correctamente |
| `Audio/Hito5C/GolpeSilla.wav` | Golpe grave de plástico al colisionar una silla soltada con Rigidbody |

Los recursos nuevos son WAV PCM mono de 44.1 kHz, de 0.22, 0.28 y 0.34 segundos. Son procedurales propios del proyecto; no se importó audio externo ni música. El golpe físico tiene umbral de velocidad y separación entre impactos, sin añadir ni consumir objetivos. Solo se arma tras una suelta real; un mueble restaurado no reproduce un golpe antiguo al cargar su checkpoint.

Se mantienen los canales de Opciones. `AudioVolumeChannel` ahora aplica el volumen a **todos** los AudioSource del mismo objeto, conservando el volumen base individual y evitando multiplicaciones acumuladas. Esto corrige el emisor existente que reúne el bucle y la confirmación en un solo GameObject. Las fuentes nuevas se registran en el canal de efectos y reciben también el volumen vigente cuando se crean. El volumen general sigue en `AudioListener` y el de música conserva su canal.

Esc detiene realmente los AudioSource de acciones, además de la pausa global existente. Se borran las partículas de contacto y se cancela la animación pendiente. Reanudar no arranca un bucle hasta otro contacto válido. Finalización, reinicio y restauración no generan confirmaciones repetidas de tareas anteriores.

Se reutilizan los emisores y el material de partículas existentes. La limpieza produce partículas pequeñas a 0.015 m del contacto, en espacio mundial, con vida de 0.18 segundos. El trapeador emite menos partículas y algo mayores. Terminar una mancha produce ocho partículas breves en el punto confirmado; colocar un mueble produce ocho en su destino. Los golpes físicos usan su sonido distinto, sin la confirmación de colocación.

## Sombra

No había un modelo humano apropiado: el arte importado del proyecto contiene las sillas y La Desvelada. Se mejoró `Resources/Player/SombraJugador.prefab` conservando su GUID, material y referencias originales.

La silueta tiene cabeza proporcionada, cuello, torso y cadera redondeados, piernas más naturales, brazos con antebrazos y manos. Son 16 renderers, todos en **ShadowsOnly**, sin colliders, Rigidbody ni cuerpo visible a la cámara. Mantiene los pies en la base de la cápsula y la cabeza a su altura.

La marcha usa la distancia realmente recorrida, una zancada visual de 2.8 m y mezcla suave de intensidad entre reposo, caminar y correr. Los desplazamientos laterales orientan el paso; el salto suaviza la flexión de rodillas y brazos; el agachado sigue la altura interpolada del CharacterController. El cuerpo hereda el giro horizontal del jugador. El pitch de la cámara no inclina el cuerpo completo.

Para sustituir esta silueta en una etapa posterior haría falta un FBX de empleado de limpieza estilizado, de aproximadamente 1.8 m, con cuello, cadera, extremidades y manos articuladas, rig Humanoid y licencia propia o compatible con el proyecto. La representación seguiría usando ShadowsOnly. No se incorporó un avatar ajeno, manos FPS ni nuevas animaciones de personaje completo.

## Configuración

Recurso principal: `Assets/_Project/Resources/Tools/RespuestaHerramientas.asset`.

| Campo | Ajuste inicial |
|---|---|
| `spongeFrequency` / `spongeStroke` | 4.2 Hz / (0.038, 0.006, 0.022) m |
| `spongeSideOffset` | 0.045 m, para que la esponja abarque el punto real |
| `mopFrequency` / `mopStroke` | 1.65 Hz / (0.11, 0.003, 0.055) m |
| `contactSideOffset` | 0.14 m para el barrido del trapeador |
| `contactResponse` / `returnResponse` | 18 / 14 |
| `equipDuration` / `pickupDuration` | 0.20 / 0.22 segundos |
| `pickupVolume` / `impactVolume` | 0.50 / 0.60, antes del volumen de Opciones |
| `impactMinimumSpeed` / `impactCooldown` | 0.60 m/s / 0.22 segundos |

Estos campos solo controlan la respuesta visual y sonora. Las velocidades, radios, precios y beneficios de herramientas continúan en los assets de herramientas y campaña. Se mantienen los 3 m base de colocación, las mejoras de guantes, la asistencia de mira, E y las comprobaciones de espacio/visibilidad. No se modificaron las pilas, máscaras, pagos, JSON ni sus versiones.

`Aqui No Paso Nada > Hito 5C > Crear recursos de respuesta ausentes` permite crear recursos que falten sin sobrescribir los configurados. El comando batch y la actualización del prefab de sombra se ejecutaron exclusivamente en la copia aislada; no reconstruyen escenas de campaña.

## Archivos

Creados, con sus `.meta`:

- `Scripts/Tools/ToolResponseSettings.cs`, `ToolViewMotion.cs`, `PickupFeedback.cs`.
- `Scripts/Missions/MissionPolish.cs` y `Scripts/Furniture/FurnitureImpactFeedback.cs`.
- `Editor/Hito5CAssets.cs`.
- `Resources/Tools/RespuestaHerramientas.asset`, carpeta y metadatos.
- `Audio/Hito5C/`, sus tres WAV y metadatos.
- `Tests/Editor/Hito5CAssetTests.cs`, `Tests/PlayMode/Hito5CSensationTests.cs` y `Hito5CSensationTests.Capture.cs`.

Modificados, bajo `Assets/_Project/`:

- `Scripts/Cleaning/ToolCleaningController.cs`: datos del contacto y cierre visual al terminar, sin cambiar el pincel.
- `Scripts/Cleaning/CleaningFeedback.cs`: cancelación, canales existentes y partículas/confirmaciones.
- `Scripts/Tools/ToolInventory.cs`: acceso explícito a la vista de cada herramienta.
- `Scripts/Campaign/TrashChainPickup.cs`: publica una sola confirmación con el total, también para un grupo.
- `Scripts/Campaign/MissionGearUpgrades.cs`: conexión explícita del resultado de cadena con el feedback.
- `Scripts/Furniture/FurniturePlacementFeedback.cs` y `FurnitureDropBody.cs`: confirmación diferenciada y armado/desarmado del golpe, conservando la física.
- `Scripts/Missions/MissionManager.cs`: incorpora la presentación de esta entrega en ejecución.
- `Scripts/Player/AudioVolumeChannel.cs`, `PlayerShadow.cs`, `PlayerShadowBody.cs` y `Resources/Player/SombraJugador.prefab`.
- `Tests/PlayMode/PlayerShadowTests.cs`, el ensamblado de pruebas y `Tests/Editor/XvSceneTests.cs`. La referencia a Unity.Collections es solo para capturar audio en pruebas; ya forma parte de las dependencias existentes. La prueba antigua del salón prohíbe las sillas Meshy, permitiendo la botella Meshy aprobada.

Además: `AGENTS.md`, este reporte y `Documentation/Verification/Hito5C/`. Ninguna escena oficial o histórica se modificó. Se conserva la presentación y lógica de SinRastro de Hito 5B.

## Verificación ejecutada

| Ejecución final | Resultado | Evidencia |
|---|---|---|
| Suite completa de Editor | **124 / 124**, cero fallos | [EditMode.xml](Verification/Hito5C/EditMode.xml) |
| Suite completa de Play Mode | **179 superadas**, cero fallos, 6 omitidas | [PlayMode.xml](Verification/Hito5C/PlayMode.xml) |
| Revisión ampliada final de acciones, restauración y clips | **9 / 9**, cero fallos | [FinalActions.xml](Verification/Hito5C/FinalActions.xml) |
| Integridad de assets y representación | Sin cambios de GUID anteriores, escenas, balance, guardados, SinRastro, Packages o URP; sin comentarios C# ni metas faltantes | [Audit.json](Verification/Hito5C/Audit.json) |

Las nueve comprobaciones finales repiten casos de la suite con aserciones adicionales sobre tareas completadas y muebles físicos restaurados, además de renovar los clips; no se suman como nueve casos distintos a las 179 pruebas. Las seis omisiones son los tres grabadores explícitos de checkpoints anteriores, dos generadores explícitos de miniaturas —uno auxiliar conservado en la copia aislada— y una prueba que requiere captura nativa real del cursor. Los checkpoints anteriores sí se cargaron en sus tres pruebas de compatibilidad; no se volvieron a crear.

La primera pasada completa de Editor encontró una expectativa antigua que rechazaba cualquier recurso cuyo nombre contuviera Meshy. Se ajustó para rechazar específicamente las sillas Meshy en el salón, permitiendo la caguama ya aprobada. La repetición completa terminó con 124 pruebas superadas. Los XML de intentos previos se conservan como historial; los resultados vigentes son los tres enlazados en la tabla.

Las pruebas usan la copia aislada `Logs/Hito4CVerification`, perfiles temporales y `CampaignSession.SavePathOverride`; no utilizan las partidas personales. Se conserva la instancia abierta de Unity y Unity Hub. [Audit.json](Verification/Hito5C/Audit.json) contiene el inventario exacto respecto al comienzo de esta tarea y la comparación con la copia probada.

Las pruebas nuevas cargan SinRastro y entran desde él a los tres contratos. En cada uno comprueban:

1. Selección con 1, 2 y 3; frotado válido, movimiento visual y máscara localizada sin cambiar la orientación de cámara.
2. Detención al soltar clic y al mirar fuera, reposo suave y reanudación por contacto actual.
3. Esc durante el frotado, congelación de la mancha, bucle detenido y retorno sin sonido hasta pulsar otra vez.
4. Trapeador con otro bucle, cabeza cerca del piso y partículas en el contacto.
5. Recogida mediante E y una sola reacción/confirmación.
6. Transporte y colocación de una silla mediante E, con confirmación distinta del impacto físico.
7. Guardar una mancha parcial, basura y mueble colocado, volver a SinRastro y cargar: densidades exactas, huella igual, objetos restaurados, sin repetir audio ni animaciones.
8. Completar una mancha recorriendo su máscara con la herramienta normal; una sola confirmación. Soltar una silla con físicas, registrar impacto sin contarla como colocada, comprobar volúmenes, guardar y cargar ambos estados sin repetir la confirmación ni el golpe, y reiniciar sin efectos antiguos.

También se comprueban una recogida triple **de grupos existentes del salón**, con un único aviso +3; una pila completa de cinco sillas de la quinta colocadas con E en orden inverso; y la silueta de pie y agachada bajo la luz real de las escenas. Las pruebas de sombra existentes cubren caminar, saltar, agacharse, giro horizontal, independencia del pitch, ausencia de física y destrucción al cambiar de nivel.

Durante la preparación se detectó una conexión dependiente del orden de `Start`: la cadena ya retiraba tres grupos, pero el aviso podía escuchar la recogida individual. Se sustituyó por una conexión explícita desde la inicialización de mejoras, válida antes o después de crear el feedback. La prueba verifica tanto los tres objetivos como una sola confirmación con el total.

## Clips y capturas

Los tres clips muestran **150 fotogramas a 30 fps**, capturados renderizando la cámara real de Play Mode, con su HUD. El audio es la salida nativa del motor, registrada con [AudioRenderer de Unity](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/AudioRenderer.html), sin añadir sonidos en edición. La codificación MP4 usa FFmpeg únicamente como herramienta de entrega fuera de Assets; no se añadió un paquete al juego.

- [Departamento: esponja, trapeador, pausa y reanudación](Verification/Hito5C/contrato-01_HerramientasYAudio.mp4).
- [Quinta: herramientas y audio](Verification/Hito5C/contrato-02_HerramientasYAudio.mp4).
- [Salón: herramientas y audio](Verification/Hito5C/contrato-03_HerramientasYAudio.mp4).

Secuencia aproximada: 0–1.5 s esponja; 1.5–2 s reposo; 2–3.33 s trapeador; 3.33–4 s SinRastro en pausa; después, reanudación y contacto de trapeador. El recorrido mueve la mira entre zonas pendientes. Los WAV capturados y las medidas de audio están en la misma carpeta; [Media.json](Verification/Hito5C/Media.json) comprueba señal de ambas herramientas, silencio durante la pausa y señal posterior al reanudar.

El audio capturado es estéreo a 48 kHz, de 4.992 segundos por clip, con señal RMS de aproximadamente 0.0143 para esponja, 0.0157 para trapeador y **0 durante el tramo interior de pausa**. Son medidas de la salida capturada, no una valoración perceptiva del sonido. Se ocultó únicamente el aviso de cursor liberado de la ejecución batch para permitir ver las herramientas; no se simula que haya habido captura nativa del mouse.

Capturas:

- [Esponja en la quinta](Verification/Hito5C/contrato-02_01_Esponja.png), [trapeador](Verification/Hito5C/contrato-02_03_Trapeador.png) y [pausa](Verification/Hito5C/contrato-02_02_PausaSinAudio.png).
- [Cadena de tres grupos en el salón](Verification/Hito5C/contrato-03_08_CadenaTresGrupos.png).
- [Pila de cinco sillas](Verification/Hito5C/contrato-02_08_PilaCincoSillas.png).
- [Sombra de pie en la quinta](Verification/Hito5C/contrato-02_09_SombraDePie.png) y [agachada](Verification/Hito5C/contrato-02_10_SombraAgachado.png).
- [Sombra dentro del salón](Verification/Hito5C/contrato-03_09_SombraDePie.png) y [agachada](Verification/Hito5C/contrato-03_10_SombraAgachado.png).
- SinRastro conservado: [Contratos a 720p](Verification/Hito5C/SinRastro_1280x720_Inicio_Contratos.png), [Tiendita en pausa a 1080p](Verification/Hito5C/SinRastro_1920x1080_Pausa_Tiendita.png) y [confirmación de compra](Verification/Hito5C/SinRastro_1280x720_Inicio_ConfirmarCompra.png).

## Reproducción personal en Unity

1. Esperar la importación y abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity`. Pulsar Play y continuar un contrato disponible. No hace falta regenerar escenas ni crear otra partida personal.
2. Pulsar 2, apuntar a una zona sucia que requiera esponja y mantener clic. Recorrer la mancha: comprobar el frotado corto, la limpieza bajo la mira y su sonido. Soltar o mirar fuera debe detenerlo y devolver la herramienta.
3. Volver a frotar y pulsar Esc mientras se mantiene el clic. En SinRastro debe desaparecer el sonido continuo. Soltar el clic durante la pausa, continuar y comprobar que queda en silencio hasta una acción válida nueva. Revisar que la Tiendita y el nombre de la mejora equipada siguen funcionando.
4. Pulsar 3 y barrer una mancha de piso: comparar movimiento y sonido con la esponja, comprobar la mira y recorrer toda la superficie hasta la confirmación.
5. Pulsar 1 y recoger varios residuos seguidos con E. Si se dispone de bolsa grande o industrial, buscar grupos cercanos y visibles en el salón: una cadena debe mostrar su total con una sola reacción. La reacción no debe exigir esperar para volver a recoger.
6. Cargar una silla y colocar con E cerca de la silueta. En la quinta, completar una pila. Cargar otra silla y pulsar E fuera del destino: debe caer con físicas y sonar al golpear, conservando el objetivo pendiente.
7. En Opciones, bajar Efectos y General: comprobar ambas herramientas, recogida, finalización, colocación y golpe. Cambiar Música no debe controlar estos efectos.
8. Guardar desde Esc con una mancha parcial y un mueble colocado, volver a SinRastro y continuar. Revisar el patrón de la mancha y el escenario real, además de los contadores. No debe sonar una tarea anterior al cargar ni al reiniciar.
9. Bajo el sol de la quinta y en una zona iluminada del salón, mirar la sombra al caminar, correr con Shift, saltar y agacharse con Ctrl. Girar el cuerpo y mirar arriba/abajo: la sombra debe seguir el giro horizontal conservando el cuerpo vertical.

## Límites de la comprobación

Los recorridos son automatizados en Play Mode con Input System simulado, raycasts reales, posiciones libres comprobadas y perfiles temporales. Los clips acreditan movimiento y salida de audio del motor; no acreditan una sesión manual con captura nativa del cursor.

Queda por valorar personalmente la comodidad del ritmo repetido, el timbre y volumen con audífonos/altavoces, el tamaño visual de las herramientas y la silueta al correr en el equipo de juego. Se reutilizan las vistas geométricas provisionales de herramientas y la silueta mejorada; no se presenta un personaje riggeado nuevo como arte final. No se realizó una compilación ejecutable de Windows ni una medición de FPS en esta entrega.
