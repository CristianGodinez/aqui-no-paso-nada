# Hito 5B — Diseño compartido de SinRastro

La revisión vigente, ajustada a las capturas aprobadas recibidas después de esta entrega, está en [CorreccionVisualHito5B.md](CorreccionVisualHito5B.md). Este archivo conserva el reporte de la primera versión.

Entrega del 15 de noviembre de 2026, sobre Unity 6000.6.0f1, URP 17.6.0 e Input System 1.20.0. Se revisaron `AGENTS.md`, el reporte del Hito 4D y la implementación de `SinRastroShell`/`SinRastroApp` antes de editar.

En este mensaje no llegaron las capturas de referencia mencionadas. La implementación toma como referencia la distribución, los colores y las reglas de legibilidad escritos por el usuario. La comparación exacta con esas imágenes queda pendiente de disponer de ellas.

## Presentación implementada

SinRastro conserva una sola aplicación y un solo árbol de presentación compartido. El inicio y la pausa usan `SinRastroShell`; el generador de Editor también usa ese constructor. No es necesario regenerar las escenas existentes: la interfaz se reconstruye en ejecución sobre el componente que ya tenían.

- Encabezado verde `#132E26`, fondo crema `#F6EFDF`, saldo y acciones principales amarillos `#FFCE67`.
- TextMeshPro recibe explícitamente `#152A23` para títulos, nombres y valores sobre tarjetas claras; los nombres seleccionados y bloqueados mantienen ese color. Los títulos sobre verde usan `#FFF7E5`. Los botones deshabilitados conservan el texto oscuro y atenúan el fondo.
- Los títulos de contratos tienen un fondo sólido y espacio para dos líneas. Se verifica el tamaño preferido del texto frente a su rectángulo para detectar desbordamientos.
- En pausa, «Continuar» permanece destacado en amarillo. El mundo se ve oscurecido detrás del panel. Los Canvas del HUD de misión se ocultan temporalmente y recuperan su estado al cerrar SinRastro; sus componentes y el estado del juego permanecen activos según las reglas de pausa existentes.

## Contratos

La izquierda permite seleccionar cualquiera de los tres contratos, también los bloqueados para consultar su información. La derecha muestra título, cliente, estado, descripción, checkpoint guardado, pago y extras desde el catálogo y el progreso reales.

La acción del contrato seleccionado conserva los recorridos existentes: aceptar, continuar, cobrar pendiente o repetir mediante confirmación cuando corresponde. «Desde cero» conserva su confirmación. Un contrato bloqueado se puede consultar y no se puede iniciar. Las repeticiones ya cobradas muestran **$0 y extras sin pago**, sin anunciar de nuevo una recompensa disponible. El checkpoint muestra los objetos guardados, no porcentajes inventados.

## Tiendita y confirmación

Las cinco ramas se muestran a la izquierda, con su nivel y el precio del siguiente. A la derecha aparecen «Actual» y «Siguiente nivel», con nombres y estadísticas de las mejoras existentes. Velocidad, radio, alcance, grupos, margen de mira, paso, duración y recarga ocupan líneas independientes según la rama.

Se puede consultar una rama sin saldo o sin cumplir su requisito. El motivo y la cantidad faltante siguen siendo legibles; la acción de compra queda deshabilitada. Elegir una mejora disponible abre el diálogo con nombre, precio, saldo actual y saldo resultante. Cancelar conserva dinero y compras. Confirmar usa la operación económica anterior: solo cobra después de guardar correctamente y actualiza saldo, equipo y comparación. Se conserva el sonido de compra existente; la confirmación visual se muestra en el estado de SinRastro para evitar un aviso superpuesto al encabezado.

Mensajes y Mi empresa mantienen contenido real y desplazamiento. Opciones conserva sensibilidad, volúmenes, pantalla completa y guardado. Guardar, reiniciar, guardar y volver y guardar y salir siguen conectados al controlador de pausa anterior.

## Archivos

El inventario y las comprobaciones de integridad están en [Verification/Hito5B/Audit.json](Verification/Hito5B/Audit.json).

**C# existentes modificados:**

