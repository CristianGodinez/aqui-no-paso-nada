# AQUÍ NO PASÓ NADA — HITO 3.5: REVISIÓN DE ESCENARIO DE “LA PEDA DEL VIERNES”

El usuario ha probado manualmente el Hito 3 y confirma que la jugabilidad general funciona correctamente.

Quedan aprobadas las mecánicas principales del nivel:
- movimiento
- interacción
- limpieza
- transporte de muebles
- objetivos
- tutorial
- resultados

Sin embargo, el usuario no está conforme con el escenario actual del nivel **Hito3_LaPedaDelViernes** en dos aspectos:
1. distribución del departamento
2. apariencia visual general

## 1. Objetivo de esta iteración

Realizar una revisión del escenario del nivel 1 para mejorar:
- la distribución espacial
- la navegación
- la lectura visual
- la identidad del lugar
- la sensación de “departamento mexicano de estudiante después de una fiesta”

Esta iteración NO es el pulido final del juego. Es una mejora estructural y visual intermedia.

No iniciar todavía Hito 4.

## 2. Alcance de la revisión

Debes mejorar ahora:

### A. Distribución del departamento
Rediseñar el layout para que el departamento se sienta más natural y creíble.

Debe incluir:
- entrada
- sala
- cocina o cocina-comedor
- circulación clara entre zonas

El espacio debe sentirse como un departamento pequeño, no como una serie de habitaciones arbitrarias.

La navegación del jugador debe ser fluida y permitir limpiar por zonas sin confusión.

### B. Ubicación de objetivos
Reorganizar residuos, manchas y muebles para que estén distribuidos de forma más natural.

Mantener:
- 16 residuos
- 7 manchas
- 2 muebles transportables

Los objetivos no deben sentirse colocados de forma aleatoria solo para cumplir una cuota.

Deben apoyar la narrativa de una fiesta desastrosa.

### C. Identidad visual base
Sin llegar al arte final, mejorar la apariencia general del nivel con recursos provisionales más coherentes.

Mejorar:
- colores y materiales básicos
- diferenciación entre pisos y áreas
- paredes menos genéricas
- muebles más legibles y mejor posicionados
- ambientación mínima de fiesta/desorden

Agregar algunos props provisionales si ayudan a que la escena se sienta más viva, siempre que no compliquen innecesariamente la producción.

### D. Storytelling ambiental básico
Incorporar detalles visuales simples que cuenten la historia del desastre.

Ejemplos:
- cajas de pizza
- latas y vasos en lugares lógicos
- sillas fuera de lugar
- mesa desordenada
- un detalle absurdo o cómico
- señales claras de una peda universitaria

No hace falta implementar nuevos sistemas narrativos complejos.

## 3. Lo que NO debes hacer todavía

No implementar en esta iteración:
- modelos definitivos de alta calidad
- texturas finales
- iluminación final de Hito 5
- postprocesado completo
- animaciones nuevas
- sistema económico
- tienda
- SinRastro completo
- guardado persistente
- segundo nivel
- nuevos sistemas de gameplay fuera del escenario

## 4. Requisitos técnicos

- Mantener compatibilidad con Unity 6000.6.0f1 y URP.
- No romper Hitos 1, 2 y 3.
- No sobrescribir escenas anteriores.
- Modificar únicamente lo necesario para mejorar Hito3_LaPedaDelViernes.
- Conservar las mecánicas y controles ya aprobados.
- Mantener los archivos .meta y GUID.
- No añadir comentarios dentro del código C#.
- No introducir paquetes externos si no son imprescindibles.

## 5. Diseño recomendado del layout

Se recomienda que el nivel tenga:

### Entrada
Pequeña zona de acceso con primera vista al desorden.

### Sala
Área principal con sofá, mesa de centro y elementos de fiesta.

### Cocina / comedor
Área conectada o semiabierta con mesa, sillas y desorden de comida/bebida.

### Circulación
Pasos claros entre zonas, sin cuellos de botella innecesarios ni espacio muerto excesivo.

El jugador debe poder recorrer el escenario y entender intuitivamente qué zonas limpiar primero.

## 6. Validación del rediseño

Quiero que documentes si el nuevo layout mejora:
- claridad espacial
- legibilidad de los objetivos
- sensación de lugar real
- coherencia visual
- comodidad para limpiar y transportar muebles

## 7. Pruebas

Conserva las pruebas existentes y agrega o actualiza las necesarias si el rediseño cambia referencias de escena.

Verifica como mínimo:
- que todos los objetivos sigan siendo accesibles
- que las sillas transportables puedan completarse correctamente
- que no haya residuos imposibles de alcanzar
- que las manchas puedan limpiarse sin problemas
- que el tutorial y el HUD sigan funcionando
- que la misión continúe completándose al 100 %

## 8. Entrega

Genera `Documentation/ReporteHito3_5.md` con:
- archivos creados
- archivos modificados
- explicación del nuevo layout
- qué se mejoró respecto al escenario anterior
- qué se dejó intencionalmente para Hito 5
- pruebas realizadas
- limitaciones actuales
- instrucciones exactas para abrir y probar el nivel en Unity

No declares esto como Hito 4.

Trátalo como una iteración intermedia de mejora del nivel 1.

Comienza implementando esta revisión directamente sobre el proyecto existente.