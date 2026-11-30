# AQUÍ NO PASÓ NADA — HITO 4D
## MENÚ DE PAUSA, GUARDADO DE MISIONES Y SISTEMA COMPLETO DE MEJORAS

### 1. CONTEXTO DEL PROYECTO

Continuamos desarrollando Aquí No Pasó Nada en Unity 6000.6.0f1, URP e Input System.

Los tres contratos oficiales ya son funcionales y fueron probados personalmente por el usuario.

El Hito 4C.5 también se considera validado en cuanto a comodidad: las 88 sillas del salón no resultan pesadas de acomodar, el resaltado con R funciona y el transporte manual de muebles es satisfactorio.

Antes de comenzar el Hito 5, desarrollaremos un nuevo hito centrado en la experiencia del jugador.

**Objetivo principal: que el jugador pueda salir sin perder su trabajo y que gastar el dinero ganado en mejorar sus herramientas resulte emocionante, útil y satisfactorio.**

No debemos convertir este hito en un rediseño artístico completo. Los modelos, animaciones detalladas, sonido definitivo e interfaz final corresponden al Hito 5.

### 2. ESTADO ACTUAL QUE DEBES CONSERVAR

Inspecciona el proyecto real, AGENTS.md y toda la documentación más reciente antes de programar.

Especialmente:

- PlanCampanaTresNiveles.md
- ReporteHito4C_5_CaosYResaltado.md
- CorreccionTodoOrdenableSalon.md
- ColocacionManualYFisicaMuebles.md
- CorreccionDeteccionDestinoMuebles.md
- ColocacionAsistidaMuebles.md
- ApiladoSillasNivel2.md

La campaña contiene:

| Contrato | Residuos | Manchas | Muebles |
|---|---:|---:|---:|
| La peda del viernes | 16 | 7 | 2 |
| La carnita se salió de control | 28 | 12 | 24 |
| Los XV de la destrucción | 143 grupos | 19 | 88 |

Se conservan las bonificaciones y recompensas actuales.

- Contrato 1: $350 base y hasta $150 adicionales.
- Contrato 2: $850 base y hasta $250 adicionales.
- Contrato 3: $1,600 base y hasta $500 adicionales.

Ingresos máximos de campaña: $3,700.

Ingresos base sin extras: $2,800.

Se debe conservar el principio de que cada contrato solo puede pagar una vez. Repetir contratos no debe generar dinero adicional.

No modificar arbitrariamente el balance de herramientas existente ni las escalas o configuraciones de muebles.

---

# PARTE A — MENÚ DE PAUSA

### 3. ACTIVACIÓN DEL MENÚ

Implementar un menú de pausa accesible presionando Escape durante cualquier misión.

Escape debe dejar de funcionar únicamente como liberación del cursor durante una partida activa.

Comportamiento:

- Escape abre el menú de pausa.
- El juego se detiene.
- El cursor queda visible y desbloqueado.
- Se bloquean movimiento, cámara, herramientas, recogida de objetos, transporte y otras interacciones.
- El jugador puede seleccionar opciones con el mouse.
- Escape nuevamente permite regresar a la partida cuando no exista un cuadro de confirmación.
- Al continuar se recuperan correctamente los controles y el cursor.

Usar Time.timeScale cuando corresponda, pero considerar también los sistemas que utilizan tiempo no escalado, física, audio y animaciones.

No provocar movimientos bruscos, entradas duplicadas o errores al reanudar.

El menú debe funcionar en los tres niveles.

### 4. ESTRUCTURA DEL MENÚ

Crear una interfaz funcional y clara con estas opciones:

**CONTINUAR**

Cierra el menú y devuelve el control al jugador.

**GUARDAR PARTIDA**

Guarda inmediatamente el estado completo de la misión y muestra confirmación visual.

**OPCIONES**

Permite ajustar como mínimo:

- Sensibilidad del mouse.
- Volumen general.
- Volumen de efectos.
- Volumen de música, cuando exista música.
- Pantalla completa o modo ventana, si se puede integrar sin introducir riesgos.

