import math, os, sys
from lienzo import Lienzo, TINTA, TINTA2, es

FIG = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "figuras", "diagramas")
ROJO, AZUL, AMARILLO, GRIS, MORADO, VERDE = ("#fde8e6", "#d5483f"), ("#e6f0fc", "#2f74c9"), ("#fdf3d8", "#c78a00"), ("#efefef", "#8a8a8a"), ("#efe9fb", "#7354c4"), ("#e2f5ee", "#138a68")

def caja(l, x, y, w, h, titulo, texto="", tono=GRIS, tam=16):
    l.rect(x, y, w, h, tono[0], 10, tono[1])
    lineas = [t for t in texto.split("|") if t]
    alto = 20 + 18 * len(lineas)
    base = y + (h - alto) / 2 + 15
    l.texto(x + w / 2, base, titulo, tam, ancla="middle", peso=600, tope=w - 10)
    for i, t in enumerate(lineas):
        l.texto(x + w / 2, base + 21 + i * 18, t, 13.8, TINTA2, "middle", tope=w - 8)

def punta(l, x, y, angulo, color):
    a, b = math.radians(angulo + 155), math.radians(angulo - 155)
    l.crudo(f'<path d="M{x:.1f} {y:.1f}L{x + 12 * math.cos(a):.1f} {y + 12 * math.sin(a):.1f}L{x + 12 * math.cos(b):.1f} {y + 12 * math.sin(b):.1f}Z" fill="{color}"/>')

def flecha(l, puntos, nombre="", donde=None, color="#59626f", ancla="middle", guion=False):
    (x1, y1), (x2, y2) = puntos[-2:]
    angulo = math.degrees(math.atan2(y2 - y1, x2 - x1))
    fin = (x2 - 8 * math.cos(math.radians(angulo)), y2 - 8 * math.sin(math.radians(angulo)))
    for a, b in zip(puntos[:-1], puntos[1:-1] + [fin]):
        l.linea(*a, *b, color, 2, "6 5" if guion else "")
    punta(l, x2, y2, angulo, color)
    if nombre:
        x, y = donde or ((puntos[0][0] + puntos[1][0]) / 2, (puntos[0][1] + puntos[1][1]) / 2 - 8)
        for i, t in enumerate(nombre.split("|")):
            l.texto(x, y + i * 17, t, 13.5, TINTA2, ancla)

def sector(l, cx, cy, r, centro, ancho, tono, nombre, interior=0):
    a, b = math.radians(centro - ancho / 2 + 1.2), math.radians(centro + ancho / 2 - 1.2)
    grande = 1 if ancho > 180 else 0
    p = lambda ang, rad: f"{cx + rad * math.cos(ang):.1f} {cy - rad * math.sin(ang):.1f}"
    l.crudo(f'<path d="M{p(a, interior)}L{p(a, r)}A{r} {r} 0 {grande} 0 {p(b, r)}L{p(b, interior)}A{max(interior, .1)} {max(interior, .1)} 0 {grande} 1 {p(a, interior)}Z" fill="{tono[0]}" stroke="{tono[1]}" stroke-width="1.5"/>')
    m = math.radians(centro)
    l.texto(cx + r * .68 * math.cos(m), cy - r * .68 * math.sin(m) + 5, nombre, 13.5, ancla="middle", peso=600)

def d01_mapa():
    l = Lienzo(980, 520)
    caja(l, 40, 170, 200, 110, "El mundo", "enemigos, cajas, flores,|abismos, insectos", AMARILLO)
    caja(l, 390, 170, 200, 110, "La mente", "círculo de acciones|disponibles", MORADO)
    caja(l, 740, 170, 200, 110, "El personaje", "ataca, esquiva, salta,|corre, recoge, observa", ROJO)
    flecha(l, [(240, 225), (390, 225)], "inspira|pensamientos", (315, 193))
    flecha(l, [(590, 225), (740, 225)], "clic: usar|una acción", (665, 193))
    flecha(l, [(840, 280), (840, 330), (140, 330), (140, 280)], "cambia lo que hay alrededor, y con ello lo que se piensa después", (490, 322))
    caja(l, 220, 30, 240, 80, "Calma", "quedarse quieto frena el mundo", VERDE)
    caja(l, 520, 30, 240, 80, "Revisión (tecla E)", "ordenar, fusionar, guardar", MORADO)
    flecha(l, [(300, 110), (180, 170)]); flecha(l, [(640, 110), (520, 170)])
    caja(l, 220, 390, 240, 90, "Progresión", "ocho islas, llaves y puertas;|cada isla amplía los límites", AZUL)
    caja(l, 520, 390, 240, 90, "Lo que se ve y se oye", "contornos, colores, ondas|y sonidos: solo cuentan", GRIS)
    flecha(l, [(340, 390), (340, 332)], guion=True); flecha(l, [(640, 332), (640, 390)], guion=True)
    l.guardar(os.path.join(FIG, "01_mapa.png"))

