NOMBRES = ["Usar y fusionar", "Enfundar y correr", "Calma", "Saltos y esferas", "Resistente", "Focus, dos Resistentes", "Lanzador de piedras", "Combinación, tres rivales"]

E8 = [
    ["1", "Usar, revisar y fusionar", "Flecha sobre Atacar; esfera inmóvil", "Atacar, fusionar y romper la esfera", "Un solo gesto por paso; equivocarse no cuesta nada", "Mantener"],
    ["2", "Enfundar y correr", "Baldosas agrietadas; aparece Enfundar", "Cruzar corriendo con el arma guardada", "Exige tener Enfundar y Correr en el círculo", "Mantener"],
    ["3", "Calma", "Santuario con luz y silueta", "Quedarse quieto hasta completarla", "Es la isla más corta; no obliga a decidir", "Pedir una fusión durante la Calma"],
    ["4", "Saltar", "Huecos entre baldosas; flechas", "Dos esferas y dos tramos", "Obliga a esperar a que llegue Saltar", "Mantener"],
    ["5", "Combate con riesgo", "Resistente de 200 puntos de vida", "Vencerlo", "Salto brusco: de no haber peligro a un combate largo", "Bajar a unos 130 puntos"],
    ["6", "Focus", "Dos rivales a la vez; caen baldosas", "Vencer a los dos", "Aparece la primera caída al vacío", "Señalar mejor el beneficio de insistir"],
    ["7", "Perseguir y elegir momento", "Rival que huye y lanza piedras", "Vencerlo", "Dos caídas al perseguirlo", "Dar más margen antes de que caiga el suelo"],
    ["8", "Combinar todo", "Refuerzos que caen del cielo", "Vencer a tres rivales", "Ninguna estrategia la superó en 300 s; no hay bloqueo", "Espaciar los refuerzos"],
]

A3_TEXTO = [
    "Los tres insisten al mismo ritmo: entre 16 y 20 pensamientos por minuto. La diferencia está en lo que inspiran y, sobre todo, en lo que hacen. La esfera nunca inspira Esquivar, lo que encaja con que no ataca. Durante la revisión, o fuera de su alcance, ninguno inspira nada.",
    "El agente venció a la esfera, al Resistente y al Lanzador en el recorrido completo.",
    "**Hallazgo.** Los golpes enemigos derriban al personaje, pero **no le restan salud**. El puñetazo y la piedra tienen valores de daño asignados (18 y 8) que no llegan a aplicarse. El único peligro real es acabar fuera de la isla.",
]

FOCUS_TEXTO = [
    "**Resultado.** Insistir en el mismo rival lleva siempre al hiperfoco y casi duplica el daño medio (×1,87). Cambiar cada cuatro golpes todavía lo alcanza el 98 % de las veces, pero apenas mejora el daño (×1,16). Cambiar cada dos golpes, o en cada uno, lo impide por completo.",
    "Dentro del juego, con dos Resistentes, se vio la misma progresión: el daño por golpe subió de 14 a 18,6 y el hiperfoco se activó. Cuando el agente apuntó hacia el segundo rival, la ayuda de puntería mantuvo el primero durante tres golpes más. Una de las cuatro repeticiones se detuvo tras el primer golpe y se descarta.",
    "**Límite.** La simulación da un golpe por segundo sin interrupciones. En combate real, cada derribo devuelve el Focus a cero.",
]

RESUMEN = [
    "**Las reglas son sólidas.** Se cumplen 32 de 34 comprobaciones, y 150 000 operaciones aleatorias no produjeron ningún estado imposible.",
    "**Acumular acciones tiene un coste real.** Con seis acciones en lugar de dos, Atacar ocupa la tercera parte del espacio y se pierde unos siete segundos antes.",
    "**Detenerse ayuda por dos vías.** Quedarse quieto deja al enemigo en una quinta parte de su ritmo; ordenar conserva la capacidad de atacar casi un minuto.",
    "**La campaña es recorrible, pero la última isla resulta excesiva.** El agente supera siete de ocho islas; en la octava cae una y otra vez, organice o no la mente.",
    "**Hay cuatro desajustes que conviene resolver:** fusionar devuelve usos gastados, caer vacía el cuaderno, los golpes enemigos no restan salud y el impulso protege tanto que ordenar pierde importancia.",
]

