import os, sys
from collections import Counter
from analisis import *
from lienzo import *

FIG = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "figuras", "graficos")
def g(nombre): return os.path.join(FIG, nombre + ".png")
AZUL, NARANJA, VERDE = SERIES[:3]

def e1_estatica():
    d = grupos(leer("E1/anchura_por_ocupacion.csv"), "ocupacion")
    l = Lienzo(980, 440)
    cabecera(l, "Más acciones en el círculo, menos espacio para cada una", "Media de 100 repartos aleatorios por ocupación. Acción medida: Atacar.")
    p = Panel(l, 80, 110, 370, 250, 6.3, 360, range(1, 7), (0, 90, 180, 270, 360), "Anchura del sector (grados)", "Acciones en el círculo", xmin=.7)
    p.serie([(n, media(d[(str(n),)], "anchura_objetivo_grados")) for n in range(1, 7)], AZUL, True)
    for n in (1, 2, 6):
        v = media(d[(str(n),)], "anchura_objetivo_grados")
        l.texto(p.px(n) + 10, p.py(v) + (5 if n == 1 else -9), f"{es(v, 0)}°", 13, peso=600)
    q = Panel(l, 560, 110, 370, 250, 6.3, 100, range(1, 7), (0, 25, 50, 75, 100), "Selecciones acertadas según el error al apuntar", "Acciones en el círculo", xmin=.7, sufijo="%")
    for i, e in enumerate((10, 20, 30)):
        puntos = [(n, media(d[(str(n),)], f"acierto_error_{e}")) for n in range(1, 7)]
        q.serie(puntos, SERIES[i], True)
        l.texto(q.px(6) - 6, q.py(puntos[-1][1]) + 22, f"{es(puntos[-1][1], 0)}%", 13, peso=600, ancla="middle")
    leyenda(l, 560, 425, ["error de 10°", "error de 20°", "error de 30°"])
    l.guardar(g("e1_estatica"))

def e1_curva():
    d = grupos(leer("E1/curva.csv"), "intervalo_medio_s", "ocupacion_inicial", "tiempo_s")
    l = Lienzo(980, 440)
    cabecera(l, "Con el círculo lleno, la acción objetivo se pierde antes", "Porcentaje de 100 partidas en que Atacar sigue disponible. Mismas llegadas en ambas condiciones.")
    for i, (m, nombre) in enumerate((("4", "Llegada cada 4 s de media"), ("2", "Llegada cada 2 s de media"))):
        p = Panel(l, 80 + i * 480, 110, 370, 250, 40, 100, range(0, 41, 10), (0, 25, 50, 75, 100), nombre, "Segundos", sufijo="%")
        for j, o in enumerate(("2", "6")):
            t = sorted({float(k[2]) for k in d if k[0] == m and k[1] == o})
            p.serie([(0, 100)] + [(x, 100 * media(d[(m, o, f"{x:g}")], "disponible")) for x in t if x <= 40], SERIES[j])
        l.linea(p.px(28), p.y, p.px(28), p.y + p.h, TINTA2, 1.5, "6 4")
        l.texto(p.px(28) + 6, p.y + 14, "desgaste a los 28 s", 12.5, TINTA2)
    leyenda(l, 80, 425, ["empieza con 2 acciones", "empieza con 6 acciones"])
    l.guardar(g("e1_curva"))

def e1_causas():
    d = grupos(leer("E1/resumen.csv"), "intervalo_medio_s", "ocupacion_inicial")
    l = Lienzo(980, 330)
    cabecera(l, "Por qué se pierde la acción objetivo", "Porcentaje de 100 partidas por condición.")
    for i, (m, o) in enumerate((("4", "2"), ("4", "6"), ("2", "2"), ("2", "6"))):
        c = Counter(f["causa"] for f in d[(m, o)])
        y = 90 + i * 45
        l.texto(330, y + 19, f"{o} acciones, llegada cada {m} s", 14, ancla="end")
        x = 345
        for j, k in enumerate(("desplazada", "desgaste")):
            w = 5.8 * c[k]
            l.rect(x, y, w - 2, 28, SERIES[j], 4)
            l.texto(x + 10, y + 19, f"{c[k]}%", 14, "#ffffff" if j == 0 else TINTA, peso=600)
            x += w
    leyenda(l, 345, 300, ["otra acción la desplaza", "se gasta su duración"])
    l.guardar(g("e1_causas"))

