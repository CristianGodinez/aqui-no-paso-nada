# Hito 4B.5 — Quinta mexicana y campaña de tres niveles

Corrección vigente de sillas: las cuatro transportables y sus siluetas utilizan el [modelo de Meshy y la sustitución completa del contrato 2](CorreccionSillasNivel2.md). Se eliminan también las sillas decorativas antiguas y su geometría agrupada. La primera corrección procedural fue descartada; sus pruebas y las de esta entrega original se conservan como registros históricos.

**Estado: revisión implementada, pendiente de validación personal de arquitectura, escala, recorrido y aspecto.** El usuario probó la funcionalidad general de Hito 4B, pero no aprobó su escenario. Esta entrega no implica aprobación artística del nivel 2 y no inicia Hito 4C ni Hito 5.

Antes del rediseño se guardó el estado funcional en el commit local **`3b7d834`**, `Hito 4B funcional: segundo contrato; escenario pendiente de rediseno`. Se conserva el GDD v0.5 como referencia histórica; el [plan de tres niveles](PlanCampanaTresNiveles.md) documenta las decisiones posteriores y la fecha límite de la primera semana de diciembre de 2026.

## Diseño y dimensiones

La escena de campaña es ahora **`Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity`**. La anterior **`Hito4B_LaCarnita.unity`** sigue intacta para comparar. Se conserva también el departamento Hito 3.5.

Se tomó el [plano proporcionado](PlanoQuintaReferencia.png) como distribución de referencia. La propiedad mide **24 × 22 m**, aproximadamente **528 m² brutos**: 3.24 veces la planta anterior de 13.6 × 12 m y 6.52 veces la del departamento revisado. Los muebles conservan su escala; el crecimiento corresponde a arquitectura y recorridos.

| Zona | Construcción y función |
| --- | --- |
| Entrada y cochera, frente | Portón de barrotes con travesaños, pilares, número 24 y medidor; banqueta y calle visibles. Concreto, marcas de estacionamiento, automóvil, banco y macetas. La basura sigue el paso de invitados. |
| Patio principal, centro izquierdo | Loseta con juntas físicas, dos mesas plegables con patas cruzadas, sillas, hielera azul, banca y bocina fija. Circulación abierta entre reunión, cochera y terraza. |
| Casa y terraza, fondo izquierdo | Fachada con puerta, ventanas y protecciones; azotea con pretil, tinaco y tubería. Terraza con columnas de 3.2 m, cubierta, vigas, cableado y focos cálidos, mesa de bebidas, banca e hielera. |
| Asador, fondo derecho | Base de mampostería y ladrillo, leña, carbón, parrilla, respaldo que sostiene la campana y chimenea. Mesa de preparación y utensilios colgados. |
| Jardín y servicio, lateral derecho | Césped, pasos de concreto, árboles, jardinera, macetas y banca. Bodega cerrada, cubierta de servicio y lavadero de concreto con estrías, pileta, grifo y tubería. |

Las puertas miden unos **2.1–2.15 m**, las mesas principales tienen cubierta a **0.88 m**, las sillas mantienen **1.05 m** de altura y las bardas laterales miden **2.5 m**. Las superficies de preparación y servicio rondan 1 m. Se conserva el controlador y sus dimensiones originales.

La identidad se apoya en la vivienda, los materiales, las instalaciones domésticas y la calle. El papel picado y los carteles acompañan esa arquitectura. El humor incluye una silla decorativa en la azotea, una hielera con controles remotos, platos apilados, un flamingo sin alberca y la prohibición de invitar a los primos. Ninguno añade objetivos ni ocupa los destinos de las sillas.

![Patio y fachada de la casa](Verification/Quinta_Patio.png)

## Entorno exterior

La quinta está sobre terreno continuo de **400 × 400 m**. La calle y las banquetas se extienden **300 m** para que sus extremos queden fuera de la distancia de visión del jugador. Hay **24 fachadas vecinas**, lotes con bardas, azoteas y tinacos, vegetación y postes con cableado.

La cámara usa un alcance de **120 m**. El terreno se extiende más allá de ese alcance desde la propiedad; la niebla atmosférica se desarrolla entre 60 y 105 m. Se configura un cielo procedural y se cambia la cámara heredada a Skybox. El sol de tarde y los focos de terraza son provisionales. No se modifica la configuración URP del proyecto.