CONCLUSIONES = [
    ("Reglas verificadas", ["Generar, usar, desplazar, fusionar, guardar y recuperar funcionan sin duplicar ni perder acciones.", "La Calma frena a los rivales al 15 % sin tocar la velocidad del juego, y todo vuelve a su sitio al reiniciar, caer o pausar.", "Los tres enemigos inspiran pensamientos solo cuando están a la vista y a su alcance."]),
    ("Efectos mecánicos observados", ["La saturación reduce el espacio y la duración de una intención.", "Fusionar y ordenar protegen; el impulso protege mucho más.", "La Calma y la revisión son complementarias: una da tiempo en el mundo y la otra conserva la mente.", "Guardar compensa cuando la acción se necesita a partir de 20 segundos.", "Insistir en un rival casi duplica el daño; insistir en una familia estrecha las demás."]),
    ("Resultados que contradicen lo esperado", ["Se esperaba que ordenar costara tiempo a la mente. No cuesta: la revisión la congela. El coste solo existe si hay un enemigo cerca.", "Se esperaba que la ventaja de fusionar viniera de ocupar menos huecos. Viene de duplicar los usos.", "Se esperaba que el cuaderno fuera un lugar seguro. Se vacía al caer.", "Se esperaba que los golpes enemigos hirieran. Solo empujan."]),
    ("Correcciones implementadas", ["Durante la medición, ninguna en las reglas del juego: las decisiones D01 a D06 ya estaban en la versión probada.", "Después se aplicaron las correcciones D07 a D14 y se repitieron las pruebas afectadas (sección 14)."]),
    ("Problemas encontrados", ["De los siete cambios propuestos quedan seis resueltos y uno pendiente: la energía sobrante.", "La isla 8 concentra la dificultad: doce de las quince caídas de los dos recorridos."]),
    ("Experiencias subjetivas", ["No se ha investigado ninguna.", "**Interpretación subjetiva no evaluada en el prototipo radial.** No se puede afirmar que el círculo transmita saturación, concentración o alivio, ni que represente una vivencia concreta.", "La facilidad de aprendizaje: el agente conoce las reglas de antemano.", "La mezcla de sonido y el rendimiento en otros equipos."]),
    ("Trabajo futuro", ["Dar un destino a la energía que sobra.", "Una sesión breve con personas nuevas en el sistema: 10–15 minutos de juego y preguntas abiertas, sin explicar antes la metáfora."]),
]

E3_TEXTO = [
    "**Resultado.** Mientras el agente se movía, el Resistente vivió casi todo el tiempo real. Con el agente quieto, solo una quinta parte. A cuatro metros la diferencia es decisiva: moviéndose cerca del rival fue derribado en las cuatro repeticiones y cayó al vacío en tres; quieto, ninguna vez en 16 segundos.",
    "**Lo que añade ordenar.** Quedarse quieto protege, pero la mente sigue gastándose. Al ordenar, Atacar pasó de un uso a cuatro y terminó con el triple de duración restante.",
    "**Dato en contra.** En la simulación, ordenar durante seis segundos dio mejor resultado que hacerlo al instante (94,2 % de disponibilidad frente al 90,3 %). La razón: la revisión congela el desgaste. Para la mente no es un coste, sino una pausa.",
    "**Qué significa para el diseño.** Detenerse funciona como respuesta a la saturación. Pero es también la mejor defensa: frena tanto al rival que esperar junto a él resulta más seguro que moverse. Conviene decidir si eso es lo que se quiere.",
    "**Límite.** El agente que se mueve solo va de un lado a otro; no esquiva ni ataca. Una persona hábil recibiría menos golpes. Son cuatro repeticiones, y 16 segundos no bastan para ver qué ocurre si se espera mucho más.",
]
BUILD = "`Middle Slash.exe`, del 24 de diciembre: sin errores, 245 MB. El autor jugó entera la versión anterior a los cambios D19 y D20"
A1_TEXTO = [
    "**Resultado.** Los dos recorridos superan siete de las ocho islas, sin errores de consola. En las islas 5, 6 y 7, el recorrido 2 tardó la mitad (140 segundos frente a 282) y no cayó ninguna vez; el recorrido 1 cayó tres.",
    "**Dato en contra.** Organizar no bastó en la isla 8: ninguno la superó en 300 segundos, con siete caídas al vacío en un caso y cinco en el otro. Tampoco se puede atribuir la mejora a organizar: el recorrido 2 fusionó una vez en la isla 5 y dos en la 7, pero ninguna en la 6, y en ninguna de las tres pasó más de cuatro segundos en Calma. Parte de la diferencia puede ser azar.",
    "**¿Bloqueo o dificultad?** Es dificultad. En una comprobación aparte, el programa retiró a los tres rivales de la isla 8: llegaron los refuerzos, se abrió la puerta y el agente terminó la campaña. El camino hasta el final funciona, pero ningún recorrido automático lo completó combatiendo.",
    "**Límite.** Es un solo recorrido por estrategia, con semillas distintas. Sirve para detectar bloqueos y comparar tendencias, no para fijar la dificultad de una persona.",
]

import csv, os
def _recorrido(ruta):
    with open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "datos", ruta), encoding="utf-8-sig") as archivo:
        return {f["isla"]: f for f in csv.DictReader(archivo)}
_antes, _despues = _recorrido("A1/recorrido2.csv"), _recorrido("tras_correcciones/A1/recorrido2.csv")
def _tiempo(f): return f["duracion_s"].split(".")[0] + (" s" if f["superada"] == "1" else " s, no superada")
TRAS_RECORRIDO = [[n, _tiempo(f), _tiempo(_despues[n]) if n in _despues else "—", f["reapariciones"], _despues[n]["reapariciones"] if n in _despues else "—"] for n, f in _antes.items()]