def e2_mediana():
    l = Lienzo(980, 450)
    cabecera(l, "Fusionar y organizar retrasan el desplazamiento; el impulso casi lo evita", "Mediana de segundos hasta que Atacar es desplazada, círculo lleno. 100 partidas por barra, tope de 120 s.")
    nombres = ["normal", "normal +|organizada", "rango 2", "rango 2 +|organizada", "rango 3", "rango 3 +|organizada"]
    claves = ["rango1", "rango1_organizada", "rango2", "rango2_organizada", "rango3", "rango3_organizada"]
    p = Panel(l, 80, 95, 860, 255, 1, 130, (), (0, 30, 60, 90, 120), sufijo=" s")
    series = []
    for m, k in (("2.5", "0"), ("1.25", "0"), ("2.5", "1")):
        d = grupos(leer(f"E2/resumen_{m}s.csv"), "proteccion", "impulso_combate")
        series.append([cuantil([120 if num(f["tiempo_hasta_desplazamiento_s"]) != num(f["tiempo_hasta_desplazamiento_s"]) else num(f["tiempo_hasta_desplazamiento_s"]) for f in d[(c, k)]], .5) for c in claves])
    barras_agrupadas(p, nombres, series, decimales=0, tope=120)
    leyenda(l, 80, 430, ["llegada cada 2,5 s", "llegada cada 1,25 s", "cada 2,5 s con impulso de combate"])
    l.guardar(g("e2_mediana"))

def e2_direccion():
    d = grupos(leer("E2/direccion.csv"), "direccion_llegadas")
    l = Lienzo(980, 260)
    cabecera(l, "Lo que llega desplaza a lo que tiene delante", "Porcentaje de 100 partidas en que Atacar es desplazada antes de 60 s, según de dónde vienen los pensamientos.")
    for i, (k, n) in enumerate((("hacia_objetivo", "todas hacia Atacar"), ("repartidas", "repartidas por el círculo"), ("hacia_lado_opuesto", "todas hacia el lado opuesto"))):
        v = 100 * media(d[(k,)], "desplazada")
        y = 90 + i * 48
        l.texto(270, y + 17, n, 14, ancla="end")
        l.rect(282, y, 6 * v, 24, AZUL, 4)
        l.texto(292 + 6 * v, y + 17, f"{es(v, 0)}%", 14, peso=600)
    l.guardar(g("e2_direccion"))

def e3_nucleo():
    d = grupos(leer("E3/curva_nucleo.csv"), "condicion", "tiempo_s")
    l = Lienzo(980, 450)
    cabecera(l, "Reorganizar una vez conserva la intención de atacar", "Usos de Atacar disponibles, media de 100 partidas. La franja marca los 6 s de revisión de la condición B.")
    p = Panel(l, 80, 95, 860, 280, 60, 4, range(0, 61, 10), range(0, 5), ejex="Segundos", ejey="Usos disponibles")
    l.rect(p.px(8), p.y, p.px(14) - p.px(8), p.h, "#8b95a5", opacidad=.16)
    l.texto(p.px(8) + 6, p.y + p.h - 10, "revisión", 12.5, TINTA2)
    for j, k in enumerate(("A_sin_reorganizar", "B_con_revision", "C_sin_coste_temporal")):
        t = sorted(float(x[1]) for x in d if x[0] == k)
        p.serie([(0, 2)] + [(x, media(d[(k, f"{x:g}")], "usos_atacar")) for x in t], SERIES[j])
    leyenda(l, 80, 440, ["A: sin reorganizar", "B: con revisión de 6 s", "C: reorganización instantánea (control)"])
    l.guardar(g("e3_nucleo"))

