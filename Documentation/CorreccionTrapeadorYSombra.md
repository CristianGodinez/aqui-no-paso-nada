# Corrección del trapeador y la sombra del jugador

> Revisión posterior vigente: [PresentacionFPS_Hito5C.md](PresentacionFPS_Hito5C.md). Se retiraron las manos y brazos de la vista FPS por petición del usuario. Las referencias a manos visibles y los clips de este documento describen la revisión histórica anterior; la continuidad anatómica y el agarre de la sombra se conservan.

15 de noviembre de 2026. Revisión de Hito 5C, Unity 6000.6.0f1 y URP 17.6.0. Atiende el trapeador que parecía moverse solo, las extremidades separadas y la sombra del objeto flotando.

## Causa y corrección

La respuesta anterior desplazaba una herramienta corta hasta la mancha sin mostrar quién la sujetaba. Además, las vistas de herramientas próximas a la cámara proyectaban sus propias sombras, mientras los brazos del cuerpo permanecían en reposo. La bolsa podía aparecer como un objeto separado de la persona.

Las cápsulas de brazos y piernas se alargaban exactamente hasta sus extremos de referencia. Sus puntas redondeadas tienen sección casi nula: tocar dos puntas no garantiza continuidad de la silueta, especialmente con el sesgo de sombras. Los hombros también quedaban fuera de la superficie redondeada del torso.

Ahora:

- El trapeador tiene un mango de **1.8 m**, unión y cabezal de algodón formado por tubos curvos. Dos manos cerradas sobre el mango lo sujetan a distinta altura; brazos, antebrazos, muñecas y manos acompañan el barrido. El agarre se aproxima cuando se trabaja cerca del jugador para que ambas manos permanezcan dentro del encuadre. La mira sigue visible.
- La animación prioriza empujar y recoger el trapeador: **1.15 ciclos/s**, amplitud longitudinal de **0.14 m** y lateral de **0.06 m**. El retorno, la pausa y las transiciones mantienen los eventos existentes. La geometría del algodón se apoya en la superficie física bajo la mancha, sin cambiar el impacto que usa la limpieza.
- Se muestran manga verde y manos estilizadas. Se utiliza una mano para la bolsa y la esponja. Esta presentación no concede mejoras de guantes ni cambia sus estadísticas.
- Las herramientas y los brazos FPS tienen `ShadowCastingMode.Off`. La sombra utiliza su propio trapeador, bolsa o esponja con `ShadowsOnly`, colocado dentro de las manos del cuerpo. El cuerpo posa los brazos hacia esos agarres. No hay una segunda sombra procedente del modelo FPS.
- Las cápsulas se prolongan dentro de las articulaciones, con un margen de medio ancho en cada extremo. Los hombros nacen dentro del torso. Se conserva la continuidad con cadera, manos y pies al cambiar de postura.
- La sombra se congela con la pausa. Conserva el giro horizontal y su independencia del pitch de cámara. El cuerpo continúa siendo invisible ante la cámara y no recibe colliders.

## Recursos y configuración

Prefabs nuevos reutilizables:

- `Assets/_Project/Resources/Tools/TrapeadorConAgarre.prefab`.
- `Assets/_Project/Resources/Tools/ManosEnHerramienta.prefab`.

Mallas y materiales nuevos en `Assets/_Project/Art/Tools/Hito5C/`: dedos curvados, mechas de algodón, piel y uniforme verde. Se generaron con C# y geometría compartida. Se reutilizan los materiales existentes del mango y del trapeador. No se añadieron paquetes, modelos externos ni audio nuevo.

Configuración en `Assets/_Project/Resources/Tools/RespuestaHerramientas.asset`:

| Campo | Valor de esta revisión |
|---|---|
| `mopModel`, `handModel` | Referencias a los dos prefabs nuevos |
| `mopHandleLength` | 1.8 m |
| `mopRestHead` | (0.42, -1.2, 1.05) en espacio de cámara, con comprobación visual de altura |
| `mopFrequency` | 1.15 Hz |
| `mopStroke` | (0.06, 0.003, 0.14) m |

Son parámetros de representación. La velocidad de limpieza, el radio del pincel, el alcance, la máscara y los beneficios de mejoras permanecen iguales.

## Archivos de código y prefab modificados

