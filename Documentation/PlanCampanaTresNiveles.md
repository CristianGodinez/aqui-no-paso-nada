# Campaña oficial de tres niveles

Actualizado el 27 de octubre de 2026 con la autorización expresa del Hito 4C. La campaña contiene tres contratos obligatorios. El GDD v0.5 permanece como referencia histórica; los documentos de cada entrega y la petición actual actualizan su alcance. La fecha límite sigue siendo la primera semana de diciembre de 2026.

| Contrato | Escena oficial | Objetivos obligatorios | Economía |
| --- | --- | --- | --- |
| 1. La peda del viernes · Beto | Hito3_5_LaPedaDelViernes.unity | 16 residuos, 7 manchas, 2 muebles | Base $350; tres extras de $50 |
| 2. La carnita se salió de control · Toño | Hito4B_RevisionQuinta.unity | 28 residuos, 12 manchas, 24 sillas | Base $850; cinco extras de $50 |
| 3. Los XV de la destrucción · Marisol | Hito4C_LosXVDeLaDestruccion.unity | 143 grupos recogibles, 19 manchas, 88 sillas de banquete | Base $1,600; cinco extras de $100 |

Las escenas están bajo Assets/_Project/Scenes. Hito 3.5 conserva su distribución aprobada. La quinta conserva sus sillas Meshy a escala 1.4, cuatro individuales y veinte en cuatro pilas de cinco; el salón utiliza otro prefab de silla con funda y moño. No se reconstruyen los dos primeros escenarios para integrar el tercero.

## Flujo y persistencia

SinRastro → contrato desbloqueado → objetivos → resultados → cobrar → regresar a SinRastro.

El contrato 2 requiere completar el 1; el 3 requiere completar el 2. Las partidas anteriores con los contratos 1 y 2 completados pueden jugar el tercero inmediatamente. Se mantiene el JSON versión 2. No se reinician saldo, pagos, compras ni cobros pendientes.

ContractDefinition.BonusReward configura el importe por extra: valor predeterminado $50 para los contratos anteriores y $100 en Contrato03.asset. La recompensa se cobra una sola vez por contrato; repetirlo no genera otra recompensa ni permite añadir extras al cobro inicial. Los extras no influyen en el 100 % obligatorio.

SinRastro mantiene su estilo. La lista de contratos y los mensajes pueden desplazarse para admitir el contenido nuevo. Al volver tras completar los tres contratos, Mi empresa muestra 3/3, la reputación conseguida y la felicitación de Doña Chayo. Los escenarios siguen disponibles para repetirse.

## Salón del Hito 4C

El recinto principal mide 32 × 27 m, con techo a unos 6.16 m útiles. Se conecta a un jardín lateral de 8 × 24 m y a un frente de acceso y estacionamiento. La propiedad tiene una base de 43 × 39 m; alrededor se reutiliza la colonia simplificada y el terreno continuo de 400 m, con cielo y niebla para evitar bordes visibles.

Las seis zonas son recepción, banquetes, pista, escenario, cocina y jardín. Hay diez mesas redondas de banquete, sillas con funda blanca y moño rosa, una pista de 8 × 8 m y una tarima de 11 × 4.8 m elevada 0.45 m, accesible por rampa y escalones. El escenario incorpora pastel, letras XV, cortinas y arco de globos; la cocina tiene barra, preparación, fregadero, refrigerador y utensilios. Fachada, coches, calle y vecinos sitúan el salón dentro de la colonia.

Se reutilizan FPS, sombra, herramientas, manchas localizadas, transporte guiado, tutorial, notificaciones, misiones, economía y guardado. La geometría estática se agrupa por material; el mundo se construye en Editor, no durante la partida.

## Validación y siguientes pasos

El usuario aprobó funcionalmente el Hito 4C y autorizó Hito 4C.5: más desorden en el salón y resaltado temporal de tareas pendientes en los tres niveles. Consultar Documentation/ReporteHito4C_5_CaosYResaltado.md para la nueva revisión. Hito 5 no se inicia hasta su prueba personal.

Hito 5 queda reservado para arte final, materiales, desgaste, animaciones, audio, iluminación definitiva, presentación de SinRastro y cierre, optimización y pruebas finales. No se inicia en esta entrega.
