# Árbol Meshy y proporciones de vajilla

Entrega: 22 de noviembre de 2026. Revisión artística de los sistemas existentes.

## Resultado

El árbol aportado sustituye las ubicaciones de los árboles provisionales en las tres escenas oficiales: 8 en el departamento y su colonia, 16 en la quinta y 19 en el salón y su exterior. Las representaciones antiguas permanecen archivadas e inactivas, sin render ni colisión. No se reconstruyeron los niveles.

Los 80 grupos recogibles de vajilla del salón tienen platos de **38 cm de diámetro** y vasos de **22 cm de alto**. Antes medían aproximadamente 28.4 y 12.2 cm. Se conservan las latas de 30 cm y las caguamas de 65 cm ya solicitadas. Son proporciones de presentación deliberadamente aumentadas, coherentes con esa escala visual.

Cada mesa mezcla tres vasos de pie y cinco caídos: 30 y 50 en total. Las posiciones, giros, inclinaciones y orientación del pastel varían mediante una semilla estable por identificador. Se comprueba el apoyo usando los vértices de la malla y se evita el solape con platos, otros vasos, latas y botanas. Las poses están guardadas en escena; no cambian al cargar una partida.

El vaso y el plato conservan un único objetivo conjunto. Un collider simple en cada pieza permite recoger el grupo desde cualquiera de las dos. No hay objetivos nuevos ni MeshCollider. Las raíces y poses históricas de los objetivos no se movieron: el ancla de interacción sigue la representación visible.

## Recursos y archivos

Nuevos:

- `Assets/_Project/Art/Models/Vegetacion/ArbolSombra/Meshy/`: FBX y cuatro texturas originales del ZIP, conservados byte por byte.
- `Assets/_Project/Art/ArbolSombra/`: material URP/Lit y mapa combinado de metalicidad/suavidad obtenido de las texturas aportadas. Color original sin teñir, normal y rugosidad, mips y texturas hasta 2048.
- `Assets/_Project/Prefabs/Colonia/ArbolSombra_Meshy.prefab`: malla original compartida de 6,307 triángulos, base centrada sobre Y=0 y altura base 5 m. Las instancias varían entre 4.6 y 5.35 m. Collider de cápsula solo en el tronco.
- `Assets/_Project/Editor/ShadeTreeAssets.cs`, `ShadeTreeAssets.Build.cs`, `TreeTablewareRevision.cs`, `PartyTablewareLayout.cs`.
- `Assets/_Project/Tests/Editor/TreeTablewareArtTests.cs` y `Tests/PlayMode/ColoniaReviewTests.TreeTableware.cs`.

Modificados:

- `Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity`.
- `Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity`.
- `Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity`.
- `Assets/_Project/Prefabs/Party/VajillaBanquete_Visual.prefab` y `PlatoPastelYVaso_Visual.prefab`: conservan sus GUID.
- `Assets/_Project/Art/FiestaRevision/Vaso transparente.mat`: transparencia ligeramente más visible, conservando material y GUID.
- `Assets/_Project/Editor/PartyTablewareAssets.cs`, `PartyPropRevision.cs`, `QuintaGeometry.cs`: preparación y generadores conservan el nuevo arte y la distribución de vajilla.
- `AGENTS.md` y `Documentation/ModelosPendientesRealismo.md`.

Todos los recursos y carpetas nuevos bajo Assets incluyen su .meta. No se modificaron los C# de ejecución, paquetes, configuración del proyecto, balance, audio de bolsa, SinRastro ni recursos de herramientas. El código C# modificado o nuevo no contiene comentarios.

## Verificación ejecutada

Unity 6000.6.0f1, URP 17.6.0, Input System 1.20.0. Pruebas en una copia aislada del proyecto y perfiles temporales, con los mismos assets de producción; no se utilizó ni modificó la partida personal.

- **25/25 Edit Mode:** árbol con FBX compartido/material URP/pivote/tamaño, las 43 ubicaciones sin copas esféricas antiguas visibles, 80 vajillas con escala y apoyo correctos, estados mezclados y colliders por pieza, además de regresiones de utilería, colonia y quinta.
- **1/1 Play Mode desde SinRastro:** cargó checkpoints anteriores de los tres contratos, comparó su huella exacta, una botella ya recogida, otra pendiente, la máscara de una mancha parcial y un mueble colocado. En XV recogió con E un vaso caído, uno de pie y un plato: desapareció el grupo completo y avanzó el contador una sola vez. Guardó, salió y volvió a cargar: los tres objetivos siguieron ausentes y las 80 poses visuales persistieron.
- **19/19 regresiones de Play Mode:** checkpoints completos, muebles cargados/caídos y pilas sin duplicación, rechazo de guardados incompatibles, resaltado R y contadores reales; contacto de herramientas, pausa y mancha parcial en los tres contratos; trapeador en reposo junto a mesas sin limpiarlas.
- **Auditoría de archivos:** 1,539 archivos iniciales contrastados. Ningún archivo original eliminado ni .meta anterior alterado. Raíces, poses y campos de objetivos preservados; escenas históricas intactas. Fuente del árbol idéntica al ZIP y assets de producción idénticos a los de la copia probada. Ver `Verification/TreeTableware/Audit.json`.

Resultados reproducibles: `Verification/TreeTableware/Editor.xml`, `Play.xml`, `Regression.xml` y `PlayReview.txt`. Las capturas de Play Mode se tomaron a 1920 × 1080 con el HUD real; están enlazadas en [la galería](Verification/TreeTableware/index.html).

## Abrir y revisar en Unity

1. Esperar a que Unity importe los archivos. Salir de Play Mode si ya estaba abierto antes del cambio y volver a abrir la escena para cargar lo guardado en disco; conservar previamente cualquier edición propia sin guardar.
2. Abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity` y pulsar Play. Entrar en la quinta para revisar el árbol junto al jardín y en Los XV para revisar las mesas. Se mantienen los desbloqueos normales; para probar libremente usar un perfil temporal, sin reiniciar el personal.
3. En Game View 1920 × 1080, comparar platos y vasos con lata y caguama. Rodear las mesas: los vasos deben tener estados y direcciones distintas, apoyarse sobre el mantel y responder a E desde ambas piezas. Pulsar R para revisar pendientes.
4. Recoger un grupo, guardar desde Esc, regresar al inicio y continuar: debe seguir ausente. Una mancha parcial y los muebles ya colocados deben conservar su estado.
5. Para preparar una copia de escena en futuras revisiones existe `Aqui No Paso Nada > Arte > Actualizar árbol Meshy y vajilla`. No hace falta ejecutarlo para jugar: los cambios ya están guardados en las escenas oficiales. El comando respeta los avisos de escenas sin guardar y no regenera la misión completa.

## Límites y valoración personal

Se revisaron capturas y pruebas automatizadas reales de Play Mode. No se realizó una partida humana completa ni una medición de rendimiento en otras tarjetas gráficas. Queda por valorar personalmente el tamaño y acabado visual en movimiento. El follaje conserva la geometría y textura exactas de Meshy; no se inventaron hojas ni se sustituyó el modelo aportado.

El árbol ya no necesita otro recurso. El centro floral detallado de XV sigue pendiente; la vajilla puede recibir modelos externos de mayor detalle más adelante conservando sus objetivos actuales.
