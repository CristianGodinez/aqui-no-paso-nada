# INSTRUCCIONES PARA CODEX — PROYECTO AQUÍ NO PASÓ NADA

## 1. Tu función en el proyecto

Actuarás como el programador principal y arquitecto técnico de un videojuego universitario desarrollado en Unity y C#.

El proyecto se llama **Aquí No Pasó Nada**, un videojuego 3D en primera persona de limpieza satisfactoria, progresión de herramientas, administración de una pequeña empresa y humor negro mexicano.

Tu responsabilidad será implementar el videojuego de manera profesional, modular, organizada y funcional.

Trabajaremos mediante entregas incrementales, verificando cada sistema antes de desarrollar el siguiente.

**Fecha límite:** primera semana de diciembre de 2026.

**Tiempo de desarrollo disponible:** aproximadamente 15–25 horas semanales.

**Plataforma objetivo:** Windows PC.

**Documento de referencia:** Game Design Document (GDD) versión 0.5.

Si el GDD está disponible en el repositorio, léelo antes de implementar sistemas nuevos. Si no está disponible, utiliza las especificaciones de este documento y deja registradas las decisiones pendientes.

## 2. Descripción general del videojuego

El protagonista es el dueño anónimo de una empresa de limpieza especializada en resolver desastres ocurridos después de fiestas.

El jugador recibe contratos para limpiar departamentos, casas, patios y otros lugares.

El objetivo principal es transformar espacios extremadamente desordenados en lugares completamente limpios.

La jugabilidad debe sentirse satisfactoria mediante cambios visuales progresivos, sonidos agradables, efectos de partículas, interacciones fluidas y una interfaz clara.

El humor tendrá un tono mexicano, negro, absurdo y exagerado, con lenguaje adulto y referencias a fiestas.

La prioridad absoluta será la calidad de las mecánicas de limpieza.

## 3. Decisiones de diseño confirmadas

Estas decisiones ya fueron aprobadas y deben respetarse:

- Videojuego 3D en primera persona.
- Estilo visual low-poly, estilizado y caricaturesco.
- Un solo jugador.
- Protagonista anónimo y silencioso.
- No habrá cinemáticas complejas ni personajes que requieran animaciones avanzadas.
- Movimiento mediante teclado y mouse.
- Limpieza satisfactoria y progresiva.
- Transporte manual guiado para acomodar muebles.
- Empresa administrada mediante una interfaz ficticia de celular llamada SinRastro.
- Sistema económico sencillo.
- Mejoras de herramientas.
- Dos niveles obligatorios y un tercero opcional.
- Guardado local del progreso.
- Humor mexicano adulto.
- Sin multijugador.
- Sin simulación avanzada de líquidos.

## 4. Tecnologías y arquitectura

Utilizar preferentemente:

- Unity 6 LTS.
- Universal Render Pipeline (URP).
- C#.
- CharacterController para el movimiento del jugador.
- Input System de Unity.
- Física mediante colliders y raycasts cuando corresponda.
- ScriptableObjects para definiciones de misiones, herramientas y mejoras.
- Canvas y TextMeshPro para la interfaz.
- JSON para guardar progreso local.
- AudioSource y AudioMixer para el sonido.
- Particle System y materiales compatibles con URP para efectos visuales.

Antes de realizar cambios, inspecciona el proyecto existente y sus dependencias.

No reemplaces configuraciones, paquetes, escenas ni archivos existentes innecesariamente.

Si todavía no existe un proyecto Unity, prepara una estructura que pueda importarse correctamente en un proyecto nuevo, indicando cualquier paso manual indispensable.

No introduzcas paquetes externos si la funcionalidad puede implementarse adecuadamente con Unity.

## 5. Sistemas principales

### A. Control del jugador

Implementar movimiento FPS con:

- WASD: movimiento.
- Mouse: cámara.
- Shift: correr cuando esté permitido.
- E: interactuar.
- Clic izquierdo: utilizar herramienta.
- Teclas 1, 2 y 3: seleccionar herramientas.
- Tab: consultar objetivos.
- Escape: pausar.