Los ajustes deben conservarse al reiniciar el juego.

**REINICIAR CONTRATO**

Reinicia la misión actual desde cero, pero exige una ventana de confirmación:

"¿Quieres reiniciar este contrato? Perderás el progreso de limpieza de esta misión."

No eliminar dinero, mejoras, contratos completados ni pagos históricos.

**GUARDAR Y VOLVER A SINRASTRO**

Guarda toda la misión y regresa a la aplicación principal SinRastro.

**GUARDAR Y SALIR DEL JUEGO**

Guarda toda la misión y cierra el ejecutable de Windows correctamente.

En el Editor, manejar la salida de manera segura y compatible con Play Mode.

No abandonar ni cerrar la aplicación si la operación de guardado falla. Mostrar el error y permitir reintentar.

### 5. PRESENTACIÓN VISUAL DEL MENÚ

Aunque el diseño definitivo llegará en Hito 5, el menú debe sentirse profesional.

Usar:

- Fondo de juego oscurecido.
- Panel centrado.
- Título Aquí No Pasó Nada.
- Botones grandes y legibles.
- Estados hover y pulsado.
- Confirmaciones visibles.
- Indicador de guardado.
- Transiciones breves.
- Estética coherente con el humor del juego.

No crear una interfaz excesivamente básica que resulte difícil de utilizar.

---

# PARTE B — GUARDADO REAL DEL PROGRESO

### 6. REQUISITO MÁS IMPORTANTE DEL HITO

Actualmente el guardado conserva la empresa, dinero, compras y contratos.

Ahora debemos guardar también el progreso **dentro de las misiones**.

Ejemplo:

El jugador entra a Los XV de la destrucción.

Recoge 70 de los 143 grupos de basura.

Limpia 12 manchas, deja otra parcialmente limpia y acomoda 35 sillas.

Después presiona Escape y selecciona Guardar y volver a SinRastro.

Cuando regrese al contrato, deberá encontrar:

- Los 70 grupos ya recogidos.
- Las 12 manchas completamente limpiadas.
- La mancha parcialmente limpiada con el mismo patrón de suciedad restante.
- Las 35 sillas colocadas en sus destinos.
- Los demás muebles en sus posiciones correspondientes.
- Los contadores correctos.
- Los extras recogidos sin duplicación.
- El progreso y la recompensa pendiente coherentes.

No aceptar una implementación que simplemente guarde los porcentajes mientras reconstruye el nivel sucio.

**Debe restaurarse el estado real del escenario.**

### 7. SISTEMA DE CHECKPOINTS

Implementar checkpoints persistentes de misión.

Cada contrato debe tener un identificador estable.

Guardar el progreso de cada contrato por separado, de manera que comenzar otro contrato no borre automáticamente el progreso pendiente del anterior.

Al seleccionar un contrato con progreso guardado desde SinRastro, ofrecer:

- Continuar misión.
- Comenzar desde cero.

La segunda opción debe exigir confirmación.

No sobrescribir checkpoints válidos sin autorización del jugador.

### 8. DATOS OBLIGATORIOS DEL CHECKPOINT

Guardar y restaurar:

**Jugador**

- Posición.
- Orientación de cámara.
- Herramienta seleccionada.
- Estado necesario para recuperar el control.
- Estado del mueble que esté transportando.

**Residuos**

- Identificador único.
- Estado recogido o pendiente.
- Grupos de objetos vinculados.
- Desactivación correcta de su geometría.

**Manchas**

- Identificador único.
- Estado completo o pendiente.
- Progreso exacto de limpieza.
- Estado de la máscara localizada de suciedad.
- Zonas ya limpiadas.
- Zonas todavía sucias.

No es suficiente guardar un porcentaje. Dos máscaras con el mismo porcentaje pueden tener formas diferentes.

Guardar una representación compacta, recuperable y sin pérdida visible de las máscaras necesarias.

**Muebles**

- Identificador.
- Estado pendiente, cargado, soltado o colocado.
- Posición y rotación cuando corresponda.
- Estado de Rigidbody y velocidades relevantes para restaurar una suelta física de forma estable.
- Estado de destino.
- Escala correcta.
- Estado de las pilas de sillas.

