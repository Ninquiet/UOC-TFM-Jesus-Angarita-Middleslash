import os
from documento import Documento

RAIZ = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..")
D = lambda n: os.path.join(RAIZ, "figuras", "diagramas", n + ".png")
C = lambda n: os.path.join(RAIZ, "figuras", "capturas", n + ".png")

d = Documento("Arquitectura general de MiddleSlash", "Cómo funcionan las mecánicas, qué las dispara y qué provocan",
              ["Jesús David Angarita Ibarbuen", "Trabajo final de máster · UOC", "Diciembre de 2026", "Describe la campaña de ocho islas en su estado actual (Unity 6000.3.5f2)."], "Jesús David Angarita Ibarbuen")
d.p("Este documento explica el juego por dentro sin entrar en código. Cada apartado responde a tres preguntas: **qué la dispara**, **qué hace** y **qué provoca después**.")
d.indice()

d.h1("1. La idea en una imagen", True)
d.p("En la mayoría de los juegos de acción, el personaje puede atacar siempre que se pulse un botón. En MiddleSlash solo puede hacer lo que tiene **en la mente** en ese momento. Lo que hay alrededor inspira pensamientos, los pensamientos se convierten en acciones disponibles y usarlas cambia lo que hay alrededor.")
d.imagen(D("01_mapa"), "El ciclo principal. El mundo inspira, la mente reúne acciones y el personaje las ejecuta. La Calma actúa sobre el mundo; la revisión, sobre la mente.")
d.p("Las cuatro piezas del centro se necesitan entre sí. Un enemigo cercano llena la mente de ataques; un abismo la llena de saltos; una flor puede distraer. La dificultad está en decidir qué conservar antes que en pulsar deprisa.")

d.h1("2. Las cinco partes del proyecto")
d.imagen(D("12_capas"), "Reparto de responsabilidades. Cada parte tiene un trabajo y se comunica con las demás mediante avisos.")
d.p("La separación más importante es la primera: **lo que se ve y se oye no decide nada**. Un contorno que tiembla o una onda de color reaccionan a una regla, pero no la cambian. Por eso se puede rehacer un efecto sin alterar la dificultad.")

d.h1("3. Los pensamientos")
d.h2("Cómo nace una acción")
d.tabla("Qué hace aparecer cada pensamiento", ["Lo que hay cerca", "Pensamiento", "Familia"], [
    ["Un enemigo a la vista", "Atacar, Esquivar", "Combate (Atacar en rojo, Esquivar en azul)"],
    ["Un abismo que se puede cruzar", "Saltar", "Movimiento (azul)"],
    ["Un suelo frágil o a punto de caer", "Correr", "Movimiento (azul)"],
    ["Ningún peligro cerca y el arma en la mano", "Enfundar", "Movimiento (azul)"],
    ["Una caja o un objeto en el suelo", "Romper, Recoger", "Entorno (amarillo)"],
    ["Una flor, un insecto o nada en particular", "Mirar la flor, seguir al insecto, tararear", "Distracción (gris)"]], [3, 3, 3])
d.h2("Qué le ocurre después")
d.imagen(D("02_pensamiento"), "Recorrido de un pensamiento desde que aparece hasta que está disponible o se pierde.")
d.p("El viaje deja ver lo que viene. Los pensamientos de peligro tardan unos cinco segundos en llegar; los de movimiento y recogida, alrededor de dos y medio.")

d.h1("4. El círculo")
d.p("El círculo rodea al personaje y reparte sus 360 grados entre las acciones que contiene. Caben seis. El espacio de cada una es también lo fácil que resulta elegirla.")
d.imagen(D("03_circulo"), "El mismo círculo en tres situaciones. Cuantas más acciones hay, más estrecho es cada sector; fusionar devuelve espacio a la acción que interesa.")
d.p("Cada acción tiene **usos** (cuántas veces sirve) y **duración** (28 segundos si no se usa). El anillo de cada icono muestra esa duración.")
d.h2("Usar una acción")
d.imagen(D("04_usar"), "De la selección al movimiento. Si la acción no se puede hacer en ese momento, no se gasta.")

