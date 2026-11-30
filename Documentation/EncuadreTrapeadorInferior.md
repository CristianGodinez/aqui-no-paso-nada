# Hito 5C — Trapeador desde el borde inferior

> El encuadre de este documento se conserva. El modelo y las mechas se actualizaron después con físicas: [TrapeadorAlgodonConFisicas.md](TrapeadorAlgodonConFisicas.md). Las capturas de esta carpeta corresponden al cabezal anterior.

Revisión de encuadre sobre Unity 6000.6.0f1 y URP 17.6.0. Sustituye únicamente la pose del trapeador descrita en PresentacionFPS_Hito5C.md.

## Cambio

El anclaje anterior estaba fuera del lateral derecho y la longitud del mango se recalculaba como la distancia desde el cabezal hasta ese punto. Esto producía la diagonal demasiado horizontal y el mango que parecía alargarse.

Ahora el anclaje está debajo del encuadre. Se calcula una orientación compatible con la longitud FPS fija, manteniendo el cabezal en el contacto físico del piso. El mango cruza primero el borde inferior alrededor del 77 % del ancho y el extremo próximo queda fuera de la imagen. En reposo se recoge bajo y hacia la derecha. Se utiliza el mismo modelo, con sus mismas mallas y materiales, sin manos o brazos FPS.

Las pasadas visuales son cortas y continuas: máximo 3.5 cm lateral y 8 cm longitudinal, reducidos cerca de los pies u obstáculos. La inclinación acompaña la trayectoria del cabezal. No se mueve la cámara, el impacto del raycast, los UV ni el pincel para encuadrar. El barrido visual conserva sus 1.15 ciclos/s; la limpieza mantiene sus velocidades, radios, mejoras y alcance de 2.5 m. Los cuatro niveles de trapeador, incluido industrial, usan esta misma presentación compartida.

## Configuración y archivos

En `Assets/_Project/Resources/Tools/RespuestaHerramientas.asset`:

| Campo | Valor | Uso |
|---|---|---|
| `mopOutsideViewport` | (0.79, -0.04, 0.50) | Anclaje ligeramente bajo la pantalla; cruce inferior aproximado 0.77 |
| `mopFirstPersonHandleLength` | 2.1 m, constante | Longitud completa de la representación FPS, en gran parte recortada por pantalla; no se recalcula según el objetivo |
| `mopIdleViewport` | (0.74, 0.24, 0.95), conservado | Reposo bajo a la derecha |
| `mopStroke` | (0.035, 0.003, 0.08) m | Recorrido visual corto |
| `mopFrequency` | 1.15 Hz, conservado | Ritmo de la animación |

El anclaje X no equivale exactamente al punto donde el segmento cruza el borde: se mide el cruce de la línea proyectada en Game View. La Z configurable es la profundidad de referencia del anclaje; el cálculo ajusta su profundidad para orientar el mango de longitud constante. No cambia la longitud entre pasadas. La representación corporal de sombra conserva su propia longitud de 1.8 m y su agarre; todas las vistas FPS mantienen sombras desactivadas.

Modificados:

- `Assets/_Project/Scripts/Tools/MopFirstPersonPose.cs`: anclaje inferior y orientación de mango fijo; se conserva el apoyo del cabezal.
- `Assets/_Project/Scripts/Tools/ToolResponseSettings.cs` y su asset: configuración anterior.
- `Assets/_Project/Tests/PlayMode/Hito5CSensationTests.cs`, `.Framing.cs` y `.Grip.cs`: nueva carpeta de evidencia y expectativas de borde inferior/longitud constante.
- `AGENTS.md`, `Documentation/PresentacionFPS_Hito5C.md` y `Documentation/ReporteHito5C_SensacionDeLimpieza.md`: decisión vigente y enlaces.

Creado con su `.meta`: `Assets/_Project/Tests/PlayMode/Hito5CSensationTests.MopBottom.cs`. No se modifica el prefab del trapeador, la sombra corporal, las escenas ni los recursos de mejoras.

## Verificación real

| Prueba final | Resultado | Evidencia |
|---|---|---|
| Recursos, unión del mango y geometría de sombra en Editor | **13 / 13**, cero fallos | [Geometry.xml](Verification/TrapeadorInferior/Geometry.xml) |
| Regresión de herramientas, máscara, pausa, E, pilas y checkpoints en los tres contratos | **15 / 15**, cero fallos | [Regresion.xml](Verification/TrapeadorInferior/Regresion.xml) |
| Matriz de encuadre a 1080p | **3 / 3 fixtures**, 36 combinaciones reales | [FinalCases.xml](Verification/TrapeadorInferior/FinalCases.xml) |
| Auditoría | Diez escenas y metadatos originales conservados; sin cambios en limpieza, balance, guardado, SinRastro, Packages o ProjectSettings | [Audit.json](Verification/TrapeadorInferior/Audit.json) |