Una silla soltada sobre el suelo debe permanecer allí cuando se vuelva a cargar el contrato.

Las cuatro pilas de la quinta deben reconstruirse correctamente, conservando capacidad y ocupación.

Evitar sumar objetivos dos veces al restaurar.

**Extras**

- Recogidos.
- Pendientes.
- Recompensas asociadas.
- Estado de disponibilidad.

**Misión y campaña**

- Contadores.
- Progreso obligatorio.
- Estado de finalización.
- Pantalla de resultados pendiente.
- Cobro pendiente, cuando exista.
- Referencias necesarias para reconstruir la misión sin conceder pagos duplicados.

### 9. FRECUENCIA DE GUARDADO

Implementar:

- Guardado manual desde el menú.
- Guardado al volver a SinRastro.
- Guardado al salir.
- Guardado automático aproximadamente cada 45–60 segundos durante la partida.
- Guardado al completar objetivos importantes.
- Guardado al finalizar una misión y al confirmar un pago.

No guardar el archivo completo en cada fotograma ni en cada aplicación del pincel.

Mostrar un indicador discreto:

"Guardando..."

Y después:

"Partida guardada"

Evitar interrupciones grandes mientras el jugador camina o limpia.

### 10. SEGURIDAD Y COMPATIBILIDAD

El archivo de empresa actual utiliza JSON versión 2.

Preservar las partidas existentes.

Inspecciona el sistema real y selecciona una estrategia compatible.

Se recomienda mantener la información de empresa separada de los checkpoints de misión, usando archivos adicionales versionados cuando resulte conveniente.

Si necesitas migrar el esquema principal, implementa una migración explícita y comprobable desde versiones anteriores.

Requisitos:

- Escritura temporal y sustitución segura.
- Copia de respaldo recuperable.
- Validación de datos al cargar.
- Identificadores estables, no nombres visuales ni índices de Hierarchy.
- No duplicar pagos.
- No perder compras.
- No borrar archivos válidos por errores de lectura.
- Manejo de archivos dañados o incompletos.
- Mensajes de error comprensibles.
- Evitar modificaciones destructivas al perfil real durante pruebas.

Ante una incompatibilidad de checkpoint con una escena modificada, informar y ofrecer recuperar o reiniciar de manera segura. Nunca descartar silenciosamente el progreso.

Una vez finalizado y cobrado un contrato, conservar correctamente su condición de completado, separando el estado de campaña de los checkpoints de repetición.

### 11. RESTAURACIÓN Y ORDEN DE INICIALIZACIÓN

Prestar especial atención a los eventos y al orden de construcción de misión.

No debe suceder que:

- Una silla restaurada dispare otra vez el contador.
- Una mancha restaurada se regenere completamente.
- Un objeto recogido reaparezca por las mallas agrupadas.
- Un mueble colocado active dos veces su destino.
- Una pila pierda ocupación.
- Una compra vuelva a cobrarse.
- El sistema de resaltado R detecte estados anteriores a la restauración.

Restaurar primero el estado del mundo, sincronizar sus componentes y posteriormente habilitar los controladores e indicadores que dependan de los objetivos.

El resultado debe ser reproducible y coherente.

---

# PARTE C — SISTEMA COMPLETO DE MEJORAS

### 12. FILOSOFÍA DE DISEÑO

El objetivo no es únicamente añadir una tienda con números más altos.

**Queremos que el jugador sienta que cada herramienta comprada es mejor que la anterior.**

La progresión debe cumplir estos principios:

1. La mejora se nota inmediatamente durante la siguiente misión.
2. La herramienta reduce pequeñas fricciones del trabajo.
3. El jugador observa un cambio visible y medible.
4. Mejorar no debe convertir la limpieza en una acción completamente automática.
5. El jugador debe poder elegir qué herramienta desarrollar primero.
6. Comprar una mejora debe ser un momento satisfactorio.
7. Todas las mejoras deben funcionar en los tres contratos.
8. El sistema debe recompensar las partidas cuidadosas sin castigar permanentemente a quien no encuentra todos los extras.

