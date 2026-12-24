import os
from documento import Documento

RAIZ = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..")
F = lambda carpeta, n: os.path.join(RAIZ, "figuras", carpeta, n + ".png")
AUTOR = "Jesús David Angarita Ibarbuen"
d = Documento("Mecánicas de MiddleSlash", "Reglas y valores de la versión actual",
              [AUTOR, "Trabajo final de máster · UOC", "Diciembre de 2026", "Campaña de ocho islas. Línea base `b84d4c9` con cambios locales, después de aplicar las correcciones de las pruebas."], AUTOR)
d.p("Este documento describe cada mecánica **tal como funciona hoy**: sus reglas, sus números y los casos que suelen generar dudas. Los valores se leyeron de la escena de campaña, no de documentos anteriores.")
d.indice()

def mecanica(titulo, idea, reglas, valores=None, ojo=None, imagen=None, salto=False):
    d.h1(titulo, salto)
    d.p(idea)
    d.h3("Reglas"); d.lista(reglas)
    if valores: d.tabla(*valores)
    if ojo: d.aviso("A tener en cuenta.", ojo, "C78A00", "FDF7E6")
    if imagen: d.imagen(*imagen)

d.h1("1. Controles", True)
d.tabla("Qué hace cada entrada", ["Entrada", "Efecto"], [
    ["WASD", "Mover al personaje"], ["Mantener clic y apuntar", "Señalar una acción del círculo"], ["Soltar el clic", "Usar la acción señalada"],
    ["Seguir manteniendo", "Cargar golpes, si la acción es un Atacar con varios usos"], ["E", "Abrir o cerrar la revisión"], ["Arrastrar, en revisión", "Recolocar, fusionar, guardar o recuperar"],
    ["Clic derecho, en revisión", "Expulsar una acción del círculo"], ["Escape", "Pausa: reiniciar nivel o salir"]], [3, 7])

mecanica("2. Pensamientos", "Un pensamiento es una acción que todavía no está disponible. Nace en un objeto del mundo, viaja por la pantalla y trata de entrar en el círculo.", [
    "Solo aparece si su origen se ve en pantalla y está dentro de su alcance.", "Entra por la dirección desde la que llega.", "Cada origen espera un tiempo mínimo antes de inspirar otra vez, y tiene un máximo de copias a la vez.",
    "Durante la revisión no nace ninguno y los que están en camino se detienen.", "Mientras la Calma está completa no aparecen distracciones.", "Puede haber hasta 12 pensamientos fuera del círculo."],
    ("Qué inspira cada acción", ["Acción", "Aparece cuando…", "Espera mínima", "Viaje"], [
        ["Atacar", "hay un enemigo a la vista, a 12 m o menos", "2,5 a 3 s", "5 s"], ["Esquivar", "hay un Resistente o un Lanzador (1 de cada 5 veces)", "5 s", "5 s"], ["Saltar", "hay un hueco de hasta 4 m, a 6 m o menos", "2,5 s", "2 s"],
        ["Correr", "hay baldosas frágiles cerca o el suelo va a caer en menos de 4 s", "9 s", "2 s"], ["Enfundar", "el arma está desenvainada y no queda ningún Enfundar (cada 2 s, o antes si no hay enemigos)", "0,1 s", "2,5 s"],
        ["Romper", "hay una caja a 5–6 m", "7 s", "3 s"], ["Recoger", "hay un fragmento de energía cerca", "3 s", "2,5 s"], ["Mirar la flor", "hay una flor cerca; dos a la vez como mucho", "14 s por flor", "6 s"],
        ["Mirar el insecto", "hay un insecto cerca; dos a la vez como mucho", "16 s por insecto", "6 s"], ["Tararear", "pasan de 18 a 34 s sin enemigos cerca", "4 s", "6 s"]], [2, 5, 1.8, 1.2]),
    "El tiempo de espera no se reduce con la Calma: aunque el mundo vaya lento, los enemigos inspiran al mismo ritmo.")

