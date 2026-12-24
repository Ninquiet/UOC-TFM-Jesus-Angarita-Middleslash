# Prototipo de pensamientos

El sistema está en la campaña, `Assets/Scenes/PrototypePEC2.unity`, y en la escena de pruebas `Assets/Scenes/ThoughtsPrototype.unity`.

## Familias

- Rojo y con puntas: Atacar.
- Azul y redondo, movimiento: Esquivar, Saltar, Correr y Enfundar. Esquivar comparte impulso con Atacar.
- Amarillo, entorno: Romper, Recoger y Observar.
- Gris, distracciones: Mirar la flor, Mirar el insecto y Tararear. No dan ventaja y ocupan sitio en el círculo. Al alcanzar la calma se disuelven y dejan de aparecer mientras dura.

Mantener señalada una acción de Atacar con varios usos carga uno cada 0,5 segundos. Al soltar, el personaje encadena un golpe rápido por uso cargado; con tres o más, el último es el golpe pesado.

Usar una acción da impulso a su familia. Mientras dura, sus pensamientos aparecen antes, viajan más rápido, resisten mejor el reemplazo y ocupan más círculo. Su zona se llena de energía; las demás se apagan y se vuelven más lentas. El impulso se mantiene 6 segundos sin usos y luego decae.

## Campaña

- Saltar aparece ante un abismo que se pueda cruzar, y Correr cuando el suelo está a punto de caer o empieza un tramo frágil. Correr exige tener la espada enfundada; desenfundarla corta la carrera.
- Las cajas inspiran Romper. Al romperse dejan un fragmento que inspira Recoger y da 1 de energía.
- Calma, Chaos y la revisión están disponibles desde la primera isla. Chaos crece hasta que el jugador se queda quieto y completa Calma; un aviso lo recuerda hasta que lo consigue por primera vez.
- En la isla de Calma hay que quedarse quieto dentro del círculo de luz; el anillo dorado muestra el avance y al completarse se encienden las flechas de salida.
- Al quedarse quieto, las ondas alrededor del personaje pasan de agitadas a serenas y doradas. Tiempos en `CalmWaves`.
- La primera isla enseña la mente en cuatro pasos: arrastrar hasta Atacar, abrir con E, combinar dos iguales y romper la esfera con el resultado.
- Orden de las islas: mente, enfundar y correr, Calma, saltos, y después los enemigos que atacan.
- Al dejar atrás cada isla la mente crece: energía 5, combinar 4, cuadernito 3, combinar 5, energía 7 y combinar 6.
- Los enemigos de la isla siguiente se preparan al abrirse la puerta, fuera de cámara; los refuerzos de la última isla caen desde arriba.
- Al caer se conserva la energía que había al llegar a la isla.

## Inicio

- La portada es la escena `Title`: Jugar, Controles y Salir. Jugar carga `PrototypePEC2`, que empieza con la cinemática, que se salta con Espacio, Intro o Escape.
- Reiniciar nivel entra directo al juego, sin portada ni cinemática.
- `Opening` en `PrototypePEC2` reúne todo: `OpeningCinematic` (altura y duración de la caída), `SwordSummoning` (distancia a la que aparece la espada) y `CinematicFrame` (alto de las franjas).
- `MeleeAttack.slashExtension` define cuánto se extiende la estela de la espada, que también es la zona que golpea.

## Sonido y cielo

- Los sonidos y ritmos son los WAV de `Assets/Prototype/Audio`, asignados en `SoundBank.asset`. Para cambiar uno basta con sustituir su archivo conservando el nombre.
- `MusicBeat`, `MusicFight` y `MusicMind` duran 8 segundos a 120 pulsaciones por minuto y suenan a la vez: base, combate y mente. Sus sustitutos deben durar lo mismo.
- F4 silencia todo el audio.
- La escena `PurpleDesert` es el origen del cielo. Su foto 360 es `Assets/Prototype/Art/Sky/PurpleDesert360.png` y se muestra con el material `PurpleDesertSky`.

## Controles