### 13. ECONOMÍA GLOBAL DE MEJORAS

Los contratos proporcionan $2,800 base y hasta $3,700 con extras.

Diseñar un sistema donde el coste de todas las mejoras principales sea aproximadamente **$2,800 en total**.

Esto permite desbloquear todas las ramas completando la campaña, incluso si no se recuperaron todos los extras.

Los precios siguientes son la configuración inicial propuesta.

La tienda debe permitir ajustar los precios sin reescribir la lógica.

### 14. ESPECIALIZACIÓN 1 — ESPONJA

Nombre de rama: Espuma de élite.

| Nivel | Nombre | Precio | Efecto |
|---|---|---:|---|
| 0 | Esponja corriente | Gratis | Valores originales |
| 1 | Esponja reforzada | $250 | Velocidad ×1.75, radio ×1.10 |
| 2 | Esponja de microfibra | $200 | Velocidad ×2.10, radio ×1.18 |
| 3 | Esponja profesional premium | $250 | Velocidad ×2.50, radio ×1.28 |

Importante: el nivel 1 ya existe. Conservar su identificador, efectos aprobados y estado de compra anterior.

Los niveles superiores deben aplicar sus valores como estadísticas finales, sin multiplicar repetidamente los bonificadores de niveles anteriores.

El jugador todavía debe recorrer las superficies sucias.

No eliminar automáticamente una mancha completa con un solo contacto.

Crear feedback provisional de la mejora:

- Sonido corto al comprar, cuando exista audio disponible.
- Pequeño efecto visual de confirmación.
- Cambio apreciable del tamaño del área limpiada.
- Indicador de herramienta mejorada.

### 15. ESPECIALIZACIÓN 2 — TRAPEADOR

Nombre de rama: El terror de los pisos.

| Nivel | Nombre | Precio | Efecto |
|---|---|---:|---|
| 0 | Trapeador normal | Gratis | Valores originales |
| 1 | Trapeador profesional | $400 | Velocidad ×1.25 |
| 2 | Trapeador industrial | $200 | Velocidad ×1.55, radio ×1.12 |
| 3 | Trapeador de alto rendimiento | $250 | Velocidad ×1.90, radio ×1.25 |

El nivel 1 ya existe y debe conservar sus efectos y estado de compra.

Los niveles nuevos deben producir diferencias perceptibles al limpiar manchas extensas.

La limpieza debe continuar siendo progresiva y localizada.

No habilitar que el trapeador limpie manchas exclusivas de esponja ni viceversa.

### 16. ESPECIALIZACIÓN 3 — BOLSA DE BASURA

Nombre de rama: Tragabasura.

| Nivel | Nombre | Precio | Efecto |
|---|---|---:|---|
| 0 | Bolsa normal | Gratis | Comportamiento actual |
| 1 | Bolsa reforzada | $75 | Mayor alcance de recogida y respuesta más cómoda |
| 2 | Bolsa grande | $125 | Recogida de hasta 2 grupos próximos |
| 3 | Bolsa industrial | $200 | Recogida de hasta 3 grupos próximos |

Diseñar una recogida en cadena satisfactoria.

Cuando el jugador recoja un grupo, las mejoras superiores podrán retirar otros grupos pendientes muy cercanos y visibles, dentro de un radio configurable.

Restricciones:

- No recoger basura detrás de paredes.
- No recoger objetos a través de muebles sólidos.
- No recoger extras de bonificación automáticamente.
- No recoger objetivos fuera del alcance permitido.
- No contar dos veces un grupo.
- No eliminar decoración que no sea basura.
- No crear búsquedas costosas por todos los objetivos en cada fotograma.

En las recogidas múltiples, mostrar algo como:

"+2 grupos recogidos"

o

"¡Limpieza doble!"

Mantener los efectos breves para que no saturen el HUD.

Este sistema debe funcionar especialmente bien con los 143 grupos de residuos del salón.

El jugador debe seguir desplazándose e identificando las zonas desordenadas.

