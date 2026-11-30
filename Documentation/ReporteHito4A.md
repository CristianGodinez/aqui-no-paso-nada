# Hito 4A — SinRastro, economía y guardado

Fecha: 25 de octubre de 2026. Estado: implementado y comprobado automáticamente; **pendiente de la prueba manual del usuario**.

Actualización posterior: el usuario aprobó el funcionamiento de Hito 4A. Los valores de mejora y las mediciones de este reporte corresponden a la entrega inicial; el balance actual de la esponja y su validación se documentan en [AjusteBalanceEsponja.md](AjusteBalanceEsponja.md).

## Base estable y conservación

Se revisaron los reportes de Hitos 3, 3.5 y movilidad, AGENTS.md y las secciones de economía, bonificaciones y persistencia del GDD v0.5. Antes de implementar se creó el commit local **`9c92c0c`**, `Hitos 3 y 3.5 estables: mision y departamento aprobados manualmente`. No incluye Library, Temp, Logs, perfiles de prueba ni archivos de IDE. No se publicó en un remoto.

Se verificaron **Unity 6000.6.0f1**, **URP 17.6.0**, **Input System 1.20.0** y **uGUI/TextMeshPro 2.6.0**. No se añadieron paquetes externos ni se cambiaron las configuraciones URP.

La campaña utiliza exclusivamente **`Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity`** como contrato 1. La escena original de Hito 3 no es el nivel principal. SampleScene y las escenas históricas Hito 1, Hito 2 y Hito 3 permanecen intactas.

La integración en Hito 3.5 es aditiva: componente de enlace, tres extras opcionales y UI de campaña. Se compararon **432 bloques existentes de transformaciones y colliders** con la escena aprobada: **cero cambios**. Se conservaron los **16 residuos, 7 manchas y 2 sillas**, la distribución, los valores de movimiento/cámara, salto, postura y controles.

## Flujo entregado

La escena de entrada es **`Assets/_Project/Scenes/Hito4A_SinRastro.unity`**. SinRastro es un Canvas/TextMeshPro con aspecto de aplicación ficticia, paleta petróleo/marfil/coral y cuatro secciones:

- **Contratos:** información del cliente, descripción, base, extras, disponibilidad, aceptación, repetición y cobros pendientes.
- **Tiendita:** precio, estado de compra, fondos disponibles y mejoras permanentes.
- **Mensajes:** bienvenida de Doña Chayo, encargo de Beto y mensajes que se desbloquean al completar el primer contrato.
- **Mi empresa:** saldo, contratos completados, mejoras y bonificaciones cobradas.

El inicio ofrece **Partida nueva** y **Continuar**. Una partida nueva empieza en $0. Si ya existe un progreso, reiniciarlo requiere confirmar dentro de la aplicación; cancelar conserva la partida. El botón **Partida** permite volver a estas opciones. Las acciones de negocio quedan desactivadas detrás de estas ventanas.

El flujo principal es **SinRastro → aceptar contrato → departamento aprobado → 100 % → resultados → Cobrar recompensa → Volver a SinRastro**. El pago pendiente se guarda antes de cobrar. Si se cierra el juego o se vuelve a la aplicación sin cobrar, la ficha del contrato permite **Cobrar pendiente** sin repetir el trabajo.

Abrir Hito 3.5 directamente desde Unity conserva el modo de prueba anterior: no crea una sesión de empresa, no paga dinero y oculta los extras de campaña. Para probar economía y guardado hay que comenzar desde SinRastro.

## Contratos y recompensas

| Contrato | Base | Extras | Disponibilidad |
| --- | --- | --- | --- |
| La peda del viernes · Beto | $350 | Hasta 3 × $50 | Disponible al iniciar. Usa Hito 3.5. |
| La carnita se salió de control · Toño | $850 | Infraestructura para hasta 5 × $50 | Requisito de progreso satisfecho al completar el primero; botón bloqueado como Próximamente mientras falte el escenario. |

El contrato 2 tiene sus datos, requisito y límite de bonos, pero su ruta de escena está vacía. La aplicación impide iniciar una escena inexistente. No se construyó un segundo nivel.

