# Historial de revisiones y pruebas

Estas instrucciones conservan los hitos anteriores. Para jugar o abrir el proyecto usa el README de la raíz.

# Aquí No Pasó Nada

Prototipo universitario de limpieza en primera persona. Las revisiones de los tres niveles, sus aprobaciones y restricciones se documentan en `AGENTS.md` y `Documentation`. La revisión actual incorpora una pantalla de título cinematográfica anterior a SinRastro, pendiente de la prueba y aprobación visual del usuario.

Requiere **Unity 6000.6.0f1**, con los paquetes ya declarados en `Packages/manifest.json`. Plataforma principal: Windows. No hacen falta paquetes externos.

## Pantalla de inicio cinematográfica

Abre **Aqui No Paso Nada > Pantalla de inicio > Abrir escena** y pulsa Play. `Assets/_Project/Scenes/PantallaInicio.unity` es la primera escena de la build. **Jugar** abre SinRastro directamente; **Continuar** restaura una misión pendiente válida o permite elegir en SinRastro si hay varias. Ninguna de estas acciones inicia una partida nueva ni restablece la empresa. Opciones comparte la configuración existente. Escape y Guardar y salir en las misiones conservan su comportamiento.

Consulta [el reporte y las capturas](ReportePantallaInicio.md). Se verificó una compilación de desarrollo para Windows; todavía no es la build final de entrega. Las secciones siguientes conservan las instrucciones de revisión de los hitos anteriores.

## Colocar y soltar muebles con E

En los tres niveles, **E recoge**, **dejar la mira cerca de la silueta libre desde hasta 3 metros y pulsar E coloca** y **E fuera del destino válido suelta el mueble cerca del jugador con físicas**. Llegar al destino ya no lo coloca automáticamente. La silueta se ve a través de obstáculos mientras cargas; el HUD indica cuándo puedes colocar. Un mueble soltado puede recogerse otra vez y no suma progreso hasta colocarlo en su destino. Si no hay espacio seguro para soltar, el HUD pide separarse de los obstáculos. Consulta [la colocación asistida vigente](ColocacionAsistidaMuebles.md), [el ajuste histórico de rango y apuntado](RangoColocacionMuebles.md) y [configuración, pruebas y pasos de Unity](ColocacionManualYFisicaMuebles.md).

Corrección del 28 de octubre: se eliminaron bloqueos falsos al apuntar a las siluetas. Consulta [la corrección y sus pruebas](CorreccionDeteccionDestinoMuebles.md).

## Probar Hito 4C.5: caos y resaltado

Entra desde SinRastro a cualquiera de los tres contratos y pulsa **R** para resaltar tareas pendientes durante **3 segundos**. La recarga es de **8 segundos desde la activación**. Basura amarilla, manchas cian, muebles naranja y extras magenta. El HUD muestra la disponibilidad y avisa cuando quedan una o dos tareas de cada categoría.

Corrección del 27 de octubre: todo el desorden del salón se recoge, limpia o acomoda. El contrato de Marisol contiene ahora **143 grupos recogibles, 19 manchas, 88 sillas transportables y cinco extras**. Incluye vajilla de las diez mesas, cajas, bolsas, listones, carteles y las ocho sillas caídas. Las sillas tienen destinos individuales; el pago y el guardado se conservan. Consulta [la corrección y cómo probarla](CorreccionTodoOrdenableSalon.md). Consulta [el reporte, las pruebas y la configuración](ReporteHito4C_5_CaosYResaltado.md). La escena y el generador ya incluyen el redressing; no hace falta regenerarla.

## Probar Hito 4C: Los XV de la destrucción

1. Detén Play, espera a que Unity termine de importar y compilar, y abre `Assets/_Project/Scenes/Hito4A_SinRastro.unity`.
2. Pulsa Play y **Continuar**. Si ya completaste los contratos de Beto y Toño, el tercero se desbloquea con tu guardado actual, sin reiniciar la partida.
3. En Contratos, desplaza la lista hacia abajo con la rueda del mouse o la barra lateral y acepta **Los XV de la destrucción**, de Marisol.
4. Recorre recepción, banquetes, pista, escenario, cocina y jardín. Recoge los **143 grupos de residuos y vajilla**, limpia las **19 manchas** recorriendo su superficie y acomoda las **88 sillas de banquete** en sus siluetas individuales.
5. Antes del 100 %, recupera la **tiara** en regalos, el **zapato** junto al pastel, la **USB y el micrófono** en el DJ y el **ramo** en el jardín. Cada uno aporta **$100** y no altera el porcentaje obligatorio.
6. Cobra **$1,600 a $2,100** y pulsa **Volver a SinRastro**. Mi empresa muestra **3/3**, la reputación conseguida y el cierre de Doña Chayo. Repetir no genera otro pago.