- `Scripts/Player/PlayerShadowBody.cs`: solape real de cápsulas, hombros y pose de manos sobre herramientas.
- `Scripts/Player/PlayerShadow.cs`: conservación de la pose durante la pausa.
- `Resources/Player/SombraJugador.prefab`: postura anatómica corregida, conservando su GUID, sus 16 piezas y el material.
- `Scripts/Tools/ToolInventory.cs`: las vistas FPS no proyectan sombras.
- `Scripts/Tools/ToolViewMotion.cs`: expone contacto y fase de la animación para el agarre, manteniendo la esponja y la bolsa.
- `Scripts/Tools/ToolResponseSettings.cs` y su asset: referencias y ajustes visuales del trapeador.
- `Scripts/Missions/MissionPolish.cs`: incorpora el agarre a los sistemas existentes en ejecución.
- `Editor/Hito5CAssets.cs`: integra la generación de los recursos de agarre en la herramienta batch de verificación.
- `Tests/PlayMode/Hito5CSensationTests.cs` y `Hito5CSensationTests.Capture.cs`: verifican el cabezal nuevo y guardan evidencia de esta revisión.

Creados, con sus metadatos:

- `Scripts/Tools/MopGripModel.cs`, `FirstPersonHands.cs` y `ToolGripPresentation.cs`.
- `Editor/Hito5CGripAssets.cs`, accesible mediante `Aqui No Paso Nada > Hito 5C > Crear recursos de agarre ausentes`.
- `Tests/Editor/GripGeometryTests.cs` y `Tests/PlayMode/Hito5CSensationTests.Grip.cs`.
- Los prefabs, mallas y materiales indicados arriba.

Se actualizan `AGENTS.md`, el reporte anterior de Hito 5C y este documento. El inventario exacto está en [Audit.json](Verification/Hito5CGrip/Audit.json). No se regeneraron ni editaron escenas oficiales o históricas. Sus GUID, objetivos y poses persistentes se conservan. Se mantiene el trabajo de SinRastro y el transporte aprobado.

## Comprobaciones reales

| Ejecución final | Resultado | Evidencia |
|---|---|---|
| Suite completa de Editor | **130 / 130**, cero fallos | [EditMode.xml](Verification/Hito5CGrip/EditMode.xml) |
| Regresión de Play Mode: agarres, limpieza, sombra, pausa y checkpoints | **61 / 61**, cero fallos | [PlayMode.xml](Verification/Hito5CGrip/PlayMode.xml) |
| Revisión final de agarres, poses y clips | **19 / 19** en Play Mode y **9 / 9** de geometría/recursos, cero fallos | [FinalMotion.xml](Verification/Hito5CGrip/FinalMotion.xml), [FinalGeometry.xml](Verification/Hito5CGrip/FinalGeometry.xml) |
| Continuidad de la sombra renderizada | **9 / 9**, al menos 99.99 % de los píxeles en la silueta principal | JSON de sombras y [Audit.json](Verification/Hito5CGrip/Audit.json) |

Las comprobaciones geométricas y de sombras están incluidas en las suites: no se suman como pruebas adicionales a las 130 y 61. Los resultados enlazados son los finales. Durante la preparación se corrigieron también dos errores de instrumentación de capturas: esperar frames separados al cambiar los emisores de sombra y volver a asignar el RenderTexture antes de leer sus píxeles. No se ignoraron errores de Unity para dar las pruebas por superadas.

La revisión de capturas llevó a acercar los agarres visibles y orientar cada muñeca hacia su antebrazo. Tras ese ajuste se repitieron los 19 casos de movimiento/sombra y los nueve de geometría/recursos, además de renovar los tres clips. Son repeticiones de casos ya incluidos en las suites, no un total adicional.

En la última captura del departamento quedó un píxel aislado de muestreo entre 10,424 píxeles de sombra; las otras ocho capturas tienen el 100 % conectado. No hay una extremidad o herramienta separada en estas máscaras.

Las pruebas usan Unity real en la copia aislada `Logs/Hito4CVerification`, con perfiles temporales. No se utiliza el guardado personal ni se cierra la instancia de Unity del usuario.