Portón, bardas y puertas cerradas delimitan la propiedad. El barrio es contexto visual, no una nueva zona de juego ni un mundo abierto. Los edificios, calles y árboles se generan en Editor y quedan guardados en la escena, sin generación durante la partida.

La geometría no interactiva se agrupa en **22 mallas por material**, manteniendo colliders y rótulos. El terreno que no proyecta sombras se conserva aparte. Basura, manchas, muebles transportables y extras quedan fuera de esa agrupación. Se crean **11 materiales** propios, incluido el cielo. Se reutilizan materiales, modelos de objetivos y sistemas anteriores; no se descargaron recursos de terceros.

![Propiedad y colonia](Verification/Quinta_VistaElevada.png)

## Objetivos e integración

Se conservan exactamente **28 residuos, 12 manchas, 4 sillas transportables y 5 extras**, con todos sus identificadores. Las seis manchas de superficie y seis de suelo mantienen tamaños, resistencia, herramientas y limpieza localizada; solo se recolocan. Los destinos se distribuyen alrededor de las mesas del patio y la terraza.

| Extra, $50 cada uno | Ubicación en la revisión |
| --- | --- |
| Llaves del automóvil | Banco junto al portón |
| Celular de Toño | Mesa de bebidas de terraza |
| Cartera | Hielera azul del patio |
| Pinzas del asador | Mesa de preparación |
| Bocina portátil | Cubierta de servicio junto al jardín |

SinRastro conserva `contrato-02`, el requisito del primero, pago base **$850**, máximo **$1,100** y repetición sin nuevos pagos. El asset del contrato apunta a la revisión; su GUID y los identificadores de extras no cambian. Se puede **Continuar** una partida anterior, incluso una que ya cobró el segundo contrato: la quinta estará disponible para repetir a $0.

El guardado sigue en **versión 2**. No cambian JsonCampaignStore, CampaignSave, CampaignSaveRules, CampaignProgress, control del jugador, interacción, limpieza ni transporte. La esponja reforzada conserva **×1.75 de velocidad y ×1.10 de radio**; el trapeador conserva sus valores y su mejora **×1.25 / ×1**.

La campaña oficial pasa a **tres niveles obligatorios**. El catálogo registra tres contratos previstos y conserva dos jugables. Mi empresa muestra **2/3** al terminar la quinta y anuncia Los XV de la destrucción; ya no declara terminada toda la campaña. Este cambio es de presentación y planificación, sin introducir todavía un contrato 3 jugable ni modificar la economía.

## Archivos creados y modificados

Rutas de Assets bajo `Assets/_Project/`; todos los recursos nuevos tienen sus `.meta`.

| Nuevos archivos o carpetas | Función |
| --- | --- |
| `Scenes/Hito4B_RevisionQuinta.unity` | Escena independiente entregada. |
| `ScriptableObjects/Missions/LaCarnita_Quinta.asset` | Definición independiente de la revisión. |
| `Editor/QuintaRevisionGenerator.cs` | Crear/abrir, configurar escena y activar su referencia de campaña. Abre una escena existente sin sobrescribirla y respeta cambios sin guardar. |
| `Editor/QuintaArchitectureBuilder.cs` | Casa, terraza, entrada, cochera y perímetro. |
| `Editor/QuintaSocialBuilder.cs` | Patio, asador, jardín y servicio. |
| `Editor/QuintaPartyBuilder.cs` | Ambientación, focos y humor provisional. |
| `Editor/QuintaObjectivesBuilder.cs` | Recolocación de los objetivos originales sin sustituir sus componentes. |
| `Editor/QuintaGeometry.cs` | Materiales, ventanas con protecciones, vegetación, tinacos y mesas plegables. |
| `Editor/NeighborhoodBuilder.cs` | Contexto de colonia reutilizable a partir de límites de propiedad. |
| `Editor/EnvironmentMeshBaker.cs` | Agrupación de mallas de entorno por material. |
| `Materials/Quinta/` y `Art/GeneratedQuinta/` | Materiales y mallas generadas. Estas mallas se mantienen mediante el generador; se ajusta el diseño en los builders o la escena. |
| `Tests/Editor/QuintaSceneTests.cs` | Escala, identidades, accesibilidad, exterior y conservación. |
| Documentación y evidencias | Este reporte, ReferenciaHito4B_5.md, PlanoQuintaReferencia.png, PlanCampanaTresNiveles.md y archivos `Verification/Hito4B_5*` / `Quinta_*`. |

