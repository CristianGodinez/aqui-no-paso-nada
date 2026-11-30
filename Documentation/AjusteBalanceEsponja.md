# Ajuste de balance — esponja reforzada

El funcionamiento de Hito 4A y este ajuste de balance fueron aprobados manualmente por el usuario antes de autorizar Hito 4B. Este documento conserva los resultados de la iteración de balance; el segundo contrato se documenta en [ReporteHito4B.md](ReporteHito4B.md).

Este documento sustituye los valores anteriores de esponja reforzada de las secciones 7.2/F.4 del GDD v0.5 y del reporte inicial de Hito 4A. Se conserva el DOCX como referencia histórica.

## Valores actuales

| Herramienta | Velocidad respecto a su versión normal | Radio respecto a su versión normal | Precio |
| --- | --- | --- | --- |
| Esponja normal | ×1 | ×1 | Inicial |
| Esponja reforzada comprada | **×1.75** | **×1.10** | $250, sin cambios |
| Trapeador normal | ×1 | ×1 | Inicial |
| Trapeador profesional comprado | ×1.25, sin cambios | ×1, sin cambios | $400, sin cambios |

La esponja normal conserva `Cleaning Speed = 1` y `Brush Radius = 0.20`. La mejora usa **radio 0.22 m**, frente a 0.20 m normal. Es un aumento del radio del 10 %, equivalente a un diámetro de 0.44 m frente a 0.40 m; no se cambia la distancia máxima de interacción.

La misión aprobada ya tiene un multiplicador base de limpieza **2**, que se mantiene. Con esponja reforzada, el multiplicador efectivo pasa de **2.5 a 3.5**: `2 × 1.75`. Esto representa un 75 % más de velocidad frente a la esponja normal actual y un 40 % más frente a la mejora anterior. El alcance adicional del pincel también ayuda a cubrir la suciedad, por lo que el tiempo total de una mancha depende del recorrido y de su forma.

La Tiendita muestra **75 % más rápida · Radio +10 %** a partir de los datos del asset. El HUD muestra **HERRAMIENTA: ESPONJA REFORZADA** cuando está equipada y comprada. Sin propiedad de la mejora, sigue indicando ESPONJA y utiliza los valores normales. La presentación también se actualiza si el proveedor de mejoras se conecta con esa herramienta ya seleccionada.

## Compra y persistencia

Se conserva el identificador **`esponja-reforzada`**, el precio y la estructura del guardado JSON versión 2. La partida guarda la propiedad por identificador, no una copia congelada de los multiplicadores. Por eso una mejora comprada antes de este ajuste recibe los valores nuevos al continuar y entrar de nuevo al contrato, **sin volver a comprarla ni reiniciar la partida**.

No se modificaron pagos, saldo, compras duplicadas, desbloqueos, extras, formato del guardado ni sus mecanismos de respaldo y recuperación. Las pruebas también verifican una compra persistida y la migración de un guardado versión 1 con la mejora ya adquirida.

El multiplicador de radio se consulta solo para la herramienta seleccionada y solo si el progreso posee su mejora. No se escriben velocidad ni radio sobre los ToolDefinition compartidos. El asset de esponja normal, el de trapeador normal y el de trapeador profesional se conservan.

## Configuración para ajustes posteriores

1. Detén Play.
2. En Project abre **Assets > _Project > ScriptableObjects > Campaign > EsponjaReforzada**.
3. Ajusta **Speed Multiplier** y **Radius Multiplier** en el Inspector. Los valores entregados son **1.75** y **1.10**.
4. Guarda el asset y vuelve a probar desde SinRastro. No necesitas editar escenas ni modificar el perfil del jugador.

El generador de datos usa esos mismos valores cuando el asset aún no existe; conserva el asset existente para respetar ajustes hechos en el Inspector. El radio predeterminado de otras mejoras es ×1. La Tiendita calcula sus porcentajes desde estos campos, evitando que su texto quede fijado al balance anterior.