d.h1("5. Ordenar la mente")
d.h2("Revisión con la tecla E")
d.p("**Qué la dispara:** pulsar E, en cualquier momento. **Qué hace:** abre el círculo exterior y el cuaderno, y congela la mente. **Qué provoca:** tiempo para pensar, a cambio de quedarse expuesto. El puntero se coloca solo sobre la acción hacia la que se mueve el ratón.")
d.imagen(D("05_revision"), "Durante la revisión se detiene la mente, pero no el mundo.")
d.h2("Fusionar")
d.p("**Qué la dispara:** arrastrar una acción sobre otra igual durante la revisión. **Qué hace:** las convierte en una sola, más grande. **Qué provoca:** el doble de usos, más duración, más resistencia a ser empujada y ataques cargados de varios golpes.")
d.imagen(D("06_fusion"), "Solo se fusionan acciones iguales. Si se supera el límite, una animación las separa de nuevo.")
d.h2("Cuaderno y energía")
d.p("**Qué los dispara:** arrastrar una acción al cuaderno. **Qué hacen:** la guardan sin que se gaste, a cambio de dos piezas de energía. **Qué provocan:** permiten preparar algo para más adelante; mientras está guardada, no se puede usar.")
d.imagen(D("07_cuaderno"), "La energía se gana jugando y se gasta guardando. Recuperar una acción no cuesta nada y siempre encuentra sitio.")

d.h1("6. Calma y Caos")
d.p("**Qué dispara la Calma:** quedarse quieto. **Qué hace:** frena a los enemigos y la caída de baldosas de forma progresiva: tras medio segundo de espera, tarda dos segundos y medio en completarse. **Qué provoca:** más margen para reaccionar y un círculo sin distracciones.")
d.imagen(D("08_calma"), "Cómo se frena el mundo mientras el personaje está quieto. Al final, los enemigos se mueven al 15 % de su velocidad.")
d.p("El **Caos** es lo contrario: crece con el tiempo y se nota en los contornos, los colores y la respiración del personaje. En la versión actual es una señal expresiva: invita a detenerse, pero no cambia ninguna regla por sí solo. Llegar a la Calma completa lo devuelve a cero.")
d.aviso("No confundir.", "Calma y revisión son independientes. La Calma frena el **mundo** y se activa estando quieto. La revisión congela la **mente** y se activa con E. Se pueden usar a la vez.")

d.h1("7. Insistir: Focus e impulso")
d.imagen(D("09_focus"), "Dos recompensas a la insistencia, con objetivos distintos.")
d.p("El **Focus** premia golpear siempre al mismo rival y puede acabar en **hiperfoco**: el doble de daño durante un instante. El **impulso** premia repetir un tipo de acción, sea o no combate, y encoge las demás. Esquivar cuenta como combate, aunque se dibuje en azul. Cambiar de objetivo reinicia el primero; cambiar de actividad reparte el segundo.")

d.h1("8. Los enemigos")
d.imagen(D("11_enemigos"), "Cada enemigo pide una respuesta distinta. La esfera, que no ataca, tampoco inspira Esquivar.")
d.p("Al golpear a un enemigo este retrocede y puede quedar aturdido. **No hay salud: el único peligro es caer.** Al vencerlo suelta la llave que abre la salida y una pieza de energía.")
d.h2("Qué pasa cuando el personaje recibe un golpe")
d.imagen(D("14_golpe"), "Cada golpe rompe el suelo. El riesgo crece porque las baldosas no vuelven hasta repetir la isla.")
d.p("**Qué lo dispara:** el puñetazo del Resistente o la piedra del Lanzador. **Qué hace:** derriba y empuja al personaje; al tocar el suelo se hunden tres baldosas de su alrededor. **Qué provoca:** menos sitio para moverse, más huecos que saltar y más riesgo de que el próximo golpe lo tire al vacío. Además cierra la revisión, rompe la Calma y borra el Focus.")
d.h2("Todo junto: un combate corriente")
d.imagen(D("13_momento"), "Ejemplo orientativo de cómo se encadenan las mecánicas. Los tiempos son aproximados.")

d.h1("9. Las islas y la progresión")
d.imagen(D("10_isla"), "Lo que ocurre en cada isla. Las ocho siguen el mismo esquema.")
d.tabla("Qué presenta cada isla y qué amplía al superarla", ["Isla", "Qué presenta", "Qué amplía"], [
    ["1", "Usar, abrir la revisión y fusionar", "—"], ["2", "Enfundar y correr sobre baldosas frágiles", "Energía máxima +1"], ["3", "Calma", "Límite de fusión +1"], ["4", "Saltar y abrirse paso", "Cuaderno +1"],
    ["5", "Primer enemigo peligroso: el Resistente", "Límite de fusión +1"], ["6", "Focus, con dos Resistentes", "Energía máxima +2"], ["7", "Perseguir al Lanzador de piedras", "Límite de fusión +1"], ["8", "Combinación, con refuerzos que caen del cielo", "Final de la campaña"]], [1, 5, 3])