def e4():
    d = grupos(leer("E4/resumen.csv"), "condicion")
    claves = ["separadas_2_usos", "fusionada_control_2_usos", "fusionada_4_usos"]
    nombres = ["dos separadas|(2 usos)", "una fusionada|con solo 2 usos", "una fusionada|(4 usos)"]
    l = Lienzo(980, 400)
    cabecera(l, "Fusionar casi duplica los ataques que se llegan a usar", "Un intento de atacar cada 10 s durante 60 s. Media de 100 partidas por condición.")
    p = Panel(l, 80, 110, 370, 200, 1, 4, (), range(0, 5), "Ataques realizados")
    barras_agrupadas(p, nombres, [[media(d[(c,)], "usos_aprovechados") for c in claves]], decimales=1)
    q = Panel(l, 560, 110, 370, 200, 1, 100, (), (0, 25, 50, 75, 100), "Tiempo con Atacar disponible", sufijo="%")
    barras_agrupadas(q, nombres, [[media(d[(c,)], "disponibilidad_pct") for c in claves]], decimales=0, sufijo="%")
    l.guardar(g("e4_usos"))

def e5():
    d = grupos(leer("E5/resumen.csv"), "condicion", "momento_necesidad_s")
    l = Lienzo(980, 440)
    cabecera(l, "Guardar solo compensa si la acción se necesita tarde", "Porcentaje de 100 partidas en que Atacar está disponible en el momento en que hace falta.")
    p = Panel(l, 80, 95, 860, 270, 95, 100, (10, 20, 30, 45, 60, 90), (0, 25, 50, 75, 100), ejex="Segundo en que se necesita la acción", sufijo="%")
    for j, k in enumerate(("nunca_guardar", "guardar_y_recuperar", "guardar_sin_tiempo_de_recuperar")):
        p.serie([(t, 100 * media(d[(k, str(t))], "disponible_al_necesitarla")) for t in (10, 20, 30, 45, 60, 90)], SERIES[j], True)
    leyenda(l, 80, 430, ["no guardarla", "guardarla y recuperarla a tiempo", "guardarla y no poder recuperarla"])
    l.guardar(g("e5_horizonte"))

def e6_impulso():
    d = grupos(leer("E6/impulso_curva.csv"), "condicion", "familia")
    l = Lienzo(980, 450)
    cabecera(l, "Insistir en una familia le da espacio; alternar lo reparte", "Grados del círculo que ocupa cada familia (dos acciones por familia). Un uso cada 2 s hasta el segundo 30.")
    for i, (c, n) in enumerate((("sostenida", "Siempre combate"), ("alternada", "Alternando las tres familias"))):
        p = Panel(l, 80 + 480 * i, 115, 370, 250, 70, 200, range(0, 71, 10), (0, 60, 120, 180), n, "Segundos", sufijo="°")
        for j, f in enumerate(("Combat", "Movement", "Interaction")):
            p.serie([(num(x["tiempo_s"]), num(x["anchura_familia_grados"])) for x in d[(c, f)]], SERIES[j])
        l.linea(p.px(30), p.y, p.px(30), p.y + p.h, TINTA2, 1.5, "6 4")
        l.texto(p.px(30) + 6, p.y + p.h - 10, "dejan de usarse", 12.5, TINTA2)
    leyenda(l, 80, 435, ["combate", "movimiento", "entorno"])
    l.guardar(g("e6_impulso"))

def e6_disponible():
    d = grupos(leer("E6/impulso_resumen.csv"), "condicion", "familia")
    l = Lienzo(980, 380)
    cabecera(l, "El coste de insistir: las otras familias duran menos", "Porcentaje de 60 s en que las acciones iniciales siguen disponibles, con llegadas cada 2,5 s. 100 partidas.")
    p = Panel(l, 80, 95, 860, 210, 1, 110, (), (0, 25, 50, 75, 100), sufijo="%")
    barras_agrupadas(p, ["combate", "movimiento", "entorno"], [[media(d[(c, f)], "disponibilidad_pct") for f in ("Combat", "Movement", "Interaction")] for c in ("sostenida", "alternada")], sufijo="%")
    leyenda(l, 80, 362, ["siempre combate", "alternando familias"])
    l.guardar(g("e6_disponible"))