La escena nueva es `Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity`. Puede abrirse mediante **Aqui No Paso Nada > Hito 4C > Crear o abrir Los XV de la destrucción**. Abrirla directamente sirve para revisar el escenario; para extras, compras, cobro y guardado hay que entrar desde SinRastro.

[Reporte, capturas, comprobaciones y pendientes de Hito 4C](ReporteHito4C.md)

## Probar Hito 4B.5: quinta mexicana

El nivel 2 contiene 24 sillas de Meshy: 4 se acomodan junto a las mesas y 20 forman cuatro pilas de cinco. Se conserva la escala 1.4 ajustada por el usuario y se amplía la presentación al cargar. Consulta [apilado, parámetros y pruebas](ApiladoSillasNivel2.md) y la [corrección previa del modelo](CorreccionSillasNivel2.md).

1. Abre `Assets/_Project/Scenes/Hito4A_SinRastro.unity`, pulsa Play y elige **Continuar** para usar tu partida existente. No hace falta reiniciarla.
2. Si ya completaste La peda del viernes, el contrato de **Toño** está disponible. Si aún no lo has terminado, completa primero el contrato de Beto. Las mejoras conservan precios y efectos aprobados.
3. Acepta **La carnita se salió de control**. La quinta revisada mide 24 × 22 m: entrada y cochera al frente, patio central, casa/terraza al fondo izquierdo, asador al fondo derecho y jardín con servicio lateral. El entorno incluye calle, banquetas y vecinos.
4. Recoge los **28 residuos**, limpia las **12 manchas** —seis de esponja y seis de trapeador— y acomoda las **24 sillas**: cuatro junto a las mesas y veinte en cuatro pilas de cinco. Cada silla apilable indica su grupo y toma el siguiente hueco libre. Mantén clic y recorre las manchas; apuntar a un punto no limpia toda su superficie.
5. Antes de terminar los obligatorios, recupera los cinco extras: **llaves** en el banco junto al portón, **celular** en la mesa de terraza, **cartera** en la hielera azul, **pinzas** en preparación y **bocina** en servicio. Cada uno paga $50 y no afecta el porcentaje de limpieza.
6. Al 100 %, cobra **$850 + hasta $250 en extras**. Regresa a SinRastro para ver mensajes, el avance 2/3 y el contrato de XV disponible. Repetir paga $0. Un pago pendiente puede cobrarse desde la ficha tras continuar.
7. Comprueba el reinicio de misión, las compras guardadas, los niveles anteriores y la comodidad del recorrido. La duración objetivo es **12–15 minutos**, pendiente de medición manual; no hay cronómetro obligatorio.

La escena actual de campaña es `Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity`. Se abre mediante **Aqui No Paso Nada > Hito 4B.5 > Crear o abrir quinta revisada**. La escena `Hito4B_LaCarnita.unity` se conserva para comparar. Abrirla directamente permite revisar los obligatorios; para extras, mejoras, pagos y guardado debes entrar desde SinRastro.

[Reporte de la revisión Hito 4B.5](ReporteHito4B_5.md) · [Plan oficial de tres niveles y estrategia de entornos](PlanCampanaTresNiveles.md) · [Reporte histórico Hito 4B](ReporteHito4B.md)

## Probar Hito 4A: campaña SinRastro

1. Detén Play, espera la compilación y abre `Assets/_Project/Scenes/Hito4A_SinRastro.unity`. También puedes usar **Aqui No Paso Nada > Hito 4A > Crear o abrir SinRastro**.
2. Pulsa Play y haz clic en Game. Elige **Partida nueva** para empezar con $0, o **Continuar** si ya tienes guardado. El botón **Partida** permite volver a esas opciones; reiniciar una partida existente pide confirmación.
3. En **Contratos**, acepta **La peda del viernes**. El primer contrato carga el departamento aprobado `Hito3_5_LaPedaDelViernes`.
4. Conservas todos los controles. Completa los 16 residuos, 7 manchas y 2 sillas. Los tres extras de Beto —USB en el escritorio, credencial en la consola de entrada y celular en el sofá— se guardan con **E** y dan $50 cada uno. Recógelos antes de terminar los obligatorios si quieres sus bonos.
5. Al 100 %, pulsa **Cobrar recompensa**: recibirás $350 más los extras, hasta $500. **Volver a SinRastro** regresa a la aplicación. Si sales antes de cobrar, el pago ya quedó pendiente y puedes recuperarlo desde Contratos al continuar.
6. **Tiendita** ofrece esponja reforzada por $250 (**velocidad ×1.75 y radio ×1.10**) y trapeador profesional por $400 (**velocidad ×1.25, radio sin cambios**). Las mejoras se conservan al repetir misiones y el HUD identifica la herramienta mejorada. Puedes comprar una de las dos con lo ganado en el primer contrato; para comprar el trapeador necesitas al menos un extra. No alcanza para ambas antes del segundo contrato.
7. Consulta **Mensajes** y **Mi empresa**. El segundo contrato se habilita al completar el primero y carga la quinta revisada del Hito 4B.5.
8. Detén Play, vuelve a abrir SinRastro y pulsa Continuar. Saldo, cobros, mensajes, contratos y compras deben conservarse. Repetir el contrato está permitido y paga **$0**; no entrega bonos adicionales.