mecanica("3. El círculo", "Reparte 360 grados entre un máximo de seis acciones. El ancho de cada sector decide lo fácil que es elegirla.", [
    "El límite entre dos acciones vecinas está a medio camino, salvo que una tenga más impulso: entonces gana terreno.", "Las acciones se colocan con al menos 30 grados de separación.", "Con una sola acción, cualquier dirección la elige.", "Usar una acción gasta un uso; sin usos, desaparece.", "Si la acción no se puede hacer en ese momento, no se gasta."],
    ("Duración, usos y resistencia de una acción", ["Fusiones", "Usos", "Duración", "Golpes que aguanta*"], [["Sin fusionar", "1", "28 s", "0 (sale al primero)"], ["Dos unidas", "4", "44 s", "1"], ["Tres unidas", "6", "60 s", "2"], ["Cuatro unidas", "8", "76 s", "3"]], [3, 2, 2, 3]),
    "*Con seis acciones en el círculo y sin otras protecciones. Colocar la acción a mano suma uno. Saltar parte con uno más y Recoger con medio.", (F("comentadas", "e1_ocupacion"), "Dos acciones frente a seis."))

mecanica("4. Choque y desplazamiento", "Ocurre cuando llega un pensamiento y el círculo está lleno.", [
    "El recién llegado presiona a la acción que tiene más cerca de su dirección.", "Cada llegada suma presión y esa presión **no se borra** con el tiempo.", "Si la presión alcanza la resistencia de la acción, esta sale y el recién llegado ocupa su sitio.", "Si resiste, es el recién llegado quien se queda fuera.", "Lo que sale despedido sigue entero 4 segundos y se apaga en 1 más. No se puede usar, pero sí recuperar en la revisión.", "Las familias con impulso desvían las llegadas hacia otras acciones."],
    None, None, (F("comentadas", "e2_choque"), "Una acción normal pierde su sitio a la primera."))
d.imagen(F("comentadas", "e2_resiste"), "Una acción fusionada aguanta.")

mecanica("5. Revisión", "La tecla E abre el círculo completo y el cuaderno para ordenar la mente.", [
    "Se puede abrir en cualquier momento en que el personaje tenga el control.", "Congela la mente: no llegan pensamientos, no se gasta la duración y no baja el impulso.", "No congela el mundo: los enemigos siguen actuando.", "No detiene lo que ya ha salido despedido: hay que atraparlo a tiempo. Mientras se sujeta, no se apaga.", "Recibir un golpe la cierra.", "Los clics en revisión no gastan acciones.", "**Ayuda al puntero.** Si el ratón va hacia una acción cercana, con un desvío de hasta 30 grados, el puntero se coloca encima. Al arrastrar, solo atraen las acciones con las que se puede fusionar. Un movimiento corto en otra dirección lo suelta."], None,
    "Una acción sacada del círculo vuelve sola, despacio, si queda dentro del límite exterior. Con clic derecho sale expulsada y se pierde.")

mecanica("6. Fusión", "Une dos acciones iguales en una más grande.", [
    "Solo entre acciones del mismo tipo.", "Se suman los usos que quedan. La primera fusión de dos acciones de un uso da una de cuatro.", "Renueva la duración y aumenta la resistencia y el tamaño del icono.", "Al agotarse la duración no desaparece: baja un nivel y sigue.", "Si se supera el límite, las dos se separan y no se pierde nada."],
    ("Límite de fusión según la isla", ["Al empezar", "Tras la isla 3", "Tras la isla 5", "Tras la isla 7"], [["3 unidas (6 usos)", "4 (8 usos)", "5 (10 usos)", "6 (12 usos)"]]),
    "Los usos gastados no vuelven: si a un Atacar de cuatro le queda uno y se une a otro normal, queda en tres.", (F("comentadas", "e4_fusion"), "Fusión de dos ataques."))

