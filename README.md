# Aquí No Pasó Nada

Juego universitario de limpieza en primera persona ambientado en fiestas mexicanas. Recoge residuos, limpia manchas y acomoda muebles mientras completas contratos y mejoras tu empresa, **SinRastro**.

![Pantalla de inicio](Documentation/Images/Portada.png)

## Jugar en Windows

1. Descarga [**AquiNoPasoNada-Windows-x64.zip**](https://github.com/CristianGodinez/aqui-no-paso-nada/releases/download/v0.1.1/AquiNoPasoNada-Windows-x64.zip).
2. Extrae **todo el ZIP** en una carpeta.
3. Abre **AquiNoPasoNada.exe**. No necesitas Unity.

Conserva el ejecutable junto a `AquiNoPasoNada_Data`, `UnityPlayer.dll` y las demás carpetas incluidas. Ejecutarlo dentro del ZIP o copiar únicamente el `.exe` no funciona.

La descarga actual se publica como [versión de prueba para amigos](https://github.com/CristianGodinez/aqui-no-paso-nada/releases/tag/v0.1.1).

## Abrir el proyecto en Unity

Requiere **Unity 6000.6.0f1**, con soporte de compilación Windows si quieres crear tu propio ejecutable. Los paquetes URP e Input System están declarados en `Packages/manifest.json`.

```sh
git clone -c core.longpaths=true https://github.com/CristianGodinez/aqui-no-paso-nada.git
```

También puedes usar **Code > Download ZIP** y extraerlo en una ruta corta, por ejemplo `C:/Juegos/AquiNoPasoNada`.

1. En Unity Hub, usa **Add > Add project from disk** y selecciona la carpeta que contiene `Assets`, `Packages` y `ProjectSettings`.
2. Abre el proyecto con la versión indicada y espera la primera importación y compilación de shaders.
3. Abre `Assets/_Project/Scenes/PantallaInicio.unity` y pulsa **Play**.
4. Selecciona **Jugar**, elige un contrato en SinRastro y comienza.

Las escenas ya están preparadas: no hace falta ejecutar generadores. Unity reconstruye `Library` automáticamente.

## Controles

| Acción | Control |
| --- | --- |
| Mover / mirar | WASD / mouse |
| Correr | Shift |
| Saltar / agacharse | Espacio / Ctrl izquierdo |
| Bolsa / esponja / trapeador | 1 / 2 / 3 |
| Recoger, cargar, colocar o soltar | E |
| Limpiar | Mantener clic izquierdo y recorrer la mancha |
| Resaltar tareas pendientes | R |
| Objetivos, extras y pistas | Tab |
| Pausa, ayuda y guardado | Escape |

Al cargar un mueble, sigue el **rastro azul**. La silueta está **verde** cuando puedes colocarlo y **roja** cuando está bloqueado. Apunta cerca de ella y pulsa **E**; fuera de un destino válido, E suelta el mueble con físicas.

## Campaña y guardado

Los tres contratos se desbloquean en orden:

1. **La peda del viernes**: departamento de estudiante.
2. **La carnita se salió de control**: quinta mexicana.
3. **Los XV de la destrucción**: salón de fiestas.

Completa las tareas obligatorias para terminar y cobrar. Los extras son opcionales: recupéralos antes de finalizar si quieres su bono. Repetir contratos no vuelve a pagar.

Cada misión conserva su checkpoint. Dinero, mejoras y opciones se guardan fuera del proyecto; en Windows, bajo `%USERPROFILE%/AppData/LocalLow/DefaultCompany/AquiNoPasoNada`. No se incluyen partidas personales en GitHub ni en la descarga.

En **Opciones**, el control Música permite bajar el fondo o silenciarlo. Si quedan uno o dos objetivos de una categoría, **R** muestra también su dirección y distancia.

## Estado de la revisión

La auditoría del 30 de noviembre de 2026 dejó **404 casos comprobados y 7 omisiones documentadas**, con verificación de desarrollo Windows para perfiles nuevos y existentes. Esto no equivale a garantizar ausencia absoluta de errores ni el mismo rendimiento en todos los equipos.

- [Correcciones de la prueba del 3 de diciembre: música y últimos residuos](Documentation/CorreccionesPruebaCompanero.md)
- [Informe de auditoría](Documentation/AuditoriaFinal.md)
- [Resultados y procedencia de cada caso](Documentation/Verification/GameAudit/AuditResults.json)
- [Historial de revisiones](Documentation/HistorialDePruebas.md)

Los tests de campaña deben ejecutarse con perfiles temporales y en una copia aislada; consulta las instrucciones del proyecto antes de ejecutarlos sobre tu entorno de juego.

Si encuentras un problema, abre un [issue](https://github.com/CristianGodinez/aqui-no-paso-nada/issues) con el nivel, pasos para reproducirlo y, si puedes, una captura.

Los recursos de terceros conservan sus derechos y licencias originales. La publicación del repositorio no les asigna una licencia nueva.