def d02_pensamiento():
    l = Lienzo(980, 430)
    caja(l, 30, 60, 170, 90, "1. Aparece", "algo cercano|lo inspira", AMARILLO)
    caja(l, 285, 60, 170, 90, "2. Viaja", "cruza la pantalla|hacia el círculo", GRIS)
    caja(l, 540, 60, 170, 90, "3. ¿Hay hueco?", "", MORADO)
    caja(l, 780, 60, 170, 90, "4. Disponible", "dentro del círculo", VERDE)
    flecha(l, [(200, 105), (285, 105)]); flecha(l, [(455, 105), (540, 105)]); flecha(l, [(710, 105), (780, 105)], "sí", (744, 96))
    caja(l, 540, 235, 170, 90, "Choque", "empuja a la acción|que tiene delante", ROJO)
    flecha(l, [(625, 150), (625, 235)], "no", (642, 198), ancla="start")
    flecha(l, [(710, 262), (840, 262), (840, 150)])
    l.texto(722, 252, "gana y entra", 13.5, TINTA2)
    caja(l, 285, 235, 170, 90, "Fuera", "flota 4 segundos|y se desvanece", GRIS)
    flecha(l, [(540, 280), (455, 280)]); l.texto(497, 268, "pierde", 13.5, TINTA2, "middle")
    l.texto(30, 390, "Una acción sale del círculo si agota sus usos o su duración, si otra la empuja o si se saca a mano.", 14.5, TINTA)
    l.guardar(os.path.join(FIG, "02_pensamiento.png"))

def d03_circulo():
    l = Lienzo(980, 420)
    for i, (cx, nombre, sectores) in enumerate((
        (170, "Pocas acciones: sectores anchos", [(90, 180, ROJO, "Atacar"), (270, 180, AZUL, "Esquivar")]),
        (490, "Círculo lleno: sectores estrechos", [(90, 60, ROJO, "Atacar"), (30, 60, AZUL, "Saltar"), (330, 60, AMARILLO, "Romper"), (270, 60, AZUL, "Esquivar"), (210, 60, GRIS, "Flor"), (150, 60, AZUL, "Correr")]),
        (810, "Fusionada: ocupa más y dura más", [(90, 150, ROJO, "Atacar ×4"), (340, 70, AZUL, "Saltar"), (270, 70, AZUL, "Esquivar"), (200, 70, AMARILLO, "Romper")]))):
        l.texto(cx, 36, nombre, 15.5, ancla="middle", peso=600)
        for s in sectores: sector(l, cx, 200, 135, *s, interior=20)
    for i, (t, n) in enumerate(((ROJO, "ataque"), (AZUL, "movimiento"), (AMARILLO, "entorno"), (GRIS, "distracción"))):
        l.rect(250 + i * 140, 372, 16, 16, t[0], 4, t[1]); l.texto(274 + i * 140, 385, n, 14)
    l.guardar(os.path.join(FIG, "03_circulo.png"))

def d04_usar():
    l = Lienzo(980, 330)
    pasos = [("Mantener clic", "el ratón apunta|hacia un sector"), ("Soltar", "se elige la acción|de ese sector"), ("¿Se puede ahora?", "por ejemplo, correr|exige arma enfundada"), ("El cuerpo actúa", "animación, golpe,|salto, recogida"), ("Se gasta un uso", "y su familia|gana impulso")]
    for i, (a, b) in enumerate(pasos):
        caja(l, 20 + i * 192, 50, 168, 100, a, b, (GRIS, GRIS, MORADO, ROJO, VERDE)[i], 15.5)
        if i: flecha(l, [(-4 + i * 192, 100), (20 + i * 192, 100)])
    caja(l, 404, 220, 168, 80, "Se niega", "la acción se conserva", GRIS, 15.5)
    flecha(l, [(488, 150), (488, 220)], "no", (500, 190), ancla="start")
    caja(l, 20, 220, 340, 80, "Mantener más tiempo carga golpes", "una acción fusionada los suelta seguidos", ROJO, 15.5)
    flecha(l, [(104, 220), (104, 150)], guion=True)
    l.guardar(os.path.join(FIG, "04_usar.png"))

