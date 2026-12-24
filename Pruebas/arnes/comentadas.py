import base64, os, struct, sys, textwrap
from lienzo import Lienzo, TINTA, TINTA2

BASE = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "figuras")
ACENTO = "#d5483f"

def montaje(nombre, paneles, columnas=None, ancho=1120):
    columnas = columnas or len(paneles)
    hueco = 16
    w = (ancho - hueco * (columnas - 1)) / columnas
    filas = [paneles[i:i + columnas] for i in range(0, len(paneles), columnas)]
    letras = int(w / 8)
    medidas = []
    for fila in filas:
        alto_img = max(w * p["zona"][3] / p["zona"][2] for p in fila)
        renglones = max(sum(len(textwrap.wrap(n[-1], letras - 4)) for n in p["notas"]) for p in fila)
        medidas.append((alto_img, 36 + alto_img + 14 + renglones * 21 + 14))
    l = Lienzo(ancho, int(sum(a for _, a in medidas)))
    y0 = 0
    for fila, (alto_img, alto) in zip(filas, medidas):
        for i, p in enumerate(fila):
            x = i * (w + hueco)
            ruta = os.path.join(BASE, "capturas", p["foto"] + ".png")
            with open(ruta, "rb") as archivo:
                datos = archivo.read()
            iw, ih = struct.unpack(">II", datos[16:24])
            zx, zy, zw, zh = p["zona"]
            e = w / zw
            l.texto(x + 2, y0 + 24, p["titulo"], 15.5, peso=600)
            l.crudo(f'<svg x="{x:.1f}" y="{y0 + 36:.1f}" width="{w:.1f}" height="{zh * e:.1f}" viewBox="{zx} {zy} {zw} {zh}"><image width="{iw}" height="{ih}" xlink:href="data:image/png;base64,{base64.b64encode(datos).decode()}"/></svg>')
            y = y0 + 36 + alto_img + 24
            for k, (nx, ny, texto) in enumerate(p["notas"], 1):
                if nx is not None:
                    cx, cy = x + (nx - zx) * e, y0 + 36 + (ny - zy) * e
                    l.circulo(cx, cy, 12, ACENTO)
                    l.texto(cx, cy + 5, k, 13, "#ffffff", "middle", 700)
                    l.circulo(x + 11, y - 5, 9, ACENTO, grosor=0)
                    l.texto(x + 11, y - .5, k, 11, "#ffffff", "middle", 700)
                for renglon in textwrap.wrap(texto, letras - 4):
                    l.texto(x + (26 if nx is not None else 2), y, renglon, 13.4, TINTA2)
                    y += 21
        y0 += alto
    l.guardar(os.path.join(BASE, "comentadas", nombre + ".png"))

TODO = (0, 0, 1135, 674)
MEDIO = (190, 60, 760, 600)
P = lambda foto, titulo, zona, *notas: dict(foto=foto, titulo=titulo, zona=zona, notas=notas)

def a1_isla1():
    montaje("a1_isla1", [
        P("a1_isla1_actuar", "Paso 1 · Usar", MEDIO, (610, 152, "Una flecha señala la única acción que hace falta: Atacar."), (735, 379, "La esfera no se mueve ni ataca. Equivocarse no tiene coste."), (860, 520, "La salida está cerrada hasta completar los pasos.")),
        P("a1_isla1_combinar", "Paso 3 · Fusionar", MEDIO, (370, 377, "Acción de origen: el ratón la agarra aquí…"), (600, 130, "…y la suelta sobre otra igual."), (680, 618, "El cuaderno ya se ve, aunque todavía no se exige usarlo."))])

def a1_islas():
    montaje("a1_islas", [
        P("a1_isla2", "Isla 2 · Enfundar y correr", TODO, (852, 490, "Baldosas frágiles: hay que cruzarlas corriendo."), (300, 534, "Correr llega desde fuera del círculo.")),
        P("a1_isla3", "Isla 3 · Calma", TODO, (700, 326, "Santuario iluminado: indica dónde quedarse quieto.")),
        P("a1_isla4", "Isla 4 · Saltar y abrirse paso", TODO, (840, 113, "Una esfera bloquea el siguiente tramo."), (750, 386, "El abismo inspira Saltar.")),
        P("a1_isla5", "Isla 5 · Primer rival peligroso", TODO, (830, 250, "El Resistente se acerca y golpea."), (566, 400, "Ondas de Calma alrededor del personaje quieto.")),
        P("a1_isla6", "Isla 6 · Focus, dos rivales", TODO, (520, 200, "Primer rival, ya al alcance."), (820, 475, "El segundo rival se aproxima: hay que elegir.")),
        P("a1_isla7", "Isla 7 · Lanzador de piedras", TODO, (800, 178, "El Lanzador guarda las distancias."), (650, 190, "Sus pensamientos viajan hacia el círculo."))], columnas=2)

def e1_ocupacion():
    montaje("e1_ocupacion", [
        P("e1_ocupacion2", "Dos acciones", MEDIO, (640, 153, "Atacar ocupa medio círculo: 180°."), (640, 467, "La otra mitad es de Esquivar.")),
        P("e1_ocupacion6", "Seis acciones", MEDIO, (640, 153, "El mismo Atacar ocupa ahora un sexto: 60°."), (None, None, "El gesto es idéntico, pero exige tres veces más puntería."))])