### 17. ESPECIALIZACIÓN 4 — GUANTES DE MUDANZA

Nombre de rama: Manos de acero.

| Nivel | Nombre | Precio | Efecto |
|---|---|---:|---|
| 0 | Sin mejora | Gratis | Transporte actual |
| 1 | Guantes resistentes | $100 | Más comodidad al transportar y colocar |
| 2 | Guantes profesionales | $150 | Mayor tolerancia al apuntar y alcance de colocación |
| 3 | Guantes industriales | $200 | Máxima comodidad de transporte |

Propuesta de parámetros:

- Base: alcance de colocación 3 m, margen de pantalla 0.12.
- Nivel 1: alcance 3.1 m, margen 0.13.
- Nivel 2: alcance 3.25 m, margen 0.15.
- Nivel 3: alcance 3.5 m, margen 0.18.

Añadir una mejora moderada a la velocidad de desplazamiento al cargar un mueble, si se puede integrar sin romper el controlador existente.

No volver a permitir colocaciones atravesando paredes.

No eliminar comprobaciones de espacio ni colisiones.

No activar sprint completo transportando muebles si eso rompe el balance o las animaciones.

Conservar el sistema de E para colocar, E para soltar y recogida posterior.

Las cuatro pilas de la quinta deben seguir funcionando.

La mejora debe resultar especialmente útil al acomodar las 88 sillas del tercer contrato.

### 18. ESPECIALIZACIÓN 5 — DETECTOR DE MUGRE

Nombre de rama: Ojo de halcón.

El jugador ya dispone del resaltado con R.

La tienda debe mejorar esa función.

| Nivel | Nombre | Precio | Efecto |
|---|---|---:|---|
| 0 | Detector básico | Gratis | 3 s, recarga 8 s, alcance 60 m |
| 1 | Detector afinado | $100 | 4 s, recarga 8 s, alcance 70 m |
| 2 | Detector avanzado | $125 | 5 s, recarga 7 s, alcance 85 m |
| 3 | Detector profesional | $175 | 6 s, recarga 6 s, alcance 100 m |

Se conservan los colores actuales:

- Basura: amarillo.
- Manchas: cian.
- Muebles: naranja.
- Extras: magenta.

Las mejoras no deben revelar objetivos completados.

Mantener la regla de profundidad y visibilidad existente. La mejora no debe convertirse en visión ilimitada a través de paredes.

El indicador del HUD debe reflejar las estadísticas adquiridas.

### 19. PRESUPUESTO TOTAL

| Rama | Coste total |
|---|---:|
| Esponja | $700 |
| Trapeador | $850 |
| Bolsa | $400 |
| Guantes | $450 |
| Detector | $400 |
| **TOTAL** | **$2,800** |

Estos precios son propuestas de diseño y deben quedar configurables.

Antes de finalizar, realizar simulaciones económicas de diferentes órdenes de compra.

No debe existir una situación en la que una mejora sea obligatoria para terminar un contrato y el jugador no pueda comprarla.

---

# PARTE D — TIENDITA SINRASTRO

### 20. NUEVA ESTRUCTURA

Ampliar la sección Tiendita existente.

Mostrar las cinco ramas de mejora.

Cada rama debe presentar:

- Nombre.
- Descripción breve.
- Nivel actual.
- Nivel siguiente.
- Precio.
- Beneficio real.
- Estado disponible, bloqueado, insuficiente dinero o máximo nivel.
- Indicador visual de progreso.

Ejemplo:

**ESPONJA DE ÉLITE**

Nivel 1/3

Velocidad actual: ×1.75

Siguiente mejora: ×2.10

Radio actual: ×1.10

Siguiente mejora: ×1.18

Precio: $200

[COMPRAR MEJORA]

Una compra exitosa actualiza inmediatamente la información de SinRastro.

No permitir repetir una compra ya adquirida.

No permitir comprar un nivel 3 sin poseer los niveles anteriores.

### 21. EXPERIENCIA SATISFACTORIA DE COMPRA

Cada compra debe sentirse como un pequeño logro.

Añadir:

- Sonido de confirmación si existe un recurso apropiado.
- Animación de confirmación sencilla.
- Breve destello o transición del elemento.
- Saldo actualizado.
- Mensaje específico de la mejora.
- Comparación antes/después.
- Indicador de máximo nivel al completar una rama.

Mensajes con personalidad mexicana, por ejemplo:

"Ahora sí vas a dejar esto como nuevo."

"Esa mugre ya valió."

"Doña Chayo estaría orgullosa... creo."

Evitar sonidos o animaciones demasiado largos.

No crear una tienda que obligue a navegar por muchas pantallas para comprar una sola mejora.

### 22. COMPATIBILIDAD CON LAS MEJORAS ANTERIORES

Es obligatorio conservar los perfiles existentes.

Una partida que ya compró Esponja reforzada debe aparecer con nivel 1 adquirido.

Una partida que compró Trapeador profesional debe aparecer con nivel 1 adquirido.

No descontar nuevamente esos importes.

No cambiar sus efectos anteriores.

Extender los datos de progreso de manera compatible con el guardado existente y prevenir duplicados.

### 23. APLICACIÓN REAL DE ESTADÍSTICAS

Centralizar las estadísticas de herramientas.

No distribuir valores mágicos en múltiples scripts.

Usar una fuente de datos configurable para niveles, precios y efectos.

Al cargar una misión:

- Leer mejoras persistentes.
- Calcular estadísticas finales.
- Aplicarlas a los sistemas reales de limpieza, basura, muebles y detector.
- Actualizar el HUD.
- Comprobar que el resultado coincide con la Tiendita.

Al regresar a una misión guardada después de comprar una mejora, utilizar el progreso anterior de limpieza con las estadísticas nuevas.

No reiniciar la misión por cambiar de herramienta o adquirir mejoras.

---

# PARTE E — SATISFACCIÓN DEL JUGADOR

### 24. GAME FEEL Y FEEDBACK

Priorizar la sensación de recompensa en cada acción.

La limpieza debe ofrecer información clara de que el trabajo está avanzando.

Implementar feedback provisional coherente con la interfaz actual.

**Al recoger residuos:**

- Respuesta inmediata.
- Breve sonido de recogida, si hay recurso disponible.
- Incremento legible del contador.
- Mensaje de combo para recogidas múltiples.

**Al limpiar manchas:**

- Ver desaparecer suciedad exactamente donde se utiliza la herramienta.
- Mantener el cambio progresivo.
- Ofrecer feedback breve al terminar una mancha.
- Evitar mensajes constantes por cada píxel limpiado.

**Al acomodar muebles:**

- Confirmación clara al colocar con E.
- Efecto breve de éxito.
- Incremento correcto del objetivo.
- Conservar la sensación física de soltar muebles fuera del destino.

**Al completar categorías:**

Ejemplos:

"¡Toda la basura recogida!"

"¡Pisos y superficies impecables!"

"¡Muebles acomodados!"

No repetir permanentemente estos mensajes.

**Al completar la misión:**

Mantener las recompensas y resultados actuales, pero agregar una sensación de cierre satisfactorio mediante sonidos, transiciones y mensajes provisionales.

No desarrollar efectos cinematográficos complejos; el Hito 5 realizará el pulido definitivo.

### 25. PROGRESIÓN PERCEPTIBLE

Un jugador que regresa al primer contrato después de terminar el tercero debe notar una gran diferencia en las herramientas.

Verificar que:

- La esponja limpia perceptiblemente más rápido.
- El trapeador abarca más superficie.
- La bolsa recoge residuos agrupados con mayor comodidad.
- Los guantes facilitan colocar muebles.
- El detector ayuda a identificar objetivos restantes.

La experiencia debe transmitir evolución profesional:

**De limpiar como principiante a trabajar como una empresa muy bien equipada.**

Las mejoras deben facilitar tareas, no eliminar por completo las decisiones ni el movimiento.

### 26. EQUILIBRIO DE DURACIÓN

La campaña tiene tres contratos con distinta densidad de objetivos.