Se modifican `CampaignCatalog.cs` y `SinRastroApp.cs` para el total previsto de tres y el estado 2/3; `CampaignAssetsBuilder.cs`, `CarnitaCampaignBuilder.cs`, `Contrato02.asset` y `CatalogoSinRastro.asset` para los datos actuales y la convivencia con el generador histórico. `EditorBuildSettings.asset` añade la revisión sin retirar escenas anteriores. Se amplían las pruebas de campaña y economía, y se actualizan AGENTS.md, README.md y la nota histórica del reporte Hito 4B.

El [manifiesto de conservación](Verification/Hito4B_5Audit.json) enumera todos los archivos de Assets/Packages/ProjectSettings añadidos y modificados. No se añadieron comentarios C# ni paquetes externos.

## Pruebas ejecutadas y alcance real

Verificado en Unity **6000.6.0f1**, URP **17.6.0**, Input System **1.20.0** y uGUI/TMP **2.6.0**, en una copia aislada con perfiles temporales. No se toca la partida real del jugador.

| Comprobación | Resultado |
| --- | --- |
| Compilación | Correcta en Unity, incluidos juego, Editor y pruebas. |
| Edit Mode completo | **68 aprobadas, 0 fallidas**. |
| Play Mode completo | **53 aprobadas, 0 fallidas, 1 omitida**. |
| Objetivos | Identificadores comparados contra Hito 4B; 28/12/4/5 exactos. |
| Accesibilidad | Aproximaciones conectadas para los 49 objetivos y cuatro destinos; navegación entre zonas antes y después de colocar las sillas, con cápsula de radio 0.30 m. |
| Interacción y limpieza | Los 28 residuos y cinco extras se recogen mediante raycast. Las 12 manchas se terminan recorriendo su superficie con herramientas reales. Herramienta incorrecta y contacto fijo no borran la mancha completa. |
| Progreso y economía | 40 % al terminar basura, 80 % tras manchas, 100 % con las cuatro sillas; bonos separados, base/máximo correctos, pago único, cobro pendiente y repetición sin dinero nuevo. |
| Compatibilidad | Perfiles anteriores con contrato 1 completado y con ambos contratos ya pagados; compra, recarga, mejoras en ambos niveles y regreso a SinRastro. |
| Regresión | Suites anteriores y prueba adicional del patio histórico completo fuera de campaña. Reinicio y restricciones del transporte siguen funcionando. |
| Entorno | Suelo exterior comprobado con rayos, terreno más amplio que la visión desde la propiedad, cielo, niebla y fachadas. Capturas desde las zonas y posiciones elevadas. |

Las pruebas trasladan al jugador entre aproximaciones despejadas y usan entrada sintética en la UI; no sustituyen caminar personalmente por el escenario. El contacto fijo utiliza cinco deltas de 30 segundos simulados por mancha, no una partida cronometrada. Los casos de economía preparan algunos estados rápidamente; la prueba de recorrido sí usa el pincel local en las doce manchas.

La prueba omitida es `EscapeBlocksMovementAndInteractionUntilClick`, que requiere captura física del cursor. No se generó una build Windows ni se validó una duración humana de 12–15 minutos.

En la medición de 360 aplicaciones del pincel, las doce texturas mantienen sus instancias y **0.75 MiB** combinados. El coste CPU medio fue **0.362 ms**, con máximo **1.451 ms**. Esta cifra no mide el fotograma completo ni garantiza FPS; renderizado y fluidez en el equipo de destino requieren prueba manual.

Evidencias: [Edit Mode](Verification/Hito4B_5EditMode.xml), [Play Mode](Verification/Hito4B_5PlayMode.xml), [pincel](Verification/Hito4B_5Performance.json) y [auditoría](Verification/Hito4B_5Audit.json).

## Capturas y límites conocidos

Se revisaron capturas reales de Unity: [entrada exterior](Verification/Quinta_EntradaExterior.png), [patio](Verification/Quinta_Patio.png), [asador](Verification/Quinta_Asador.png), [terraza](Verification/Quinta_Terraza.png), [jardín](Verification/Quinta_Jardin.png), [servicio](Verification/Quinta_Servicio.png), [conjunto elevado](Verification/Quinta_VistaElevada.png), [entorno exterior](Verification/Quinta_EntornoExterior.png), [HUD](Verification/Quinta_HUD.png) y [ficha de campaña](Verification/Quinta_Contratos.png).

