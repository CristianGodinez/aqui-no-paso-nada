# Hito 4B.5 · Fiesta de 24 sillas y apilado guiado

## Comportamiento

La escena oficial `Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity` amplía el mobiliario de cuatro a **24 sillas transportables** del modelo Meshy. Se conserva la escala **1.4** guardada por el usuario: aproximadamente **0.784 m de ancho × 1.148 m de alto × 0.770 m de fondo**. El FBX y el prefab base conservan sus dimensiones propias.

- `carnita-silla-1` a `carnita-silla-4`: conservan sus identificadores y destinos individuales junto a las mesas.
- `carnita-silla-5` a `carnita-silla-24`: veinte nuevas sillas distribuidas por la quinta, agrupadas en **cuatro pilas de cinco**. Cada silla señala su pila asignada. Las cinco de un grupo pueden transportarse en cualquier orden.
- Cada pila reserva el siguiente hueco disponible al cargar una silla. La silueta sube conforme aumenta el contador de esa pila. La primera apoya sobre el piso; las siguientes se encajan con un paso vertical de **0.154 m** y un pequeño desplazamiento hacia atrás de **0.0168 m**. Una pila completa mide aproximadamente **1.764 m** de alto.
- Las zonas están señaladas con líneas de piso y un rótulo `PILA A`, `PILA B`, `PILA C` o `PILA D`, con contador hasta 5/5.
- Actualización del 27 de octubre: E en el destino libre confirma la colocación; E fuera del destino suelta la silla cerca del jugador con físicas, sin consumir un hueco. Una silla soltada se puede recoger otra vez. Una silla ya colocada no vuelve a contarse ni puede recogerse.

El apilado continúa siendo transporte guiado con confirmación mediante E. Solo la silla soltada fuera del destino tiene físicas libres. Las colisiones de las sillas colocadas de la misma pila permiten el encaje previsto. Una silla sin colocar, una silla de otra pila, paredes y otros objetos siguen bloqueando la colocación. La silueta activa se ve a través de obstáculos; esto no permite colocar atravesando paredes. Consulta [la nueva mecánica](C:/Proyectos/AquiNoPasoNada/Documentation/ColocacionManualYFisicaMuebles.md).

El HUD, los objetivos y los resultados ahora requieren **24/24 muebles**. Se mantienen 28 residuos, 12 manchas, 5 extras, pesos 40/40/20, $850 base, bonos de $50 y guardado versión 2. La misión conserva la regla de reiniciar su limpieza al volver a entrar; no se añade persistencia parcial de pilas. Las partidas con el contrato ya pagado pueden repetir la versión ampliada sin volver a cobrar.

## Presentación al cargar

La versión anterior reducía el objeto a 0.42 de su tamaño al sujetarlo. En la quinta se usa ahora **0.82**, casi el doble de tamaño visual, con desplazamiento `(0.55, -0.95, 1.15)` y rotación `(8, 180, -14)` relativos a la cámara. Se sitúa hacia el lado derecho, inclinado, conservando espacio para apuntar y ver el camino.

El cambio de presentación solo está configurado en el nivel 2. El nivel 1 conserva su escala de transporte 0.42 y su pose anterior. Al soltar o colocar, se recupera la escala mundial 1.4. Los colliders se desactivan durante el transporte y se restauran después. Las manos y animaciones finales permanecen para Hito 5.

El volumen de comprobación de colocación ahora considera la escala real del objetivo. Para las sillas de la quinta se utiliza el tamaño del modelo más 6 cm locales de margen por eje; el BoxCollider del objeto mantiene su forma simple y escala con la silla. Así se evita usar un volumen calculado para una silla de tamaño 1 sobre un objeto de tamaño 1.4.

## Parámetros en Unity

Seleccionar **`Assets/_Project/ScriptableObjects/Missions/QuintaSillasFiesta.asset`** en Project. En Inspector:

| Campo | Uso |
| --- | --- |
| `Chair Scale` | Escala aprobada de las sillas y sus siluetas; actual 1.4 por eje. |
| `Chairs Per Stack` | Cinco en esta entrega. |
| `Stack Positions`, `Stack Yaw` | Ubicaciones y orientación de las cuatro pilas. |
| `Stack Step` | Paso local entre sillas, multiplicado por la escala de escena. |
| `Placement Padding` | Margen para comprobar que el destino está libre. |
| `Held Scale` | Tamaño de la silla al cargarla, actual 0.82. |
| `Held Position`, `Held Rotation` | Pose frente a la cámara. |

Con Play Mode detenido, aplicar mediante **Aqui No Paso Nada > Hito 4B.5 > Ampliar sillas y configurar pilas de la quinta**. El generador de la quinta utiliza esta misma configuración al reconstruir. La herramienta conserva los cuatro identificadores originales y evita eliminar objetivos si se reduce el total configurado. Cambiar capacidades o escala más allá de esta entrega necesita revisar alcance y espacio; la combinación validada es cuatro pilas de cinco con escala 1.4.

## Archivos

Nuevos, con sus metadatos:

- `Assets/_Project/Scripts/Furniture/FurnitureStack.cs`: miembros, capacidad, destino siguiente, conteo por eventos y rótulo.
- `Assets/_Project/Editor/QuintaChairLayoutSettings.cs` y `QuintaChairPartyLayout.cs`: configuración, distribución reproducible y ampliación del nivel.
- `Assets/_Project/ScriptableObjects/Missions/QuintaSillasFiesta.asset`: parámetros de esta entrega.
- `Assets/_Project/Tests/PlayMode/ChairStackGameplayTests.cs`: pilas, orden inverso con E desde el suelo, suelta, nueva recogida, obstrucciones y reinicio.

Modificados:

- `CarryableFurniture.cs`: vínculo opcional a una pila, preparación de su destino, pose configurable al cargar y cálculo del espacio a escala mundial.
- `FurnitureCarryController.cs`: presentación configurable y comprobación de obstáculos que permite únicamente las sillas ya colocadas de la pila correspondiente.
- `ChairFloorPlacement.cs`: comprobación de apoyo según la huella de la silla y lectura de altura de los pisos visibles.
- `LevelTwoChairCorrection.cs`: admite los objetivos adicionales y conserva las siluetas de apilado.
- `QuintaRevisionGenerator.cs`, `CampaignAssetsBuilder.cs`: reconstrucción y descripción de campaña actualizadas.
- `Hito4B_RevisionQuinta.unity`, `Contrato02.asset`: 24 objetivos, cuatro pilas y presentación de transporte.
- `QuintaSceneTests.cs`, `MonoblocChairTests.cs`, `CarnitaCampaignTests.cs`: accesibilidad, escala, nuevo total y regresiones de campaña.
- `AGENTS.md`, `README.md`, `CorreccionSillasNivel2.md`: decisiones vigentes y enlace a este reporte.

## Verificación

Ejecutado con Unity **6000.6.0f1**, URP 17.6.0 e Input System 1.20.0 en la copia aislada `Temp/Hito2Verification`. Los perfiles de prueba son temporales y no utilizan el guardado real del jugador.

