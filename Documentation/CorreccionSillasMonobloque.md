# Hito 4B.5 · Sillas de plástico monobloque

**Registro histórico: esta solución fue descartada por el usuario y resultó incompleta.** Sustituyó las cuatro representaciones transportables, pero dejó sillas decorativas antiguas y su geometría agrupada. El modelo oficial es ahora el FBX de Meshy; consultar [CorreccionSillasNivel2.md](CorreccionSillasNivel2.md). Las cifras y capturas que siguen documentan la iteración anterior y no validan la entrega actual.

## Decisión visual permanente

Las sillas individuales de plástico monobloque son un elemento característico de los escenarios de fiestas mexicanas de **Aquí No Pasó Nada**. Su silueta debe reconocer asiento moldeado, respaldo con ranuras verticales, descansabrazos integrados y cuatro patas abiertas. La referencia del usuario orienta la forma; no se incorpora su marca ni se utiliza la fotografía como textura.

Esta corrección pertenece al Hito 4B.5. Materiales definitivos, variantes de color, desgaste y animaciones quedan para Hito 5. La revisión estética completa de la quinta sigue pendiente de aprobación manual.

## Modelo y procedencia

- Modelo original creado para este proyecto mediante superficies paramétricas y extrusiones curvas en C#, guardado como malla 3D estática nativa de Unity. No requiere Blender, importadores, descargas ni paquetes externos.
- Un solo MeshFilter, MeshRenderer y submesh por silla. No utiliza cubos, tablones o primitivas superpuestas como modelo final.
- Asiento ligeramente cóncavo, borde redondeado, cinco ranuras pasantes con extremos curvos, brazos moldeados continuos con las patas delanteras y cuatro patas ahusadas. Normales suaves y UV básicas para el pulido posterior.
- **0.559 m de ancho × 0.802 m de alto × 0.529 m de fondo**, asiento cercano a 43 cm. Pivote al nivel de las cuatro plantas, orientación frontal +Z y escala 1.
- **7,258 vértices / 14,516 triángulos**, malla compartida entre instancias; no se genera geometría durante la partida.
- Material propio **URP/Lit**, marfil, metálico 0 y suavidad 0.34. Se entrega como recurso original reutilizable del proyecto, sin dependencias de assets externos ni atribuciones de terceros.

## Archivos y funcionamiento

| Archivo | Función |
| --- | --- |
| `Assets/_Project/Art/Furniture/SillaMonobloque.asset` | Malla nativa reutilizable. |
| `Assets/_Project/Materials/Furniture/PlasticoMarfilMonobloque.mat` | Material marfil independiente. |
| `Assets/_Project/Prefabs/Furniture/SillaMonobloque.prefab` | Prefab visual compartido, sin identificador ni lógica de misión propios. |
| `Assets/_Project/Editor/MonoblocChairMesh.cs` | Diseño paramétrico del asiento, respaldo, brazos y patas. |
| `Assets/_Project/Editor/MoldedMeshBuilder.cs` | Soldadura de vértices y construcción de superficies curvas. |
| `Assets/_Project/Editor/MonoblocChairAssets.cs` | Creación de recursos y aplicación acotada a la quinta revisada. |
| `Assets/_Project/Editor/QuintaRevisionGenerator.cs` | Aplica el modelo también al generar una nueva quinta. |
| `Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity` | Cuatro sillas transportables y sus cuatro siluetas actualizadas. |
| `Assets/_Project/Tests/Editor/MonoblocChairTests.cs` | Dimensiones, cuatro pies, ranuras, recursos, colliders, apoyo e idempotencia. |
| `Assets/_Project/Tests/PlayMode/CarnitaCampaignTests.cs` | Transporte, cancelación, colocación, obstrucciones y conteo. |

Los objetos originales `carnita-silla-1` a `carnita-silla-4` conservan sus componentes CarryableFurniture, identificadores, referencias al controlador, destinos y contador. Las siluetas utilizan la misma malla con el material verde transparente existente y capa Ignore Raycast. El prefab visual no introduce colliders duplicados.

Cada BoxCollider original se conserva y ajusta al volumen de la nueva malla. La comprobación de espacio de colocación mantiene el volumen conservador aprobado de 0.72 × 1.05 × 0.72 m. Se conservan distancia de colocación, escala de transporte, bloqueos, cancelación y conteo único. El apoyo se ajusta al piso visible, con margen de 1 mm; los pisos de terraza y las losetas tienen alturas ligeramente diferentes.

Las escenas históricas, los demás objetivos, sus GUID, las cantidades 28/12/4/5, economía, compras, herramientas y guardado permanecen preservados. No se inicia Hito 4C ni Hito 5.

## Herramienta y reutilización

La escena entregada ya contiene las sillas. El menú **Aqui No Paso Nada > Hito 4B.5 > Actualizar sillas monobloque de la quinta** permite aplicar la corrección a una quinta anterior. Respeta la decisión de guardar escenas abiertas con cambios, valida los cuatro objetivos antes de aplicar y conserva una escena ya actualizada sin reescribirla. Los recursos existentes no se regeneran silenciosamente.

