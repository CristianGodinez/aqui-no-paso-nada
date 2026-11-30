# AQUÍ NO PASÓ NADA — HITO 2: SISTEMA DE LIMPIEZA

El usuario ha probado manualmente el Hito 1 en Unity y confirmó que el movimiento, cámara, balanceo, interacción y recogida de basura funcionan correctamente.

El Hito 1 queda aprobado.

## 1. Preparación

Antes de implementar nuevos sistemas:

- Revisa el estado actual del repositorio y los documentos de Documentation.
- Conserva el movimiento, cámara, balanceo e interacción que ya funcionan.
- Crea un commit de Git que identifique el Hito 1 como versión estable, incluyendo únicamente archivos pertinentes del proyecto y excluyendo los archivos temporales de Unity.
- Consulta el GDD v0.5 si está disponible.
- Mantén compatibilidad con Unity 6000.6.0f1 y URP.
- No introduzcas comentarios dentro del código C#.

## 2. Objetivo principal

Implementar un sistema modular de limpieza progresiva de manchas y suelos.

El objetivo es que el jugador pueda equipar una herramienta, apuntar hacia una superficie sucia y limpiarla utilizando el clic izquierdo del mouse.

La suciedad debe desaparecer visualmente mientras el jugador limpia.

Es fundamental que la limpieza produzca una sensación satisfactoria y que los resultados sean visibles.

## 3. Herramientas

Implementa tres herramientas:

1. Bolsa de basura: permite utilizar el sistema de recogida existente.
2. Esponja: limpia manchas sobre superficies.
3. Trapeador: limpia manchas sobre el suelo.

Controles:

- Tecla 1: bolsa de basura.
- Tecla 2: esponja.
- Tecla 3: trapeador.
- Clic izquierdo sostenido: utilizar la herramienta equipada.

La interfaz debe indicar qué herramienta está seleccionada.

Las herramientas deben ser configurables, de forma que más adelante podamos agregar mejoras que incrementen la velocidad de limpieza.

## 4. Sistema de manchas

Cada mancha tendrá:

- Identificador.
- Tipo de superficie.
- Herramienta requerida.
- Resistencia configurable.
- Progreso de limpieza.
- Estado de completado.

Requisitos funcionales:

- La limpieza será gradual.
- Mantener el clic izquierdo limpiará mientras se apunte a una mancha válida.
- Al soltar el clic, la limpieza se detendrá.
- Si la herramienta es incorrecta, la mancha no avanzará.
- El proceso debe funcionar independientemente de la tasa de fotogramas.
- Una mancha completada no podrá contarse dos veces.
- El jugador debe recibir información visual del progreso.

## 5. Efecto visual satisfactorio

La prioridad es que el jugador vea claramente cómo la suciedad desaparece.

Preferimos un efecto de limpieza localizada, donde desaparezca primero la zona sobre la cual se está frotando.

Investiga e implementa la solución más conveniente para Unity 6 con URP, por ejemplo mediante máscaras o RenderTextures.

No necesitamos simulación realista de agua, espuma o fluidos.

Si la limpieza localizada resulta demasiado compleja para esta iteración, implementa primero una versión estable de desaparición progresiva y explica cómo mejoraremos el efecto posteriormente.

Utiliza materiales y recursos temporales cuando sea necesario.

## 6. Interfaz

Agregar al HUD:

- Herramienta seleccionada.
- Indicación contextual sobre la mancha.
- Barra de progreso individual al limpiarla.
- Contador de manchas completamente limpiadas.

Conserva el contador de basura del Hito 1.

El HUD debe actualizarse mediante eventos siempre que resulte adecuado.

## 7. Audio y partículas

Agregar retroalimentación audiovisual básica.

Al limpiar:

- Reproducir un sonido corto o continuo relacionado con la herramienta.
- Mostrar un efecto visual discreto en la zona de contacto.
- Reproducir una confirmación cuando se termine de limpiar una mancha.

Si todavía no contamos con archivos de audio, crea la infraestructura y deja el sistema preparado para asignarlos desde el Inspector.

No bloquees el desarrollo por falta de recursos artísticos definitivos.

## 8. Escena de pruebas

No sobrescribas Hito1_Prototipo.unity.

Crea una escena independiente llamada Hito2_Limpieza.unity.

Debe incluir:

- El controlador FPS existente.
- Una botella recogible.
- Una mesa con una mancha limpiable mediante esponja.
- Una sección del suelo con una mancha limpiable mediante trapeador.
- Las tres herramientas seleccionables.
- El HUD actualizado.

Si es posible, genera y configura la escena mediante una herramienta de Editor, como hiciste en el Hito 1.

## 9. Arquitectura y calidad

- Reutiliza los sistemas ya implementados.
- Evita duplicar la lógica de limpieza de suelos y superficies.
- Utiliza componentes reutilizables y configurables.
- Evita dependencias rígidas entre herramientas y escenas.
- Respeta los archivos .meta y GUID.
- No modifiques innecesariamente ProjectSettings ni los paquetes existentes.
- Conserva las pruebas automáticas anteriores.
- Agrega pruebas para herramientas correctas e incorrectas, avance gradual, interrupción de limpieza y prevención de conteo duplicado.

## 10. Alcance

No implementes todavía:

- Transporte de muebles.
- Economía.
- Tienda.
- SinRastro.
- Contratos completos.
- Sistema de guardado.
- Segundo nivel.
- Modelos visuales definitivos.

Concéntrate exclusivamente en lograr un sistema de limpieza sólido, reutilizable y satisfactorio.

## 11. Entregable

Al finalizar, genera Documentation/ReporteHito2.md con:

- Archivos creados y modificados.
- Explicación técnica del sistema de limpieza.
- Controles.
- Pruebas automatizadas y resultados reales.
- Limitaciones conocidas.
- Instrucciones exactas para probar la escena desde Unity.
- Recomendaciones para mejorar la sensación de limpieza.

No declares el hito completado hasta que el usuario haya realizado sus pruebas manuales.

Comienza implementando el Hito 2 directamente en el proyecto existente.