HEURISTICAS = [
    ["1. Se entiende qué hay disponible", "1", "Icono, color, nombre y usos en cada acción", "Los nombres pierden contraste sobre el suelo morado", "Oscurecer ligeramente el fondo de los nombres"],
    ["2. Se distingue lo que llega de lo que ya está", "0", "Lo que viaja está fuera del círculo y sin sector", "—", "—"],
    ["3. Las consecuencias son visibles", "1", "Hay animación al desplazar, separar, guardar y gastar", "Con varias llegadas seguidas es difícil saber cuál empujó a cuál", "Resaltar un instante a la acción que gana el sitio"],
    ["4. Se sabe qué hacer en cada isla", "1", "Un símbolo de control por reto; la salida se ilumina", "La isla 6 no explica por qué conviene insistir en un rival", "Mostrar el Focus con más claridad en el enemigo"],
    ["5. El control responde", "0", "La acción empieza al soltar; si no procede, no se gasta", "—", "—"],
    ["6. El error se puede reparar", "2", "Se puede repetir cada isla sin límite", "Caer borra también el cuaderno, que se presenta como lugar seguro", "Conservar el cuaderno al repetir la isla"],
    ["7. La información no satura", "2", "Los textos son breves y se ocultan los límites que no se usan", "En la isla 8 coinciden tres enemigos, seis acciones y hasta tres pensamientos en camino", "Espaciar los refuerzos o reducir distracciones en combate"],
    ["8. Los sistemas son coherentes entre sí", "2", "Calma, revisión y cuaderno usan el mismo gesto de arrastre", "Fusionar devuelve usos gastados; el Caos y los golpes parecen peligrosos y no restan nada", "Sumar los usos reales; decidir si el Caos y los golpes deben tener coste"],
    ["9. El ritmo permite aprender", "1", "Las islas 1 a 4 presentan una cosa cada vez", "La isla 5 pasa de no haber peligro a un rival de 200 puntos de vida", "Bajar la vida del primer Resistente"],
    ["10. Las opciones son relevantes", "1", "Fusionar, guardar, sacar y calmarse sirven para cosas distintas", "La energía sobra si no se guarda; el impulso protege más que organizar", "Dar otro uso a la energía; rebajar la resistencia del impulso"],
]

DECISIONES = [
    ["D01", "La primera isla no enseñaba a ordenar la mente", "Aprender una acción, luego la revisión y luego la fusión reduce lo que hay que entender de golpe", "Isla 1 con una esfera inmóvil y tres pasos guiados", "El recorrido automático completa los tres pasos", "Una mecánica central necesita su propia isla"],
    ["D02", "Atacar y Esquivar se confundían por compartir forma", "Una silueta distinta permite reconocerlas sin leer", "Rombo para ataque, círculo para movimiento", "Comprobado en captura; no se ha medido con personas", "El color no basta por sí solo"],
    ["D03", "Las acciones grises ocupaban el círculo sin remedio", "Si la Calma las borra, detenerse tiene un beneficio en la mente", "Al completar la Calma, las distracciones se disipan", "Comprobado en juego y en secuencia de imágenes", "Une la Calma con la mecánica central"],
    ["D04", "Una acción fusionada solo daba usos sueltos", "Cargarla convierte preparar en una recompensa visible", "Mantener pulsado carga varios golpes, con cámara lenta", "El tiempo vuelve a la normalidad tras el combo y al reiniciar", "La cámara lenta debe restaurarse en todos los finales"],
    ["D05", "La Calma solo se explicaba con texto", "Un lugar iluminado y una silueta comunican «quédate aquí»", "Santuario en la isla 3, con ondas al avanzar", "El recorrido automático la completa; falta comprobar si se entiende", "Mostrar la postura es más directo que nombrarla"],
    ["D06", "La revisión solo se abría estando en Calma", "Poder abrirla siempre convierte el riesgo en una decisión", "La tecla E funciona en cualquier momento; un golpe la cierra", "Interrupción y reanudación comprobadas en juego", "El coste está en el mundo, no en la mente"],
]