Los datos de autoría son ScriptableObjects: identificador, título, cliente, descripción, base, escena, desbloqueo inicial, requisito y bonos admitidos. El estado de cada jugador —desbloqueado, completado y cobrado— vive en el guardado por identificador; no se escribe sobre los assets al jugar.

Se incorporaron tres encargos opcionales de Beto, usando E y el mismo sistema de interacción:

| Extra | Ubicación | Bonificación |
| --- | --- | --- |
| USB de la tesis | Extremo libre del escritorio | $50 |
| Credencial de Beto | Consola del recibidor derecho | $50 |
| Celular de Beto | Sofá | $50 |

Se muestran sus ubicaciones y avance en un panel separado. No son basura obligatoria ni forman parte del porcentaje 40/40/20. Se puede terminar el contrato sin recogerlos. Deben recogerse antes de completar los obligatorios, porque al finalizar se bloquea el control del jugador.

La primera finalización fija los extras obtenidos y guarda un pago de **$350 a $500**. Cobrar añade ese dinero una sola vez y registra los bonos pagados. Repetir está permitido, pero entrega **$0** y no permite recuperar bonos omitidos en la primera entrega. Un cobro pendiente sigue perteneciendo a la primera entrega y no se incrementa mediante una repetición.

## Mejoras

| Mejora | Precio | Efecto |
| --- | --- | --- |
| Esponja reforzada | $250 | Velocidad de frotado de la esponja × 1.25. |
| Trapeador profesional | $400 | Velocidad de frotado del trapeador × 1.25. |

La Tiendita se habilita al completar el primer contrato. Comprueba fondos, propiedad y requisito antes de descontar. Una compra duplicada o sin saldo no modifica el estado. La propiedad y el nuevo saldo se guardan juntos antes de confirmar la operación.

ToolInventory consulta las mejoras de la sesión al calcular su multiplicador. El valor base aprobado de Hito 3.5 sigue en **2**; una herramienta mejorada usa **2 × 1.25 = 2.5**. La otra permanece en 2 y la bolsa no cambia. No se duplican componentes de limpieza ni se modifican los ToolDefinition compartidos.

Con el primer contrato se puede elegir una mejora o ahorrar. El trapeador requiere al menos un extra para llegar a $400. El máximo de $500 no alcanza para comprar ambas, cuyo costo conjunto es $650; esto sigue el balance del GDD. Repetir no genera ingresos adicionales. El segundo contrato aportará nuevos ingresos cuando exista su escenario.

## Guardado y recuperación

Archivo: **`Application.persistentDataPath/sinrastro-save.json`**. En este equipo, la ruta de Unity verificada es:

`C:\Users\crist\AppData\LocalLow\DefaultCompany\AquiNoPasoNada\sinrastro-save.json`

El esquema actual es **versión 2** y persiste saldo, contratos completados/desbloqueados/cobrados, mejoras compradas, mensajes desbloqueados, bonos cobrados y pagos pendientes con sus extras. No guarda suciedad parcial, posición del jugador ni progreso a mitad de una misión.

- **Finalizar:** guarda contrato completado, desbloqueos, mensajes y cobro pendiente. El saldo aún no aumenta.
- **Cobrar:** guarda saldo, contrato pagado y bonos cobrados, retirando el pendiente.
- **Comprar:** guarda saldo descontado y propiedad de la mejora.
- **Partida nueva:** guarda un estado inicial y reinicia el progreso activo tras la confirmación cuando corresponda.

Se escribe primero un `.tmp`, se vacía el archivo a disco y se reemplaza el principal, conservando un `.bak` de la transacción anterior. La memoria y la interfaz solo confirman el nuevo estado cuando la escritura tiene éxito. Ante un fallo se muestra un mensaje y se puede reintentar sin aplicar el cobro o descuento parcialmente en memoria.

Al cargar, se usa el principal válido; si no puede leerse, se intenta el respaldo. Al recuperarse de un principal dañado, la siguiente escritura conserva el respaldo válido en lugar de sustituirlo por el archivo corrupto. Si ambos son inválidos, se ofrece una partida nueva y se informa el problema sin escribir durante la carga. Se reparan listas nulas, duplicados, identificadores desconocidos, saldo negativo y desbloqueos sin requisito cumplido.

