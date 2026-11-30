# Sombra del jugador

Fecha: 26 de octubre de 2026. Ajuste aditivo del prototipo actual, sin iniciar otro hito.

## Comportamiento

El jugador proyecta una silueta humana con cabeza, torso, cadera, brazos y piernas. Se orienta con el cuerpo del FPS, independientemente de la inclinación de la cámara. Los brazos y las piernas se mueven de forma sencilla según el desplazamiento real; al detenerse regresan suavemente a reposo.

La postura sigue la altura del CharacterController: de pie mide 1.8 m y al agacharse se adapta a 1.05 m, flexionando las piernas y adelantando el torso. Al saltar, la silueta sube con el jugador. Las luces y los obstáculos existentes determinan dónde se proyecta la sombra.

El cuerpo tiene 11 MeshRenderers configurados en ShadowsOnly y material URP/Lit opaco. No se dibuja como un cuerpo visible en primera persona. No añade colliders, Rigidbody, cámaras ni materiales instanciados por fotograma. La geometría provisional usa mallas integradas de Unity; no se incorporaron paquetes ni modelos externos.

## Archivos

Modificados en esta entrega:

- `Assets/_Project/Scripts/Player/FirstPersonController.cs`: añade PlayerShadow al activar un FPS que todavía no lo tenga.
- `AGENTS.md`: conserva la decisión de usar una silueta que solo proyecta sombras.

Creados, con sus metadatos correspondientes bajo Assets:

- `Assets/_Project/Scripts/Player/PlayerShadow.cs`: carga e instancia el cuerpo, sigue la cápsula y calcula el movimiento de la silueta.
- `Assets/_Project/Scripts/Player/PlayerShadowBody.cs`: referencias explícitas de las partes y cálculo de postura.
- `Assets/_Project/Resources/Player/SombraJugador.prefab`: cuerpo reutilizable con sus 11 renderers.
- `Assets/_Project/Resources/Player/SombraJugador.mat`: material URP/Lit, incluido en las compilaciones mediante la referencia del prefab.
- `Assets/_Project/Tests/PlayMode/PlayerShadowTests.cs`: cuatro pruebas de integración.
- Este reporte y los archivos `Documentation/Verification/PlayerShadow*` de resultados y capturas.

La integración ocurre al ejecutar el jugador y también cubre las escenas reconstruidas por los generadores existentes. No fue necesario guardar cambios en ninguna escena, modificar generadores ni actualizar manualmente cada instancia FPS.

## Comprobaciones realizadas

Unity 6000.6.0f1, URP 17.6.0 e Input System 1.20.0, mediante la copia aislada `Temp/Hito2Verification`:

- **Edit Mode: 74 aprobadas, 0 fallidas.** Incluye las comprobaciones de escenas, objetivos, prefabs de sillas y economía existentes.
- **Play Mode: 62 aprobadas, 0 fallidas, 1 omitida.** Las cuatro pruebas nuevas verifican renderers exclusivos de sombras y ausencia de física adicional; activación sin duplicados; agacharse y recuperar altura manteniendo los pies; independencia de la inclinación de cámara; movimiento de piernas; salto y aterrizaje; presencia en los dos niveles oficiales y destrucción del cuerpo anterior al cambiar de escena.
- Se mantuvieron las pruebas de movimiento, limpieza, transporte y apilado de las 24 sillas, finalización de contratos, pagos únicos, compras y persistencia. Usan perfiles temporales.
- La prueba omitida es la existente sobre captura física del cursor mediante Escape/clic, que Unity batch no puede comprobar.
- **Revisión visual en Play Mode con Direct3D 11:** entrada desde SinRastro al contrato 2, con un perfil temporal. Se capturaron las posturas de pie y agachado bajo el sol real de la quinta. La comparación entre fotogramas con el cuerpo activo e inactivo detectó su sombra en ambas posturas; el material dispone del pase ShadowCaster.
- **Auditoría de archivos:** el único asset previo modificado es FirstPersonController.cs. Escenas, GUID existentes, sillas y sus escalas, materiales anteriores, economía, guardado, Packages y ProjectSettings se conservan. Sin metadatos faltantes, GUID duplicados ni comentarios en el C# de esta entrega. La copia verificada coincide con los assets entregados.

Evidencia: `PlayerShadowEditMode.xml`, `PlayerShadowPlayMode.xml`, `PlayerShadowVisual.json`, `PlayerShadowAudit.json`, `PlayerShadow_01_DePie.png` y `PlayerShadow_02_Agachado.png`, dentro de `Documentation/Verification`.

La revisión visual fue automatizada con posiciones de cámara y postura controladas. No se presenta como una sesión manual completa con teclado y mouse ni como una prueba de ejecutable Windows. El aspecto final del personaje y las animaciones detalladas siguen pendientes de la fase de acabado.

## Cómo probar en Unity

1. Detener Play Mode si está activo y esperar a que Unity importe y compile los archivos.
2. Para probar solo este cambio, abrir `Assets/_Project/Scenes/Hito4B_RevisionQuinta.unity` y pulsar Play. Para probar desde campaña, abrir `Hito4A_SinRastro.unity`, continuar la partida y entrar al contrato de Toño cuando esté desbloqueado.
3. Hacer clic en Game, avanzar desde el portón hasta una zona soleada y mirar hacia el suelo con el sol a la espalda. La sombra puede quedar detrás del jugador cuando cambie de orientación o mezclarse con la de paredes, muebles y techos.
4. Caminar con WASD, correr con Shift, saltar con Espacio y mantener Ctrl izquierdo para agacharse. Comprobar que la silueta acompaña el movimiento, reduce su altura al agacharse y cambia su proyección sobre el suelo durante el salto.
5. Recoger una silla con E y comprobar que el transporte, la silueta de destino y los contadores siguen funcionando.
6. En Hierarchy, durante Play, expandir `Jugador FPS > Sombra del jugador`: sus partes deben tener Cast Shadows = Shadows Only y carecer de colliders. Esta instancia se elimina al salir de Play.

Para repetir las pruebas automáticas, abrir Window > General > Test Runner y ejecutar PlayMode. La clase específica es PlayerShadowTests.

## Configuración

El prefab `Assets/_Project/Resources/Player/SombraJugador.prefab` concentra las mallas y el material. Mantener sus referencias, renderers en ShadowsOnly y ausencia de colliders al editarlo.

PlayerShadow usa por defecto una zancada de 1.6 m y suavizado de movimiento 12. Para personalizarlos de forma persistente en un jugador concreto, añadir PlayerShadow a su GameObject fuera de Play Mode y editar esos campos en Inspector; el controlador reutilizará ese componente. No cambiar las velocidades del FirstPersonController para ajustar la animación de la sombra.

Siguiente paso: validar personalmente la lectura de la sombra al recorrer la quinta y el departamento, especialmente cerca de paredes y durante el transporte de muebles.