def d05_revision():
    l = Lienzo(980, 400)
    caja(l, 380, 30, 220, 80, "Tecla E", "en cualquier momento", MORADO)
    caja(l, 30, 170, 280, 200, "Se detiene la mente", "no llegan pensamientos nuevos|no se gasta la duración|no se pierde el impulso", GRIS)
    caja(l, 350, 170, 280, 200, "Se puede ordenar", "arrastrar para recolocar|juntar iguales para fusionar|bajar al cuaderno para guardar|clic derecho para sacar", VERDE)
    caja(l, 670, 170, 280, 200, "El mundo sigue", "los enemigos aún actúan|un golpe cierra la revisión|estar quieto carga la Calma", ROJO)
    for x in (170, 490, 810): flecha(l, [(490, 110), (490, 138), (x, 138), (x, 170)] if x != 490 else [(490, 110), (490, 170)])
    l.guardar(os.path.join(FIG, "05_revision.png"))

def d06_fusion():
    l = Lienzo(980, 300)
    caja(l, 30, 50, 130, 80, "Atacar ×1", "", ROJO); l.texto(180, 98, "+", 26, ancla="middle", peso=600); caja(l, 200, 50, 130, 80, "Atacar ×1", "", ROJO)
    flecha(l, [(330, 90), (420, 90)], "juntar")
    caja(l, 420, 30, 220, 120, "Atacar ×4", "sector más grande|dura más y resiste mejor", ROJO, 19)
    caja(l, 720, 50, 230, 80, "Límite", "hasta 3 fusiones al principio;|crece al superar islas", AZUL)
    flecha(l, [(720, 90), (640, 90)], guion=True)
    caja(l, 30, 200, 130, 80, "Atacar", "", ROJO); l.texto(180, 248, "+", 26, ancla="middle", peso=600); caja(l, 200, 200, 130, 80, "Saltar", "", AZUL)
    flecha(l, [(330, 240), (420, 240)])
    caja(l, 420, 200, 220, 80, "No se fusionan", "solo se juntan iguales", GRIS)
    l.guardar(os.path.join(FIG, "06_fusion.png"))

def d07_cuaderno():
    l = Lienzo(980, 370)
    caja(l, 30, 40, 200, 110, "De dónde sale", "vencer enemigos|cumplir objetivos y cruzar|romper cajas", AMARILLO)
    caja(l, 330, 40, 180, 110, "Energía", "con un máximo que|crece por islas", AMARILLO)
    caja(l, 610, 40, 180, 110, "Cuaderno", "guarda la acción|sin que se gaste", MORADO)
    flecha(l, [(230, 95), (330, 95)]); flecha(l, [(510, 95), (610, 95)], "guardar|cuesta 2", (560, 66))
    caja(l, 610, 240, 180, 90, "Círculo", "vuelve con su|duración completa", VERDE)
    flecha(l, [(700, 150), (700, 240)], "recuperar|es gratis", (712, 190), ancla="start")
    caja(l, 30, 240, 480, 90, "Si la energía ya está al máximo", "la que sobra se pierde", GRIS)
    flecha(l, [(420, 150), (420, 240)], guion=True)
    l.guardar(os.path.join(FIG, "07_cuaderno.png"))

def d08_calma():
    l = Lienzo(980, 380)
    x = lambda t: 80 + t * 220
    y = lambda v: 250 - v * 180
    for v, n in ((0, "ritmo normal"), (.5, ""), (1, "casi detenido")): l.linea(80, y(v), 740, y(v)); l.texto(80, y(v) - 6, n, 13, TINTA2)
    curva = [(0, .25), (.83, .3), (1.67, .45), (2.5, .85), (3, .85)]
    l.trazo([(x(a), y(b)) for a, b in curva] + [(x(3), y(0)), (x(0), y(0))], "none", 0, VERDE[1], .15); l.trazo([(x(a), y(b)) for a, b in curva], VERDE[1], 3)
    for t in (0, 1, 2, 2.5): l.texto(x(t), 272, f"{es(t, 1) if t % 1 else int(t)} s", 13, TINTA2, "middle")
    l.circulo(x(2.5), y(.85), 6, VERDE[1])
    l.texto(410, 26, "Cuánto se frena el mundo mientras el personaje está quieto", 15.5, ancla="middle", peso=600)
    caja(l, 770, 40, 190, 100, "Al llegar arriba", "el Caos se disipa y las|distracciones se borran", VERDE, 15)
    caja(l, 770, 170, 190, 100, "Se rompe", "de golpe si recibe un|impacto; poco a poco|si se mueve", ROJO, 15)
    l.texto(80, 330, "Frena a los enemigos y la caída de baldosas. No frena al personaje ni a la mente: los pensamientos siguen llegando.", 14.5)
    l.guardar(os.path.join(FIG, "08_calma.png"))