- **Edit Mode: 74 aprobadas, 0 fallidas.** Validación de 24 modelos Meshy y sus siluetas, escala 1.4, colliders, apoyo y conservación de los identificadores originales. La prueba de navegación comprueba acceso a objetivos y zonas antes de acomodar las sillas y a los objetivos pendientes después de formar las pilas.
- **Play Mode: 58 aprobadas, 0 fallidas, 1 omitida de 59.** Cuatro nuevas pruebas cubren llenar las cuatro pilas en orden inverso, avance de huecos, capacidad, cancelación y pose al cargar, rechazo de sillas de otro grupo/no colocadas y paredes, reinicio y requisito de 24 muebles. Pasan además las regresiones anteriores de movimiento, salto/agachado, limpieza, campaña, pagos y compras.
- La omisión corresponde a la captura física del cursor en batch; Escape/clic se revisan manualmente en Game.
- Revisión adicional real en **Play Mode/D3D11**, entrando desde SinRastro: escena con 24 sillas, presentación ampliada al cargar, silueta de pila, cuatro pilas de 5/5, HUD 24/24 y contrato completado al 100 %. Se cobró $1,100 y se recargó el perfil temporal: saldo $1,350, contrato terminado y esponja reforzada conservados.
- Reconstrucción completa del nivel en la copia aislada: el generador produjo **24 sillas Meshy**, sin recurrir al modelo descartado. Se restauró después la escena verificada; no se reconstruyeron escenas históricas del proyecto principal.
- Las pruebas detectaron apoyos desiguales en algunos bordes de piso. Se ajustó la selección de posiciones nuevas para comprobar los cuatro apoyos con la rotación y escala reales. La base de las pilas también utiliza la huella escalada.
- Auditoría: escenas históricas y GUID existentes preservados, FBX sin alterar, cuatro componentes originales conservados y veinte identificadores nuevos. Sin metadatos faltantes, GUID duplicados ni comentarios en C# nuevo/modificado. La copia probada coincide con los archivos entregados bajo Assets, Packages y ProjectSettings.

Las capturas proceden del juego en ejecución, con cámaras posicionadas por la herramienta de revisión. La colocación invoca el transporte y las comprobaciones físicas reales; no sustituye una prueba humana completa caminando con WASD. Para capturar resultados se prepararon los demás objetivos mediante sus APIs; la suite de campaña también verifica los barridos de limpieza. No se midió una duración humana de la misión ni se generó una compilación Windows.

Evidencia:

- [Edit Mode](Verification/ChairStacksEditMode.xml), [Play Mode](Verification/ChairStacksPlayMode.xml).
- [Revisión visual y persistencia](Verification/ChairStacksPlayReview.json), [reconstrucción](Verification/ChairStacksRebuild.json), [auditoría](Verification/ChairStacksAudit.json).
- [Fiesta con 24 sillas](Verification/ChairStacks_02_Fiesta24Sillas.png), [silla al cargar](Verification/ChairStacks_08_Transporte.png), [silueta de apilado](Verification/ChairStacks_09_Silueta.png).
- [Cuatro pilas completas](Verification/ChairStacks_13_PilasCompletas.png), [muebles 24/24](Verification/ChairStacks_10_Muebles24de24.png), [contrato completado](Verification/ChairStacks_11_ContratoCompleto.png).

## Prueba manual

1. Salir de Play Mode, esperar la compilación y volver a abrir `Hito4A_SinRastro.unity`.
2. Entrar en el contrato de Toño desde SinRastro. El HUD debe indicar **0/24** muebles y deben verse más sillas repartidas por la fiesta.
3. Cargar una silla con E: debe verse mayor frente a la cámara, inclinada hacia la derecha, conservando la visibilidad central. Fuera del destino, pulsar E para soltarla: debe caer con físicas y recuperar el tamaño elegido en el suelo, sin avanzar el contador.
4. Volver a recogerla o cargar otra silla destinada a apilar. La indicación identifica su pila. Mantener la mira cerca de su silueta desde hasta 3 metros y pulsar E cuando el HUD permita colocar; comprobar el aumento de muebles y el contador de la pila. El rango horizontal también se mantiene en los huecos altos.
5. Llevar las demás de ese grupo en cualquier orden. La silueta debe ascender hasta completar **5/5**. Repetir en las cuatro zonas para dejar veinte sillas apiladas.
6. Acomodar también las cuatro de las mesas. Comprobar **24/24** muebles. Los residuos y manchas siguen siendo necesarios para terminar la misión.
7. Terminar el contrato y revisar cobro, repetición y progreso de SinRastro. El pago y las compras mantienen las reglas anteriores.

La entrega permanece en Hito 4B.5. La validación personal de comodidad al cargar y aspecto de las pilas sigue correspondiendo al usuario; no se inicia Hito 4C ni Hito 5.