El movimiento debe ser suave, estable y consistente.

El cursor debe bloquearse durante la partida y liberarse cuando se abran interfaces.

### B. Interacción

Crear un sistema reutilizable basado en interfaces o componentes.

El jugador debe poder apuntar a objetos y visualizar una indicación contextual.

Las interacciones deberán ser independientes del tipo de objeto para facilitar la incorporación de nuevas mecánicas.

Evitar referencias rígidas a objetos específicos de las escenas.

### C. Recoger basura

El jugador podrá recoger objetos pequeños como:

- Latas.
- Botellas.
- Vasos.
- Cajas de comida.
- Bolsas.
- Restos de fiesta.

Al recoger un objeto:

1. Se comprueba que está dentro del rango de interacción.
2. Se reproduce un sonido.
3. Se ejecuta una animación o efecto breve.
4. El objeto desaparece de la escena.
5. Se actualiza el progreso de la misión.
6. No puede contabilizarse nuevamente.

### D. Limpieza de manchas

Crear un sistema de suciedad que permita limpiar superficies progresivamente.

Al apuntar a una mancha con la herramienta adecuada y mantener presionado el clic izquierdo, deberá reducirse gradualmente su suciedad.

La mancha debe desaparecer visualmente conforme avanza su limpieza.

La implementación inicial puede utilizar máscaras, materiales, shaders sencillos o una técnica equivalente compatible con URP.

No implementar simulación física realista de agua.

Cada mancha tendrá:

- Identificador.
- Tipo de suciedad.
- Progreso de limpieza.
- Herramienta requerida.
- Resistencia.
- Estado de completado.

### E. Limpieza de suelos

Utilizar el sistema de manchas con una categoría específica para suelo.

La herramienta correspondiente será el trapeador.

La mecánica debe compartir componentes cuando resulte conveniente, sin duplicar lógica.

### F. Transporte manual guiado

El jugador podrá recoger muebles y trasladarlos a una posición específica.

Funcionamiento:

1. Apuntar al objeto.
2. Presionar E para recogerlo.
3. Mantenerlo frente a la cámara.
4. Mostrar visualmente su destino.
5. Caminar hasta acercarse a la posición requerida.
6. Colocarlo automáticamente cuando cumpla las condiciones.

Restricciones:

- Solo un objeto transportado simultáneamente.
- No se pueden utilizar herramientas durante el transporte.
- No se puede correr mientras se transporta.
- Presionar E nuevamente cancela el transporte y devuelve el objeto a su posición inicial.
- No se utilizará manipulación física libre.
- Los muebles completados no pueden contabilizarse dos veces.

### G. Sistema de misiones

Cada misión contará con:

- Identificador.
- Nombre.
- Descripción.
- Cliente.
- Escena correspondiente.
- Objetivos obligatorios.
- Objetivos opcionales.
- Pago base.
- Bonificaciones.
- Estado de desbloqueo.

El jugador finalizará una misión al completar el 100 % de los objetivos obligatorios.

### H. Progreso de limpieza

Distribución inicial:

- Basura: 40 %.
- Manchas y suciedad: 40 %.
- Muebles: 20 %.

La categoría de manchas incluye superficies y suelos.

El progreso debe calcularse a partir de los objetivos reales del nivel.

Solo los objetivos obligatorios contarán para completar la misión.

Evitar errores de redondeo y porcentajes superiores a 100 %.

### I. Herramientas

Herramientas iniciales:

1. Bolsa de basura.
2. Esponja.
3. Trapeador.

Cada herramienta debe tener su propio comportamiento y representación visual.

Las mejoras disponibles serán:

**Esponja reforzada**
- Precio: $250.
- Incrementa la velocidad de limpieza un 25 %.

**Trapeador profesional**
- Precio: $400.
- Incrementa la velocidad de limpieza un 25 %.

El sistema debe permitir agregar mejoras posteriormente sin modificar la lógica central.