Las tomas elevadas y desde la calle son cámaras de inspección; no añaden vuelo ni permiten salir de la propiedad. Se usa un perfil de prueba y se adapta temporalmente el Canvas para exportarlo, sin guardar esas adaptaciones en la escena.

La copia de verificación comenzó con paquetes distintos y se sincronizó completamente con Assets, Packages y ProjectSettings del proyecto. Los paquetes originales no cambiaron. Durante la exportación se observó una excepción interna del indexador `UnityEditor.Search`; las suites y las capturas finales terminaron correctamente.

El barrio es provisional y modular, sin interiores jugables. La casa y la bodega tienen puertas cerradas. El entorno lejano utiliza repetición y niebla; no pretende una colonia simulada. Materiales, iluminación, vegetación y mobiliario necesitan valoración visual del usuario antes de aprobar la revisión. Las animaciones y recursos finales siguen reservados para Hito 5.

## Plan del tercer nivel y entornos compartidos

**Los XV de la destrucción es obligatorio**, pero solo está planificado. El [plan oficial](PlanCampanaTresNiveles.md) propone vestíbulo, banquetes, pista, escenario de quinceañera, comida/servicio y jardín/acceso exterior, con **42 residuos, 18 manchas y 6 muebles preliminares**. Pago, extras y duración quedan pendientes de diseño. Su implementación corresponde a Hito 4C, tras validar esta quinta.

La estrategia compartida reutiliza calle, banquetas, bardas, ventanas con protecciones, tinacos, vegetación, cielo, materiales y agrupación de mallas. El departamento recibirá contexto visible desde sus ventanas en una iteración posterior; el salón tendrá fachada y estacionamiento propios. No se rediseñó el nivel 1 ni se construyó el 3.

## Cómo probar en Unity

1. Detén Play, guarda tus escenas con cambios y espera a que Unity termine de importar/compilar.
2. Abre **Assets > _Project > Scenes > Hito4A_SinRastro**, pulsa Play y elige **Continuar**. No necesitas Partida nueva.
3. Acepta o repite el contrato de Toño. Si ya lo cobraste, será repetición a $0. La campaña debe cargar **Hito4B_RevisionQuinta**. Si aún no completaste a Beto, termina primero su contrato.
4. Comprueba el portón y la calle visible, visita cochera, patio, terraza, asador, jardín y servicio. Mira por encima de las bardas y salta desde zonas accesibles: deben verse vecinos, vegetación o cielo, sin bordes del suelo ni vacío.
5. Verifica escala y comodidad: puertas, mesas y sillas deben conservar proporciones humanas; el crecimiento debe sentirse en el conjunto y los recorridos.
6. Conservas WASD, mouse, Shift, Espacio y Ctrl. Con **1 + E**, recoge los 28 residuos. Con **2 / 3 + clic**, barre las seis superficies y seis manchas del suelo. La esponja comprada debe identificarse como reforzada; no cambia su balance.
7. Recupera los cinco extras según las pistas del HUD antes de terminar los obligatorios. Con E, lleva las cuatro sillas a las mesas del patio y terraza, evitando ocupar tú la silueta. E vuelve a cancelar el transporte.
8. Completa 28/28, 12/12 y 4/4. En una primera entrega el pago será $850–$1,100; en repetición $0. Vuelve a SinRastro, comprueba saldo y mejoras guardadas, y verifica **2/3** sin declarar campaña terminada.
9. Prueba Reiniciar misión, Escape/clic y el departamento anterior. Revisa una vuelta normal para valorar fluidez, claridad y duración.

Para inspección directa, abre **Hito4B_RevisionQuinta.unity** o usa **Aqui No Paso Nada > Hito 4B.5 > Crear o abrir quinta revisada**. La apertura directa prueba los obligatorios; para extras, mejoras y economía entra desde SinRastro. La escena histórica **Hito4B_LaCarnita** queda disponible para comparar.

Las suites se ejecutan en **Window > General > Test Runner**, EditMode y PlayMode. Sus perfiles son temporales.

El siguiente paso es la prueba personal del usuario y corregir sus observaciones sobre escala, arquitectura y recorrido. **No se declara aprobado Hito 4B.5 ni se inicia Hito 4C/Hito 5 automáticamente.**
