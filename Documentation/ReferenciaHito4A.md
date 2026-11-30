# AQUÍ NO PASÓ NADA — HITO 4A: SINRASTRO, ECONOMÍA Y GUARDADO

El usuario ha probado y aprobado la revisión del departamento del Hito 3.5.

La distribución actual del nivel 1 es satisfactoria. Los detalles artísticos restantes se corregirán durante el Hito 5.

## 1. Preparación

Antes de implementar:

- Revisa el estado del repositorio y los reportes anteriores.
- Crea un commit estable del Hito 3 y su revisión 3.5, sin incluir archivos temporales.
- Consulta el GDD v0.5 y AGENTS.md.
- Conserva todas las mecánicas ya aprobadas.
- Utiliza Unity 6000.6.0f1 y URP.
- No incluyas comentarios dentro del código C#.

La escena aprobada del primer contrato es:

`Assets/_Project/Scenes/Hito3_5_LaPedaDelViernes.unity`

Esta será la versión oficial del nivel 1 en la campaña.

No utilizar la escena original del Hito 3 como nivel principal.

## 2. Objetivo principal

Implementar un sistema de gestión de empresa que permita:

1. Abrir la aplicación SinRastro.
2. Consultar contratos.
3. Aceptar y comenzar una misión.
4. Completarla.
5. Recibir dinero.
6. Comprar mejoras.
7. Guardar el progreso.
8. Volver a SinRastro.

El sistema debe ser modular y reutilizable para futuras misiones.

## 3. Interfaz SinRastro

Crear una escena de administración independiente.

La interfaz representará una aplicación de celular ficticia con cuatro secciones:

- Contratos.
- Tiendita.
- Mensajes.
- Mi empresa.

Utilizar Canvas y TextMeshPro.

El estilo debe ser caricaturesco, legible y coherente con la identidad visual del proyecto.

No implementar un teléfono físico animado.

## 4. Contratos

Crear una estructura de datos mediante ScriptableObjects.

Cada contrato tendrá:

- Identificador único.
- Nombre.
- Cliente.
- Descripción.
- Recompensa.
- Escena.
- Estado de desbloqueo.
- Estado de finalización.

Contrato 1: La peda del viernes.

Pago base: $350.

Contrato 2: La carnita se salió de control.

Pago base: $850.

El segundo contrato aparecerá bloqueado hasta completar el primero.

Por ahora, el segundo nivel todavía no existe. Mostrarlo en la interfaz como bloqueado y dejar preparada su integración posterior.

## 5. Economía

Implementar:

- Saldo.
- Recompensas por contrato.
- Compras.
- Comprobación de fondos.
- Prevención de compras duplicadas.

Las recompensas solo podrán cobrarse una vez por contrato.

Repetir contratos deberá ser posible, pero no generará dinero adicional.

Preparar la infraestructura para bonificaciones opcionales de $50 por objetivo secundario, con un máximo de tres en el contrato 1 y cinco en el contrato 2.

Si es necesario introducir esos objetivos en la escena del primer contrato, hazlo sin modificar los 16 residuos, 7 manchas y 2 muebles obligatorios.

Los objetivos secundarios no deben bloquear la finalización de la misión.

## 6. Tienda

Implementar inicialmente dos mejoras:

Esponja reforzada:
- Precio $250.
- Limpieza 25 % más rápida.

Trapeador profesional:
- Precio $400.
- Limpieza 25 % más rápida.

Las mejoras deben aplicarse al sistema existente de herramientas sin duplicar componentes de limpieza.

Después de comprar una mejora, deberá permanecer activa en todas las misiones posteriores.

## 7. Guardado

Implementar guardado JSON en Application.persistentDataPath.

Persistir:

- Dinero.
- Contratos completados.
- Contratos desbloqueados.
- Mejoras compradas.
- Mensajes desbloqueados.
- Bonificaciones cobradas.

Guardar al finalizar contratos y realizar compras.

Evitar pagos duplicados si se repite una misión.

Gestionar correctamente archivos inexistentes, datos inválidos y versiones anteriores del guardado.

No es necesario guardar el progreso de limpieza a mitad de un contrato.

## 8. Flujo de juego

El flujo debe ser:

SinRastro → Seleccionar contrato → Jugar misión → Resultados → Cobrar → Regresar a SinRastro.

Integrar la escena aprobada del Hito 3.5.

El botón de volver al inicio debe llevar a SinRastro cuando se acceda desde la campaña.

La pantalla de resultados debe mostrar el pago recibido y diferenciarlo de una misión repetida que ya no genera dinero.

Asegurar que iniciar una partida nueva y cargar el progreso existente funcionen correctamente.

## 9. Pruebas

Mantener las pruebas anteriores.

Agregar pruebas para:

- Desbloqueo de contratos.
- Cobrar solamente una vez.
- Repetir una misión.
- Comprar mejoras.
- Rechazar compras sin dinero suficiente.
- Evitar compras duplicadas.
- Persistencia tras reiniciar el juego.
- Aplicación real de mejoras.
- Navegación entre SinRastro y el contrato.
- Finalización y regreso al menú.
- Conservación de las mecánicas del nivel 1.

## 10. Límites

No desarrollar todavía:

- Segundo escenario.
- Tercer escenario.
- Modelos definitivos.
- Animaciones finales.
- Iluminación final.
- Nuevas mecánicas de limpieza.
- Multijugador.

No modificar la distribución del departamento aprobado.

## 11. Entrega

Crear `Documentation/ReporteHito4A.md`.

Documentar los archivos creados y modificados, pruebas ejecutadas, limitaciones, pasos de verificación manual y cualquier configuración necesaria.

No declarar aprobado el Hito 4A hasta que el usuario lo pruebe manualmente.

Comienza implementando directamente sobre el proyecto existente.