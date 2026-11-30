# AMPLIACIÓN OBLIGATORIA DEL HITO 4D — MENÚ INTEGRADO DURANTE LA PARTIDA

Necesito ampliar el alcance del menú de pausa solicitado en el Hito 4D.

El objetivo es que el jugador tenga acceso a un menú completo durante cualquier misión, inspirado en la comodidad de PowerWash Simulator.

No quiero únicamente un menú con Continuar, Opciones y Salir.

Quiero que SinRastro funcione también como centro de operaciones accesible desde cualquier nivel.

## 1. Menú integrado con Escape

Al pulsar Escape durante una misión, detener el juego, desbloquear el cursor y mostrar un menú completo.

Secciones obligatorias:

- Continuar.
- Contratos.
- Tiendita.
- Mi empresa.
- Mensajes.
- Opciones.
- Guardar partida.
- Guardar y salir.

Todas deben ser funcionales, no botones decorativos.

El jugador debe poder navegar entre estas secciones sin abandonar innecesariamente la escena actual.

## 2. Contratos y cambio de nivel

Desde el menú de pausa, permitir consultar los tres contratos.

Mostrar:

- Nombre y cliente.
- Estado de desbloqueo.
- Progreso guardado de cada misión.
- Recompensa.
- Estado de finalización.
- Opción Continuar o Iniciar/Reiniciar.

Al seleccionar otro contrato:

1. Guardar automáticamente la misión actual mediante el sistema de checkpoints del Hito 4D.
2. Validar que el guardado fue exitoso.
3. Mostrar una transición de carga.
4. Cargar el contrato seleccionado.
5. Restaurar su checkpoint si existe.
6. Conservar dinero, mejoras, extras, progreso y pagos.

Si el guardado falla, no cambiar de escena ni descartar el progreso.

Respetar los requisitos de desbloqueo de campaña.

Los contratos completados pueden repetirse, pero nunca generar pagos adicionales.

No borrar el progreso de otro contrato al cambiar de nivel.

## 3. Tiendita dentro de las misiones

El jugador debe poder abrir la Tiendita desde el menú Escape sin regresar al menú principal.

Debe poder:

- Consultar todas las ramas de mejoras.
- Revisar su saldo.
- Comprar mejoras.
- Ver estadísticas actuales y siguientes.
- Confirmar compras.
- Volver a la misión actual.

Las compras deben utilizar el mismo sistema persistente de SinRastro.

No crear una economía independiente.

Los cambios deben aplicarse inmediatamente al reanudar la partida.

Ejemplo: si compro una esponja mejorada en mitad de una misión, al cerrar el menú puedo utilizarla sin reiniciar el contrato.

Toda compra confirmada debe guardarse de forma segura antes de considerarse exitosa.

## 4. Mi empresa y Mensajes

Desde el menú integrado permitir consultar:

- Dinero disponible.
- Contratos completados.
- Reputación.
- Mejoras adquiridas.
- Mensajes de clientes.
- Historial de contratos.

Reutilizar los sistemas y datos existentes de SinRastro.

No duplicar la lógica de campaña.

## 5. Pausa y navegación

Mientras el menú esté abierto:

- No debe avanzar el tiempo de juego.
- No deben caer ni desplazarse muebles con físicas.
- No debe continuar la limpieza.
- No deben registrarse interacciones.
- El mouse debe poder utilizarse normalmente.
- No deben ejecutarse acciones de juego al interactuar con botones.
- Las animaciones de interfaz deben funcionar aunque el mundo esté pausado.

Cerrar el menú debe recuperar correctamente la cámara, los controles y el estado anterior.

El menú debe funcionar durante el transporte de muebles, la limpieza y cualquier otra actividad normal.

## 6. Experiencia satisfactoria

Quiero que el jugador sienta que puede administrar su empresa en cualquier momento.

Priorizar:

- Navegación rápida.
- Pocos clics.
- Transiciones suaves.
- Información clara.
- Guardados confiables.
- Compras con retroalimentación satisfactoria.
- Cambio de contrato cómodo.
- Mejoras aplicadas inmediatamente.
- Ausencia de pantallas de carga innecesarias.

No convertir el menú en una interrupción frustrante.

El estilo artístico final se realizará durante el Hito 5, pero el flujo completo debe quedar implementado ahora.

## 7. Integración técnica

Preferir reutilizar los componentes, modelos de datos y lógica de SinRastro existentes, con una presentación adaptada al menú de pausa.

No mantener dos implementaciones independientes de la tienda, los contratos o los mensajes.

La interfaz puede tener dos modos de presentación: centro de operaciones inicial y menú superpuesto durante la partida.

Conservar el sistema de guardado completo especificado en el prompt principal del Hito 4D.

## 8. Pruebas obligatorias

Verificar:

1. Escape abre el menú en los tres niveles.
2. Se puede comprar una mejora y continuar limpiando.
3. Se puede cambiar del nivel 3 al nivel 2 sin perder progreso.
4. Se puede regresar al nivel 3 y recuperar exactamente su checkpoint.
5. Las máscaras de manchas parcialmente limpiadas se restauran.
6. Los muebles soltados, cargados y colocados conservan su estado.
7. Los extras no reaparecen si ya fueron recogidos.
8. Las compras no se duplican.
9. Los pagos no pueden repetirse.
10. El cursor y los controles funcionan al reanudar.
11. Se pueden consultar mensajes y estadísticas sin alterar la misión.
12. El guardado y cambio de escenas funcionan también en una compilación Windows.

Documentar este menú integrado dentro de:

Documentation/ReporteHito4D_PausaGuardadoYMejoras.md

Esta ampliación es obligatoria para considerar completo el Hito 4D.

No comenzar el Hito 5 ni declarar aprobado el sistema sin validación personal del usuario.