def d09_focus():
    l = Lienzo(980, 420)
    l.texto(30, 30, "Focus: insistir en el mismo enemigo", 16, peso=600)
    caja(l, 30, 50, 170, 90, "Golpear", "al mismo rival", ROJO); caja(l, 270, 50, 170, 90, "Focus sube", "más daño y|más rapidez", ROJO); caja(l, 510, 50, 200, 90, "Hiperfoco", "a veces, tras cuatro golpes:|el doble de daño", MORADO); caja(l, 780, 50, 170, 90, "Vuelve a cero", "si cambia de rival,|cae o deja de golpear", GRIS)
    for a, b in ((200, 270), (440, 510), (710, 780)): flecha(l, [(a, 95), (b, 95)])
    l.texto(30, 210, "Impulso: insistir en el mismo tipo de acción", 16, peso=600)
    caja(l, 30, 230, 170, 90, "Repetir familia", "por ejemplo, atacar|una y otra vez", ROJO); caja(l, 270, 230, 170, 90, "Su color crece", "más sitio, más llegadas|y más resistencia", ROJO); caja(l, 510, 230, 200, 90, "Las otras encogen", "llegan más despacio y|cuesta más conservarlas", AZUL); caja(l, 780, 230, 170, 90, "Se iguala", "seis segundos después|empieza a bajar", GRIS)
    for a, b in ((200, 270), (440, 510), (710, 780)): flecha(l, [(a, 275), (b, 275)])
    l.texto(30, 380, "Focus mira a quién se golpea. Impulso mira qué tipo de acción se usa. Son dos sistemas independientes.", 14.5)
    l.guardar(os.path.join(FIG, "09_focus.png"))

def d14_golpe():
    l = Lienzo(980, 330)
    pasos = (("Golpe", "puñetazo o piedra", ROJO), ("Derribo", "empuja hacia atrás", ROJO), ("Tres baldosas caen", "de las ocho que|lo rodean", GRIS), ("Menos suelo", "más huecos, menos|sitio para huir", AMARILLO), ("Caer al vacío", "se repite la isla", MORADO))
    for i, (titulo, texto, color) in enumerate(pasos):
        caja(l, 20 + i * 192, 40, 168, 100, titulo, texto, color)
        if i: flecha(l, [(20 + i * 192 - 24, 90), (20 + i * 192, 90)], guion=i == 4)
    flecha(l, [(680, 140), (680, 200), (104, 200), (104, 140)], "otro golpe, con menos suelo", (392, 192))
    l.texto(30, 262, "Un golpe solo no hace perder: la última flecha, discontinua, ocurre si el empujón o un mal paso llevan al hueco.", 14.5)
    l.texto(30, 290, "Las baldosas que sostienen al personaje y al enemigo que golpeó no se hunden.", 14.5)
    l.guardar(os.path.join(FIG, "14_golpe.png"))

def d10_isla():
    l = Lienzo(980, 440)
    caja(l, 30, 50, 190, 90, "Entrar en la isla", "aparece un reto", AZUL); caja(l, 280, 50, 190, 90, "Cumplir el objetivo", "vencer, calmarse,|cruzar...", ROJO); caja(l, 530, 50, 190, 90, "Se abre la puerta", "con la llave que|suelta el enemigo", AMARILLO); caja(l, 770, 50, 180, 90, "Cruzar", "energía y, a veces,|un límite mayor", VERDE)
    for a, b in ((220, 280), (470, 530), (720, 770)): flecha(l, [(a, 95), (b, 95)])
    flecha(l, [(860, 140), (860, 190), (125, 190), (125, 140)], "siguiente isla", (490, 182))
    caja(l, 280, 250, 190, 90, "Las baldosas caen", "poco a poco, a partir|de la isla 6", GRIS); caja(l, 530, 250, 190, 90, "Caer al vacío", "un golpe puede|empujar fuera", GRIS); caja(l, 770, 250, 180, 90, "Repetir la isla", "el círculo empieza|de nuevo", AZUL)
    flecha(l, [(470, 295), (530, 295)]); flecha(l, [(720, 295), (770, 295)])
    l.texto(30, 395, "Al repetir se recupera la energía del último punto seguro, pero se pierden las acciones del círculo. El cuaderno se conserva.", 14.5)
    l.guardar(os.path.join(FIG, "10_isla.png"))

