# AQUÍ NO PASÓ NADA — HITO 4B: SEGUNDO CONTRATO

El usuario ha probado y aprobado completamente el Hito 4A, incluyendo SinRastro, economía, tienda, guardado y el ajuste de la esponja reforzada.

La esponja reforzada utiliza actualmente un multiplicador de velocidad de 1.75 y un multiplicador de radio de 1.10. Estos valores están aprobados y deben conservarse.

Nuestro siguiente objetivo es implementar el segundo contrato jugable de la campaña.

## 1. Preparación

Antes de comenzar, inspecciona el repositorio y verifica su estado.

Crea un commit estable que incluya el Hito 4A y el ajuste de balance de la esponja.

Consulta el GDD, AGENTS.md y los reportes anteriores.

Utiliza Unity 6000.6.0f1 y URP.

Conserva todas las mecánicas aprobadas y evita modificar innecesariamente las escenas existentes.

No incluyas comentarios dentro del código C#.

## 2. Objetivo principal

Desarrollar el segundo nivel del videojuego:

**Contrato 02 — La carnita se salió de control**

Cliente: Toño.

Premisa: Toño organizó una carnita asada para seis personas, pero terminaron llegando cuarenta. El patio quedó completamente destruido y necesita nuestros servicios.

El jugador debe limpiar un espacio más grande y desordenado que el departamento de Beto.

El escenario debe transmitir humor mexicano, descontrol y una fiesta que terminó de manera absurda.

## 3. Diseño del escenario

Crear una escena independiente:

`Assets/_Project/Scenes/Hito4B_LaCarnita.unity`

Esta vez debemos evitar los errores visuales y espaciales que motivaron el rediseño del Hito 3.5.

Utiliza la calidad de distribución y ambientación del departamento revisado como referencia mínima.

Construir un patio mexicano estilizado con las siguientes zonas:

**Patio principal:** espacio de reunión con mesa, sillas de plástico, hieleras, botellas y restos de comida.

**Zona del asador:** asador, carbón, utensilios, manchas difíciles y restos de la carnita asada.

**Área techada:** mesa con bebidas, botanas, cajas y decoración de fiesta.

**Zona de servicio:** fregadero exterior, almacenamiento o pequeña cocina conectada al patio.

Las áreas deben estar conectadas naturalmente, sin pasillos excesivamente estrechos ni grandes espacios vacíos.

El escenario será más grande que el departamento del primer contrato, pero deberá mantenerse compacto y cómodo de recorrer.

No es necesario utilizar modelos definitivos, pero sí crear mobiliario y decoración provisional suficientemente reconocibles.

## 4. Objetivos obligatorios

Implementar exactamente:

- 28 residuos recogibles.
- 12 manchas limpiables.
- 4 muebles transportables.

Para los residuos, utilizar una combinación de botellas, latas, vasos, platos y restos de comida.

Distribuirlos de acuerdo con las actividades de la fiesta, evitando ubicaciones aleatorias.

Las manchas deben estar repartidas entre superficies y suelo, aprovechando tanto la esponja como el trapeador.

Los cuatro muebles transportables serán preferentemente sillas de plástico desacomodadas.

Mantener el sistema de transporte manual guiado aprobado.

Los muebles deberán colocarse en destinos lógicos, sin bloquear la circulación.

## 5. Objetivos opcionales

Agregar cinco objetos secundarios que Toño necesita recuperar.

Propuesta:

1. Llaves del automóvil.
2. Celular perdido.
3. Cartera.
4. Pinzas del asador.
5. Bocina portátil.

Cada objeto otorga $50 adicionales.

Total de bonificaciones: $250.

Estos objetos deben ser distinguibles de la basura y no afectar el 100 % de limpieza obligatoria.

Deben recogerse antes de finalizar los objetivos obligatorios.

## 6. Narrativa y humor

Mantener el tono mexicano adulto, absurdo y exagerado.

Incorporar mensajes de Toño al comenzar, durante y al terminar la misión.

Ejemplos de tono:

«Carnal, te juro que solo invité a seis personas. No sé quién trajo un inflable».

«Si encuentras unas pinzas de asador, son mías. Si encuentras un diente, ese no».

«No sé qué chingados pasó aquí, pero quedó mejor que antes».

Agregar algunos detalles ambientales cómicos mediante carteles, objetos o decoraciones provisionales.

No implementar personajes animados ni cinemáticas complejas.

## 7. Progresión de dificultad

El segundo contrato debe sentirse más exigente que el primero por:

- Mayor tamaño del escenario.
- Más objetivos.
- Mayor variedad de residuos.
- Manchas distribuidas en más superficies.
- Cuatro muebles que necesitan acomodarse.

No incrementar artificialmente la dificultad haciendo que las manchas tarden demasiado en limpiarse.

La duración objetivo es de aproximadamente 12–15 minutos.

No implementar temporizador obligatorio.

## 8. Integración con SinRastro

El contrato 2 ya existe como ficha provisional en la campaña.

Actualizarla para que permita jugar el nivel cuando el jugador haya completado el primer contrato.

Requisitos:

- Mantener el contrato 1 funcional.
- Conservar los datos de guardado existentes.
- Permitir continuar desde partidas creadas durante Hito 4A.
- No obligar al jugador a empezar una partida nueva.
- Desbloquear el segundo contrato cuando se cumpla el requisito.
- Sustituir el estado Próximamente por el estado correspondiente.
- Cargar la escena del segundo contrato.
- Regresar correctamente a SinRastro al finalizar.

No modificar el diseño visual general de SinRastro. Su rediseño definitivo está reservado para el Hito 5.

## 9. Economía y recompensas

El segundo contrato debe otorgar:

Pago base: $850.

Cinco bonificaciones opcionales de $50.

Recompensa máxima: $1,100.

La recompensa solo podrá cobrarse una vez.

Repetir el contrato estará permitido, pero no generará dinero adicional.

Las mejoras compradas deberán funcionar también en este escenario.

Conservar los precios y multiplicadores de las herramientas existentes.

No modificar el esquema de guardado salvo que sea estrictamente necesario, y mantener compatibilidad con las partidas anteriores.

## 10. Presentación visual inicial

Aunque el pulido definitivo será en Hito 5, queremos que el nuevo escenario ya tenga personalidad.

Utilizar:

- Colores cálidos.
- Mobiliario low-poly estilizado.
- Materiales visualmente coherentes.
- Iluminación exterior provisional agradable.
- Decoraciones de fiesta.
- Papel picado.
- Hieleras.
- Sillas de plástico.
- Un asador reconocible.
- Objetos absurdos relacionados con la historia.

No usar solamente cubos sin identidad para representar todos los objetos.

Cuando sea posible, construir modelos provisionales más expresivos mediante geometría sencilla de Unity.

## 11. Arquitectura

Reutilizar los sistemas existentes de:

- Movimiento.
- Interacción.
- Herramientas.
- Limpieza localizada.
- Transporte.
- Objetivos.
- Misiones.
- Economía.
- Bonificaciones.
- Guardado.
- SinRastro.

Evitar duplicar scripts o crear sistemas específicos del segundo nivel cuando los actuales puedan reutilizarse.

Preferir datos configurables mediante ScriptableObjects.

No modificar la distribución del departamento aprobado de Hito 3.5.

## 12. Pruebas obligatorias

Verificar:

- Accesibilidad de los 28 residuos.
- Limpieza de las 12 manchas.
- Transporte correcto de los cuatro muebles.
- Recogida de los cinco objetos opcionales.
- Cálculo de progreso 40/40/20.
- Finalización de todos los objetivos.
- Pago base y bonificaciones.
- Prevención de pagos duplicados.
- Desbloqueo desde SinRastro.
- Compatibilidad con partidas existentes.
- Mejoras de herramientas en ambos niveles.
- Regreso correcto al menú.
- Reinicio de misión.
- Funcionamiento de los niveles anteriores.
- Ausencia de errores de compilación.

Verificar que las doce manchas no produzcan problemas evidentes de rendimiento.

Mantener las pruebas automatizadas anteriores y agregar las correspondientes al nuevo contrato.

## 13. Alcance excluido

No implementar todavía:

- Tercer nivel.
- Rediseño visual de SinRastro.
- Modelos 3D definitivos.
- Animaciones finales de manos y herramientas.
- Audio definitivo.
- Postprocesado final.
- Nuevos sistemas económicos.
- Multijugador.
- Mecánicas complejas de líquidos.

Estas tareas quedan para el Hito 5 o para ampliaciones posteriores.

## 14. Entrega

Generar:

`Documentation/ReporteHito4B.md`

El reporte debe incluir arquitectura, archivos modificados y creados, diseño del escenario, objetivos, integración con SinRastro, pruebas realizadas, problemas conocidos e instrucciones exactas de verificación manual.

La escena debe quedar lista para abrirse desde Unity y también para acceder a ella desde SinRastro.

No declarar aprobado el Hito 4B hasta que el usuario lo pruebe personalmente.

**Comienza implementando el segundo contrato en el proyecto existente.**
