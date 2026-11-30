# Corrección de recipientes y trapeador junto a mesas

## Cambios

Los recipientes rojos señalados por el usuario estaban construidos y registrados como vasos. El instalador anterior buscaba exclusivamente piezas llamadas «Lata cuerpo» o «Lata de fiesta», por lo que aquellos quedaban fuera. Ahora incluye también los cuerpos «Vaso rojo» y desactiva su cuerpo, borde e interior antes de añadir el prefab Meshy. Los generadores de departamento, quinta y salón conservan la sustitución en futuras creaciones.

| Escena oficial | Latas anteriores | Rojos convertidos | Latas actuales | Botellas ámbar |
|---|---:|---:|---:|---:|
| Hito3_5_LaPedaDelViernes.unity | 5 | 3 | 8 | 4 |
| Hito4B_RevisionQuinta.unity | 5 | 5 | 10 | 6 |
| Hito4C_LosXVDeLaDestruccion.unity | 9 | 7 | 16 | 9 |

Hay **34 latas visuales y 19 botellas ámbar**. Los quince recipientes convertidos conservan sus raíces, identificadores persistentes, colliders y grupos originales; su aviso pasa de «vaso» a «lata». Los nombres históricos de sus objetos en la jerarquía se mantienen para no renombrar objetivos ni alterar referencias. Los grupos de basura siguen siendo **16 / 28 / 143**, las manchas **7 / 12 / 19** y los muebles **2 / 24 / 88**. No se añaden objetivos.

Los vasos transparentes, copas y fragmentos de vajilla del salón mantienen su representación. La selección de conversión incluye los quince cuerpos rojos completos encontrados en las tres escenas, sin confundirlos con otra decoración roja.

Se aumenta el tamaño de los prefabs visuales compartidos:

- `Assets/_Project/Prefabs/Party/LataModeloEspecial_Visual.prefab`: de **0.14 a 0.20 m** de altura, aproximadamente 43 % más; diámetro próximo a **0.10 m**.
- `Assets/_Project/Prefabs/Party/LaDesvelada_Visual.prefab`: de **0.35 a 0.45 m**, aproximadamente 29 % más.

Se conservan el FBX, UV, geometría y texturas aportadas, materiales y etiquetas. No se tiñe ni repinta la lata ni la caguama. Se modifican los hijos de los prefabs y su apoyo sobre las superficies, manteniendo los GUID. El collider del prefab visual de la botella se ajusta a su nueva geometría; los colliders anteriores de las raíces de misión y los alcances de recogida no se modifican.

El apoyo de cada instancia se recalcula usando sus vértices reales después de escalar, tanto de pie como acostada, a 2 mm de la superficie. Se conservan posición, rotación y escala de los objetivos que utiliza la huella del checkpoint.

## Trapeador

La pose de reposo comprobaba un rayo hacia el centro del cabezal. Ese rayo podía quedar libre mientras el algodón ocupaba parte de una mesa. Las raíces ancladas de las mechas podían entrar en el mueble y la simulación intentaba resolver una posición imposible.

La comprobación ahora usa un barrido de cápsula que cubre el cabezal y el algodón colgante. Retrae la pose antes del obstáculo, reservando un margen. El algodón conserva su gravedad, fricción y amortiguación mojada. El cambio se limita al encuadre de reposo: no altera el raycast de limpieza, el pincel, el ritmo, las mejoras ni la colocación de muebles. Una mesa sigue requiriendo esponja; apuntarle con el trapeador y pulsar clic no limpia la mancha ni reproduce sonido de contacto.

En `Assets/_Project/Resources/Tools/RespuestaHerramientas.asset`:

| Campo | Valor | Uso |
|---|---:|---|
| `mopIdleClearance` | 0.18 m | Radio del volumen que protege el algodón |
| `mopIdleSurfaceMargin` | 0.04 m | Margen antes del mueble |

Se mantienen el mango de 3.6 cm, su longitud FPS fija, el anclaje inferior, la ausencia de manos y la sombra independiente.

## Archivos

Modificados:

- Las tres escenas oficiales de la tabla y los dos prefabs visuales.
- `Editor/LataMeshyAssets.cs`, `LaDesveladaAssets.cs`, `LataMeshyInstaller.cs`, `CarnitaPropBuilder.cs`, `RevisedObjectivesBuilder.cs`, `CarnitaObjectivesBuilder.cs` y `XvObjectivesBuilder.cs`, bajo `Assets/_Project/`.
- `Scripts/Tools/MopFirstPersonPose.cs`, `ToolResponseSettings.cs` y `Resources/Tools/RespuestaHerramientas.asset`.
- Pruebas de arte de latas/botellas y Play Mode de recogida, escala y herramientas; carpeta de evidencia independiente.
- `AGENTS.md`, el reporte principal del Hito 5C y la referencia de integración de la lata.

Creados con `.meta`:

- `Assets/_Project/Editor/RecipientesCampanaRevision.cs`: revisión explícita de tamaños, sustitución y apoyo, sin reconstruir escenarios.
- `Assets/_Project/Tests/PlayMode/Hito5CSensationTests.Tables.cs`: revisión de reposo frente a mesas en los tres contratos.

La auditoría comprueba que los únicos cambios de componentes de juego en las escenas son los quince avisos de recogida. No se cambia código de guardado, IDs, poses originales, máscaras, economía, paquetes, URP ni escenas históricas. El C# nuevo y modificado no contiene comentarios.

## Verificación real

Se usa Unity 6000.6.0f1, URP 17.6.0 e Input System 1.20.0, en `Logs/Hito4CVerification`, sin cerrar el Unity personal ni Unity Hub. Los guardados usan perfiles temporales.

