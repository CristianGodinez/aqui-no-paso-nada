# AQUÍ NO PASÓ NADA — HITO 3: PRIMERA MISIÓN JUGABLE

El usuario ha probado manualmente el Hito 2 y confirma que las mecánicas de limpieza y las mejoras de detección funcionan satisfactoriamente.

El Hito 2 queda aprobado.

Nuestro siguiente objetivo es convertir las mecánicas existentes en una misión completa, con objetivos, progresión, narrativa, transporte de muebles y pantalla de resultados.

## 1. Preparación y conservación

Antes de implementar:

- Inspecciona el estado actual del repositorio.
- Conserva todas las mecánicas aprobadas de los Hitos 1 y 2.
- Crea un commit estable del Hito 2, incluyendo los ajustes de detección.
- Consulta Documentation/GDD_Aqui_No_Paso_Nada_v0_5.docx.
- Trabaja con Unity 6000.6.0f1 y URP.
- No incluyas comentarios dentro del código C#.
- No modifiques innecesariamente ProjectSettings, Packages ni los archivos .meta.

No sobrescribas las escenas originales.

## 2. Objetivo principal

Implementar la primera misión completa del videojuego:

**Contrato 01 — La peda del viernes**

El jugador llega a un departamento después de una fiesta universitaria. Su trabajo consiste en limpiar todo el desastre antes de que regresen los padres del cliente.

Al terminar debe aparecer una pantalla de resultados y una confirmación de misión completada.

La duración objetivo de la misión es de 8 a 10 minutos, aunque no tendrá un temporizador obligatorio.

## 3. Escenario

Crear una escena nueva llamada:

Assets/_Project/Scenes/Hito3_LaPedaDelViernes.unity

Construir un departamento pequeño que contenga una sala, una cocina o comedor y una entrada.

Utilizar inicialmente geometría básica, materiales estilizados y objetos provisionales.

El escenario debe ser funcional y reconocible. No necesitamos todavía modelos 3D definitivos.

Distribuir:

- 16 objetos de basura recogibles.
- 7 manchas limpiables.
- 2 muebles transportables.

Las manchas deben incluir superficies y suelo, para que el jugador tenga que utilizar tanto esponja como trapeador.

Reutiliza los componentes y sistemas existentes.

## 4. Transporte manual guiado

Implementar un sistema reutilizable para recoger y acomodar muebles.

Funcionamiento:

1. El jugador apunta a un mueble desordenado.
2. Presiona E para recogerlo.
3. El objeto queda suspendido delante de la cámara.
4. Aparece una silueta o indicador que representa su destino.
5. El jugador transporta el objeto hasta la ubicación indicada.
6. Cuando se encuentra suficientemente cerca, el mueble se coloca automáticamente en su posición correcta.
7. Se actualiza el progreso de la misión.

Restricciones:

- Solo se puede transportar un mueble a la vez.
- No se permite correr durante el transporte.
- No se permite limpiar ni recoger basura mientras se transporta un mueble.
- Presionar E durante el transporte cancela la acción y devuelve el mueble a su posición original.
- No utilizar físicas libres.
- Evitar que el objeto transportado bloquee la cámara o los raycasts del jugador.
- Evitar colocar objetos atravesando paredes o superficies.
- Los muebles ya acomodados no deben contabilizarse dos veces.

Implementar dos muebles en el primer nivel, preferentemente sillas.

La lógica debe ser reutilizable en otros escenarios.

## 5. Sistema de objetivos

Desarrollar un MissionManager o arquitectura equivalente que administre las tareas obligatorias.

Las categorías iniciales serán:

Basura: 40 % del progreso general.

Manchas: 40 % del progreso general.

Muebles: 20 % del progreso general.

Las manchas de suelo y superficies forman parte de una misma categoría.

Cada objetivo debe registrarse correctamente y actualizar el progreso mediante eventos.

El porcentaje se calculará a partir de los objetivos reales de la escena.

La misión únicamente finalizará cuando todos los objetivos obligatorios estén completos, evitando finalizar anticipadamente por redondeo del porcentaje.