- WASD mueve al personaje.
- Pulsa clic izquierdo en cualquier posición: aparece un puntero luminoso en el centro del círculo. Mantén pulsado, mueve el ratón hacia una acción y suelta para ejecutarla. Soltar sin salir de la zona central no ejecuta ninguna acción.
- Atacar permite continuar el combo existente mediante nuevas selecciones.
- La asistencia de ataque cubre 360 grados alrededor del personaje. Entre candidatos visibles y al alcance, prioriza al enemigo con Focus acumulado; sin Focus, considera ángulo y distancia.
- Esquivar avanza en la dirección de movimiento; si estás quieto, hacia delante. Tiene recuperación y protección temporal.
- Con el arma desenfundada, Enfundar aparece como pensamiento a los 2 segundos de no tener ninguno en el círculo ni en camino, y antes si entras en revisión o no hay enemigos vivos a menos de 6 metros. Nace del propio personaje, tarda 2,5 segundos en llegar y no pierde probabilidad por el impulso de otra familia. Los guardados en el cuadernito no cuentan.
- El límite de la mente solo se ve durante la revisión.
- El círculo queda tenue mientras no se usa y se hace visible al mantener clic. Los pensamientos llegan desde sus fuentes del escenario como espíritus blancos.
- E abre y cierra la revisión en cualquier momento, también en movimiento. El puntero nace sobre el personaje. Al completar Calm (3 segundos quieto) aparece un recordatorio sobre él.
- Escape pausa y abre el menú, con Reiniciar nivel y Salir del juego; Escape de nuevo vuelve a la partida, también a la revisión.
- El ratón del sistema está oculto y capturado: solo aparece en el menú. Al jugar, su movimiento dirige el puntero luminoso, que solo existe mientras se elige una acción o se organiza.

## Organizar con Calm

Pulsa E. El mundo no se detiene, pero quedarse quieto lo ralentiza con Calm. En revisión, arrastra los iconos con clic izquierdo:

- A otra dirección del círculo para reubicarlos.
- Sobre otra acción del mismo tipo para combinarlas, si el límite de combinación lo permite. Al gastar usos la acción encoge, libera puntos de combinación y se puede volver a cargar.
- Al cuadernito, que se abre bajo el círculo, para guardarlas pagando energía. El hueco vacío muestra el coste; en rojo, si no alcanza.
- Desde el cuadernito al círculo o fuera de él para recuperarlas.
- Fuera del círculo, dentro del límite de la mente: vuelven despacio hacia él, también durante la revisión. Si está lleno, compiten por un hueco como cualquier otra llegada.
- Fuera del límite de la mente para olvidarlas: siguen enteras 4 segundos y se apagan en 1 más; si vuelves a sujetarlas a tiempo, se salvan. El borde se tiñe de rojo al arrastrar hacia allí.
- Con clic derecho sobre una acción, también del cuadernito, se patea: sale volando hacia la esquina y se pierde.

Solo recibir un golpe interrumpe la revisión; se puede volver a abrir enseguida.

El anillo blanco indica duración; el naranja indica presión de otras llegadas. Combinar dos acciones renueva su duración.

Con el círculo lleno, el pensamiento que llega marca con arcos de su color la acción a la que se dirige. Si la reemplaza, ocupa su hueco y la expulsa hacia fuera. Si la acción resiste, aparece un escudo dorado y el recién llegado rebota.

Una acción organizada resiste más, pero puede ser desplazada. Los sectores de selección se estrechan al acumular acciones.

Durante la revisión ninguna acción se usa ni pierde duración, salvo las que se desvanecen fuera del límite. Si un golpe la interrumpe, el clic tarda 0,3 segundos en volver a ejecutar acciones.

Al entrar en revisión dejan de generarse pensamientos. Los que ya están en camino sí llegan, y Enfundar puede nacer justo al entrar.

El límite de combinación indica cuántas acciones iguales caben en una. Empieza en 3. Durante la revisión, los puntos sobre cada acción muestran las plazas ocupadas y libres. Al arrastrar, un halo claro señala dónde se puede combinar; un anillo rojo con candado, que se superaría el límite. Si se suelta igualmente, las dos acciones chocan, se separan y ninguna se pierde.

Cada acción normal permite un uso y luego se rompe. Al fusionarse, cada acción normal aporta el doble: dos fusionadas permiten 4 usos y tres, 6. Las que ya estaban fusionadas aportan los usos que les quedan, sin restaurar los consumidos. La acción crece con cada fusión. El número junto al icono indica cuántos quedan. El rango aumenta la resistencia al desplazamiento y la duración; no modifica el daño.

La duración temporal sigue disminuyendo dentro del círculo. Al agotarse, una acción pierde un rango, conservando como máximo los usos que corresponden a ese rango; en rango I desaparece. Dentro del límite de la mente, aunque esté fuera del círculo, conserva su duración normal mientras regresa. Más allá del límite se desvanece en 4 segundos, igual que las acciones desplazadas por otras llegadas. Durante el viaje desde el escenario aún no consume duración útil.

