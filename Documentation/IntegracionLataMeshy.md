# Integración de la lata Meshy en los tres contratos

Actualización posterior: [CorreccionRecipientesYTrapeador.md](CorreccionRecipientesYTrapeador.md). El usuario incluyó los recipientes rojos antes registrados como vasos: ahora hay 34 representaciones de lata (8/10/16), con altura de 0.20 m. La Desvelada mide 0.45 m. Las cifras de 19 latas y 0.14 m que siguen documentan la primera integración.

Se integra el FBX aportado en `Meshy_AI_Crushed_Modelo_Especial_Can_20261116_texture_fbx.zip`, conservando su geometría y sus cuatro texturas originales. No se generó otra lata ni se repintó su etiqueta.

## Resultado

| Contrato y escena oficial | Latas sustituidas | Total de grupos recogibles conservado |
|---|---:|---:|
| La carnita se salió de control — `Hito4B_RevisionQuinta.unity` | 5/5 | 28 |
| La peda del viernes — `Hito3_5_LaPedaDelViernes.unity` | 5/5 | 16 |
| Los XV de la destrucción — `Hito4C_LosXVDeLaDestruccion.unity` | 9/9 | 143 |

Las 19 latas usan una sola malla y un mismo material compartido mediante `Assets/_Project/Prefabs/Party/LataModeloEspecial_Visual.prefab`. La inspección encontró exclusivamente latas recogibles; no había otras latas decorativas ni piezas incluidas en lotes estáticos que retirar.

El proyecto no tenía un prefab común de lata: las representaciones anteriores eran cilindros, bandas y tapas guardados directamente en las escenas. Se conservan sus objetos raíz, componentes, colliders, referencias, identificadores persistentes y poses. Se desactivan solamente los renderers antiguos y sus sombras, añadiendo el nuevo prefab como hijo visual. No se superponen dos latas visibles ni se registran objetivos adicionales. Recoger con E oculta el grupo completo y suma una unidad con la bolsa normal. R utiliza la malla nueva para los objetivos pendientes.

## Presentación y recursos

- Fuentes intactas: `Assets/_Project/Art/Models/Latas/ModeloEspecial/Meshy/`, con el FBX y albedo, normal, metallic y roughness del ZIP.
- Prefab compartido: `Assets/_Project/Prefabs/Party/LataModeloEspecial_Visual.prefab`, sin scripts de juego ni colliders adicionales.
- Material: `Assets/_Project/Art/LataModeloEspecial/LataModeloEspecial_URP.mat`, URP/Lit opaco, color base blanco, albedo original, normal con intensidad 0.45 y metallic/smoothness derivados de los mapas aportados. Roughness se convierte a smoothness sin modificar el archivo fuente.
- Altura de pie: **0.14 m**, diámetro aproximado de **0.07 m**, conservando las proporciones del modelo. La caguama conserva sus 0.35 m. El pivote visual queda centrado horizontalmente y en la base.
- La orientación interior del modelo gira 225° alrededor del eje vertical para presentar la etiqueta. No se cambia la rotación de los objetivos. Se conservaron las vistas de inspección de cuatro lados para decidir este giro.
- Hay latas de pie y acostadas: 3/2 en departamento, 3/2 en quinta y 6/3 en salón. La pose se aplica exclusivamente al hijo visual. Su apoyo se calcula con el vértice real más bajo, a 1.5 mm de la superficie detectada; no con el límite conservador del renderer.
- La tapa, anilla y base pertenecen al modelo original. Las vistas de pie permiten revisar la tapa y las acostadas muestran el extremo inferior. Se conserva la textura en ambas.

La malla original contiene 193,832 vértices y 360,476 triángulos. Las instancias comparten este recurso, pero no se hizo una simplificación ni una medición de rendimiento en una compilación Windows.

## Archivos creados y modificados

Creados, con sus metadatos bajo Assets:

- La carpeta de fuentes indicada, el material, su mapa metallic/smoothness derivado y el prefab visual.
- `Assets/_Project/Editor/LataMeshyAssets.cs`: importación, material, escala y prefab.
- `Assets/_Project/Editor/LataMeshyInstaller.cs`: inspección de piezas anteriores, instalación sin duplicación y ajuste del apoyo.
- `Assets/_Project/Tests/Editor/LataMeshyArtTests.cs`: identidad de recursos, proporciones, generadores, registros, apoyo e idempotencia.
- `Assets/_Project/Tests/PlayMode/LataMeshyPlayTests.cs`: entrada desde SinRastro, E, R, captura, guardado y restauración real.

Modificados:

- Las tres escenas oficiales de la tabla, exclusivamente en su representación visual de latas.
- `Assets/_Project/Editor/CarnitaPropBuilder.cs` y `RevisedObjectivesBuilder.cs`: futuras creaciones usan el modelo compartido.
- `Assets/_Project/Editor/QuintaRevisionGenerator.cs`: la revisión de la quinta también sustituye latas heredadas de su escena histórica de origen.
- `AGENTS.md`: decisión permanente de representación de latas.

No se regeneraron escenas. Se mantienen intactas las otras siete escenas, incluidas las históricas y SinRastro, los GUID originales, el código de juego, los checkpoints, la economía, las herramientas y los ajustes de URP y paquetes. La auditoría compara los componentes anteriores completos y solo admite apagar renderers y añadir hijos visuales, sin cambiar las poses originales. El C# nuevo y modificado no contiene comentarios.