Para otros escenarios, arrastrar `SillaMonobloque.prefab` desde Project. Es un recurso visual: para un objetivo nuevo se necesita un padre de misión con identificador único, CarryableFurniture, BoxCollider y destino, siguiendo los generadores existentes. El pivote queda sobre el piso y la escala debe mantenerse en 1. No modificar identificadores de objetivos ya existentes al reutilizarlo.

## Comprobaciones reales

Ejecutadas con Unity **6000.6.0f1** en `Temp/Hito2Verification`, sincronizando Assets, Packages y ProjectSettings del proyecto. Las pruebas económicas utilizan perfiles JSON temporales, sin abrir ni modificar el perfil real del jugador.

- **Edit Mode: 73 aprobadas, 0 fallidas.** Incluye cinco pruebas nuevas del modelo: proporciones, cuatro pies a nivel cero, normales suaves, cinco ranuras realmente pasantes comprobadas con raycasts contra la malla, identidad de objetivos, prefab compartido, siluetas y collider. El apoyo se comprueba mediante raycasts contra las mallas visibles del escenario en las cuatro posiciones iniciales y los cuatro destinos. Se verifica que aplicar de nuevo no reescribe la escena. También pasan las regresiones anteriores, incluido acceso por zonas antes y después de colocar los muebles.
- **Play Mode: 54 aprobadas, 0 fallidas y 1 omitida (55 casos).** La prueba nueva carga las cuatro sillas mediante el interactor, cancela con E usando Input System, recupera posición y colisión, comprueba silueta y bloqueos de herramienta/carrera, rechaza destinos ocupados y coloca cada silla una sola vez hasta 4/4. La prueba completa de campaña conserva los objetivos 28/12/4/5, pagos, compras, repetición y recarga de guardado.
- La omisión es la prueba existente `EscapeBlocksMovementAndInteractionUntilClick`, que requiere captura física del cursor no disponible en batch. No es una prueba fallida del modelo.
- Auditoría por SHA-256 respecto al inicio de esta corrección: **611 archivos existentes**, solo tres modificados bajo Assets (generador de la quinta, escena revisada y pruebas de campaña), **17 archivos nuevos** incluyendo metadatos, ninguno eliminado. Todos los `.meta` existentes, escenas históricas, código de juego/guardado, paquetes y ProjectSettings se conservan. Los cuatro componentes de objetivo mantienen incluso sus fileID y referencias serializadas, comparados con la escena histórica de nivel 2. Sin GUID duplicados, metadatos faltantes o comentarios en C# nuevo/modificado.
- Se corrigieron durante la verificación el ancho del bisel de las ranuras y el cálculo de apoyo, que ahora utiliza cada superficie original y sus transformaciones, excluyendo las cajas envolventes de geometría agrupada. Las suites anteriores corresponden al resultado corregido.

Evidencia: [Edit Mode](Verification/MonobloqueEditMode.xml), [Play Mode](Verification/MonobloquePlayMode.xml), [auditoría](Verification/MonobloqueAudit.json) y [dimensiones de malla](Verification/MonobloqueMesh.json). La copia probada coincide con todos los archivos entregados bajo Assets, Packages y ProjectSettings.

Capturas renderizadas directamente con Unity/D3D11: [modelo en tres cuartos](Verification/SillaMonobloque_Modelo.png), [frente](Verification/SillaMonobloque_Frente.png), [reverso](Verification/SillaMonobloque_Respaldo.png), [colocación en la quinta](Verification/SillaMonobloque_Quinta.png) y [silueta](Verification/SillaMonobloque_Silueta.png). Son vistas preparadas para inspección de la geometría, sin modificar las cámaras guardadas del juego. La [imagen del usuario](ReferenciaSillaMonobloque.png) se conserva únicamente como referencia de diseño.

También se actualizan este documento, `AGENTS.md`, `README.md` y el enlace desde `ReporteHito4B_5.md` para conservar la decisión visual y las instrucciones de prueba.

## Prueba manual en Unity

1. Abrir el proyecto con Unity **6000.6.0f1** y esperar a que termine la importación.
2. Abrir `Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity` y pulsar **Play** para la prueba independiente. También se puede entrar desde `Hito4A_SinRastro.unity` con un perfil que tenga disponible el contrato de Toño.
3. Acercarse a cada una de las cuatro sillas. Comprobar asiento curvo, cinco ranuras visibles a través del respaldo, dos brazos y cuatro patas. Revisar su escala junto a mesas y su apoyo sobre el suelo desde ambos lados.
4. Apuntar a la silla y pulsar **E**: debe aparecer su silueta verde con la misma forma. Intentar cambiar de herramienta o correr durante el transporte; se mantienen los bloqueos aprobados.
5. Pulsar **E** de nuevo: debe regresar a su posición original, recuperar colisión y no incrementar el contador.
6. Volver a cargarla y caminar hacia su propio destino. Debe colocarse al acercarse con el espacio libre, ocultar la silueta e incrementar una sola vez el contador de muebles. Un obstáculo debe impedir la colocación.
7. Repetir con las cuatro; el contador debe indicar **4/4** y cada silla colocada debe apoyar sus cuatro patas. Comprobar que los demás objetivos siguen disponibles normalmente.

La prueba automática no sustituye la aprobación del usuario sobre estilo, sensación de escala y comodidad visual al cargar el modelo. No se genera una compilación Windows en esta corrección.