- `Assets/_Project/Scripts/UI/SinRastroShell.cs`: marco, encabezado, navegación y panel compartido.
- `Assets/_Project/Scripts/UI/SinRastroView.cs`: referencias explícitas de selección y detalle.
- `Assets/_Project/Scripts/UI/SinRastroApp.cs`: enlaces de selección y actualización de vistas, manteniendo las operaciones de campaña.
- `Assets/_Project/Scripts/UI/SinRastroApp.Shell.cs`: refresco de información al recibir el estado de guardado.
- `Assets/_Project/Scripts/UI/UpgradePresentation.cs`: estadísticas en líneas independientes.
- `Assets/_Project/Scripts/UI/MissionFeedback.cs`: opción de conservar el sonido sin duplicar el aviso visual.
- `Assets/_Project/Editor/SinRastroUiBuilder.cs`: reutilización del constructor compartido para futuras generaciones.
- `Assets/_Project/Tests/PlayMode/CampaignFlowTests.cs`, `CarnitaCampaignTests.cs` y `XvCampaignTests.cs`: los recorridos de UI seleccionan antes de pulsar la acción del panel de detalle.

**C# nuevos, cada uno con su .meta:**

- `Assets/_Project/Scripts/UI/SinRastroStyle.cs`.
- `Assets/_Project/Scripts/UI/SinRastroShell.Pages.cs`.
- `Assets/_Project/Scripts/UI/SinRastroShell.Dialogs.cs`.
- `Assets/_Project/Scripts/UI/SinRastroApp.Presentation.cs`.
- `Assets/_Project/Scripts/UI/SinRastroApp.Backdrop.cs`.
- `Assets/_Project/Tests/PlayMode/SinRastroDesignTests.cs`.

También se actualiza `AGENTS.md` con la autorización limitada de Hito 5B y se añade este reporte y su evidencia. No se cambia ningún archivo de escena, contrato, mejora, geometría, material, paquete o configuración URP. Los archivos anteriores conservan sus GUID. No se incluyen comentarios en C#.

## Verificación ejecutada

Las pruebas se ejecutan con Unity en una copia aislada bajo `Logs/Hito4CVerification`; el proyecto principal y el Editor abierto del usuario se conservan. Las pruebas de diseño usan Game View con resolución fija real, comprueban `Screen.width`/`Screen.height` y la escala del Canvas, y simulan clics de mouse y Escape con Input System. Los guardados y las pruebas económicas usan perfiles temporales con `SavePathOverride`, sin operar sobre la partida personal.

| Suite | Resultado | Evidencia |
|---|---|---|
| Progresión de mejoras, economía del tercer contrato y almacenamiento | 20/20 | [EditMode.xml](Verification/Hito5B/EditMode.xml) |
| Diseño, campaña, pausa y checkpoints | 68/68 | [PlayModeFinal.xml](Verification/Hito5B/PlayModeFinal.xml) |
| Repetición final de diseño y pausa tras los ajustes visuales | 36/36 | [DesignFinal.xml](Verification/Hito5B/DesignFinal.xml) |

Los 36 casos repetidos son los seis de diseño y los treinta de pausa incluidos en los 68; no representan casos únicos adicionales. La regresión incluye los recorridos existentes de los tres contratos, compras, cobros, reinicios, opciones, fallo de guardado y restauración de muebles/checkpoints. La salida usa `ExitOverride`: se comprueban el guardado y la solicitud de salida sin cerrar un proceso Windows.

Los casos nuevos verifican en **1280 × 720 y 1920 × 1080**:

1. Nombres reales y largos, tarjetas seleccionadas, contrato bloqueado, datos de pagos/extras y color explícito de TextMeshPro. Se comprueban altura de texto y dos líneas máximas en los nombres actuales.
2. Comparación de las cinco ramas, una estadística por línea, compra disponible, cancelación sin cambio en archivo/saldo y confirmación con saldo persistido de $1,000 a $750.
3. Saldo $0: la Tiendita sigue siendo consultable desde inicio y pausa; el botón deshabilitado no abre compra ni descuenta dinero.
4. Escape abre la presentación compartida, congela el juego, conserva «Continuar» y oculta temporalmente el HUD del mundo.
5. Cancelar una compra de guantes en pausa conserva $1,000; confirmarla deja $900 y conserva la mejora al cambiar de contrato.
6. Guardar, cambiar de contrato desde la interfaz de pausa y volver restaura la basura recogida y **cada densidad float de la mancha parcial**, además del saldo y la mejora. La regresión existente cubre los estados de muebles, pilas y checkpoints de los tres escenarios.