Guardar mueve la misma acción al cuadernito; las piezas de energía gastadas bajan desde el indicador y se rompen sobre su página. Allí no envejece. Fuera de la revisión, el cuadernito cerrado asoma por el borde inferior con una cinta del color de cada acción guardada. Recuperarla conserva el rango y los usos restantes, y restaura su duración temporal, sin insertarla automáticamente en el círculo.

## Encuentro

Un enemigo vivo, cercano y visible puede inspirar Atacar o Esquivar. En cada intento hay un 80 % de probabilidad de Atacar y un 20 % de Esquivar. La baliza azul inspira Esquivar al acercarse. Cada fuente tiene un intervalo y un máximo de acciones disponibles. Observar no forma parte del círculo inicial.

Los espíritus salen de la posición real de la fuente, o del límite de la mente si la fuente queda más allá. Se elevan, aceleran hacia el círculo y llegan en 5 segundos. En el último tramo toman el color de su acción y se condensan en su icono.

Derrotar al enemigo libera 1 de energía y envía su llave a la puerta. Abrirla completa el objetivo y libera 1; cruzarla libera 2. La energía se ve siempre arriba a la izquierda. Al ganarla aparece +1 en su origen y un rombo dorado viaja hasta la celda que llena. Si no cabe más, el rombo se disipa. El enemigo reaparece después de un intervalo para permitir repetir el encuentro.

## Ajustes

- `ThoughtSettings.asset`: capacidad del círculo, energía inicial, coste, presión, tiempos de viaje, asentamiento y desvanecimiento, radio del círculo (210) y del límite de la mente (610), opacidad en reposo del círculo (0,12) y de sus iconos (0,45) y umbral de Calm para revisar.
- `ThoughtSettings.asset`, `driftSpeed`: velocidad con la que regresa una acción dejada fuera, en radios del círculo por segundo.
- `ThoughtSettings.asset`, `pointerSensitivity`: velocidad del puntero.
- `ThoughtSettings.asset`, `sizePerUse` y `maximumSize`: tamaño de cada acción según sus usos restantes.
- `ThoughtSettings.asset`, `chargeInterval` y `dissolveDuration`: ritmo de carga de golpes y disolución de las distracciones.
- Componente `CharacterActionStateMachine`, `flurrySpeed` y `flurryLinkDelay`: velocidad del combo cargado y pausa entre golpes.
- Componente `FlurrySlowMotion`: intensidad de la cámara lenta del combo cargado y tiempo que tarda en entrar y salir.
- `ThoughtSettings.asset`, impulso: ganancia por uso, duración, y efecto en cadencia, viaje, resistencia y espacio.
- Una definición `.asset` por acción: familia, icono opcional, color, viaje, duración, resistencia y límites de rango.
- `Scenery/Crate`, `Flower` e `Insect`: prefabs que se pueden colocar en cualquier escena con el sistema; encuentran la sesión por sí solos.
- Componente `TerrainThoughtStimulus`: distancia y anchura de los abismos que inspiran Saltar y aviso de derrumbe.
- Componente `WanderingThoughtStimulus`: cada cuánto se te ocurre Tararear.
- Componente `ThoughtWorldProgress`: lo que crece la mente al terminar cada isla.
- Componente `CharacterSprint`, en Movement/Sprint: velocidad y duración de Correr.
- Componente `ThoughtGrowth`, en `ThoughtSystems.prefab`: límite de combinación (3), capacidad de energía (4) y del cuadernito (2). `IncreaseCombinations`, `IncreaseEnergy` e `IncreaseNotebook` los amplían como recompensa de progreso.
- Componentes `ThoughtEmitter`: intervalo y máximo de copias por estímulo.
- Componente `EnemyThoughtStimulus`: alcance, intervalo de comprobación y probabilidad de Atacar.
- Componente `SheatheThoughtStimulus`, en `ThoughtSystems.prefab`: recurrencia, distancia segura, intervalo y probabilidad de Enfundar.
- Componente `CharacterDodge`, en Movement/Dodge del personaje: distancia, duración, recuperación y protección.
- Componentes de recompensas y ciclo del encuentro: energía e intervalo de reaparición.
- Componente Calm existente: curva de ralentización y recuperación.

La configuración está en `Assets/Prototype/Thoughts`. Los sistemas de presentación, interacción, inventario y ejecución están separados en hijos de `Thought systems`.

Focus por actividad, hiperfoco y progresión permanente quedan para la siguiente fase. Esta escena reutiliza la acumulación de Focus para priorizar el objetivo, sin sus bonos de daño, velocidad ni hiperfoco. Las pruebas técnicas verifican funcionamiento; la claridad de la metáfora y la experiencia de juego requieren probarlo con personas.
