# Modelos para continuar el acabado de fiesta

La dirección visual vigente usa los modelos Meshy aportados y sus texturas PBR como referencia. Se retiraron los árboles de esferas, los arbustos esféricos y los centros florales de primitivas de las escenas oficiales. El árbol Meshy aportado el 22 de noviembre ya está integrado en los tres contratos; las posiciones y representaciones anteriores se conservan inactivas. Consultar [Árbol y vajilla](ArbolMeshyYVajilla.md).

## Recurso necesario

**Centro floral de XV.** Un arreglo pequeño de rosas blancas y rosas con hojas y un florero sencillo, de unos 35–45 cm de altura total y 20–30 cm de ancho. Pétalos y flores distinguibles, con volumen irregular; no globos ni esferas. Sin mesa, mantel ni fondo. FBX y texturas PBR, pivote en la base del florero. Ruta prevista: `Assets/_Project/Art/Models/Decoracion/CentroFloralXV/`.

Ese recurso permitirá recuperar los centros de mesa con la dirección artística de los modelos aportados.

## Vajilla opcional para mayor detalle

La revisión actual ya incluye platos con borde y cavidad, vasos huecos transparentes y rebanadas triangulares con capas, generados como mallas compartidas. Para alcanzar el detalle de textura de los recursos Meshy se pueden aportar por separado:

- Plato usado para presentar a unos 38 cm, con borde fino y algunas migas.
- Vaso desechable transparente, abierto, para presentar a unos 22 cm de alto, sin líquido incorporado como bloque opaco.
- Rebanada triangular de pastel de unos 12 × 10 × 8 cm, bizcocho y crema distinguibles.

Evitar que los tres objetos estén fusionados con una mesa. Los prefabs `VajillaBanquete_Visual` y `PlatoPastelYVaso_Visual` separan plato, vaso y rebanada para sustituir sus mallas conservando los 80 grupos recogibles y sus IDs.

No hace falta generar nuevamente el árbol, las bolsas de Doritos, las latas, La Desvelada, el Vocho, el lavadero ni el ventilador. Se conservan sus modelos y texturas originales. El papel picado se retiró; no es un recurso necesario para continuar esta revisión.
