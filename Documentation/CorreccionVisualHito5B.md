# Hito 5B — Corrección según el prototipo aprobado

Actualización posterior: los cinco pictogramas de mejoras representan ahora sus herramientas, con mayor tamaño y detalle. Ver [CorreccionBotellasEIconos.md](CorreccionBotellasEIconos.md) para capturas y comprobaciones de esta revisión.

15 de noviembre de 2026. Esta revisión sustituye la composición de la primera entrega visual de Hito 5B. Se tomaron como referencia principal las dos capturas aportadas, conservadas en `Verification/Hito5BRevision/ReferenciaContratos.png` y `ReferenciaTiendita.png`.

## Comparación visual realizada

Se revisaron renders finales reales de Play Mode a 1280 × 720 junto a ambas referencias, además de comprobar 1920 × 1080. La composición se adapta a 16:9; las referencias originales tienen otra relación de aspecto. No se copian el saldo $400 ni el progreso 42 % del ejemplo: se muestran los datos reales del perfil de prueba.

[Abrir la comparación lado a lado](Verification/Hito5BRevision/Comparacion.html).

| Elemento de la referencia | Resultado en Unity |
|---|---|
| Logotipo grande bicolor y saldo sobre verde | Sin en crema, Rastro e importe en amarillo; «Saldo disponible» en crema, sin rectángulo amarillo |
| Navegación horizontal | Contratos, Tiendita, Mensajes y Mi empresa debajo del encabezado, con subrayado terracota activo |
| Jerarquía tipográfica | Títulos grandes en negrita, nombres destacados y texto secundario menor; se reutiliza la fuente sans incluida en el proyecto |
| Selección salvia y borde oscuro | `#DCE5D7`, borde verde oscuro y textos `#152A23`; se comprobó específicamente Guantes |
| Tarjetas con iconos y bordes suaves | Geometría vectorial nativa de UI para gotas, ondas, bolsa, mano y detector; tarjetas redondeadas con separación |
| Comparación compacta | Encabezado verde con mejora y nivel; Actual/Siguiente nivel en bloques bajos, estadísticas en líneas independientes |
| Precio fuera del botón | Importe a la izquierda y «Comprar mejora» a la derecha |
| Contratos con imagen y título debajo | Miniaturas de las tres escenas oficiales, con título completo en franja verde opaca debajo |
| Progreso guardado | Conteos, barra y porcentaje calculados desde el checkpoint usando los mismos pesos de MissionDefinition que el HUD |
| Acciones de pausa | Partida abre el menú secundario; «Esc · Continuar» permanece a la derecha; se ve el mundo oscurecido alrededor |

Los nombres de la lista de Tiendita son **Esponja, Trapeador, Bolsa, Guantes y Detector de mugre**. Los nombres anteriores de las ramas, como «Manos de acero», aparecen en el detalle. El nivel se muestra como «Nivel 0 de 3» o su valor real; los tres indicadores del encabezado también reflejan ese nivel.

Las tarjetas y el panel usan superficies opacas. TextMeshPro recibe explícitamente `#152A23` sobre crema/salvia y `#FFF7E5` sobre verde. La selección no vuelve blancos los nombres de tarjetas claras. Los contratos bloqueados y los botones deshabilitados mantienen texto legible. Se comprobó que «La carnita se salió de control» ocupa dos líneas en la lista y aparece completo en el detalle.

## Funcionalidad conservada

Se conserva `SinRastroApp`, `CampaignSession` y el controlador de pausa. Elegir una rama permite comparar sin cobrar. «Comprar mejora» abre la confirmación; cancelar conserva saldo y compras, y confirmar utiliza el guardado y la transacción anteriores. Saldo insuficiente, requisitos y máximo nivel conservan sus bloqueos. No cambian precios ni efectos.

El menú Partida mantiene Opciones, Guardar partida, Reiniciar contrato, Guardar y volver y Guardar y salir durante las misiones. En inicio ofrece administrar la partida, Opciones y Salir del juego. Mensajes, Mi empresa y la navegación entre contratos siguen disponibles. El menú secundario se cierra al ejecutar una acción o cambiar de sección y se muestra por encima de Opciones cuando se abre desde esa pantalla.