def e2_choque():
    zona = (300, 30, 540, 470)
    montaje("e2_choque", [
        P("e2_desplaza_antes", "1. Llega un pensamiento", zona, (700, 95, "«Recoger» vuela hacia Atacar. El círculo está lleno."), (520, 153, "Un aro avisa de qué acción está en peligro.")),
        P("e2_desplaza_despues", "2. Atacar sale despedido", zona, (620, 153, "«Recoger» ocupa el sitio."), (440, 130, "Atacar queda fuera: ya no se puede usar y se desvanece."))])
    montaje("e2_resiste", [
        P("e2_resiste_antes", "1. Llega otro pensamiento", zona, (700, 92, "«Observar» vuela hacia el mismo sitio."), (510, 153, "Esta vez hay un Atacar fusionado (×4), más grande.")),
        P("e2_resiste_despues", "2. La acción fusionada aguanta", zona, (640, 118, "Un arco de luz muestra que ha resistido."), (430, 129, "El recién llegado es quien queda fuera."))])

def e4_fusion():
    zona = (230, 40, 680, 634)
    montaje("e4_fusion", [
        P("e4_antes", "Antes", zona, (640, 143, "Un Atacar de un uso."), (350, 363, "Otro Atacar igual.")),
        P("e4_arrastre", "Durante", zona, (640, 143, "Se arrastra uno sobre el otro.")),
        P("e4_despues", "Después", zona, (640, 143, "Queda un solo Atacar de cuatro usos, con un sector mayor."), (690, 552, "El juego lo confirma: «4 usos · Duración renovada»."))])

def e5_guardar():
    zona = (0, 0, 860, 674)
    montaje("e5_guardar", [
        P("e5_antes", "Antes", zona, (165, 48, "Tres piezas de energía."), (290, 615, "Huecos libres del cuaderno; cada uno cuesta dos piezas.")),
        P("e5_guardando", "Al guardar", zona, (270, 98, "Dos piezas bajan del marcador hacia el cuaderno."), (340, 600, "Atacar ×4 ya está anotado.")),
        P("e5_despues", "Después", zona, (165, 48, "Queda una pieza: no alcanza para guardar otra."), (None, None, "En el círculo solo permanece Esquivar, que ahora ocupa los 360°."))])

def e3_distracciones():
    zona = (300, 30, 540, 470)
    montaje("e3_distracciones", [
        P("e3_distracciones_antes", "1. Al detenerse", zona, (None, None, "Tres de las seis acciones son distracciones (gris).")),
        P("e3_distracciones_disipandose", "2. Calma completa", zona, (None, None, "A los 2,5 s las grises se deshacen en partículas.")),
        P("e3_distracciones_despues", "3. Mente despejada", zona, (None, None, "Quedan las útiles, con el doble de espacio."))])

def e3_juego():
    montaje("e3_juego", [
        P("e3_calma", "Quieto: el mundo se frena", TODO, (None, None, "El sello dorado indica Calma completa. Los pensamientos de peligro siguen llegando.")),
        P("e3_revision", "Quieto y ordenando", TODO, (None, None, "Con E se congela también la mente y se pueden fusionar los dos ataques."))])

def e6_impulso():
    zona = (300, 30, 540, 500)
    montaje("e6_impulso", [
        P("e6_impulso_antes", "Sin impulso", zona, (None, None, "Las seis acciones ocupan lo mismo.")),
        P("e6_impulso_despues", "Tras tres usos de combate", zona, (650, 152, "Atacar crece y brilla."), (650, 470, "Esquivar también: es de la familia de combate, aunque se pinte de azul."), (None, None, "Las demás se apagan y encogen."))])

def e6_focus():
    montaje("e6_focus", [
        P("e6_focus_golpe2", "Primeros golpes", TODO, (None, None, "La isla se ve entera y los dos rivales importan por igual.")),
        P("e6_focus_golpe7", "Hiperfoco", TODO, (None, None, "Todo se apaga salvo el rival elegido. El círculo casi desaparece."))])

def a3_enemigos():
    montaje("a3_enemigos", [
        P("a3_isla2", "Esfera", (470, 170, 420, 330), (None, None, "No ataca. Sirve para aprender a golpear.")),
        P("a3_isla5", "Resistente", (470, 110, 420, 330), (None, None, "Busca el cuerpo a cuerpo.")),
        P("a3_isla7", "Lanzador de piedras", (440, 110, 420, 330), (None, None, "Mantiene la distancia y ataca de lejos."))])

def golpe_baldosas():
    montaje("golpe_baldosas", [
        P("derribo_baldosas", "Justo después del golpe", (400, 130, 520, 400), (630, 340, "El personaje, derribado. Su baldosa aguanta."), (755, 372, "Hueco: tres baldosas vecinas se han hundido."), (716, 262, "El enemigo. Su baldosa tampoco cae."))], ancho=820)

if __name__ == "__main__":
    for nombre in sys.argv[1:]:
        globals()[nombre]()