Se admite migración desde **versión 1**, con los campos de progreso anteriores: sus contratos ya completados se consideran pagados para impedir que la migración entregue dinero otra vez. La siguiente operación válida escribe versión 2. Un guardado con versión posterior se puede consultar, pero bloquea operaciones normales que lo sobrescribirían; reiniciarlo exige elegir y confirmar una partida nueva.

El respaldo representa una transacción anterior: recuperarlo puede retroceder la última operación, manteniendo juntos saldo, propiedad y cobros de ese estado. No es un sistema de guardado en la nube ni de múltiples ranuras.

## Arquitectura y archivos

CampaignProgress contiene las reglas de negocio y confirmación de operaciones. CampaignSaveRules normaliza/migra datos; JsonCampaignStore realiza I/O. CampaignSession conserva la empresa entre escenas. CampaignMissionBridge conecta la misión existente con mejoras, extras, resultados y regreso. SinRastroApp presenta datos y acciones mediante referencias explícitas a SinRastroView; no busca objetos globales en Update.

**Creados**, con sus .meta bajo Assets:

| Grupo | Archivos |
| --- | --- |
| Escena | `Assets/_Project/Scenes/Hito4A_SinRastro.unity` |
| Datos | `Assets/_Project/ScriptableObjects/Campaign/`: Contrato01.asset, Contrato02.asset, EsponjaReforzada.asset, TrapeadorProfesional.asset y CatalogoSinRastro.asset |
| Campaña | `Assets/_Project/Scripts/Campaign/`: ContractDefinition.cs, UpgradeDefinition.cs, CampaignCatalog.cs, CampaignProgress.cs, CampaignSaveRules.cs, CampaignSession.cs y CampaignMissionBridge.cs |
| Extras | `Assets/_Project/Scripts/Campaign/BonusPickup.cs`, `BonusObjectives.cs` |
| Persistencia | `Assets/_Project/Scripts/Saving/CampaignSave.cs`, `JsonCampaignStore.cs` |
| UI | `Assets/_Project/Scripts/UI/SinRastroApp.cs`, `SinRastroView.cs` |
| Editor | `Assets/_Project/Editor/CampaignAssetsBuilder.cs`, `CampaignSceneIntegration.cs`, `SinRastroUiBuilder.cs`, `SinRastroSceneGenerator.cs` |
| Pruebas | `Assets/_Project/Tests/Editor/CampaignEconomyTests.cs`, `CampaignSceneTests.cs`; `Assets/_Project/Tests/PlayMode/CampaignFlowTests.cs` |
| Documentación | `Documentation/ReferenciaHito4A.md`, este reporte y evidencias `Documentation/Verification/Hito4A*` |

**Modificados:**

- `Assets/_Project/Scripts/Tools/ToolInventory.cs`: proveedor de multiplicador por herramienta, conservando el valor base.
- `Assets/_Project/Scripts/UI/MissionHud.cs`: texto de pago y acción/caption de regreso configurables. En modo de prueba conserva su resultado y pantalla provisional anteriores.
- `Assets/_Project/Scripts/UI/CleaningHud.cs`: permite ocultar el aviso de cursor liberado durante resultados para que no se mezcle con el texto del pago; lo conserva durante la partida.
- `Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity`: integración aditiva, tres extras y controles de cobro; geometría aprobada intacta.
- `ProjectSettings/EditorBuildSettings.asset`: SinRastro como primera escena y Hito 3.5 como contrato oficial, conservando SampleScene y la referencia de acciones de entrada. Es el único cambio de ProjectSettings, necesario para navegar también en una futura build.
- `AGENTS.md` y `README.md`: hito activo, preservación, perfiles aislados y pasos de campaña.

Los generadores reutilizan los datos existentes y no sobrescriben la escena SinRastro al abrirla. La instalación del enlace comprueba si ya existe para no duplicarlo. El menú respeta escenas con cambios sin guardar y no genera durante Play. No se añadieron paquetes, comentarios C#, arte definitivo, animaciones o nuevas mecánicas de limpieza.