Debe funcionar correctamente aunque otro nivel tenga cantidades diferentes de objetivos.

## 6. Interfaz de misión

Actualizar el HUD para mostrar:

- Nombre de la misión.
- Porcentaje general de limpieza.
- Basura recogida sobre el total.
- Manchas completadas sobre el total.
- Muebles acomodados sobre el total.
- Herramienta actualmente seleccionada.
- Indicaciones contextuales.

Utilizar Tab para mostrar u ocultar un panel ampliado de objetivos.

La interfaz deberá ser legible y no ocupar demasiado espacio mientras el jugador limpia.

## 7. Tutorial

Implementar un tutorial sencillo con mensajes contextuales.

El tutorial debe explicar progresivamente:

- Movimiento e interacción.
- Recolección de basura.
- Selección de esponja.
- Limpieza de manchas.
- Uso del trapeador.
- Transporte de muebles.
- Consulta de objetivos mediante Tab.

Evitar ventanas que interrumpan constantemente la jugabilidad.

Utilizar indicaciones breves que desaparezcan cuando el jugador complete la acción correspondiente.

## 8. Narrativa y humor

Incorporar los siguientes elementos narrativos:

Cliente: Beto, estudiante universitario.

Premisa: organizó una fiesta que terminó en desastre y necesita limpiar antes del regreso de sus padres.

El protagonista no habla y no tiene nombre.

Los mensajes del cliente deben utilizar lenguaje mexicano informal, humor negro y situaciones absurdas.

Implementar al menos tres mensajes:

- Introducción al comenzar la misión.
- Comentario cómico durante la limpieza.
- Agradecimiento al completar el contrato.

Los mensajes pueden aparecer como notificaciones temporales con aspecto de celular.

Todavía no desarrollar la aplicación completa SinRastro.

## 9. Finalización de misión

Cuando todos los objetivos obligatorios estén completos:

- Desactivar las acciones de limpieza.
- Mostrar una pantalla de resultados.
- Indicar el porcentaje final.
- Mostrar los residuos, manchas y muebles completados.
- Presentar un mensaje cómico de Beto.
- Mostrar el pago base teórico de $350.

El dinero todavía no debe guardarse ni incorporarse a una economía funcional.

Agregar una opción para reiniciar la misión y otra para regresar al menú principal, si este existe.

Si todavía no hay menú principal funcional, proporcionar una alternativa provisional segura.

## 10. Arquitectura y pruebas

Desarrollar componentes reutilizables, evitando dependencias rígidas con el nivel 1.

Preferir eventos para actualizar objetivos e interfaz.

Mantener las pruebas de los Hitos 1 y 2.

Agregar pruebas automáticas para:

- Recoger y cancelar transporte.
- Acomodar muebles.
- Impedir acciones incompatibles durante el transporte.
- Evitar objetivos duplicados.
- Calcular correctamente el progreso.
- Detectar finalización de misión.
- Reiniciar la escena y restaurar sus objetivos.
- Mantener el funcionamiento anterior de limpieza y recogida.

No modificar los controles de movimiento aprobados.

## 11. Límites del desarrollo

No implementar todavía:

- Economía funcional.
- Tienda.
- Guardado persistente.
- Segundo nivel.
- Aplicación completa SinRastro.
- Personajes animados.
- Modelos definitivos.
- Sistemas complejos de física.
- Tercer escenario.

Concentrarse en lograr una primera misión completa, estable y entretenida.

## 12. Entrega

Generar Documentation/ReporteHito3.md.

Documentar archivos creados, archivos modificados, arquitectura, controles, pruebas realizadas, limitaciones y pasos exactos para jugar la misión desde Unity.

Si puedes generar y configurar la escena directamente, hazlo.

Si necesitas preparar una herramienta de Editor para construirla, hazlo sin sobrescribir las escenas anteriores.

No declarar el Hito 3 aprobado hasta que el usuario realice una prueba manual satisfactoria.

**Comienza implementando el Hito 3 sobre el proyecto Unity existente.**