def e6_focus():
    d = grupos(leer("E6/focus_resumen.csv"), "patron")
    claves = ["sostenido", "cambia_cada_4_golpes", "cambia_cada_2_golpes", "alterna_cada_golpe"]
    nombres = ["mismo rival", "cambia cada|4 golpes", "cambia cada|2 golpes", "cambia en|cada golpe"]
    l = Lienzo(980, 400)
    cabecera(l, "El Focus premia insistir en el mismo rival", "30 golpes, uno por segundo, con los valores de la campaña. Media de 200 repeticiones por patrón.")
    p = Panel(l, 80, 110, 370, 210, 1, 110, (), (0, 25, 50, 75, 100), "Partidas que entran en hiperfoco", sufijo="%")
    barras_agrupadas(p, nombres, [[100 * media(d[(c,)], "entra_en_hiperfoco") for c in claves]], sufijo="%")
    q = Panel(l, 560, 110, 370, 210, 1, 2.2, (), (0, .5, 1, 1.5, 2), "Daño medio por golpe (1 = normal)")
    barras_agrupadas(q, nombres, [[media(d[(c,)], "multiplicador_medio") for c in claves]], decimales=2)
    l.guardar(g("e6_focus"))

def e7():
    d = grupos(leer("E7/balance.csv"), "ruta", "politica")
    cap = [num(f["capacidad_energia"]) for f in leer("E7/fuentes_por_isla.csv")]
    l = Lienzo(980, 460)
    cabecera(l, "Sin guardar, la energía se queda al máximo y se pierde", "Energía al salir de cada isla según cuánto se use el cuaderno.")
    for i, (r, n) in enumerate((("solo_obligatorio", "Solo recompensas obligatorias"), ("con_cajas", "Rompiendo también las cajas"))):
        p = Panel(l, 80 + 480 * i, 115, 370, 250, 8.3, 8, range(1, 9), (0, 2, 4, 6, 8), n, "Isla", xmin=.7)
        l.trazo([(p.px(k + 1), p.py(v)) for k, v in enumerate(cap)], TINTA2, 1.5)
        l.texto(p.px(1), p.py(4) - 10, "capacidad", 12.5, TINTA2)
        for j, q in enumerate(("nunca", "selectiva", "frecuente")):
            p.serie([(num(f["isla"]), num(f["energia_final"])) for f in d[(r, q)]], SERIES[j], True)
    leyenda(l, 80, 445, ["nunca guarda", "guarda 1 por isla", "intenta guardar 3 por isla"])
    l.guardar(g("e7_energia"))

def a1_recorridos():
    datos = [leer(f"A1/recorrido{n}.csv") for n in (1, 2)]
    l = Lienzo(980, 420)
    cabecera(l, "El recorrido 2 acortó tres combates; la última isla no se superó", "Segundos por isla en cada recorrido automático. La isla 8 se detuvo a los 300 s sin superarla.")
    p = Panel(l, 80, 118, 850, 218, 1, 320, (), (0, 100, 200, 300), "Segundos por isla", sufijo=" s")
    barras_agrupadas(p, [f"isla {i}" for i in range(1, 9)], [[num(f["duracion_s"]) for f in d] for d in datos], tope=300, grosor=38)
    leyenda(l, 80, 405, ["recorrido 1: sin organizar", "recorrido 2: fusiona cuando puede"])
    l.guardar(g("a1_recorridos"))

def e3_juego():
    casos = ["A_en_movimiento", "B_quieto", "C_quieto_con_revision"]
    nombres = ["moverse", "quieto", "quieto|y ordenar"]
    d = grupos(leer("E3/juego_lejos.csv") + leer("E3/juego_cerca.csv"), "condicion", "distancia_m")
    l = Lienzo(980, 440)
    cabecera(l, "Quedarse quieto frena al enemigo, pero no lo detiene", "Resistente en la isla 5, durante 16 segundos reales. Media de cuatro repeticiones por barra.")
    p = Panel(l, 80, 115, 370, 230, 1, 18, (), (0, 4, 8, 12, 16), "Segundos que vive el enemigo", sufijo=" s")
    q = Panel(l, 560, 115, 370, 230, 1, 2.2, (), range(0, 3), "Veces que derriba al personaje")
    for panel, campo in ((p, "tiempo_encuentro_s"), (q, "derribos")):
        barras_agrupadas(panel, nombres, [[media(d[(c, k)], campo) for c in casos] for k in ("8", "4")], decimales=1 if panel is p else 0, grosor=38)
    leyenda(l, 80, 428, ["empieza a 8 m", "empieza a 4 m"])
    l.guardar(g("e3_juego"))

if __name__ == "__main__":
    for nombre in sys.argv[1:] or [n for n, f in list(globals().items()) if callable(f) and n[0] in "ea" and n[1:2].isdigit()]:
        globals()[nombre]()
        print("figura", nombre)
