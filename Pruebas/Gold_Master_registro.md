# Middle Slash: registro de la prueba de la Gold Master

Se juega con teclado y ratón, sin Unity y desde el ZIP extraído. Rellena solo lo que hayas visto.

> Esta ficha aprueba el ZIP del apartado «Versión probada». La versión actual es posterior y todavía no se ha jugado entera.

## Versión actual, pendiente de jugar

| Campo | Valor |
|---|---|
| ZIP | `Builds/Middle Slash.zip` |
| SHA-256 | `9FA2DC5951C51620909AF06BAB7F18A58A209AB33E906132678204FF98107936` |
| Ejecutable | `Middle Slash/Middle Slash.exe` |
| Cambios | Nombre del juego, aviso de llave perdida y enemigos más agresivos en las islas 5 a 8 |
| Comprobado | Build sin errores y arranque de 15 segundos sin gráficos. En el editor, el agente supera las islas 5 a 8 |
| Falta | Un recorrido completo de una persona |
| Registro de la partida | `%USERPROFILE%\AppData\LocalLow\UOC TFM\Middle Slash\Telemetry` |

## Versión probada

| Campo | Valor |
|---|---|
| ZIP | `Builds/MiddleSlash-Windows-2026-12-24-GM.zip` |
| SHA-256 | `3EAD7F6D6C592C8B98D7C5B4761D8F62FD6EEEE318EF0B78DD3AA842BC1507E0` |
| Código | Revisión `b84d4c9` con cambios locales sin confirmar |
| Carpeta de extracción | `Builds/GM-2026-12-24` |
| Sistema | Windows 11 Home 10.0.26300, 64 bits |
| Equipo | Ryzen 5 5600H, RTX 3060 Laptop, 64 GB de RAM |
| Fecha y hora de la prueba | 24 de diciembre de 2026, de 16:49 a 17:00 |

## Comprobado antes de jugar

| Comprobación | Dónde | Resultado |
|---|---|---|
| Build | Unity 6000.3.5f2, Windows de 64 bits | 0 errores, 4 avisos; 245 MB, 69 MB comprimida |
| Escenas incluidas | Build | Solo `Title` y `PrototypePEC2` |
| Integridad del ZIP | ZIP | Correcta; extraído en la carpeta indicada |
| Arranque de 20 segundos sin gráficos | ZIP extraído | Sin errores ni excepciones |
| Recorrido automatizado, con el mismo código | Editor | 8 de 8 islas en 326 segundos, dos caídas, 0 errores del juego |
| Reglas del núcleo, con el mismo código | Editor | 25 de 25 |
| Casos en juego (cuaderno, caída, golpe, pausa, reinicio), con el mismo código | Editor | 9 de 9 |
| Ayuda al puntero y acciones fuera del círculo | Editor | Correcta |

El arranque sin gráficos no comprueba imagen, sonido ni controles.

## Recorrido

| Paso | Qué hacer | Qué debe pasar | Resultado |
|---|---|---|---|
| 1. Arranque | Abrir `AberracionPEC2.exe` y pulsar Jugar | Menú, imagen, sonido y controles bien | Correcto: sin errores en el registro; el autor confirma imagen y sonido, y completó la campaña con teclado y ratón |
| 2. Isla 1 | Abrir la mente con E y fusionar dos acciones iguales | El puntero se coloca sobre la acción a la que te diriges | Superada en 31 s, con una fusión. Ayuda al puntero comprobada en el editor |
| 3. Isla 2 | Enfundar, correr y saltar | Correr solo funciona con el arma enfundada | Superada en 31 s |
| 4. Isla 3 | Quedarse quieto unos 3 segundos | Llega la Calma y se van las distracciones | Superada en 16 s |
| 5. Isla 4 | Vencer y cruzar los tramos frágiles | Se abre la puerta | Superada en 49 s |
| 6. Isla 5 | Vencer al Resistente | La puerta se abre | Superada en 43 s, con un derribo |
| 7. Isla 6 | Encadenar golpes al mismo enemigo | Aparecen Focus e hiperfoco | Superada en 39 s. El hiperfoco apareció en las islas 5 y 8, no en esta |
| 8. Isla 7 | Vencer al Lanzador | La puerta se abre | Superada en 44 s |
| 9. Isla 8 | Vencer a los refuerzos y salir | Cinemática final y vuelta al menú | Superada en 252 s, con tres repeticiones. El autor confirma la cinemática final |
| 10. Reinicio | Cerrar y abrir otra vez | Arranca sin errores | Correcto: el ejecutable arrancó dos veces sin errores, una sin gráficos y otra en la partida del autor |

## Provocar a propósito

| Prueba | Cómo | Qué debe pasar | Resultado |
|---|---|---|---|
| Derribo | Dejarse golpear (isla 5) | Cae el personaje y se rompen baldosas; no hay barra de salud | Cinco derribos registrados; el autor no señala fallos |
| Caída | Guardar una acción en el cuaderno y saltar al vacío (isla 4 o posterior) | Se repite la isla; el cuaderno se conserva; la energía gastada no vuelve | Tres repeticiones de isla tras un derribo. Que el cuaderno se conserva y la energía no vuelve se comprobó en el editor |
| Expulsión | Dejar que una acción salga del círculo | Sigue entera 4 segundos, se apaga en 1 y se puede atrapar con E | 75 acciones desplazadas. Los tiempos y el rescate se comprobaron en el editor |
| Pausa | Escape, reiniciar nivel | La campaña vuelve a empezar sin errores | Correcto en el editor y en la build: el autor confirma que reiniciar y salir funcionan |

## Primer recorrido manual

El 24 de diciembre de 2026 el autor jugó antes otro recorrido completo, con una versión anterior del código, y confirmó que funciona. No consta desde dónde se jugó. El resultado válido es el del ZIP definitivo.

## Resultado del ZIP definitivo

| Campo | Valor |
|---|---|
| Islas completadas | 8 / 8, en 8 min 24 s |
| Reapariciones | 3, todas en la isla 8 |
| Derribos | 5: uno en la isla 5 y cuatro en la 8 |
| Errores bloqueantes | Ninguno registrado; la campaña llegó al final |
| Otras incidencias | Ninguna señalada por el autor |
| Resultado general | Aprobado |

El juego anota islas, repeticiones y derribos en `%USERPROFILE%\AppData\LocalLow\UOC TFM\Aberracion PEC2\Telemetry`. El archivo más reciente es el de la última partida.

### Incidencias

| Isla | Pasos | Esperado | Observado | Gravedad |
|---|---|---|---|---|
| | | | | |