## Comprobaciones reales

Las pruebas se ejecutaron en Unity 6000.6.0f1 con Direct3D11, en la copia aislada `Logs/Hito4CVerification`. Se mantuvieron abiertos el Unity del usuario y Unity Hub. Todos los perfiles de prueba son temporales.

La prueba de integración entra primero a la quinta desde SinRastro y después al departamento y al salón. En cada contrato recoge una lata con E, comprueba su desaparición completa y el incremento del contador, guarda, vuelve a SinRastro y carga el contrato de nuevo. Comprueba la misma huella del escenario, la lata recogida ausente y el contador restaurado. Después pulsa R, verifica que una lata pendiente esté resaltada y la recogida excluida, y recoge todas las demás latas con E, una por una.

Las comprobaciones de compatibilidad cargan además los checkpoints temporales anteriores a la integración artística, con máscara parcial exacta, mueble colocado, basura pendiente/recogida, mejora y saldo preservados. No se desactiva la validación de huellas ni se utilizan partidas personales.

Resultados finales y auditoría:

- **12/12 pruebas de Editor**, cero fallos: [Editor.xml](Verification/LataMeshy/Editor.xml). Incluyen seis casos de latas y seis de conservación del arte anterior.
- **13/13 pruebas de Play Mode**, cero fallos: [PlayModeCierre.xml](Verification/LataMeshy/PlayModeCierre.xml). Un caso recorre los tres contratos en orden quinta/departamento/salón y recoge las 19 latas; tres cargan checkpoints anteriores al arte y nueve cubren la persistencia de misiones.
- [Medidas de distancia, FOV, IDs y restauración de cada contrato](Verification/LataMeshy/PlayReview.json).
- [Dimensiones reales de la malla](Verification/LataMeshy/ModelBounds.json).
- [Auditoría de componentes, GUID, archivos fuente y copia probada](Verification/LataMeshy/Audit.json).

Los intentos intermedios permanecen como historial. `PlayModeFinal.xml` contiene un fallo de la búsqueda de una posición de cámara para una lata sobre la tarima: el instrumento intentaba usar el piso situado debajo de ella. Se corrigió la búsqueda para admitir el apoyo libre sobre la tarima y mantener las vistas fuera de las mesas. No fue necesario mover la lata ni modificar la misión. `PlayModeCierre.xml` es el resultado final.

## Capturas desde la cámara de juego

Son renders de Play Mode a **1920 × 1080**, con HUD y el FOV real de 75°, sin zoom. Las vistas de cerca utilizan la postura de agacharse mediante Ctrl. Se oculta únicamente el aviso de cursor liberado causado por la ejecución batch, que taparía la lata.

| Contrato | Distancia normal de recogida | Cerca | Acostada | Pendiente resaltada con R |
|---|---|---|---|---|
| Quinta | [Normal](Verification/LataMeshy/contrato-02_01_DistanciaRecogida.png) | [Cerca](Verification/LataMeshy/contrato-02_02_Cerca.png) | [Acostada](Verification/LataMeshy/contrato-02_03_Acostada.png) | [R](Verification/LataMeshy/contrato-02_04_ResaltadaR.png) |
| Departamento | [Normal](Verification/LataMeshy/contrato-01_01_DistanciaRecogida.png) | [Cerca](Verification/LataMeshy/contrato-01_02_Cerca.png) | [Acostada](Verification/LataMeshy/contrato-01_03_Acostada.png) | [R](Verification/LataMeshy/contrato-01_04_ResaltadaR.png) |
| Salón | [Normal](Verification/LataMeshy/contrato-03_01_DistanciaRecogida.png) | [Cerca](Verification/LataMeshy/contrato-03_02_Cerca.png) | [Acostada](Verification/LataMeshy/contrato-03_03_Acostada.png) | [R](Verification/LataMeshy/contrato-03_04_ResaltadaR.png) |

La etiqueta y sus colores se reconocen en la cara impresa; el tamaño de las letras se reduce naturalmente al alejarse. La valoración de su lectura en movimiento y del brillo en el monitor del usuario queda para una partida personal. Las pruebas usan teclado simulado y posiciones de cámara físicamente libres, no constituyen una partida humana completa ni un build de Windows.

## Cómo probarlo en Unity

1. Salir de Play y esperar la importación. Si una escena oficial estaba abierta antes del cambio, volver a abrirla desde disco o aceptar la recarga para evitar guardar una copia antigua mantenida en memoria. No hace falta cerrar Unity Hub.
2. Abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity`, pulsar Play y entrar primero a «La carnita se salió de control».
3. Revisar una lata en una mesa y otra en el suelo; acercarse y agacharse con Ctrl para observar etiqueta, tapa y base. Recoger una con E: debe desaparecer completa y aumentar el contador.
4. Pulsar Esc, Guardar, volver a SinRastro y continuar el mismo contrato. La lata recogida debe seguir ausente. Pulsar R para comprobar las restantes.
5. Repetir la revisión en los otros dos contratos. Los contadores totales siguen siendo 16, 28 y 143 grupos.

No es necesario ejecutar los generadores para ver el cambio. La herramienta de Editor `Aqui No Paso Nada > Arte > Integrar latas Meshy en campaña` queda disponible para una integración explícita; respeta los cambios sin guardar y omite las latas ya instaladas.