## Pruebas realmente ejecutadas

Se usó Unity real en `Temp/Hito2Verification`, con los Assets, Packages y ProjectSettings de la entrega. Todas las pruebas económicas usan perfiles temporales con rutas propias; las de flujo verifican expresamente esa ruta. Las capturas también usan un perfil aislado. No se utilizó el guardado real del jugador para financiar pruebas.

| Comprobación | Resultado |
| --- | --- |
| Compilación y generación | Correctas con Unity 6000.6.0f1. Escena, datos y enlace guardados. |
| Edit Mode completo | **54 aprobadas, 0 fallidas**: 35 anteriores y 19 casos nuevos. |
| Play Mode completo | **47 aprobadas, 0 fallidas, 1 omitida**: 40 anteriores y siete nuevos casos de campaña. |
| Negocio | Desbloqueos, recompensa base/bonos, repetición, validación de extras, pagos únicos y compras con fondos/prerrequisitos/propiedad. |
| Persistencia | Reiniciar servicio/juego, cobro pendiente tras cerrar, respaldo corrupto, archivos inválidos, versión 1, versión futura, reparación de datos y rollback cuando no se puede escribir. |
| UI y escenas | Clics mediante ratón sintético e Input System para partida nueva, continuar, secciones, contrato oficial, cobro, regreso, compra, repetición y confirmación/cancelación del reinicio. |
| Mejoras reales | Después de comprar y reiniciar la sesión, esponja y trapeador eliminan aproximadamente **1.25 veces** la suciedad de su versión base en la misma zona y tiempo, sin mutar sus assets. |
| Extras | Los tres objetos opcionales son alcanzables y se recogen mediante PlayerInteractor; la misión también termina sin ninguno. |
| Regresión | Permanecen las pruebas de movimiento, salto, agacharse, interacción, limpieza, transporte, accesibilidad, tutorial, HUD, 100 % y reinicio. |
| Integridad | 432 bloques existentes de transformaciones/colliders sin cambios. Metadatos/GUID existentes conservados; sin paquetes nuevos ni alteraciones URP. |
| Render | Capturas de la aplicación, misión, resultados, cobro, tienda, compra y empresa con Direct3D11. |

Evidencia: [Edit Mode XML](Verification/Hito4AEditMode.xml), [Play Mode XML](Verification/Hito4APlayMode.xml), [auditoría general](Verification/Hito4AAudit.json) y [geometría aprobada](Verification/Hito4ALayoutAudit.json).

La prueba omitida requiere captura física del cursor en una ventana enfocada, que Unity batch no reproduce. Las pruebas usan entrada sintética o estados controlados de captura. Algunas completan objetivos mediante sus API para verificar la empresa y los resultados; no simulan una partida humana de principio a fin.

La primera sincronización de la copia de pruebas había restaurado la escena sin el enlace; las pruebas de integración lo detectaron. Se corrigió la sincronización y se repitieron las suites sobre la escena entregada. También se sustituyeron símbolos no disponibles en la fuente por texto compatible.

Capturas: [Inicio](Verification/Hito4A_Inicio.png), [Contratos](Verification/Hito4A_Contratos.png), [Extras en misión](Verification/Hito4A_MisionExtras.png), [Pago pendiente](Verification/Hito4A_ResultadosPendientes.png), [Pago recibido](Verification/Hito4A_PagoRecibido.png), [Tiendita](Verification/Hito4A_Tiendita.png), [Compra guardada](Verification/Hito4A_CompraGuardada.png), [Mensajes](Verification/Hito4A_Mensajes.png) y [Mi empresa](Verification/Hito4A_Empresa.png).

La exportación adapta temporalmente Canvas a cámara y oculta el aviso de cursor liberado solo en la copia de verificación. Como antes, el Editor de esa copia emitió una excepción interna de `UnityEditor.Search.SearchDatabase` al iniciar; la exportación terminó correctamente. No se atribuye ese aviso al juego ni se afirma una sesión gráfica manual sin incidencias.

## Verificación manual desde Unity

