# AQUÍ NO PASÓ NADA — HITO 4C.5: CAOS DEL SALÓN + RESALTADO DE OBJETIVOS

## Contexto

El usuario ya probó el Hito 4C y confirma que:

- El salón se siente suficientemente grande y realmente parece un lugar para XV años.
- Las seis zonas son reconocibles y el recorrido es cómodo.
- El piso ya no presenta manchas grises extrañas ni parpadeos.
- El exterior tiene calles, construcciones y paisaje, sin sensación de vacío.
- Puedes recoger basura, limpiar manchas y acomodar las seis sillas.
- El contrato termina correctamente, permite cobrar y muestra 3/3 en SinRastro.

Por lo tanto, el Hito 4C queda aprobado funcionalmente.

Sin embargo, antes de comenzar el Hito 5, el usuario quiere dos mejoras importantes sobre el nivel 3:
1. Que el salón de XV años se vea mucho más desordenado, caótico y creíble.
2. Implementar un sistema para resaltar temporalmente objetivos pendientes, inspirado en PowerWash Simulator.

## Objetivo de esta iteración

Realizar una mejora de calidad visual intermedia y calidad de vida sobre el nivel 3:
- aumentar el nivel de desastre y storytelling ambiental del salón
- reforzar el desorden de mesas y sillas
- añadir más clutter y señales de una fiesta verdaderamente fuera de control
- implementar resaltado temporal de objetivos pendientes

No iniciar todavía el Hito 5.

---

## PARTE A — MÁS CAOS EN EL SALÓN DE XV AÑOS

### Objetivo visual
El salón debe verse como si la fiesta hubiera terminado en un verdadero desmadre.

Actualmente el nivel ya funciona, pero el usuario quiere que el entorno transmita mucho más caos, exceso y desastre.

### Requisitos de redressing / dressing del nivel

Revisar y mejorar la escena oficial del contrato 3.

### 1. Mesas y sillas
Aumentar la densidad del salón con más mobiliario visible.

Agregar o redistribuir:
- más mesas redondas de banquete
- más sillas en general
- más sillas claramente desacomodadas
- algunas sillas caídas o volteadas
- algunas sillas lejos de su mesa
- agrupaciones de mobiliario que sugieran que la fiesta terminó de forma caótica

No convertir esto en una nueva mecánica obligatoria de apilar sillas.
La misión debe conservar sus 6 muebles transportables aprobados.

Las sillas adicionales pueden ser decorativas o no interactivas, siempre que no confundan al jugador respecto a los objetivos.

### 2. Más basura y clutter decorativo
Sin alterar necesariamente el conteo obligatorio de residuos, agregar mucho más “clutter” visual no interactivo o decorativo cuando convenga, para que el lugar se vea realmente saturado.

Ejemplos deseados:
- bolsas de papas
- botanas tiradas
- platos y vasos desechables
- botellas adicionales
- servilletas
- charolas
- cajas vacías
- restos de pastel
- confeti
- globos tronados
- adornos caídos
- cajas o bolsas junto a las paredes
- basura acumulada debajo o alrededor de mesas

No quiero que el salón se vea limpio con solo algunos residuos importantes; debe sentirse desbordado.

### 3. Manchas y señales de desastre
Aumentar el storytelling ambiental con señales más extremas del desastre.

Ejemplos:
- vómito
- derrames grandes
- manchas de comida
- suciedad en zonas de tráfico
- restos de salsa o grasa
- marcas extrañas cerca de la pista o la cocina
- objetos chamuscados o una pequeña zona quemada/negra si encaja con la historia
- decoración dañada
- grafitis o rayones improvisados en algunas superficies
- evidencias de que la fiesta se salió de control

Mantener coherencia con el tono del juego: humor negro, exagerado y mexicano.

### 4. Diferenciación entre interactivo y decorativo
Muy importante:
- los nuevos elementos decorativos no deben hacer imposible leer el nivel
- debe seguir siendo fácil distinguir objetivos interactivos de decoración
- no ocultes objetivos obligatorios de forma injusta
- los elementos decorativos deben enriquecer el caos, no volver frustrante la misión

### 5. Rendimiento
El redressing no debe provocar caídas graves de rendimiento.