No aplicar bonificadores que hagan triviales las primeras misiones o interminables las últimas.

Comparar tiempos de limpieza y recogida entre herramientas base y mejoradas mediante pruebas reproducibles.

Validar que los efectos se correspondan con sus estadísticas reales.

Las métricas automatizadas son orientativas y no sustituyen una partida humana.

---

# PARTE F — INTEGRACIÓN Y PRUEBAS

### 27. REQUISITOS DE INTEGRACIÓN

Preservar:

- Las tres escenas oficiales.
- Todos los objetivos actuales.
- La campaña 3/3.
- SinRastro.
- El sistema de pagos únicos.
- Los guardados existentes.
- Las cuatro pilas de la quinta.
- Las 88 sillas del salón.
- El sistema de caída física de muebles.
- La colocación con E.
- El alcance compartido de colocación.
- El resaltado con R.
- La sombra provisional del jugador.
- El equilibrio aprobado de movimiento.
- Los modelos importados de Meshy.

No regenerar escenarios completos si no es necesario.

No añadir comentarios dentro del código C#.

Conservar metadatos y GUID.

### 28. PRUEBAS OBLIGATORIAS DEL MENÚ

Verificar:

1. Escape abre pausa en los tres contratos.
2. El jugador y las físicas se detienen.
3. No funcionan herramientas ni movimiento mientras está pausado.
4. El cursor se desbloquea correctamente.
5. Continuar restaura el tiempo y el control.
6. Escape no genera menús duplicados.
7. Guardar muestra confirmación.
8. Salir sin pérdida de progreso funciona.
9. Reiniciar exige confirmación.
10. Cancelar el reinicio conserva la misión.
11. Guardar y volver a SinRastro funciona.
12. Guardar y salir funciona en Windows.
13. Los fallos de escritura no se informan falsamente como éxitos.

### 29. PRUEBAS OBLIGATORIAS DEL GUARDADO

Realizar casos reales de guardar, descargar la escena, volver a abrir y comparar el estado.

Probar:

- Residuos parcialmente recogidos.
- Grupos grandes de residuos del tercer nivel.
- Manchas parcialmente limpiadas.
- Máscaras de suciedad restauradas con precisión.
- Muebles colocados.
- Muebles soltados con físicas.
- Mueble transportado en el momento de guardar.
- Pilas parcialmente completadas.
- Cuatro pilas completas.
- Extras recogidos.
- Posición del jugador.
- Herramienta equipada.
- Regreso desde SinRastro.
- Salida del ejecutable y nueva ejecución.
- Reinicio deliberado de un contrato.
- Guardado previo a la pantalla de resultados.
- Pago pendiente.
- Pago único después de restaurar.
- Contratos ya terminados.
- Partidas antiguas sin checkpoints.

Probar especialmente el nivel 3 con una cantidad significativa de objetivos completados.

La restauración debe coincidir con el estado guardado, no solo con sus contadores.

### 30. PRUEBAS OBLIGATORIAS DE MEJORAS

Verificar:

- Compra individual de cada nivel.
- Restricciones de niveles.
- Saldo insuficiente.
- Prevención de compra duplicada.
- Persistencia.
- Migración de mejoras anteriores.
- Estadísticas aplicadas correctamente.
- Limpieza localizada con nuevos radios.
- Recogida múltiple sin atravesar obstáculos.
- Transporte y colocación mejorados sin atravesar paredes.
- Detector con alcance, duración y recarga configurados.
- Cambios aplicados al continuar misiones guardadas.
- Simulación de economía de campaña completa.
- Imposibilidad de obtener dinero extra repitiendo contratos.

### 31. RENDIMIENTO Y BUILD

Ejecutar las suites actuales de EditMode y PlayMode.

Agregar pruebas nuevas para los sistemas implementados.

Prestar atención al contrato 3, que contiene:

- 143 grupos de residuos.
- 19 manchas.
- 88 muebles.
- Cinco extras.

Comprobar que el autosave no produzca pausas excesivas ni asignaciones de memoria innecesarias.

No recrear materiales, texturas o mallas en cada actualización de HUD.