Las repeticiones cobradas siguen mostrando pago $0 y extras sin pago. No se cambian IDs de contratos, compras u objetivos, formatos de JSON, validación de checkpoints, escenas ni poses originales.

## Recursos y archivos

El inventario exacto está en [Audit.json](Verification/Hito5BRevision/Audit.json).

**Presentación existente modificada:**

- `Assets/_Project/Scripts/UI/SinRastroShell.cs`: composición horizontal, encabezado, navegación, menú Partida y marco compartido.
- `SinRastroShell.Pages.cs`: listas, tarjetas compactas, miniaturas, títulos, comparación y precio.
- `SinRastroShell.Dialogs.cs`: adaptación de Opciones y Partida al espacio disponible sin barra lateral.
- `SinRastroStyle.cs`: paleta, pesos de títulos, selección salvia, superficies e iconos.
- `SinRastroView.cs`: referencias de la nueva presentación.
- `SinRastroApp.cs`, `SinRastroApp.Shell.cs` y `SinRastroApp.Presentation.cs`: selección, datos, subrayado, menú secundario y actualización del detalle.

Las rutas abreviadas de esa lista están bajo `Assets/_Project/Scripts/UI/`.

**Archivos nuevos:**

- `Assets/_Project/Scripts/UI/SinRastroSurface.cs`: panel y borde redondeados mediante malla UI.
- `Assets/_Project/Scripts/UI/SinRastroIcon.cs`: iconos vectoriales sin tipografías de símbolos ni paquetes nuevos.
- `Assets/_Project/Scripts/UI/SinRastroVisualCatalog.cs`: referencias de miniatura y MissionDefinition por contrato.
- `Assets/_Project/Editor/SinRastroVisualCatalogBuilder.cs`: creación protegida del catálogo visual en la copia de verificación; conserva un catálogo existente.
- `Assets/_Project/Resources/UI/SinRastro/Visuales.asset` y `Contrato01.png`, `Contrato02.png`, `Contrato03.png`, con sus metadatos y los de las carpetas.
- `Assets/_Project/Tests/PlayMode/SinRastroPreviewTests.cs`: captura explícita de las escenas oficiales, sin guardar cambios en ellas. Protege miniaturas existentes ante nuevas ejecuciones.

Las tres miniaturas son renders del departamento, la quinta y el salón reales del proyecto, sin HUD ni herramienta delante de la cámara. El recorte del banner conserva la proporción de la imagen. No se incorpora como escenario la ilustración del prototipo.

**Pruebas existentes adaptadas:** `SinRastroDesignTests.cs`, `CampaignFlowTests.cs` y `MissionPauseTests.cs`. Los recorridos ahora abren Partida antes de pulsar sus acciones y verifican los nuevos nombres y niveles. También se actualizan `AGENTS.md` y la documentación. Todos los C# nuevos/modificados conservan la convención sin comentarios.

## Pruebas realmente ejecutadas

Unity 6000.6.0f1, URP 17.6.0 e Input System 1.20.0. Se usó la copia aislada `Logs/Hito4CVerification`, con perfiles temporales y Direct3D11 para Play Mode. No se cerró el Editor del usuario ni se usó su partida personal.

| Comprobación | Resultado | Evidencia |
|---|---|---|
| Diseño, campaña, pausa y checkpoints | 68/68 | [PlayModeFinal.xml](Verification/Hito5BRevision/PlayModeFinal.xml) |
| Mejoras, economía y almacenamiento | 20/20 | [EditMode.xml](Verification/Hito5BRevision/EditMode.xml) |
| Captura de miniaturas oficiales en Play Mode | 1/1 | [Previews.xml](Verification/Hito5BRevision/Previews.xml) |
| Integridad de escenas, metadatos, paquetes y código protegido | Correcto | [Audit.json](Verification/Hito5BRevision/Audit.json) |

Los seis recorridos de diseño incluidos en las 68 pruebas usan Game View a **1280 × 720 y 1920 × 1080**, comprobando las dimensiones reales de Screen y la escala del Canvas. Simulan mouse y Escape mediante Input System. Verifican:

- Contratos desde inicio y pausa, incluido uno bloqueado y el nombre largo del contrato 2.
- Selección de Guantes: nombre principal, salvia, borde verde, icono y «Manos de acero» en el detalle.
- Comparación de las cinco ramas, estadísticas por línea, precio y confirmación.
- Cancelar compra conserva $1,000 en memoria y archivo; confirmar esponja deja $750 y actualiza la comparación.
- Saldo $0 desde inicio y pausa: se puede consultar y no se puede comprar.
- Guardar en pausa, cambiar de contrato y volver conserva basura recogida y **cada float de la máscara parcial**, además de dinero y mejora de guantes.
- Porcentaje del checkpoint igual al porcentaje del HUD para el estado guardado.
- Menú Partida y recuperación de controles/HUD al continuar.

La regresión existente comprueba también muebles, pilas, compra única, requisitos, niveles máximos, reinicio confirmado, opciones, checkpoints futuros y fallos de guardado. La salida se verifica con `ExitOverride`, sin cerrar un ejecutable Windows. La primera regresión detectó un recorrido antiguo que intentaba pulsar Administrar partida sin abrir su menú; se actualizó el recorrido y se repitieron las 68 pruebas.

La inspección de capturas detectó inicialmente que el componente de icono necesitaba CanvasRenderer; se corrigió y se comprobaron los iconos renderizados. Las capturas finales corresponden a esa corrección, al ajuste de nombres a dos líneas y a las miniaturas sin herramienta.

Las capturas se renderizan desde el juego real y temporalmente usan ScreenSpaceCamera para escribir PNG; la interfaz normal sigue en ScreenSpaceOverlay. No hay zoom para presentar la UI. No se generó una compilación Windows ni se afirma una sesión humana completa.

## Capturas finales

| Resolución / acceso | Contratos | Guantes en Tiendita | Compra |
|---|---|---|---|
| 720p · Inicio | [Ver](Verification/Hito5BRevision/1280x720_Inicio_Contratos.png) | [Ver](Verification/Hito5BRevision/1280x720_Inicio_Tiendita.png) | [Ver](Verification/Hito5BRevision/1280x720_Inicio_ConfirmarCompra.png) |
| 720p · Esc | [Ver](Verification/Hito5BRevision/1280x720_Pausa_Contratos.png) | [Ver](Verification/Hito5BRevision/1280x720_Pausa_Tiendita.png) | [Ver](Verification/Hito5BRevision/1280x720_Pausa_ConfirmarCompra.png) |
| 1080p · Inicio | [Ver](Verification/Hito5BRevision/1920x1080_Inicio_Contratos.png) | [Ver](Verification/Hito5BRevision/1920x1080_Inicio_Tiendita.png) | [Ver](Verification/Hito5BRevision/1920x1080_Inicio_ConfirmarCompra.png) |
| 1080p · Esc | [Ver](Verification/Hito5BRevision/1920x1080_Pausa_Contratos.png) | [Ver](Verification/Hito5BRevision/1920x1080_Pausa_Tiendita.png) | [Ver](Verification/Hito5BRevision/1920x1080_Pausa_ConfirmarCompra.png) |

También se incluyen Partida, contrato bloqueado, saldo insuficiente, Mensajes, Mi empresa, Opciones y Detector. El comparador enlazado al principio muestra ambas referencias junto a las capturas de Unity a 720p.

## Abrir y revisar en Unity

1. Esperar a que termine la compilación e importación. Abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity` y pulsar Play. No regenerar escenas.
2. Entrar a la partida y alternar Contratos/Tiendita. Seleccionar Guantes y el segundo contrato; comprobar sus títulos, selección, niveles y lectura.
3. Pulsar Comprar mejora con saldo suficiente y cancelar; repetir y confirmar si se desea comprarla realmente. Revisar el saldo.
4. Entrar a una misión, pulsar Esc y revisar la misma interfaz. Abrir Partida para Opciones, Guardar, Reiniciar o Salir; Esc · Continuar regresa al juego.
5. Revisar Game View en 1280 × 720 y 1920 × 1080. Comparar con `Verification/Hito5BRevision/Comparacion.html`.

Queda la valoración personal del acabado y la comodidad en el monitor del usuario, así como el cursor en una ventana interactiva. Esta corrección termina en Hito 5B.