El guardado JSON de empresa está en `Application.persistentDataPath/sinrastro-save.json`, con respaldo `.bak`. Desde Hito 4D cada contrato conserva también checkpoints de limpieza, muebles, extras y jugador. La lista actual de escenas comienza con PantallaInicio, seguida de SinRastro; conserva los tres contratos oficiales y las escenas históricas.

[Reporte Hito 4A, arquitectura y pruebas](ReporteHito4A.md)

[Balance actual de la esponja, configuración y prueba manual](AjusteBalanceEsponja.md). Si ya habías comprado la mejora, basta con Continuar y equipar la esponja; no necesitas reiniciar tu partida ni comprarla de nuevo.

## Probar Hito 3.5: escenario revisado

Para jugar con economía y guardado inicia desde SinRastro. Abrir directamente el departamento conserva el modo de prueba anterior, sin cobros ni extras de campaña.

1. Detén Play y espera la importación/compilación. Guarda cualquier trabajo propio pendiente antes de cambiar de escena.
2. Abre `Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity` o usa **Aqui No Paso Nada > Hito 3.5 > Crear o abrir escenario revisado**. La escena ya está generada.
3. Pulsa Play y haz clic en Game. La entrada abre a una sala a la izquierda, comedor a la derecha y cocina semiabierta al fondo. El paso central conecta las tres zonas.
4. Conservas WASD, mouse, Shift para correr, **Espacio para saltar**, **Ctrl izquierdo mantenido para agacharte**, E para recoger/colocar/soltar, clic para limpiar, 1/2/3 para herramientas y Tab para objetivos.
5. Completa **16 residuos, 7 manchas y 2 sillas**, con limpieza a velocidad 2. Las siluetas de ambas sillas corresponden al comedor. Puedes acercarte por su lado frontal o lateral sin ocupar la silueta.
6. Revisa navegación, claridad del desorden y apariencia. Verifica los resultados al 100 % y el reinicio. El escenario anterior de Hito 3 sigue disponible para comparar.

La revisión conserva mecánicas, tutorial, HUD, narrativa y pago de referencia. Añade una distribución más compacta, cocina equipada, pisos diferenciados, paredes con lambrín, techo provisional, rincón de estudio y detalles de fiesta. No incorpora sistemas de Hito 4 ni arte final de Hito 5.

[Reporte Hito 3.5, imágenes y pruebas](ReporteHito3_5.md)

**Crear una copia nueva** en el menú de Hito 3.5 genera una escena con nombre único y datos propios. El generador conserva las escenas existentes y pide a Unity resolver cambios sin guardar.

## Probar Hito 3: La peda del viernes

1. Abre el proyecto en Unity 6000.6.0f1 y espera la importación. Guarda tus cambios de escena antes de cambiar a otra.
2. Abre `Assets/_Project/Scenes/Hito3_LaPedaDelViernes.unity`. La escena ya está generada.
3. Pulsa Play y haz clic en Game. WASD mueve, mouse gira, **Espacio salta** y **Ctrl izquierdo mantenido agacha**. Shift corre cuando estás de pie y no transportas una silla. Si hay un obstáculo encima, permaneces agachado hasta salir a un espacio libre. Se conservan los valores aprobados de caminar, correr y sensibilidad.
4. Con **1 Bolsa**, apunta a los residuos y pulsa **E**. Hay 16: botellas, latas, vasos y cajas.
5. **2 Esponja** limpia las cuatro manchas de superficies; **3 Trapeador**, las tres del suelo. Mantén clic izquierdo y recorre las zonas sucias con la mira. La velocidad de frotado se duplicó en esta misión.
6. Apunta a una silla roja y pulsa **E**. Camina hacia su silueta verde, visible a través de obstáculos, y vuelve a pulsar **E** cuando el HUD indique que puedes colocarla. Puedes acercarte por delante de ambas siluetas. No te metas dentro de ellas; el jugador también puede bloquear el destino. **E fuera del destino la suelta con físicas junto al jugador**, sin sumar progreso; puedes volver a recogerla.
7. **Tab** alterna el detalle de objetivos. **Escape** libera el cursor; clic en Game recupera el control.
8. Completa **16/16 residuos, 7/7 manchas y 2/2 muebles** para ver los resultados y el pago teórico de $350. Usa **Reiniciar misión** o **Volver al inicio**; este último abre una pantalla provisional con opciones para repetir y consultar resultados.