def d11_enemigos():
    l = Lienzo(980, 350)
    for i, (n, hace, piensa, pide, tono) in enumerate((("Esfera", "no ataca; bloquea el paso", "solo Atacar", "practicar sin peligro", GRIS), ("Resistente", "se acerca y golpea de cerca", "Atacar y Esquivar", "medir la distancia y el momento", ROJO), ("Lanzador de piedras", "huye y ataca de lejos", "Atacar y Esquivar", "perseguir y elegir la ocasión", AMARILLO))):
        x = 30 + i * 320
        caja(l, x, 40, 280, 60, n, "", tono, 18)
        for j, (a, b) in enumerate((("Qué hace", hace), ("Qué inspira", piensa), ("Qué exige", pide))):
            l.texto(x + 10, 135 + j * 62, a, 13.5, TINTA2); l.texto(x + 10, 157 + j * 62, b, 15.5, peso=600)
    l.guardar(os.path.join(FIG, "11_enemigos.png"))

def d12_capas():
    l = Lienzo(980, 470)
    capas = (("Presentación", "Dibuja y suena. Escucha lo que pasa y no decide nada.", "círculo, cuaderno, contornos, ondas, estela de la espada, sonidos", GRIS), ("Mente", "Decide qué acciones hay disponibles.", "pensamientos, círculo, fusión, cuaderno, energía, impulso", MORADO), ("Personaje", "Convierte la acción elegida en movimiento.", "ataque, esquiva, salto, carrera, enfundar, caída, Calma, Focus", ROJO), ("Mundo", "Pone los retos y lanza los estímulos.", "enemigos, cajas, flores, insectos, baldosas", AMARILLO), ("Progresión", "Ordena la partida.", "islas, lecciones, puertas, puntos seguros, crecimiento de límites", AZUL))
    for i, (n, q, e, t) in enumerate(capas):
        y = 24 + i * 86
        l.rect(30, y, 920, 72, t[0], 10, t[1]); l.texto(50, y + 43, n, 18, peso=600); l.texto(230, y + 31, q, 15); l.texto(230, y + 54, e, 13.5, TINTA2)
    l.guardar(os.path.join(FIG, "12_capas.png"))

def d13_momento():
    l = Lienzo(980, 400)
    l.linea(60, 120, 930, 120, "#59626f", 2)
    pasos = ((80, "0 s", "Entra en la isla", "un enemigo queda|a la vista", AMARILLO), (255, "2 s", "Nace «Atacar»", "sale del enemigo|hacia el círculo", ROJO), (430, "7 s", "Entra", "el círculo tiene ya|dos ataques", ROJO), (605, "8 s", "Se retira y pulsa E", "los fusiona en|un Atacar ×4", MORADO), (780, "14 s", "Carga y suelta", "varios golpes;|sube el Focus", ROJO))
    for x, t, n, d, tono in pasos:
        l.circulo(x + 75, 120, 8, tono[1]); l.texto(x + 75, 98, t, 15, ancla="middle", peso=600)
        caja(l, x, 150, 160, 100, n, d, tono, 14.5)
    l.texto(60, 310, "Si no se retira a tiempo, el golpe del enemigo interrumpe la revisión y rompe la Calma.", 14.5)
    l.texto(60, 336, "Si espera demasiado, los ataques se gastan solos o un pensamiento nuevo los empuja fuera.", 14.5)
    l.texto(60, 48, "Un combate corriente, paso a paso", 16, peso=600)
    l.guardar(os.path.join(FIG, "13_momento.png"))

if __name__ == "__main__":
    for n in sys.argv[1:] or [k for k in list(globals()) if k[0] == "d" and k[1:3].isdigit()]:
        globals()[n]()