mecanica("7. Golpes cargados", "Mantener el clic sobre un Atacar con varios usos acumula golpes que se sueltan seguidos.", [
    "Cada medio segundo carga un golpe, hasta el número de usos.", "Al soltar se dan todos y se gastan esos usos.", "Durante la serie el juego baja al 55 % de velocidad y la recupera en 0,4 segundos.", "Cambiar de acción antes de soltar reinicia la carga."])

mecanica("8. Cuaderno y energía", "El cuaderno conserva acciones para más tarde. Cada vez que se guarda una, cuesta energía.", [
    "Guardar cuesta 2 piezas; recuperar es gratis.", "Lo guardado no se gasta ni se puede usar.", "Al recuperarlo vuelve con los mismos usos y la duración completa.", "Lo recuperado siempre entra: si el círculo está lleno, ocupa el sitio de la acción más cercana.", "La energía por encima del máximo se pierde."],
    ("Energía y capacidad", ["Concepto", "Valor"], [["Energía inicial", "2"], ["Energía máxima", "4; 5 tras la isla 2; 7 tras la isla 6"], ["Huecos del cuaderno", "2; 3 tras la isla 4"], ["Por enemigo vencido", "1"], ["Por objetivo cumplido y por cruzar la puerta", "1 cada uno"], ["Por caja rota", "1, en un fragmento que se recoge"]], [5, 5]),
    "El cuaderno se conserva al repetir una isla. La energía vuelve, como mucho, al valor del último punto seguro: lo gastado no se recupera.", (F("comentadas", "e5_guardar"), "Guardar un ataque fusionado."))

mecanica("9. Calma y Caos", "Quedarse quieto carga la Calma. El Caos crece mientras no se alcanza.", [
    "Hay que estar quieto medio segundo antes de que empiece a cargarse.", "La Calma frena a los enemigos, las piedras y la caída de baldosas. No cambia la velocidad del personaje.", "Al completarse borra las distracciones del círculo y pone el Caos a cero.", "Al moverse se pierde poco a poco; con un golpe, casi al instante.", "El Caos crece a la mitad de velocidad tras tres golpes seguidos al mismo rival.", "El Caos altera contornos, colores y respiración. **No cambia ninguna regla de juego.**"],
    ("Velocidad del mundo mientras el personaje está quieto", ["Tiempo quieto", "0,5 s", "1,3 s", "2,2 s", "3 s o más"], [["Velocidad de los enemigos", "75 %", "70 %", "55 %", "15 %"]], [3, 1.5, 1.5, 1.5, 2]),
    "Tras completar la Calma, los enemigos tardan unos 7 segundos en recuperar su ritmo normal si el personaje se mueve.", (F("comentadas", "e3_distracciones"), "La Calma limpia el círculo de distracciones."))

mecanica("10. Focus e hiperfoco", "Premia golpear siempre al mismo enemigo.", [
    "Cada golpe al mismo rival suma un 22 %, y con él el daño (hasta ×1,5) y la rapidez.", "Desde el 70 % y con al menos cuatro golpes, cada golpe tiene un 45 % de probabilidad de activar el hiperfoco.", "En hiperfoco el daño se duplica y la pantalla se oscurece salvo el rival.", "Cambiar de rival lo reinicia y termina el hiperfoco en 2,5 segundos.", "Sin golpear, empieza a bajar a los 3,4 segundos.", "Recibir un golpe lo pone a cero."], None,
    "La probabilidad hace que el hiperfoco no llegue siempre en el mismo golpe.", (F("comentadas", "e6_focus"), "Del combate normal al hiperfoco.", 13))