CORRECCIONES = [
    ["D07", "Fusionar devolvía usos gastados (P1)", "Al fusionar se suman los usos que quedan", "Las 25 reglas del núcleo se cumplen (antes, 24)"],
    ["D08", "Caer vaciaba el cuaderno (P2)", "El cuaderno se conserva; la energía gastada no se recupera", "Los nueve casos en juego se cumplen (antes, ocho)"],
    ["D09", "Lo recuperado podía rebotar (P3)", "Entra siempre y ocupa el sitio de la acción más cercana", "A los 30 segundos está disponible el 100 % de las veces (antes, el 76 %)"],
    ["D10", "El impulso anulaba el desplazamiento (P4)", "Resistencia extra de 2,5 a 1 y menor desvío de las llegadas", "En combate sostenido, una acción sin fusionar aguanta 46 segundos de mediana; antes no se perdía en los 120 de la prueba"],
    ["D11", "Los golpes enemigos no tenían coste claro (P6)", "Se descarta la salud: el golpe derriba y rompe el suelo; el único peligro es caer", "Ocho golpes seguidos no hacen perder; caer al vacío sí"],
    ["D12", "La isla 8 no se superaba (P7)", "Refuerzos de uno en uno, con 3 segundos de respiro; el suelo cae cada 2,2 segundos en vez de cada 0,9", "El agente la supera en 62 segundos sin caer; antes no lo lograba en 300"],
    ["D13", "La campaña terminaba con un cuadro de texto", "Cinemática final, reflejo de la inicial", "Se reproduce entera y vuelve al menú"],
    ["D14", "El fondo no transmitía altura", "Skybox de islas oscuras con paralaje en tres capas", "Sin coste medible a 1920 × 1080 en el editor"],
    ["D15", "Había pocas distracciones", "16 flores y 8 insectos más, y hasta dos copias de cada distracción a la vez", "Sin organizar, el agente superó siete islas con cero fusiones; no acabó la octava. Las distracciones solas no obligan a organizar"],
    ["D16", "Fusionar y rescatar acciones exigía demasiada precisión", "El puntero se coloca sobre la acción hacia la que va el ratón; lo que sale del círculo aguanta 4 segundos entero y 1 apagándose", "Acierta con 18° de desvío, no atrae acciones que no se pueden fusionar y una acción rescatada al apagarse vuelve al círculo"],
    ["D17", "La Calma empezaba con cualquier parada", "Medio segundo de espera antes de cargarse", "Empieza a los 0,5 segundos y se completa a los 3; moverse la corta y reinicia la espera"],
    ["D18", "Algunas clases reunían varias responsabilidades", "Clases separadas por función y carpetas por tema; las reglas no cambian", "El agente supera las ocho islas en 326 segundos, con dos caídas y sin errores de consola"],
    ["D19", "Las islas 5 a 7 resultaban fáciles: el autor tardó menos de 45 segundos en cada una", "Resistentes que saltan y giran antes y descansan menos (en la isla 5, algo menos exigentes); el Lanzador repite antes y su piedra vuela más rápido. La isla 8 sube menos", "El agente supera las cuatro últimas islas en 37, 67, 25 y 72 segundos, con dos caídas, ambas en la 6. La isla 5 se suavizó tras un primer intento en que no la superó"],
    ["D20", "El aviso de llave perdida se leía mal y no explicaba qué había pasado", "Franja con una llave y dos frases: cayó con la llave y la isla vuelve a empezar", "Comprobado en el editor"],
]

PENDIENTES = [
    ["P1", "Fusionar no debe devolver usos gastados", "N08", "Sumar los usos que quedan", "Repetir N08 y E4"],
    ["P2", "El cuaderno debería sobrevivir a una caída", "Casos límite", "Conservar lo guardado al repetir la isla", "Repetir los casos límite"],
    ["P3", "Recuperar del cuaderno puede fallar con el círculo lleno", "E5", "Dar prioridad de entrada a lo recuperado", "Repetir E5"],
    ["P4", "El impulso protege tanto que organizar pierde sentido", "E2", "Rebajar su resistencia de 2,5 a cerca de 1", "Repetir E2 y E6"],
    ["P5", "La energía sobra", "E7", "Darle otro uso o reducir las recompensas fijas", "Repetir E7"],
    ["P6", "Los golpes enemigos no quitan salud", "A1 y E3", "Decidir: aplicar el daño ya configurado o retirar la salud", "Repetir A1 y E3"],
    ["P7", "La isla 8 no se supera de forma automática", "A1", "Espaciar los refuerzos o retrasar la caída del suelo", "Repetir A1"],
]