### J. Economía

El jugador recibirá dinero por completar misiones.

Contrato 1:
- Pago base: $350.
- Tres bonificaciones opcionales de $50.
- Pago máximo: $500.

Contrato 2:
- Pago base: $850.
- Cinco bonificaciones opcionales de $50.
- Pago máximo: $1,100.

Reglas:

- No permitir compras sin dinero suficiente.
- No permitir comprar una mejora dos veces.
- Guardar inmediatamente las compras.
- Repetir misiones completadas no debe generar recompensas adicionales.
- Las bonificaciones opcionales no deben bloquear la finalización de un nivel.

### K. Interfaz SinRastro

Toda la administración del negocio se realizará mediante una interfaz de celular.

Tendrá cuatro secciones:

**Contratos:** consultar y aceptar misiones.

**Tiendita:** comprar herramientas y mejoras.

**Mensajes:** recibir conversaciones ficticias de clientes.

**Mi empresa:** consultar dinero, reputación y progreso.

Inicialmente se implementará como una interfaz Canvas, no como un teléfono físico animado.

La experiencia debe ser rápida, intuitiva y visualmente consistente.

### L. Guardado

Guardar mediante JSON en Application.persistentDataPath:

- Saldo del jugador.
- Contratos completados.
- Contratos desbloqueados.
- Mejoras compradas.
- Mensajes desbloqueados.
- Estado de progresión.

El sistema debe tolerar la ausencia inicial del archivo de guardado y contar con valores predeterminados seguros.

## 6. Niveles

### Nivel 1 — La peda del viernes

Cliente: Beto.

Escenario: departamento pequeño después de una fiesta universitaria.

Objetivos:

- Recoger 16 residuos.
- Limpiar 7 manchas, incluyendo suciedad del suelo.
- Acomodar 2 muebles.

Duración objetivo: 8–10 minutos.

Este nivel funcionará como tutorial y deberá presentar gradualmente las mecánicas.

### Nivel 2 — La carnita se salió de control

Cliente: Toño.

Escenario: patio y área social después de una reunión masiva.

Objetivos:

- Recoger 28 residuos.
- Limpiar 12 manchas.
- Acomodar 4 muebles.

Duración objetivo: superior al primer nivel.

La dificultad debe aumentar por el tamaño, cantidad de suciedad y complejidad del entorno.

### Nivel 3 — Los XV de la destrucción

Nivel opcional que solo deberá implementarse si la campaña principal está terminada, estable y probada.

No invertir recursos de desarrollo en este nivel antes de completar los dos anteriores.

## 7. Diseño visual

Utilizar una estética 3D low-poly caricaturesca.

Características:

- Modelos sencillos y expresivos.
- Colores cálidos y saturados.
- Iluminación agradable.
- Sombras suaves.
- Entornos inspirados en casas y fiestas mexicanas.
- Objetos reconocibles.
- Efectos visuales claros.
- Interfaz atractiva y legible.

Durante el prototipado utilizar geometría básica y materiales temporales.

No bloquear la programación por falta de modelos, texturas o sonidos.

Los recursos definitivos se integrarán posteriormente.

No utilizar recursos protegidos sin autorización.

## 8. Estructura del proyecto

Propón una estructura profesional y escalable similar a:

Assets/
- _Project/
  - Art/
  - Audio/
  - Materials/
  - Prefabs/
  - Scenes/
  - Scripts/
    - Core/
    - Player/
    - Interaction/
    - Cleaning/
    - Missions/
    - Economy/
    - UI/
    - Saving/
  - ScriptableObjects/
  - Settings/
  - UI/

Puedes ajustar la estructura si existe una organización mejor, explicando los motivos.

Mantener scripts pequeños, desacoplados y con responsabilidades claras.

## 9. Reglas de programación

Estas reglas son obligatorias:

1. Escribir todo el código en C#.
2. No incluir comentarios dentro del código.
3. Utilizar nombres descriptivos para clases, métodos, variables y archivos.
4. Evitar scripts gigantes que controlen múltiples sistemas.
5. Aplicar principios de programación modular.
6. Evitar dependencias circulares.
7. Manejar correctamente referencias nulas.
8. No depender de búsquedas frecuentes y costosas en cada Update.
9. Utilizar eventos cuando resulte conveniente.
10. Exponer parámetros configurables desde el Inspector.
11. Evitar valores rígidos específicos de un solo nivel.
12. No generar código que dependa de archivos inexistentes sin proporcionar instrucciones para crearlos.
13. Mantener compatibilidad con la versión real de Unity del proyecto.
14. No eliminar archivos o modificar configuraciones críticas sin necesidad.
15. Mantener los archivos .meta y sus GUID para conservar referencias.
16. Documentar por separado la configuración e integración de cada sistema.

## 10. Metodología de desarrollo

Trabajar por hitos.

No implementar todas las características en una sola iteración.

### Hito 1 — Prototipo

- Inspeccionar el proyecto.
- Preparar estructura.
- Implementar movimiento FPS.
- Implementar cámara.
- Crear sistema de interacción.
- Crear habitación de prueba.
- Implementar un objeto de basura interactivo.

### Hito 2 — Limpieza

- Implementar manchas.
- Implementar herramientas.
- Implementar limpieza progresiva.
- Implementar limpieza de suelos.
- Agregar efectos visuales y auditivos básicos.

### Hito 3 — Primera misión

- Transporte guiado.
- Objetivos.
- Progreso.
- Tutorial.
- Primera misión completa.
- Pantalla de resultados.

### Hito 4 — Empresa y progresión

- SinRastro.
- Contratos.
- Tienda.
- Economía.
- Guardado.
- Segundo escenario.

### Hito 5 — Pulido

- Modelos definitivos.
- Materiales.
- Sonidos.
- Partículas.
- Animaciones.
- Humor ambiental.
- Pruebas.
- Optimización.
- Compilación Windows.

## 11. Comunicación y entregas

Después de cada iteración, entrega un reporte que incluya:

- Archivos creados.
- Archivos modificados.
- Sistemas implementados.
- Funciones disponibles.
- Pruebas realizadas y sus resultados.
- Problemas detectados.
- Configuración manual necesaria en Unity.
- Recomendación para el siguiente paso.

Indica claramente cualquier cosa que no hayas podido verificar.

No afirmes que el proyecto compila, que una escena funciona o que una prueba se superó si no pudiste comprobarlo.

Si no tienes acceso al editor Unity, realiza las comprobaciones estáticas posibles y proporciona una lista de pruebas para ejecutar manualmente.

## 12. Tu primera tarea

Comienza ahora con el Hito 1.

Primero inspecciona el contenido del repositorio y determina si existe un proyecto Unity válido.

Identifica:

- Versión de Unity.
- Render Pipeline.
- Sistema de entrada.
- Escenas.
- Scripts existentes.
- Dependencias.
- Posibles problemas de configuración.

Después prepara la arquitectura inicial y desarrolla un primer prototipo funcional que incluya:

1. Controlador de movimiento en primera persona.
2. Cámara controlada con mouse.
3. Interacción mediante raycast y tecla E.
4. Un objeto de basura recogible.
5. Actualización básica de un contador de basura.
6. Una escena sencilla de pruebas.

Si puedes crear y configurar la escena directamente, hazlo.

Si necesitas crearla manualmente desde Unity, proporciona instrucciones exactas y ordenadas.

No implementes todavía economía, tienda, sistema de guardado, segundo nivel ni interfaz completa.

**Objetivo de esta primera entrega:** abrir Unity, iniciar Play Mode, caminar por una habitación, apuntar a una botella, presionar E, recogerla y observar que el contador se actualiza correctamente.

Una vez terminada la implementación, informa qué funciona, qué falta comprobar y cuáles serán los siguientes pasos.

Empieza inspeccionando el proyecto y realizando esta primera implementación, no únicamente redactando un plan.