La primera pasada detectó que las dos líneas de pago necesitaban más altura. Se corrigió el rectángulo y se repitió la verificación. La revisión de imágenes también llevó a ocultar el HUD detrás del panel, conservar el escenario visible y aclarar el fondo de la opción de pantalla completa. Se corrigió además el plano de renderizado de la instrumentación para que el escenario no ocluyera las capturas de UI; la interfaz normal usa ScreenSpaceOverlay. Las pruebas finales y las capturas corresponden a esos ajustes.

Se verifica por hashes que las escenas, metadatos anteriores, código de economía/guardado, assets de mejoras, Packages y ProjectSettings permanecen iguales al comenzar esta tarea. El código fuente final coincide con la copia verificada.

## Capturas

Renders reales de Play Mode con Direct3D11, a las resoluciones indicadas y sin zoom. Las capturas convierten temporalmente los Canvas a ScreenSpaceCamera para renderizarlos a PNG; restauran el modo original después. Los clics de prueba se realizan con la interfaz en su modo normal.

| Resolución y acceso | Contratos | Tiendita | Confirmación |
|---|---|---|---|
| 1280 × 720 · Inicio | [Ver](Verification/Hito5B/1280x720_Inicio_Contratos.png) | [Ver](Verification/Hito5B/1280x720_Inicio_Tiendita.png) | [Ver](Verification/Hito5B/1280x720_Inicio_ConfirmarCompra.png) |
| 1280 × 720 · Pausa | [Ver](Verification/Hito5B/1280x720_Pausa_Contratos.png) | [Ver](Verification/Hito5B/1280x720_Pausa_Tiendita.png) | [Ver](Verification/Hito5B/1280x720_Pausa_ConfirmarCompra.png) |
| 1920 × 1080 · Inicio | [Ver](Verification/Hito5B/1920x1080_Inicio_Contratos.png) | [Ver](Verification/Hito5B/1920x1080_Inicio_Tiendita.png) | [Ver](Verification/Hito5B/1920x1080_Inicio_ConfirmarCompra.png) |
| 1920 × 1080 · Pausa | [Ver](Verification/Hito5B/1920x1080_Pausa_Contratos.png) | [Ver](Verification/Hito5B/1920x1080_Pausa_Tiendita.png) | [Ver](Verification/Hito5B/1920x1080_Pausa_ConfirmarCompra.png) |

También se entregan capturas de contrato bloqueado y saldo insuficiente para ambas resoluciones y ambos accesos, y de Mensajes, Mi empresa, Opciones y la rama de detector. El inventario completo está en `Audit.json`.

## Cómo probarlo y qué queda pendiente

1. Esperar a que Unity termine de compilar. Abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity` y pulsar Play. No ejecutar generadores ni reconstruir escenas.
2. En Game View seleccionar 1280 × 720; entrar a la partida y consultar Contratos. Seleccionar un contrato bloqueado y revisar su título, cliente, descripción, requisito y acción deshabilitada. Volver a uno disponible.
3. Abrir Tiendita, recorrer las cinco ramas y comparar estadísticas. Elegir una mejora disponible, cancelar y revisar el saldo; volver a elegirla y confirmar. Comprobar los valores actualizados. Con poco saldo, comprobar que se pueden consultar las ramas sin poder comprar.
4. Abrir una misión desde Contratos y pulsar Esc. Revisar el escenario oscurecido, la navegación compartida y «Continuar». Abrir Mensajes, Mi empresa y Opciones. Guardar, cambiar a otro contrato desde pausa y volver al anterior; comprobar el estado real del escenario.
5. Repetir la revisión visual en Game View a 1920 × 1080. Al continuar, comprobar que vuelven el HUD y los controles del juego.

Quedan para revisión personal la comodidad de navegación, el tamaño percibido de letra en el monitor del usuario, el cursor en una ventana interactiva y la comparación con las capturas de referencia ausentes. Las pruebas automatizadas preparan algunos estados mediante APIs reales y no equivalen a una partida humana completa. No se generó un build Windows en esta entrega. El alcance termina en Hito 5B.