## Archivos modificados

Todas las rutas de código siguientes están bajo `Assets/_Project/`.

| Archivo | Cambio |
| --- | --- |
| `ScriptableObjects/Campaign/EsponjaReforzada.asset` | Velocidad 1.75 y radio 1.10; conserva identificador, precio y GUID. |
| `Scripts/Campaign/UpgradeDefinition.cs` | Multiplicador de radio configurable y configuración explícita de ambas cifras. |
| `Scripts/Campaign/CampaignProgress.cs` | Consulta de radio y nombre de mejora por herramienta, condicionados a su propiedad. |
| `Scripts/Campaign/CampaignMissionBridge.cs` | Conecta velocidad, radio y nombre con el inventario existente. |
| `Scripts/Tools/ToolInventory.cs` | Expone radio y nombre efectivo, conserva el factor base y emite un evento de presentación. |
| `Scripts/Cleaning/CleanableStain.cs` | Aplica el factor opcional de radio al pincel local, con valor predeterminado 1. |
| `Scripts/Cleaning/ToolCleaningController.cs` | Pasa velocidad y radio efectivos al limpiar. |
| `Scripts/UI/CleaningHud.cs` | Identifica la herramienta comprada y responde a cambios de presentación. |
| `Scripts/UI/SinRastroApp.cs` | Muestra los efectos configurados en la ficha de compra. |
| `Editor/CampaignAssetsBuilder.cs` | Valores nuevos para generar el asset de esponja reforzada. |
| `Tests/Editor/CampaignEconomyTests.cs` | Expectativas del balance, propiedad y persistencia, manteniendo los casos del trapeador. |
| `Tests/PlayMode/CampaignFlowTests.cs` | Medición de velocidad/radio, HUD, recarga y recorrido real de las cuatro superficies. |

También se actualizaron `AGENTS.md`, `README.md` y la nota de seguimiento de `Documentation/ReporteHito4A.md`. Se creó este documento y las evidencias `Documentation/Verification/BalanceEsponja*`.

No se generaron escenas nuevas ni se reescribieron escenas anteriores, metadatos existentes, configuraciones URP, Packages o ProjectSettings. No se añadieron paquetes ni comentarios C#.

## Comprobaciones ejecutadas

Unity real **6000.6.0f1**, URP **17.6.0**, Input System **1.20.0**, usando la copia aislada de verificación y perfiles temporales. Las pruebas no utilizan la partida real del jugador.

| Comprobación | Resultado |
| --- | --- |
| Compilación | Correcta en Unity. |
| Edit Mode completo | **54 aprobadas, 0 fallidas**. Incluye economía, compras, migración y persistencia con las cifras nuevas. |
| Play Mode completo | **48 aprobadas, 0 fallidas, 1 omitida**. Se mantienen los casos anteriores y se añade una prueba de recorrido de manchas. |
| Velocidad efectiva | Tras comprar y reiniciar la sesión, se mide ×1.75 frente al mismo pincel y tiempo con velocidad normal, aislando el efecto del radio. |
| Radio efectivo | La máscara limpiada alcanza píxeles del anillo entre el radio normal y el ampliado. El normal conserva esos píxeles sucios. |
| Valores normales | Al retirar el proveedor de mejoras, velocidad base 2, radio ×1 y nombre normal. Los assets de herramientas no se mutan. |
| Trapeador | Conserva ×1.25 de velocidad al comprar y ×1 de radio. Su máscara coincide píxel por píxel con el pincel anterior a igual velocidad. |
| HUD y tienda | Identificación de herramienta reforzada, actualización aunque ya esté seleccionada, porcentajes 75/10 y compra persistida. |
| Necesidad de recorrer | En las **cuatro manchas de superficie** se mantiene contacto fijo con deltas que suman 150 segundos simulados. Ninguna se completa. Las cuatro se terminan después al barrer su superficie con la cámara y ToolCleaningController. |
| Regresión de campaña | Compras, pagos únicos, repetición sin pago, extras, regreso a SinRastro, reinicio y guardado continúan aprobados. |
| Conservación | Auditoría SHA256 de 474 archivos previos: escenas, metadatos, herramientas normales, trapeador profesional, Packages y ProjectSettings sin cambios. Sin GUID duplicados, metadatos faltantes ni comentarios C#. La copia comprobada coincide con los archivos entregados. |