mecanica("11. Impulso", "Premia repetir una familia de acciones: combate, movimiento o entorno.", [
    "Cada uso suma un 34 % a su familia y resta un 25 % a las demás.", "Se mantiene 6 segundos y después baja un 6 % por segundo.", "La familia dominante ocupa más círculo, llega el doble de rápido y resiste mejor.", "Las otras llegan más despacio y con la mitad de probabilidad.", "Saltar y Enfundar son esenciales: nunca pierden probabilidad."],
    ("Efecto del impulso al máximo", ["Efecto", "Familia dominante", "Las demás"], [["Espacio en el círculo", "×2,4 al repartir con sus vecinas", "el que queda"], ["Frecuencia", "×2", "×0,65"], ["Velocidad del viaje", "×1,8", "×1"], ["Resistencia extra", "+1 choque", "ninguna"]], [3, 4, 3]),
    "Esquivar se dibuja en azul, pero pertenece a la familia de combate.", (F("comentadas", "e6_impulso"), "El círculo tras tres usos de combate.", 10))

d.h1("12. El personaje", True)
d.tabla("Acciones del cuerpo", ["Acción", "Reglas", "Valores"], [
    ["Atacar", "Golpea en arco hacia delante, con ayuda de puntería. Desenvaina si hace falta.", "25 de daño base (14 el primer tajo); alcance 3,45 m, más 0,7 m del destello; arco de 55°"],
    ["Esquivar", "Desplazamiento corto en la dirección de marcha. Protege durante casi todo el gesto.", "2,3 m en 0,3 s; protección el 75 %; espera de 0,6 s"],
    ["Saltar", "Cruza huecos. Corriendo llega más alto.", "1,5 m; 2,1 m corriendo"], ["Correr", "Exige la espada enfundada.", "2,8 s a ×1,35 de velocidad"], ["Enfundar", "Guarda la espada y permite correr.", "—"],
    ["Romper, Recoger, distracciones", "Actúan sobre el objeto más cercano a la vista.", "Espera de 0,7 s"], ["Moverse", "Velocidad normal.", "5 m/s"], ["Resistir golpes", "No hay salud: un golpe derriba y rompe el suelo de alrededor. Solo caer al vacío obliga a repetir la isla.", "Ver sección 14"]], [2, 5, 4])

d.h1("13. Los enemigos")
d.imagen(F("comentadas", "a3_enemigos"), "Esfera, Resistente y Lanzador de piedras.")
d.tabla("Los tres enemigos", ["", "Esfera", "Resistente", "Lanzador de piedras"], [
    ["Vida", "2 golpes", "200 en la isla 5; 130 después", "150"], ["Ataque", "ninguno", "serie de 4 puñetazos; 2 en la isla 5", "piedra, a menos de 12 m"], ["Movimiento", "quieta", "patrulla y salta hacia el jugador", "corre entre puntos; huye a menos de 3,5 m"],
    ["Descanso", "—", "queda agotado tras la serie: 3 s en la isla 6, 3,75 s en la 8 y 4,25 s en la 5", "0,9 s tras lanzar"], ["Momento vulnerable", "—", "justo antes de golpear y todo el descanso", "justo antes de lanzar y al recuperarse"], ["Pensamientos", "Atacar", "Atacar y Esquivar", "Atacar y Esquivar"]], [2, 2, 4, 4], 17)
d.lista(["Golpear en el momento vulnerable aturde al enemigo 3 segundos.", "Cada golpe del enemigo derriba al personaje, rompe la Calma, cierra la revisión y borra el Focus.", "Vencer a un enemigo da su llave y una pieza de energía."])

mecanica("14. Recibir un golpe: el suelo se rompe", "Los enemigos no quitan salud. Lo que quitan es suelo, y el único peligro es caer.", [
    "El golpe derriba al personaje y lo empuja 0,75 m en dirección contraria al enemigo.", "Al tocar el suelo se hunden **tres baldosas** de las ocho que lo rodean, elegidas al azar.", "Nunca se hunde la baldosa que lo sostiene ni la que sostiene al enemigo que golpeó.", "Si alrededor quedan menos de tres baldosas, se hunden las que haya.", "Las baldosas no vuelven hasta que se repite la isla: los golpes se acumulan.", "Si en una de ellas hay otro enemigo que guarda su llave, cae con ella. Sin esa llave la puerta no se abre: aparece el aviso «Llave perdida» y la isla se repite.", "El personaje es invulnerable hasta la mitad del gesto de levantarse.", "En un hueco de una o dos baldosas aparece el pensamiento Saltar."], None,
    "Un golpe solo no hace perder. El peligro crece con cada uno: queda menos sitio para moverse y el siguiente empujón puede acabar en el vacío. En las islas 6 a 8 se suma al suelo que cae por tiempo.",
    (F("comentadas", "golpe_baldosas"), "Las tres baldosas que se hunden tras un golpe.", 12.5), True)

