# AQUÍ NO PASÓ NADA — HITO 4C: LOS XV DE LA DESTRUCCIÓN

## 1. Contexto y objetivo

Continuaremos desarrollando el videojuego Aquí No Pasó Nada en Unity 6000.6.0f1 con URP y C#.

El usuario ha probado los sistemas principales de los hitos anteriores. El segundo nivel cuenta con una quinta mexicana, sillas 3D de Meshy y mecánica de apilado de 24 sillas. También se implementó una sombra provisional del jugador.

El acabado visual de las animaciones, herramientas, sombra e interfaz SinRastro se realizará durante el Hito 5.

El objetivo de esta iteración es crear el **tercer nivel obligatorio y cierre de la campaña: Los XV de la destrucción**.

Este nivel debe ser más ambicioso en ambientación, arquitectura y distribución que los anteriores.

Es especialmente importante evitar los problemas visuales que tuvimos anteriormente: escenarios demasiado pequeños, mobiliario genérico y lugares sin contexto exterior.

## 2. Preparación

Antes de comenzar:

1. Inspecciona el proyecto, AGENTS.md y la documentación existente.
2. Consulta el plan actualizado de los tres niveles.
3. Revisa el estado de Git y conserva los cambios existentes.
4. Crea un commit estable del Hito 4B.5 y sus correcciones únicamente si están validados y todavía no están registrados.
5. Conserva los modelos 3D importados por el usuario, incluidos los FBX originales de Meshy.
6. No modifiques las mecánicas aprobadas de los dos primeros niveles.
7. Mantén las versiones actuales de Unity, URP e Input System.
8. No incluyas comentarios dentro del código C#.

## 3. Diseño general de la misión

Nombre: Los XV de la destrucción.

Cliente: Marisol, tía de la quinceañera y organizadora del evento.

Historia:

Una fiesta de XV años que debía ser elegante terminó convertida en un desastre monumental.

El salón amaneció con botellas, comida, muebles desacomodados, confeti, decoraciones caídas y objetos personales extraviados.

La familia necesita que nuestra empresa deje el lugar impecable antes de que los propietarios inspeccionen el salón.

Mantener el humor mexicano negro, irreverente y exagerado, sin convertir la misión en una experiencia de terror.

El protagonista continuará siendo anónimo y silencioso.

## 4. Escena y arquitectura

Crear una escena nueva:

`Assets/_Project/Scenes/Hito4C_LosXVDeLaDestruccion.unity`

Construir un salón de eventos mexicano completo y reconocible.

Dimensiones orientativas del recinto principal: aproximadamente 32 × 27 metros. Se permite ajustar estas medidas si mejora la distribución y el ritmo.

No basta con generar un rectángulo enorme lleno de mesas.

El escenario debe contener espacios diferenciados, arquitectura creíble, elementos visuales importantes y una circulación natural.

### A. Entrada y recepción

- Puertas dobles de acceso.
- Área de bienvenida.
- Mesa de regalos.
- Cartel decorativo de XV años.
- Globos y arreglos.
- Conexión visual con el salón principal.

### B. Área de banquetes

- Mesas redondas con manteles.
- Sillas de salón de eventos.
- Centros de mesa.
- Vajilla.
- Vasos y restos de bebidas.
- Decoraciones caídas.
- Pasillos suficientemente amplios.

Las mesas y sillas deben ser proporcionales a un salón real.

### C. Pista de baile

- Piso visualmente diferenciado.
- Zona amplia para bailar.
- Confeti.
- Vasos y botellas.
- Manchas.
- Bocinas y equipo de DJ.
- Iluminación decorativa provisional.

Esta será una de las zonas visualmente más importantes.

### D. Escenario principal

- Plataforma elevada de poca altura.
- Fondo decorativo de XV años.
- Mesa del pastel.
- Decoración floral.
- Espacio para fotografías.
- Elementos cómicos de una fiesta que terminó mal.

El escenario debe ser un punto de interés visual desde diferentes partes del salón.

### E. Cocina y servicio

- Mesas de preparación.
- Charolas.
- Fregadero.
- Utensilios.
- Basura.
- Manchas de comida.
- Almacenamiento básico.

### F. Jardín o terraza exterior

- Área social adicional.
- Vegetación y jardineras.
- Mesas auxiliares.
- Luces decorativas.
- Restos de fiesta.
- Conexión arquitectónica con el salón.

El jardín debe aportar variedad y no sentirse como un espacio añadido sin propósito.

## 5. Entorno exterior obligatorio

El usuario ha establecido que todos los niveles deben existir dentro de un ambiente reconocible, sin plataformas flotando en el vacío.

El tercer nivel necesita:

- Fachada exterior del salón.
- Estacionamiento o zona de acceso.
- Calle y banquetas.
- Muros perimetrales.
- Edificios o terrenos vecinos.
- Vegetación.
- Cielo visible.
- Iluminación ambiental coherente.
- Terreno continuo más allá del área jugable.

El entorno exterior puede ser no interactivo y de geometría simplificada.

No construir un mundo abierto.

Evitar que el jugador vea los límites del terreno desde entradas, ventanas o puntos altos accesibles.

Reutilizar el sistema de entorno desarrollado para la quinta cuando sea técnicamente conveniente, sin copiar de manera idéntica su arquitectura.

## 6. Identidad visual mexicana

Este nivel debe sentirse como un salón de XV años que realmente podría encontrarse en México.

Elementos característicos:

- Mesas redondas de banquete.
- Sillas con fundas o sillas elegantes de salón.
- Manteles.
- Centros de mesa.
- Decoración rosa, blanca y dorada.
- Arreglos florales.
- Letras grandes de XV.
- Mesa de pastel.
- Área de DJ.
- Iluminación festiva.
- Cocina de servicio.
- Entrada decorada.

No utilizar las sillas de plástico de la quinta como mobiliario principal del salón.

Si se utilizan modelos provisionales, deben representar adecuadamente el objeto real. Evitar acumulaciones de cubos que no sean reconocibles.

No generar ni importar recursos protegidos sin licencia adecuada.

## 7. Objetivos de misión

Crear exactamente:

- 42 residuos obligatorios.
- 18 manchas limpiables.
- 6 muebles transportables.

Distribuir los objetivos entre las seis zonas del recinto.

Distribución inicial sugerida:

| Zona | Residuos | Manchas |
|---|---:|---:|
| Entrada y recepción | 6 | 2 |
| Banquetes | 14 | 5 |
| Pista de baile | 8 | 4 |
| Escenario principal | 5 | 2 |
| Cocina y servicio | 6 | 3 |
| Jardín exterior | 3 | 2 |
| TOTAL | 42 | 18 |

Las cantidades por zona son ajustables durante el diseño, pero deben mantenerse los totales obligatorios.

Utilizar las herramientas existentes y conservar la limpieza progresiva localizada.

Las manchas deben ser accesibles y encontrarse sobre superficies coherentes.

Los seis muebles pueden ser sillas de banquete desacomodadas. Si resulta sencillo reutilizar el transporte guiado para otro tipo de mobiliario, pueden incluirse hasta dos objetos diferentes, siempre que no requieran una mecánica nueva.

No implementar otra tarea de apilar 24 sillas. Esa mecánica caracteriza al nivel 2.

## 8. Objetivos secundarios

Implementar cinco objetos opcionales, cada uno con una bonificación propuesta de $100.

Objetos:

1. Tiara de la quinceañera.
2. Zapato perdido.
3. Memoria USB del fotógrafo.
4. Micrófono del maestro de ceremonias.
5. Ramo de flores extraviado.

Los objetos deben ser reconocibles y estar colocados en lugares que tengan sentido.

El sistema debe reutilizar BonusPickup y la infraestructura económica actual.

Los extras no afectarán al 100 % obligatorio de limpieza.

No deben poder cobrarse dos veces.

## 9. Economía y desbloqueo

Pago base propuesto: $1,600.

Cinco extras de $100.

Recompensa máxima: $2,100.

Estos importes deben quedar configurables en los datos del contrato para poder balancearlos posteriormente.

El tercer contrato se desbloqueará al completar el segundo.

El flujo será:

SinRastro → Contrato 3 → Salón de XV años → Limpieza completa → Resultados → Cobrar → Regresar a SinRastro.

Permitir repetir el nivel sin obtener una segunda recompensa.

Mantener la compatibilidad con los guardados existentes, especialmente las partidas que ya completaron los contratos 1 y 2.

No modificar el esquema de guardado si las estructuras existentes permiten agregar el contrato.

## 10. Cierre narrativo de la campaña

Este será el último contrato obligatorio.

Implementar:

- Mensaje inicial de Marisol.
- Mensaje cómico al alcanzar aproximadamente el 50 %.
- Mensaje al completar el nivel.
- Mensaje final de Doña Chayo felicitando al jugador.
- Estado 3/3 contratos completados en SinRastro.
- Una confirmación narrativa de que la empresa ya tiene reputación.

Ejemplo de humor:

«Mijo, dicen que fue una fiesta elegante. Encontraron un zapato adentro del pastel».

El final debe ser divertido y cerrar satisfactoriamente la pequeña campaña.

No desarrollar cinemáticas complejas ni personajes animados.

Puede resolverse mediante mensajes, resultados y una pantalla final sencilla.

El rediseño artístico definitivo de esa pantalla será parte del Hito 5.