Las 36 combinaciones corresponden a tres contratos × cuatro niveles de trapeador × tres situaciones. No se contabilizan como 36 métodos independientes de NUnit. El cruce inferior medido queda entre **76.84 % y 77.00 %** del ancho; la longitud se mantiene en 2.1 m con diferencias numéricas inferiores a 0.001 m. Las nueve capturas independientes de sombra conservan el 100 % de los píxeles en la silueta principal.

Las ejecuciones de preparación `Encuadre.xml`, `PlayMode.xml` y `Final1080.xml` conservan los fallos de selección del punto de prueba descritos debajo. Los resultados finales son los enlazados en la tabla.

Las pruebas se ejecutan en Play Mode desde SinRastro, en la copia aislada `Logs/Hito4CVerification`, con perfiles temporales e Input System simulado. Se compran las mejoras con el sistema real en esos perfiles y se reinicia el contrato de prueba entre niveles. No se utiliza la partida personal ni se cierra su Unity.

Se comprueba que el segmento alcanza el borde inferior sin cambiar de longitud, cruza entre 75–80 %, el cabezal queda a menos de 5.5 cm de la altura del contacto y a menos de 12 cm en el plano, y no se crea anatomía FPS. Los casos al límite están a aproximadamente 2.47 m de los 2.5 m existentes. Las pruebas de limpieza verifican además máscara local, E, pausa, audio y checkpoint parcial; las de sombra siguen independientes.

Durante la preparación se afinó el recorrido de prueba: esperar sobre un único píxel ya limpio deja de producir contacto válido, como debe suceder; el recorrido ahora busca suciedad pendiente. La detección de muebles del recorrido se ajustó para incluir tableros finos situados sobre el piso. Estos cambios afectan únicamente a la instrumentación de prueba.

## Clip y capturas

[Ver clip de 1080p con HUD y audio nativo](Verification/TrapeadorInferior/Trapeador1080.mp4).

270 fotogramas a 30 fps, aproximadamente 9 s. Tres tramos: 0–3 s mancha cercana; 3–6 s al límite del alcance; 6–9 s junto a un mueble. Cada tramo incluye reposo, entrada al contacto y varias pasadas. Para grabar se eligen manchas con suciedad pendiente y posiciones libres del jugador, evitando obstáculos entre la cámara y el mango; no se ocultan muebles ni se modifica su colisión. La captura corresponde al trapeador normal en la quinta; industrial y los demás niveles están cubiertos por las capturas y mediciones. No se añade audio en edición.

- [Cercana](Verification/TrapeadorInferior/contrato-02_Nivel0_Caso0_1080.png).
- [Al límite](Verification/TrapeadorInferior/contrato-02_Nivel0_Caso1_1080.png).
- [Junto a un mueble](Verification/TrapeadorInferior/contrato-02_Nivel0_Caso2_1080.png).
- [Industrial al límite](Verification/TrapeadorInferior/contrato-02_Nivel2_Caso1_1080.png).
- [Mediciones de encuadre por nivel](Verification/TrapeadorInferior/contrato-02_Encuadre1080.json).
- [Datos del clip y audio](Verification/TrapeadorInferior/Media.json).

## Probar personalmente

1. Salir de Play, esperar la importación y abrir `Assets/_Project/Scenes/Hito4A_SinRastro.unity`. No regenerar escenas.
2. Entrar a la quinta, fijar Game View a 1920 × 1080 y pulsar 3. Mirar al frente y al piso: la herramienta debe reposar baja a la derecha.
3. Limpiar una mancha cercana, alejarse hasta justo antes de «Acércate para limpiar» y repetir junto a una silla o mesa. El mango debe entrar por abajo alrededor del 77 %, mantener su longitud y acompañar el cabezal apoyado.
4. Comparar con el industrial si ya está comprado. Pulsar Esc durante una pasada, soltar el clic y continuar: reposo hasta otro contacto válido.

La evidencia procede de recorridos automatizados en Play Mode y de la cámara de Game View renderizada a 1080p; no se presenta como una sesión manual con captura nativa del cursor. Queda la valoración personal del encuadre y del tacto durante una partida prolongada. No se realizó una compilación nueva de Windows.