Reutiliza prefabs, materiales y objetos repetidos cuando sea posible.

Evita instanciaciones innecesarias costosas en Play Mode.

---

## PARTE B — RESALTADO TEMPORAL DE OBJETIVOS PENDIENTES

### Objetivo principal
Crear un sistema para resaltar temporalmente objetivos pendientes, inspirado en PowerWash Simulator, para que el jugador pueda localizar más fácilmente los últimos objetos o manchas que le faltan.

### Activación
- tecla: `R`

### Comportamiento
- al presionar `R`, se deben resaltar únicamente los objetivos aún pendientes
- duración del resaltado: aproximadamente 3 segundos
- cooldown: aproximadamente 8 segundos
- el sistema debe funcionar en los tres niveles

### Qué debe resaltar
Solo objetivos no completados:
- basura pendiente
- manchas pendientes
- muebles pendientes
- objetos extra/bonificación pendientes

No resaltar:
- objetivos ya completados
- objetos decorativos
- muebles ya acomodados
- manchas ya limpiadas
- extras ya recogidos

### Apariencia visual
Implementar una solución clara y funcional.

Opciones aceptables:
- outline temporal
- emisión/pulso temporal
- material temporal de resaltado
- icono simple si fuera necesario

Preferencia:
1. contorno o emisión
2. pulso sutil
3. buena legibilidad a distancia

Si es viable, usar diferentes colores:
- basura: amarillo
- manchas: cian
- muebles: naranja
- extras: magenta

Si esto complica demasiado la implementación actual, se acepta una primera versión con un único color de resaltado para todos los objetivos pendientes.

### HUD
Agregar retroalimentación mínima:
- indicador de cooldown
- o texto breve como “Resaltado disponible” / “Reutilizable en X s”

Además, cuando queden pocos objetivos, mostrar mensajes útiles:
- “Faltan 2 residuos”
- “Falta 1 mancha”
- “Falta 1 mueble”
- “Falta 1 extra”

Mantener el HUD claro y no demasiado recargado.

---

## Arquitectura

Reutilizar sistemas actuales de misión y progreso.

El resaltado debe basarse en los objetivos reales pendientes, no en búsquedas manuales por nombre.

Idealmente crear una base común o interfaz para objetivos resaltables.

Evitar:
- duplicar lógica por escena
- hardcodear comportamientos por nivel
- romper contratos, guardado o economía

---

## Compatibilidad

Conservar:
- niveles 1, 2 y 3
- contratos y progreso 3/3
- economía y guardado
- SinRastro
- limpieza
- transporte
- extras
- mejora de esponja
- mecánica de apilado del nivel 2
- sombra provisional del jugador

No modificar innecesariamente las demás mecánicas aprobadas.

No incluir comentarios dentro del código C#.

---

## Pruebas

Agregar o actualizar pruebas para verificar:

### Sobre el resaltado
1. que solo resalta objetivos pendientes
2. que no resalta objetivos ya completados
3. que funciona con basura
4. que funciona con manchas
5. que funciona con muebles
6. que funciona con extras
7. que respeta duración
8. que respeta cooldown
9. que funciona en los tres niveles
10. que no rompe el progreso ni el guardado

### Sobre el redressing del salón
11. que el contrato 3 sigue pudiéndose completar
12. que los 42 residuos, 18 manchas, 6 muebles y 5 extras siguen accesibles
13. que los nuevos props decorativos no bloquean navegación crítica
14. que el salón se ve más cargado y desordenado
15. que el rendimiento sigue siendo razonable
16. que no aparecen errores por nuevos objetos o materiales

---

## Entrega

Crear:

`Documentation/ReporteHito4C_5_CaosYResaltado.md`

Incluir:
- archivos creados y modificados
- qué se añadió al redressing del salón
- qué objetos decorativos se agregaron
- cómo se evitó confundir decoración con objetivos
- arquitectura del sistema de resaltado
- controles
- duración y cooldown
- pruebas realizadas
- limitaciones actuales
- instrucciones para probarlo manualmente

No comenzar todavía el Hito 5 hasta que el usuario pruebe esta iteración.

Implementa directamente sobre el proyecto actual.