El menú **Aqui No Paso Nada > Hito 3 > Crear o abrir La peda del viernes** abre la escena existente o la genera si falta. **Crear una copia nueva** crea otra escena con nombre único. Ambos respetan las escenas originales y la confirmación de Unity para cambios sin guardar.

El tutorial y los mensajes de Beto aparecen sin pausar. Transportar una silla impide correr, limpiar, recoger basura y cambiar de herramienta; la herramienta se oculta durante el transporte. La misión termina solo cuando se completan todas las tareas obligatorias.

[Reporte de Hito 3](ReporteHito3.md) · [Configuración y arquitectura](Hito3.md)

[Ajuste posterior: limpieza rápida, salto y agacharse](ReporteAjustesMovilidad.md)

Las animaciones de manos, herramientas y personajes siguen previstas para Hito 5. La duración objetivo de 8–10 minutos debe medirse jugando; todavía no se considera validada.

## Probar Hito 2: limpieza

1. Abre el proyecto con Unity 6000.6.0f1, espera la compilación y abre `Assets/_Project/Scenes/Hito2_Limpieza.unity`.
2. Pulsa Play y haz clic en Game para capturar el cursor.
3. **1** equipa bolsa, **2** esponja y **3** trapeador. El HUD indica la selección y se ve una representación provisional de cada herramienta.
4. Acércate a la mesa y equipa la esponja. Apunta a la mancha junto a la botella, mantén clic izquierdo y mueve la mira sobre las zonas sucias. Limpiar solo un punto deja el resto de la mancha intacto.
5. Suelta el clic: el avance se detiene. La barra muestra el progreso de esa mancha. Una herramienta incompatible muestra cuál necesitas.
6. Rodea la mesa por la derecha, equipa el trapeador y repite sobre la mancha del suelo.
7. Con la bolsa equipada, recoge la botella con E. Los contadores de basura y manchas se mantienen separados.
8. Escape libera el cursor; clic en Game lo recupera. Sal y vuelve a entrar en Play para reiniciar la prueba.

El menú **Aqui No Paso Nada > Hito 2 > Crear o abrir limpieza** abre la escena existente o la genera si falta. **Crear una copia nueva** conserva la escena anterior y crea otra con nombre único.

La mira verde indica una acción disponible; ámbar indica que necesitas acercarte o cambiar de herramienta. La selección admite un pequeño margen alrededor del centro. Si aparece «Zona limpia», mueve la mira hacia la suciedad que queda. El ajuste se aplica también a la escena existente, sin regenerarla.

[Configuración técnica](Hito2.md) · [Reporte de Hito 2](ReporteHito2.md)

## Probar Hito 1

1. En Unity Hub, abre este proyecto con Unity 6000.6.0f1 y espera a que termine la importación y compilación.
2. Abre `Assets/_Project/Scenes/Hito1_Prototipo.unity`.
3. Si la escena todavía no existe, usa **Aqui No Paso Nada > Hito 1 > Crear o abrir prototipo**. El generador importa los recursos esenciales de TextMeshPro incluidos en uGUI si faltan.
4. Pulsa **Play** y haz clic dentro de la pestaña **Game** si el cursor no se captura.
5. Camina hacia la mesa con **WASD**, mira con el **mouse** y mantén **Shift izquierdo** para correr.
6. Apunta al cuerpo de la botella desde menos de **2.5 metros**. Al aparecer **[E] Recoger botella**, pulsa **E** una vez.
7. La botella desaparece y el contador cambia de **0 / 1** a **1 / 1**. Se muestra el mensaje de prototipo completado.
8. **Escape** libera el cursor y detiene el control del jugador. Un clic izquierdo dentro de **Game** lo recupera. Detén y vuelve a iniciar Play para repetir la prueba.

La botella comienza fuera de alcance para comprobar que es necesario acercarse. La mesa y las paredes tienen colisión. Las herramientas se prueban a partir del Hito 2. El controlador compartido incorpora ahora Espacio para saltar y Ctrl izquierdo para agacharse, también en esta escena.

## Documentación

- [Segundo contrato y verificación: Hito 4B](ReporteHito4B.md)
- [SinRastro, economía y guardado: Hito 4A](ReporteHito4A.md)
- [Revisión de escenario Hito 3.5](ReporteHito3_5.md)
- [Reporte de Hito 3 y pruebas](ReporteHito3.md)
- [Arquitectura de misión y transporte](Hito3.md)
- [Configuración y arquitectura del Hito 1](Hito1.md)
- [Reporte de cambios y comprobaciones](ReporteHito1.md)
- [Referencia de diseño proporcionada](ReferenciaProyecto.md)
- [Reglas de desarrollo](AGENTS.md)