La prueba del contacto fijo no es una partida de 150 segundos cronometrada: satura la limpieza de un solo punto mediante llamadas con delta amplio, para comprobar que permanece suciedad fuera del pincel. La velocidad mayor acelera el frotado local, pero no convierte el contacto en un borrado global.

Evidencias: [Edit Mode](Verification/BalanceEsponjaEditMode.xml), [Play Mode](Verification/BalanceEsponjaPlayMode.xml) y [auditoría de conservación](Verification/BalanceEsponjaAudit.json).

Capturas de Unity: [Tiendita](Verification/BalanceEsponja_Tiendita.png), [HUD reforzado](Verification/BalanceEsponja_HUD.png) y [limpieza localizada](Verification/BalanceEsponja_FrotadoLocal.png). La exportación usa un perfil aislado y adapta temporalmente el Canvas para capturarlo; esas adaptaciones no se guardan en la escena entregada.

En la captura localizada, un segundo simulado de contacto fijo deja la mancha en 56 % de progreso y conserva suciedad alrededor. La Tiendita y el nombre reforzado se revisaron visualmente en las imágenes. Durante la exportación apareció una excepción interna del indexador `UnityEditor.Search`; la exportación terminó correctamente y las pruebas de juego no registraron fallos.

La prueba omitida requiere captura física del cursor, que el modo batch no reproduce. Las pruebas usan entrada sintética o estados controlados de captura. No se ejecutó una build Windows ni se midió todavía la percepción del jugador o el tiempo de una partida completa. La aprobación de la sensación de la mejora requiere su prueba manual.

## Cómo probar manualmente

1. Detén Play y espera a que Unity termine de compilar/importar.
2. Abre **Assets > _Project > Scenes > Hito4A_SinRastro** o usa **Aqui No Paso Nada > Hito 4A > Crear o abrir SinRastro**.
3. Pulsa Play, haz clic en Game y elige **Continuar** si ya compraste la esponja. **No necesitas Partida nueva** para actualizar una compra existente.
4. Si aún no la compraste, completa/cobra el primer contrato y adquiere **Esponja reforzada por $250** en Tiendita. La ficha debe mostrar **75 % más rápida** y **Radio +10 %**. Las compras y el cobro siguen funcionando como antes.
5. Entra o repite **La peda del viernes** desde Contratos. Equipa con **2** y comprueba **HERRAMIENTA: ESPONJA REFORZADA**.
6. Acércate a una mancha de mesa, mantén clic en su centro y deja la mira fija. La zona de contacto debe limpiarse rápido, pero debe quedar suciedad fuera de ella. Mueve la mira por el resto hasta completarla.
7. Comprueba también comedor, barra y encimera: debe sentirse más ágil y cubrir una franja algo mayor, manteniendo la necesidad de recorrer cada superficie.
8. Selecciona **3 Trapeador** y comprueba su comportamiento habitual en el suelo. Su velocidad y radio no se ajustaron en esta iteración.
9. Detén Play, vuelve a SinRastro, pulsa Continuar y repite el contrato: la esponja reforzada debe seguir activa sin descontar dinero otra vez.

Para comparar con una esponja normal sin tocar tu compra guardada, puedes abrir directamente Hito 3.5 como prueba técnica: sin una sesión de campaña, utiliza los valores normales. No hace falta borrar ni reiniciar el perfil. La comparación formal de ambas versiones ya se ejecutó en las pruebas aisladas.

La diferencia fue confirmada por el usuario y se conserva en Hito 4B. No se modifican estos multiplicadores al incorporar el segundo contrato.