## 11. Calidad artística intermedia

Aunque el arte final se realizará durante el Hito 5, necesitamos que la arquitectura y distribución de este nivel sean satisfactorias desde ahora.

Prioridades:

1. Distribución creíble del salón.
2. Escala humana correcta.
3. Diferenciación entre zonas.
4. Mobiliario reconocible.
5. Buena circulación.
6. Entorno exterior coherente.
7. Decoración provisional.
8. Iluminación funcional.

No construir solamente geometría genérica y dejar todos los problemas espaciales para después.

Utilizar modelos existentes cuando sean adecuados, pero no detener el desarrollo por falta de un objeto artístico definitivo.

## 12. Arquitectura y rendimiento

Reutilizar los sistemas existentes:

- FPS.
- Interacción.
- Herramientas.
- Máscaras de suciedad.
- Transporte de muebles.
- Objetivos.
- Tutorial.
- Mensajes.
- Campaña.
- Economía.
- Guardado.
- SinRastro.
- Sombra provisional del jugador.

No duplicar controladores o managers innecesariamente.

La misión contiene más manchas que las anteriores. Verificar el coste de sus máscaras y la fluidez de la escena.

Optimizar elementos repetidos mediante prefabs y materiales compartidos.

No utilizar MeshColliders de alta resolución para mobiliario estático o transportable si los colliders simples son suficientes.

Evitar scripts que generen miles de objetos innecesarios durante Play Mode.

## 13. Integración con SinRastro

Registrar el tercer contrato en el catálogo.

Comprobar:

- Bloqueado al comenzar una partida nueva.
- Desbloqueado cuando se completa el segundo.
- Disponible inmediatamente en partidas anteriores que ya cumplan los requisitos.
- Carga correcta del nuevo escenario.
- Cobro único.
- Bonificaciones.
- Persistencia.
- Repetición.
- Regreso al menú.
- Estado final de campaña 3/3.

No rediseñar visualmente SinRastro durante este hito.

Conservar las mejoras existentes de esponja y trapeador sin modificar sus valores.

## 14. Pruebas automáticas y manuales

Conservar todas las pruebas anteriores y agregar las necesarias.

Verificar:

- Accesibilidad de los 42 residuos.
- Limpieza de las 18 manchas.
- Transporte correcto de los seis muebles.
- Recuperación de los cinco extras.
- Progreso 40/40/20.
- Finalización única de misión.
- Pago de $1,600 a $2,100.
- Prevención de cobros duplicados.
- Desbloqueo desde SinRastro.
- Compatibilidad de guardados existentes.
- Mejoras compradas.
- Repetición sin pago.
- Pantalla final de campaña.
- Regreso correcto al menú.
- Reinicio de misión.
- Ausencia de objetivos inaccesibles.
- Ausencia de vistas evidentes al vacío.
- Funcionamiento de los niveles 1 y 2, incluidas las 24 sillas y sus cuatro pilas.

Realizar una revisión visual desde posiciones jugables.

Generar capturas de:

- Entrada exterior.
- Fachada y estacionamiento.
- Salón de banquetes.
- Pista de baile.
- Escenario principal.
- Cocina.
- Jardín.
- Vista elevada de distribución.
- Resultados finales.
- Cierre de campaña en SinRastro.

Si es posible, ejecutar también una compilación de prueba para Windows, sin sustituir el proyecto original ni declarar la build final.

Distinguir claramente las pruebas automáticas de las verificaciones que todavía debe realizar el usuario.

## 15. Conservación

No sobrescribir ni reconstruir los escenarios aprobados.

Conservar:

- Departamento Hito 3.5.
- Quinta Hito 4B.5.
- Modelo Meshy de silla plástica.
- Mecánica de apilado.
- Sombra provisional.
- Sistema económico.
- Guardado existente.
- Valores de movimiento y limpieza.

No incluir comentarios dentro de C#.

Mantener los GUID y archivos .meta existentes.

No eliminar recursos históricos sin necesidad.

## 16. Entrega

Crear:

`Documentation/ReporteHito4C.md`

Incluir:

- Arquitectura del nivel.
- Dimensiones reales.
- Distribución de zonas.
- Materiales y modelos utilizados.
- Objetivos.
- Narrativa.
- Economía.
- Integración con SinRastro.
- Archivos creados y modificados.
- Pruebas realizadas y resultados.
- Problemas conocidos.
- Capturas.
- Instrucciones para jugar desde Unity.
- Lista de mejoras visuales pendientes para Hito 5.

No declarar el Hito 4C aprobado hasta que el usuario lo pruebe personalmente.

Comienza inspeccionando el proyecto y desarrollando la escena directamente. No te limites a redactar una propuesta.