d.h1("15. Las islas", True)
d.tabla("Las ocho islas", ["Isla", "Reto", "Enemigos", "Cajas", "Flores e insectos", "Suelo", "Al superarla"], [
    ["1", "Usar y fusionar", "1 esfera", "0", "0 y 0", "firme", "—"], ["2", "Enfundar y correr", "1 esfera", "2", "2 y 2", "tramo frágil", "energía +1"], ["3", "Calma", "ninguno", "2", "4 y 2", "firme", "fusión +1"], ["4", "Saltos y pasillo", "2 esferas", "2", "3 y 2", "tramos frágiles", "cuaderno +1"],
    ["5", "Combate", "1 Resistente", "2", "4 y 2", "firme", "fusión +1"], ["6", "Focus", "2 Resistentes", "3", "5 y 2", "cae", "energía +2"], ["7", "Persecución", "1 Lanzador", "3", "5 y 2", "cae", "fusión +1"], ["8", "Combinación", "1 Resistente; después, 1 Lanzador y 1 Resistente, de uno en uno", "1", "6 y 3", "cae", "fin"]], [.8, 2.2, 3, .9, 1.6, 1.8, 2], 17)
d.lista(["Las flores y los insectos son las fuentes de distracción. Una flor cae con su baldosa.", "La puerta se abre al cumplir el objetivo. En los combates la abre la llave del enemigo.", "Desde la isla 6 cae una baldosa cada 0,9 segundos, tras 5 segundos de margen; en la isla 8, cada 2,2. La Calma frena ese reloj.", "En la isla 8 cada refuerzo llega 3 segundos después de vencer al rival anterior.", "Caer repite la isla: vuelven los enemigos, las cajas y el suelo.", "Al repetir, el círculo vuelve a tener solo Atacar y Esquivar, y se pierden el Focus y el impulso. El cuaderno se conserva. Los límites ampliados se conservan."])

mecanica("16. El final", "Al cruzar la última puerta empieza una cinemática, reflejo de la que abre el juego.", [
    "El personaje respira, alza la espada y la deja ir en forma de luz.", "La isla se deshace a su alrededor y la cámara se aleja hasta mostrar las islas oscuras de abajo.", "Aparece el título. Cualquier tecla vuelve al menú.", "Se puede saltar con Espacio, Intro o Escape."], None, None, (F("capturas", "final_9"), "Última imagen de la campaña.", 14))

d.h1("17. El fondo")
d.p("La campaña flota a gran altura. El fondo es un skybox fotografiado en una escena propia, `FloatingIslands`, con islas oscuras muy por debajo del nivel.")
d.lista(["La foto se guarda en tres capas: aire y horizonte, islas medias e islas cercanas. Entre ellas pasa una niebla que se mueve despacio.", "Cada capa se desplaza a distinta velocidad cuando la cámara avanza. Esa diferencia crea el paralaje.", "Es solo visual: no cambia la luz del nivel ni ninguna regla."])
d.imagen(F("capturas", "fondo_altura"), "Las islas oscuras quedan muy por debajo del nivel.")

d.h1("18. Qué no está implementado")
d.lista(["**Focus según la actividad.** Hoy depende del enemigo golpeado.", "**Consecuencias del Caos.** Es una señal visual.", "**Partida guardada.** Reiniciar vuelve a la primera isla."])
d.guardar(os.path.join(RAIZ, "Mecanicas_actuales_MiddleSlash.docx"))