- **Continuidad geométrica:** se reconstruyen colliders convexos temporales de las mallas reales en pruebas de Editor y se comprueba solape positivo entre las piezas. Las 16 piezas forman un solo grupo conectado de pie, caminando, corriendo, agachado y en salto. Estos colliders no se incluyen en los prefabs ni en el juego.
- **Agarre en Play Mode:** ambas manos coinciden con sus puntos del mango durante el barrido y permanecen dentro de la pantalla. Las manos del cuerpo coinciden con los agarres de su trapeador de sombra. La boca de la bolsa queda dentro de la mano de la sombra.
- **Sin duplicación:** todas las vistas FPS y sus manos tienen sombras desactivadas; las representaciones de sombra usan exclusivamente `ShadowsOnly` y carecen de física.
- **Continuidad renderizada:** se captura la sombra con y sin sus emisores en frames distintos. Se aísla una superficie neutra mediante capas temporales para que techos, sillas y otras sombras no oculten las uniones. Se conserva la dirección, color, intensidad y configuración URP de la luz del contrato. Se comprueba por píxeles la continuidad de la silueta principal de pie, agachada y trapeando. Son nueve comprobaciones, además de las capturas normales dentro de las escenas; no son capturas del escenario final sobre un suelo nuevo.
- **Limpieza e integración:** se vuelve a probar esponja, trapeador, E, recogida múltiple, la pila de cinco sillas, Esc durante la limpieza, efectos, colocación, caída física y restauración de manchas parciales. Las densidades guardadas se recuperan exactamente. Se comprueban también los checkpoints temporales anteriores a los cambios de arte.

## Evidencia visual

![Trapeador sujeto por ambas manos durante el contacto](Verification/Hito5CGrip/contrato-02_11_TrapeadorConDosManos.png)

Clips con movimiento y audio real del motor:

- [Departamento](Verification/Hito5CGrip/contrato-01_HerramientasConAgarre.mp4).
- [Quinta](Verification/Hito5CGrip/contrato-02_HerramientasConAgarre.mp4).
- [Salón](Verification/Hito5CGrip/contrato-03_HerramientasConAgarre.mp4).

En cada clip, el trapeador aparece aproximadamente entre 2–3.33 s y después de 4 s; se incluye la pausa y la reanudación. [Media.json](Verification/Hito5CGrip/Media.json) registra la salida de audio y comprueba el silencio en pausa.

Sombras en contexto: [quinta de pie](Verification/Hito5CGrip/contrato-02_09_SombraDePie.png), [quinta agachado](Verification/Hito5CGrip/contrato-02_10_SombraAgachado.png) y [salón](Verification/Hito5CGrip/contrato-03_09_SombraDePie.png).

Capturas aisladas para revisar las uniones: [de pie](Verification/Hito5CGrip/contrato-02_12_SombraContinuaDePie.png), [agachado](Verification/Hito5CGrip/contrato-02_13_SombraContinuaAgachado.png) y [trapeando](Verification/Hito5CGrip/contrato-02_14_SombraTrapeando.png). Los JSON junto a estas imágenes contienen los recuentos de píxeles.

## Cómo probarlo en Unity

1. Salir de Play Mode y esperar la importación. Abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity` y pulsar Play. No se necesita regenerar las escenas ni empezar otra partida.
2. Entrar a la quinta o al salón. Pulsar 3 y mirar al piso: comprobar el mango largo y las dos manos. Mantener clic sobre una mancha de trapeador y recorrerla; los brazos deben empujar y recoger el mango, conservando el agarre.
3. Soltar el clic y mirar fuera. La herramienta debe volver al reposo. Pulsar Esc durante el contacto, continuar y comprobar que no queda una animación o sonido anterior activo.
4. Bajo luz directa en la quinta, mirar la sombra al caminar, girar, saltar y agacharse. Revisar hombros, codos y rodillas. Pulsar 1: la bolsa de la sombra debe estar unida a la mano. Repetir con el trapeador y dentro del salón en una zona iluminada.
5. Guardar una mancha parcial y continuarla; probar E y una silla. El cambio visual no debe modificar el progreso ni el transporte.

La implementación y las pruebas automáticas quedan verificadas con las evidencias anteriores. Queda por valorar personalmente la comodidad de la pose, el tamaño de manos/mango y el acabado estilizado. No se realizó una compilación ejecutable de Windows en esta corrección.