1. Abre **`C:\Proyectos\AquiNoPasoNada`** con **Unity 6000.6.0f1**, detén Play y espera la importación/compilación. Guarda cualquier edición propia pendiente.
2. Abre **Assets > _Project > Scenes > Hito4A_SinRastro** o usa **Aqui No Paso Nada > Hito 4A > Crear o abrir SinRastro**. Ya está generada; no hace falta regenerar el departamento ni cerrar Unity Hub.
3. Pulsa **Play** y haz clic en **Game**. Elige **Partida nueva** para comenzar desde $0. Si existe progreso, la aplicación pedirá confirmación antes de reiniciarlo.
4. Revisa Contratos, Tiendita, Mensajes y Mi empresa. El contrato de Toño y la compra de mejoras deben estar bloqueados inicialmente.
5. En Contratos pulsa **Aceptar y comenzar** en La peda del viernes. Debe abrirse el departamento de **Hito 3.5**, con el layout aprobado y contadores **0/16, 0/7 y 0/2**.
6. Conservas WASD, mouse, Shift, Espacio, Ctrl izquierdo, E, clic, 1/2/3, Tab y Escape. Si quieres bonos, guarda con E el USB del escritorio, la credencial del recibidor y el celular del sofá antes de completar lo obligatorio.
7. Completa el nivel. Debe aparecer el 100 % y el desglose **$350 + extras**, con **Cobrar recompensa**. Sin extras, el contrato debe terminar igualmente.
8. Pulsa Cobrar una vez: saldo entre **$350 y $500**, mensaje **Pago recibido** y botón desactivado como **Cobrado**. Vuelve a SinRastro.
9. En Tiendita compra una mejora que alcance con tu saldo. Comprueba descuento, etiqueta Comprada y que no pueda volver a comprarse. El trapeador necesita al menos $400.
10. Repite el contrato. La herramienta comprada debe limpiar 25 % más rápido respecto a su velocidad anterior; la otra no cambia. Al terminar otra vez, el resultado debe indicar **misión repetida / $0**, sin nuevos bonos ni dinero.
11. Regresa a SinRastro, detén Play y vuelve a iniciarlo desde esa escena. Pulsa **Continuar**. Deben mantenerse saldo, contratos, compras, mensajes y bonos cobrados.
12. Para probar cobro pendiente en una partida nueva, termina el contrato y detén Play **antes de cobrar**. Al continuar, la ficha debe ofrecer **Cobrar pendiente** y entregar la recompensa una sola vez. No necesitas volver a jugar el contrato.
13. Prueba **Partida > Partida nueva > Conservar partida** y después, si quieres reiniciar de verdad, confirma **Sí, empezar de cero**. El saldo vuelve a 0 y desaparecen compras y completados del progreso activo.
14. Si abres directamente el departamento para una prueba técnica, es normal ver el flujo provisional anterior y el pago de referencia. La economía se activa desde SinRastro.
15. Para repetir las pruebas abre **Window > General > Test Runner**, guarda tus escenas y ejecuta Run All en EditMode y PlayMode. Las pruebas usan perfiles temporales y no borran tu partida.

La lista estándar de escenas ya está preparada. Si más adelante se crea un Build Profile con lista propia, deberá incluir SinRastro y la escena oficial Hito 3.5. No se ejecutó una build Windows en esta entrega.

## Límites y siguiente paso

El segundo contrato es una ficha bloqueada pendiente de escenario. La UI actual tiene las dos fichas y las dos mejoras del alcance; ampliar el catálogo más allá de estas necesita ampliar también sus vistas. La lógica de contratos, compras, guardado y enlace de misión es reutilizable.

No se guarda una limpieza a medias, no hay nube ni multijugador. Las pruebas no sustituyen la evaluación manual de comodidad de la UI, claridad de los extras o duración. Las capturas se revisaron a 1920 × 1080; falta probar la legibilidad en otros tamaños de Game. Arte, animaciones e iluminación finales siguen en Hito 5. No se modificó la distribución aprobada ni se desarrolló otro escenario.

El siguiente paso es probar el ciclo completo desde SinRastro, incluyendo una compra y un reinicio de Play. **Hito 4A no se declara aprobado hasta que el usuario lo confirme después de jugarlo.**