d.h1("10. Resumen: qué dispara qué", True)
d.tabla("Todas las mecánicas en una página", ["Mecánica", "Se dispara cuando…", "Hace que…", "Se termina cuando…"], [
    ["Pensamiento", "hay algo cerca que lo inspira", "una acción viaja al círculo", "se usa, caduca o la empujan"],
    ["Usar", "se suelta el clic sobre un sector", "el personaje actúa y se gasta un uso", "acaba la animación"],
    ["Golpes cargados", "se mantiene el clic en una acción fusionada", "salen varios golpes seguidos a cámara lenta", "se agotan los golpes cargados"],
    ["Choque", "llega un pensamiento y no cabe", "empuja a la acción de esa dirección", "una de las dos queda fuera"],
    ["Revisión", "se pulsa E", "la mente se congela y se puede ordenar", "se pulsa E o llega un golpe"],
    ["Fusión", "se juntan dos acciones iguales", "queda una más grande y duradera", "se gastan sus usos"],
    ["Cuaderno", "se arrastra una acción al cuaderno", "se conserva; cuesta 2 de energía", "se recupera; sobrevive al repetir la isla"],
    ["Calma", "el personaje se queda quieto", "el mundo se frena", "se mueve o recibe un golpe"],
    ["Caos", "pasa el tiempo sin Calma", "tiemblan contornos y respiración", "se completa la Calma"],
    ["Focus", "se golpea al mismo rival", "aumenta el daño y la rapidez", "se cambia de rival o pasa el tiempo"],
    ["Impulso", "se repite una familia de acciones", "esa familia crece y las otras encogen", "pasan seis segundos sin usarla"],
    ["Puerta", "se cumple el objetivo de la isla", "se abre el paso y da energía", "se cruza"],
    ["Golpe recibido", "un enemigo acierta", "derribo y tres baldosas hundidas", "el personaje se levanta; el hueco se queda"],
    ["Reinicio", "el personaje cae al vacío", "la isla y el círculo vuelven a empezar", "aparece de nuevo en la isla"]], [2, 4, 4, 4], 17)

d.h1("11. Dónde está cada cosa")
d.p("Para orientarse en el proyecto basta con estas carpetas:")
d.tabla("Carpetas principales, dentro de `Assets`", ["Carpeta", "Contenido"], [
    ["`Scenes`", "Pantalla de título, campaña, prototipo de pensamientos y las dos escenas donde se fotografían los fondos"],
    ["`Prototype/Scripts`", "Reglas del juego, una carpeta por tema (detalle en la tabla siguiente)"],
    ["`Prototype/Thoughts`", "Definición de cada pensamiento y su código"],
    ["`Prototype/Prefabs`", "Enemigos, objetos y efectos listos para colocar"],
    ["`Prototype/Audio`", "Sonidos y mezcla"], ["`Prototype/Art`", "Modelos, animaciones, materiales y cielos"],
    ["`Prototype/Editor`", "`Build` genera la versión de Windows, `Tools` reúne las ventanas de trabajo y `Authoring`, el montaje de escenas"]], [3, 7])
d.tabla("Código del juego por temas", ["Carpeta", "Se ocupa de"], [
    ["`Scripts/Player`", "Personaje: movimiento, estados (`States`) y animación (`Animation`)"],
    ["`Scripts/Combat`", "Golpes, combos y objetivos; `Effects` contiene lo que se ve al golpear"],
    ["`Scripts/Enemies`", "Lo común a los enemigos, y una carpeta para el Resistente y otra para el Lanzador"],
    ["`Scripts/Arena`", "Baldosas, derrumbe y caída"],
    ["`Scripts/Level`", "Islas, puertas, llaves y reapariciones"],
    ["`Scripts/Lessons`", "Lo que enseña cada isla; `Goals` tiene una clase por objetivo"],
    ["`Scripts/Calm`, `Chaos` y `Focus`", "Una carpeta por mecánica"],
    ["`Scripts/Interface`, `Cinematics`, `Audio` y `Session`", "Menús, escenas de apertura y cierre, sonido y registro de la partida"],
    ["`Thoughts/Scripts/Mind`", "Reglas de la mente: círculo, fusión, viaje, energía e impulso"],
    ["`Thoughts/Scripts/Interaction` e `Interface`", "Manejo del ratón y dibujo del círculo, por separado"],
    ["`Thoughts/Scripts/Stimuli` y `World`", "Qué inspira cada pensamiento y los objetos del escenario"]], [4, 7])
d.p("En la escena de campaña, el grupo `Systems` sigue el mismo reparto: `Session`, `Arena`, `Level`, `Interface`, `ThoughtSystems`, `Opening` y `Ending`.")
d.p("Los valores que se ajustan con más frecuencia (duraciones, tamaño del círculo, coste de guardar) están reunidos en un único archivo de ajustes de pensamientos, de modo que se puede equilibrar el juego sin tocar las reglas.")
d.guardar(os.path.join(RAIZ, "Arquitectura_general_MiddleSlash.docx"))