La prueba anterior al ajuste reprodujo **24 muestras de mechas dentro de una mesa del departamento**. Después del ajuste hubo **cero** muestras dentro de mesas en los tres contratos. En ese caso del departamento el espacio mínimo medido pasó de 0 a aproximadamente **0.126 m**. El ensayo recorre cambios de mira junto a la mesa y mantiene clic con el trapeador para comprobar que la mancha de esponja y el sonido no se activen. Las cifras corresponden a este ensayo, no a una garantía sobre cualquier posición imaginable.

Las primeras mediciones de salto de punta incluyeron el traslado inicial del jugador al punto de prueba; se corrigió la inicialización del instrumento antes de medir desplazamientos entre fotogramas consecutivos. Ese dato intermedio no se interpreta como un salto real de la simulación. La reproducción de penetración no dependía de ese dato.

La verificación de recipientes entra desde SinRastro primero a la quinta, después al departamento y al salón. Comprueba que no haya cuerpos rojos anteriores visibles, recoge cada lata con E y una botella por contrato, comprueba los contadores y la desaparición del grupo completo. Guarda una lata recogida y carga desde SinRastro para comprobar que siga ausente y que la huella no cambie. R distingue pendientes de recogidas.

La regresión de herramientas comprueba limpieza real localizada, pausa durante contacto, sonido, muebles, una mancha parcial guardada/restaurada y cuatro variantes del trapeador en tres situaciones por contrato. La compatibilidad carga también los tres checkpoints temporales anteriores al arte. No se desactiva su validación.

Resultados y evidencia:

- **25/25 pruebas de Play Mode** y **20/20 de Editor**, cero fallos. Las tres comprobaciones de mesas están incluidas en esos 25 casos; la repetición inicial `MesaDespues.xml` no añade casos únicos. La matriz del trapeador abarca 36 combinaciones: tres contratos, cuatro niveles y tres situaciones.
- [Instalación y conteos](Verification/RecipientesYMesas/Installation.json).
- [Reproducción anterior](Verification/RecipientesYMesas/MesaAntes.xml) y [comprobación inicial corregida](Verification/RecipientesYMesas/MesaDespues.xml).
- [Pruebas finales de Play Mode](Verification/RecipientesYMesas/PlayMode.xml).
- [Pruebas de Editor](Verification/RecipientesYMesas/Editor.xml).
- [Recogidas, distancias y restauración](Verification/RecipientesYMesas/PlayReview.json).
- [Auditoría de componentes, poses y metadatos](Verification/RecipientesYMesas/Audit.json).

Las capturas usan la cámara de juego en Play Mode a 1920 × 1080 y conservan el HUD. Las de recipientes mantienen el FOV de 75°; la vista cercana usa Ctrl. Se oculta solamente el aviso de cursor liberado del modo batch.

| Contrato | Latas | Cerca | Botella mayor | Trapeador junto a mesa |
|---|---|---|---|---|
| Departamento | [Normal](Verification/RecipientesYMesas/contrato-01_01_DistanciaRecogida.png) | [Cerca](Verification/RecipientesYMesas/contrato-01_02_Cerca.png) | [Botella](Verification/RecipientesYMesas/contrato-01_05_BotellaMasGrande.png) | [Mesa](Verification/RecipientesYMesas/contrato-01_TrapeadorJuntoMesa.png) |
| Quinta | [Normal](Verification/RecipientesYMesas/contrato-02_01_DistanciaRecogida.png) | [Cerca](Verification/RecipientesYMesas/contrato-02_02_Cerca.png) | [Botella](Verification/RecipientesYMesas/contrato-02_05_BotellaMasGrande.png) | [Mesa](Verification/RecipientesYMesas/contrato-02_TrapeadorJuntoMesa.png) |
| Salón | [Normal](Verification/RecipientesYMesas/contrato-03_01_DistanciaRecogida.png) | [Cerca](Verification/RecipientesYMesas/contrato-03_02_Cerca.png) | [Botella](Verification/RecipientesYMesas/contrato-03_05_BotellaMasGrande.png) | [Mesa](Verification/RecipientesYMesas/contrato-03_TrapeadorJuntoMesa.png) |

Las pruebas son automatizadas. Queda valorar personalmente el nuevo tamaño y la comodidad en movimiento; no se hizo una compilación Windows ni una medición de rendimiento de esa compilación.

## Cómo probar y ajustar

1. Salir de Play y esperar la importación. Recargar desde disco una escena que estuviera abierta antes del cambio, para no guardar una versión antigua mantenida en memoria.
2. Abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity` y entrar a la quinta. Los recipientes rojos completos deben ser latas Meshy y tanto latas como caguamas deben verse mayores.
3. Recoger con E, guardar con Esc y volver a cargar; comprobar ausencia, contador y resaltado con R.
4. Equipar 3 y acercarse a una mesa, mirar sus bordes y superficie. El algodón debe quedar fuera del mueble. Mantener clic sobre una mancha de mesa no debe limpiarla; equipar 2 sí permite limpiarla. Repetir limpieza de piso y Esc durante el contacto.
5. Repetir la revisión en departamento y salón. No ejecutar generadores de escenarios.

Para futuros ajustes, los tamaños compartidos se definen en `LataMeshyAssets.Height` y `LaDesveladaAssets.Height`. El menú `Aqui No Paso Nada > Arte > Actualizar tamaño de latas y botellas` aplica esos valores y vuelve a apoyar las instancias, respetando cambios sin guardar. No hace falta ejecutarlo para recibir esta entrega: ya está aplicado. Los márgenes del trapeador se editan directamente en `RespuestaHerramientas.asset` fuera de Play.