Comprobar que los datos de limpieza y físicas se restauran sin errores.

Generar una nueva compilación de prueba para Windows 64 bits y ejecutar una prueba de integración que incluya guardado, cierre, reapertura, compras y progreso restaurado.

Diferenciar en el reporte las pruebas automatizadas de las comprobaciones pendientes del usuario.

### 32. ORDEN DE IMPLEMENTACIÓN

Desarrollar el hito en etapas internas verificables.

**Etapa 1 — Guardado de misión**

Implementar serialización, restauración, compatibilidad y checkpoints para los tres niveles.

Probar restauración con residuos, manchas y muebles antes de continuar.

**Etapa 2 — Menú de pausa**

Integrar Escape, pausa, opciones, guardar y salir.

Verificar que no se pierda progreso.

**Etapa 3 — Sistema de mejoras**

Ampliar la Tiendita y migrar compras antiguas.

Implementar y probar las cinco ramas.

**Etapa 4 — Feedback satisfactorio**

Añadir confirmaciones visuales y mensajes provisionales.

Evitar efectos excesivos.

**Etapa 5 — Regresión completa**

Probar las tres misiones, economía, guardados, compras y build Windows.

No dar por terminada una etapa si existen fallos críticos que comprometan la siguiente.

### 33. DOCUMENTACIÓN DE ENTREGA

Crear:

`Documentation/ReporteHito4D_PausaGuardadoYMejoras.md`

Debe contener:

- Resumen funcional.
- Arquitectura del menú.
- Flujo de pausa.
- Estructura de checkpoints.
- Compatibilidad y migraciones del guardado.
- Cómo se serializan las manchas parcialmente limpiadas.
- Cómo se restauran las pilas y los muebles con físicas.
- Sistema de autosave.
- Tabla definitiva de mejoras.
- Precios y estadísticas.
- Funcionamiento de la Tiendita.
- Resultados de pruebas.
- Evidencia de recompra y pago único.
- Resultados de build Windows.
- Archivos modificados y creados.
- Problemas conocidos.
- Instrucciones detalladas de prueba manual.
- Mejoras artísticas pendientes del Hito 5.

Agregar capturas de:

- Menú de pausa.
- Pantalla de opciones.
- Guardado exitoso.
- Continuar misión desde SinRastro.
- Misión restaurada.
- Tiendita completa.
- Compra de mejora.
- Rama al máximo nivel.
- Feedback de recogida múltiple.
- Contrato completado utilizando mejoras.

### 34. CRITERIOS DE ACEPTACIÓN

El Hito 4D estará listo para validación cuando se cumplan estos escenarios:

**Escenario A**

Entro al salón, limpio una parte, recojo objetos, acomodo sillas, guardo, salgo del juego y regreso. Todo sigue como lo dejé.

**Escenario B**

Entro a SinRastro, compro una mejora y regreso a una misión guardada. La mejora está activa y el progreso anterior permanece.

**Escenario C**

Compro varias mejoras para una herramienta. Percibo una diferencia real y satisfactoria, sin que la limpieza pierda su carácter progresivo.

**Escenario D**

Reinicio una misión mediante confirmación. El contrato vuelve a su estado inicial, pero conservo dinero, mejoras y contratos completados.

**Escenario E**

Termino el tercer contrato, cobro, regreso a SinRastro, cierro el ejecutable y lo abro de nuevo. La campaña continúa mostrando 3/3, el saldo correcto y las mejoras compradas.

**Escenario F**

Las compras y los cobros no pueden duplicarse mediante salidas, cargas, errores de escritura o repeticiones.

### 35. RESTRICCIÓN FINAL

No iniciar el Hito 5.

No declarar el Hito 4D aprobado automáticamente.

Implementar todos los sistemas directamente sobre el proyecto existente y proporcionar pruebas reales.

Cuando termines, entregar el reporte y las instrucciones para que el usuario pueda probar personalmente el menú, el guardado y las mejoras.

La prioridad absoluta es:

**Una experiencia cómoda, persistente, progresiva y satisfactoria para el jugador.**
