import re
CLARO = {"Time.timeScale": "velocidad del juego", "Notebook": "en el cuaderno", "Wheel": "en el círculo", "guardada: en": "guardada: en", "revision False": "revisión cerrada", "meditando False": "mente en marcha",
         "revision": "revisión", "Revision": "Revisión", "raton": "ratón", "energia": "energía", "circulo": "círculo", "generacion": "generación", "accion ": "acción ", "camara": "cámara", "limite ": "límite ", "limites": "límites", "limite,": "límite,", "unicas": "únicas", "perdidas": "pérdidas", "recien": "recién"}
def limpio(texto):
    texto = re.sub(r"(\d)\.(\d)", r"\1,\2", texto)
    for original, final in CLARO.items(): texto = re.sub(r"(?<!\w)" + re.escape(original) if original[-1] in " ," else r"\b" + re.escape(original) + r"\b", final, texto)
    return re.sub(r"(límite)(?=\d)", r"\1 ", texto)
inv = leer_pc("A2/invariantes_nucleo.csv"); casos = leer_pc("A2/casos_limite_juego.csv")
ruta = {n: leer(f"A1/recorrido{n}.csv") for n in (1, 2, 3) if os.path.exists(os.path.join(RAIZ, "datos", f"A1/recorrido{n}.csv"))}
bien = lambda t: sum(f["resultado"] == "Correcto" for f in t)

d.h1("Resumen")
d.p("Se han probado las reglas del círculo de pensamientos, los ocho niveles de la campaña y la relación entre Calma, fusión, cuaderno, Focus y energía. Las pruebas son **automatizadas**: simulaciones con las mismas clases del juego y un agente guionizado que maneja ratón y teclado virtuales dentro de Unity.")
d.lista(RESUMEN)
d.aviso("Qué no dice este informe.", "La experiencia de las personas no se ha medido: **interpretación subjetiva no evaluada en el prototipo radial**. Los datos muestran qué hace el sistema, no qué se siente al jugarlo.", "C78A00", "FDF7E6")
d.indice(1)

d.h1("1. Cómo se ha probado")
d.tabla("Tres niveles de evidencia", ["Nivel", "Pregunta", "Cómo se obtiene aquí"], [
    ["Verificación técnica", "¿La regla hace lo que dice?", "Comprobaciones con resultado esperado"],
    ["Consecuencia de diseño", "¿Qué efecto tiene la regla?", "Comparaciones con las mismas semillas"],
    ["Experiencia de juego", "¿Cómo lo vive una persona?", "No evaluado"]], [3, 4, 4])
d.p("**Simulaciones.** Usan el inventario, el círculo, el impulso y la energía reales, a 60 pasos por segundo. Cada condición se repite con 100 semillas, y la semilla fija qué pensamientos llegan, cuándo y desde dónde. Así, dos condiciones con la misma semilla viven exactamente las mismas llegadas.")
d.p("**Pruebas en el juego.** El agente juega la campaña en el editor, con todos los sistemas activos. Son menos repeticiones, pero incluyen enemigos, cámara, animaciones y física.")
d.tabla("Línea base", ["Elemento", "Valor"], [
    ["Revisión de Git", "`b84d4c9`, con cambios locales sin confirmar"], ["Huella de los cambios", "`4b961b0` (contenido de Assets, ProjectSettings y Packages)"],
    ["Unity", "6000.3.5f2, URP"], ["Escena", "Campaña de ocho islas (`PrototypePEC2`)"], ["Build de Windows", BUILD],
    ["Círculo", "6 acciones; 12 pensamientos fuera; viaje de 5 s; 4 s antes de desvanecerse"], ["Acción normal", "28 s de duración; +16 s por cada fusión; 2 usos por rango al fusionar"],
    ["Energía", "2 al empezar; máximo 4, hasta 7; guardar cuesta 2"], ["Calma", "2,5 s hasta el 85 % de frenado; se recupera a 0,12 por segundo"],
    ["Impulso", "+0,34 por uso; se mantiene 6 s; baja 0,06 por segundo"], ["Focus", "+0,22 por golpe; hiperfoco desde 0,7 con cuatro golpes y 45 % de probabilidad"]], [3, 7])
d.p("La guía de pruebas hablaba de cinco subniveles. La campaña actual tiene **ocho islas**, y se han probado las ocho.")

d.h1("2. Recorrido completo (A1)", True)
d.p("**Pregunta.** ¿Se puede recorrer la campaña sin quedar bloqueado? **Cómo se midió.** El agente juega desde la primera isla, con un máximo de 300 segundos por isla. En el recorrido 1 ataca en cuanto puede, **sin ordenar la mente**. En el recorrido 2 intenta **fusionar ataques y detenerse** cuando hay una pausa.")
d.imagen(C("a1_isla1"), "Isla 1. El tutorial aísla cada gesto: primero usar una acción; después abrir la revisión y fusionar dos iguales.", 12)
d.tabla("Resultado por isla", ["Isla", "Reto"] + [c for n in ruta for c in (f"R{n}: tiempo", f"R{n}: repeticiones")], [
    [str(i + 1), NOMBRES[i]] + [c for n in ruta for c in ((es(num(ruta[n][i]["duracion_s"]), 0) + " s" + ("" if ruta[n][i]["superada"] == "1" else " (no superada)"), ruta[n][i]["reapariciones"]) if i < len(ruta[n]) else ("—", "—"))] for i in range(8)], [1, 4] + [2.4, 2] * len(ruta))
d.imagen(G("a1_recorridos"), "Tiempo por isla en cada recorrido.", 14)
for t in A1_TEXTO: d.p(t)
d.imagen(C("a1_islas"), "Islas 2 a 7 durante el recorrido 1. Cada una añade un reto y mantiene activos los anteriores.", 14)

d.h2("Matriz de progresión del tutorial (E8)")
d.tabla("Qué enseña cada isla y qué se observó", ["Isla", "Mecánica nueva", "Estímulo que la enseña", "Prueba para superarla", "Observado", "Cambio propuesto"], E8, [.7, 2, 2.4, 2.4, 2.6, 2.6], 16)

d.h1("3. Reglas y casos límite (A2)")
d.p(f"**Pregunta.** ¿Se puede duplicar, perder o bloquear una acción? Se comprobaron {len(inv)} reglas en simulación y {len(casos)} situaciones dentro del juego. **Se cumplen {bien(inv) + bien(casos)} de {len(inv) + len(casos)}.** Además, 150 000 operaciones aleatorias no produjeron ningún estado imposible.")
d.tabla("Situaciones comprobadas dentro del juego", ["Situación", "Esperado", "Observado", "Resultado"], [[limpio(f["regla"]), limpio(f["esperado"]), limpio(f["observado"]), "Correcto" if f["resultado"] == "Correcto" else "**No cumple**"] for f in casos], [4, 3.2, 3.6, 1.6], 16)
d.p("La prueba más exigente junta cuatro sucesos en el mismo instante: una acción guardada, una fusión, la llegada de un pensamiento y un cambio de isla. No se duplicó ni se perdió nada.")
d.p("Las dos comprobaciones que no se cumplen son hallazgos de diseño:")
d.lista(["**Fusionar devuelve usos gastados.** Un Atacar de cuatro usos con solo uno restante, unido a uno normal, vuelve a tener cuatro. Lo esperado eran tres. Permite atacar casi sin límite si siempre hay otra acción igual.",
         "**Caer vacía el cuaderno.** La guía del proyecto lo presenta como un lugar seguro, pero al repetir la isla se pierde lo guardado y la energía que costó."])

d.h1("4. Enemigos (A3)")
d.p("**Pregunta.** ¿Cada enemigo aporta estímulos distintos y todos se pueden vencer? El agente permaneció a cinco metros de cada uno, inmóvil, mientras se contaban los pensamientos que inspiraba.")
d.imagen(C("a3_enemigos"), "Los tres enemigos durante la medición.")
est = grupos(leer("A3/estimulos.csv"), "enemigo", "situacion")
d.tabla("Pensamientos por minuto que inspira cada enemigo", ["Enemigo", "Atacar", "Esquivar", "En revisión", "Fuera de alcance"], [
    [n] + [es(60 * sum(num(f[c]) for f in est[(k, "quieto")]) / sum(num(f["segundos"]) for f in est[(k, "quieto")]), 1) for c in ("pensamientos_atacar", "pensamientos_esquivar")] + [es(m(est[(k, s)], "por_minuto"), 0) for s in ("en revision", "fuera de alcance")]
    for k, n in (("Esfera de practica", "Esfera"), ("Resistente", "Resistente"), ("Lanzador de piedras", "Lanzador de piedras"))], [3, 2, 2, 2, 2])
for t in A3_TEXTO: d.p(t)

d.h1("5. Saturación del círculo (E1)", True)
experimento("Acciones acumuladas y acceso a una intención", "Si hay más acciones en el círculo, ¿cuesta más conservar y elegir Atacar?", "Empezar con dos acciones frente a empezar con seis, con las mismas llegadas.", "Reparto de sectores con 100 disposiciones por ocupación, y 60 segundos de llegadas con 100 semillas. La medida principal es el porcentaje de tiempo con Atacar disponible.")
d.imagen(C("e1_ocupacion"), "La misma acción con el círculo casi vacío y con el círculo lleno.")
d.imagen(G("e1_estatica"), "Espacio de Atacar y selecciones acertadas. El error al apuntar es un supuesto de la simulación, no una medida de personas.")
s = grupos(leer("E1/resumen.csv"), "intervalo_medio_s", "ocupacion_inicial")
filas = []
for it in ("4", "2"):
    a, b = s[(it, "2")], s[(it, "6")]
    dif, (lo, hi), _ = pareada(a, b, "tiempo_hasta_perdida_s")
    filas.append([f"cada {it} s", es(m(a, "disponibilidad_pct")) + " %", es(m(b, "disponibilidad_pct")) + " %", es(m(a, "tiempo_hasta_perdida_s")) + " s", es(m(b, "tiempo_hasta_perdida_s")) + " s", f"{es(dif)} s (de {es(lo)} a {es(hi)})"])
d.tabla("Dos acciones frente a seis (media de 100 parejas; intervalo del 95 %)", ["Llegadas", "Disponible con 2", "Disponible con 6", "Se pierde con 2", "Se pierde con 6", "Diferencia"], filas, [1.6, 2, 2, 2, 2, 2.8])
d.imagen(G("e1_curva"), "Cuánto aguanta Atacar en cada condición.")
d.imagen(G("e1_causas"), "Con el círculo lleno, Atacar se pierde sobre todo porque otra acción la empuja.")
resultado("La hipótesis se sostiene. Con seis acciones, Atacar ocupa la tercera parte del espacio que con dos y se pierde unos siete segundos antes. Cambia también la causa: de gastarse a ser empujada.")
d.p("**Dato en contra.** En la réplica dentro del juego, con una sola semilla, Atacar duró más con seis acciones (26,6 s) que con dos (21,8 s). Una partida suelta puede contradecir la media; por eso no se saca ninguna conclusión de ella.")
lectura("La saturación funciona como obstáculo: reduce el espacio y el tiempo de una intención sin tocar los controles.", "El efecto depende de la frecuencia de llegada. No indica si una persona lo percibe como saturación.")

d.h1("6. Desplazamiento y resistencia (E2)")
experimento("Qué protege a una acción", "¿Fusionar, organizar y el impulso retrasan que una acción sea empujada?", "Seis niveles de protección, con y sin impulso, a tres frecuencias de llegada.", "Círculo lleno, sin desgaste por tiempo, hasta 120 segundos.")
d.imagen(C("e2_choque"), "Una acción normal frente a una llegada con el círculo lleno.")
d.imagen(C("e2_resiste"), "La misma situación contra una acción fusionada.")
d.imagen(G("e2_mediana"), "Tiempo hasta que Atacar es empujada fuera del círculo.")
d.imagen(G("e2_direccion"), "La dirección de llegada importa tanto como la cantidad.")
resultado("Fusionar u organizar a mano duplica el tiempo que aguanta; las dos cosas juntas lo triplican. El **impulso** pesa mucho más: con él, Atacar casi nunca se pierde a ritmo normal.")
lectura("Organizar tiene un efecto real, pero queda eclipsado en cuanto se ataca varias veces seguidas. Conviene rebajar la resistencia que da el impulso (hoy +2,5) para que la decisión de organizar siga importando.", "El impulso se mantuvo al máximo durante toda la prueba, que es su mejor caso.")

d.h1("7. Calma y revisión (E3)", True)
experimento("Detenerse para reorganizar", "¿Parar y ordenar mejora las opciones futuras, y a qué precio?", "A: seguir sin ordenar. B: quedarse quieto. C: quedarse quieto y ordenar con E.", "Primero en simulación, para aislar el efecto sobre la mente. Después en el juego, con el Resistente a ocho y a cuatro metros, cuatro semillas y 16 segundos por caso.")
d.imagen(C("e3_juego"), "Las dos formas de detenerse, medidas en la isla 5.", 14)
d.imagen(C("e3_distracciones"), "Beneficio añadido de la Calma: al completarse, borra las distracciones del círculo.", 14)
d.imagen(G("e3_nucleo"), "En la mente: ordenar una sola vez conserva la capacidad de atacar durante casi un minuto.")
d.imagen(G("e3_juego"), "En el mundo: cuánto avanza el enemigo y cuántas veces derriba al personaje.")
j = grupos(leer("E3/juego_lejos.csv") + leer("E3/juego_cerca.csv"), "distancia_m", "condicion")
d.tabla("Dentro del juego (media de cuatro semillas, 16 s reales)", ["Distancia", "Caso", "Tiempo vivido por el enemigo", "Derribos", "Caídas al vacío", "Pensamientos nuevos", "Usos de Atacar"], [
    [k + " m", n, es(m(j[(k, c)], "tiempo_encuentro_s")) + " s", es(m(j[(k, c)], "derribos")), str(sum(f["reinicio_s"] != "" for f in j[(k, c)])) + " de 4", es(m(j[(k, c)], "pensamientos_generados")), es(statistics.fmean(num(f["usos_objetivo"]) if f["objetivo_disponible"] == "1" else 0 for f in j[(k, c)]))]
    for k in ("8", "4") for c, n in (("A_en_movimiento", "A: moverse"), ("B_quieto", "B: quieto"), ("C_quieto_con_revision", "C: quieto y ordenar"))], [1.3, 2.4, 2.4, 1.3, 1.4, 1.8, 1.6])
for t in E3_TEXTO: d.p(t)

d.h1("8. Fusión (E4)", True)
experimento("Convertir varias acciones en una mejor", "¿Es mejor una acción fusionada que dos separadas?", "Dos Atacar separados, uno fusionado de cuatro usos, y uno fusionado limitado a dos usos como control.", "Un intento de ataque cada diez segundos durante un minuto, 100 semillas.")
d.imagen(C("e4_fusion"), "Dos acciones de un uso se convierten en una de cuatro.")
d.imagen(G("e4_usos"), "Ataques realizados y tiempo con Atacar disponible.")
resultado("La acción fusionada da el doble de ataques. El control explica por qué: con solo dos usos, fusionar mejora poco. La ventaja viene de que **la regla duplica los usos**, no de ocupar un solo hueco.")
lectura("Fusionar siempre compensa: no hay motivo para mantener dos acciones iguales separadas. Si se busca un dilema, la fusión debería costar algo.", "El ritmo de ataque es fijo; en combate real se gastan más deprisa.")

d.h1("9. Cuaderno (E5)")
experimento("Guardar para más tarde", "¿Cuándo compensa pagar por guardar una acción?", "No guardar, guardar y recuperar a tiempo, o guardar y no poder recuperar.", "La acción se necesita entre los segundos 10 y 90; 100 semillas por momento.")
d.imagen(C("e5_guardar"), "Guardar una acción, paso a paso.")
d.imagen(G("e5_horizonte"), "Disponibilidad de la acción según cuándo se necesita.")
resultado("Si se necesita pronto, guardar no aporta nada. A partir de 20 segundos, sí: a los 30 segundos nadie que no la guardara la conserva, frente al 76 % de quienes sí lo hicieron.")
d.p("**Hallazgo.** Recuperar no llega al 100 %: con el círculo lleno, la acción recuperada compite como cualquier otra y puede rebotar. Además vuelve con la duración completa, así que guardarla también la renueva.")
lectura("El cuaderno cumple su papel de memoria externa, pero falla justo cuando más se necesita. Lo recuperado debería entrar con prioridad.", "La simulación supone que se sabe de antemano qué se necesitará y cuándo.")

d.h1("10. Focus, hiperfoco e impulso (E6)", True)
d.p("El proyecto tiene dos sistemas que premian la insistencia. **Focus** depende del enemigo golpeado; **impulso**, del tipo de acción. Un Focus basado en la actividad, como el que plantea la guía, no está implementado.")
d.h2("Focus en un enemigo")
d.imagen(C("e6_focus"), "Del combate normal al hiperfoco: el mundo se oscurece y solo queda el rival.")
d.imagen(G("e6_focus"), "Insistir en un rival frente a repartir los golpes.")
for t in FOCUS_TEXTO: d.p(t)
d.h2("Impulso de una familia de acciones")
d.imagen(C("e6_impulso"), "El círculo antes y después de tres usos de combate.", 12)
d.imagen(G("e6_impulso"), "Espacio que gana y cede cada familia.")
d.imagen(G("e6_disponible"), "Lo que se gana en combate se pierde en las demás familias.")
resultado("Insistir en combate mantiene sus acciones disponibles el 100 % del tiempo, pero deja las de movimiento y entorno cerca del 30 %. Alternar las mantiene todas entre el 44 y el 60 %.")
d.p("**Hallazgo.** Esquivar se dibuja en azul, como el movimiento, pero cuenta como combate. Esquivar refuerza los ataques, y el color no lo anuncia.")
lectura("Hay un intercambio claro entre profundidad y variedad. El coste existe y se puede ver.", "Que ese estrechamiento se interprete como concentración no se ha evaluado.")

d.h1("11. Energía (E7)", True)
experimento("Una economía para guardar", "¿La energía obliga a elegir?", "No guardar nunca, guardar una acción por isla o intentar guardar tres, con y sin cajas.", "Se recorren las recompensas reales de las ocho islas.")
d.imagen(G("e7_energia"), "Energía disponible al salir de cada isla. La línea gris es la capacidad máxima.")
resultado("La campaña ofrece 27 piezas en la ruta obligatoria y 15 más en cajas. Guardando una acción por isla nunca falta. Intentando guardar tres, el juego rechaza una o dos por isla. Sin guardar, la energía se queda al máximo y lo que se gana después se pierde.")
d.p("Las recompensas no dependen solo de pelear: 11 piezas vienen de enemigos, 16 de objetivos y puertas y 15 de cajas.")
lectura("La energía limita a quien usa mucho el cuaderno, pero no significa nada para quien no lo usa. Necesita otro destino o menos recompensas fijas.", "La política de guardado es fija; una persona la adaptaría.")

d.h1("12. Evaluación heurística", True)
d.p("Revisión con diez criterios. La gravedad va de 0 (sin problema) a 3 (impide jugar). La hizo quien conoce el proyecto, y esa familiaridad oculta problemas que alguien nuevo sí encontraría.")
d.tabla("Diez criterios", ["Criterio", "Grav.", "Qué funciona", "Problema", "Propuesta"], HEURISTICAS, [2.6, .8, 3, 3.2, 3], 16)

d.h1("13. Registro de decisiones", True)
d.p("Cambios ya incorporados en la versión probada. Ninguno está confirmado todavía en Git, así que todos parten de la revisión `b84d4c9` y no tienen revisión posterior.")
d.tabla("Decisiones tomadas", ["ID", "Situación observada", "Hipótesis", "Cambio", "Comprobación", "Qué se aprendió"], DECISIONES, [.8, 2.6, 2.8, 2.6, 2.8, 2.4], 16)
d.p("Estas propuestas nacen de las pruebas. **No se ha cambiado ninguna regla del juego** durante la medición.")
d.tabla("Cambios propuestos al terminar las pruebas", ["ID", "Cambio", "Prueba que lo motiva", "Modificación concreta", "Regresión necesaria"], PENDIENTES, [.8, 3.6, 2, 3.4, 2.4], 16)

d.h1("14. Correcciones aplicadas después", True)
d.p("Los capítulos anteriores describen la versión probada. Con sus resultados se aplicaron estas correcciones y se repitieron las pruebas afectadas.")
d.tabla("Qué se cambió y qué dio al repetir la prueba", ["ID", "Problema", "Cambio", "Resultado al repetir"], CORRECCIONES, [.8, 3.2, 4, 4], 17)
d.tabla("Recorrido completo del agente, antes y después", ["Isla", "Antes (s)", "Después (s)", "Caídas antes", "Caídas después"], TRAS_RECORRIDO, [1.4, 2, 2, 2, 2])
d.imagen(C("golpe_baldosas"), "Un golpe no quita salud: rompe el suelo.", 14)
d.p("**Límite.** Es un recorrido por versión y con el mismo agente. Indica que la isla 8 ya se puede superar, no cuánto le costará a una persona. **Sigue pendiente** la energía sobrante (P5): lo que no cabe se pierde.")

d.h2("Partida del autor")
d.p("El 24 de diciembre, antes de los cambios D19 y D20, el autor completó las ocho islas en 8 minutos y 24 segundos, sin errores en el registro.")
d.tabla("Partida del autor, según el registro del juego", ["Isla", "Tiempo (s)", "Fusiones", "Derribos", "Repeticiones"], [
    ["1", "31", "1", "0", "0"], ["2", "31", "2", "0", "0"], ["3", "16", "0", "0", "0"], ["4", "49", "2", "0", "0"],
    ["5", "43", "2", "1", "0"], ["6", "39", "4", "0", "0"], ["7", "44", "2", "0", "0"], ["8", "252", "17", "4", "3"]], [1.4, 2, 2, 2, 2])
d.p("**Qué se observa.** Hizo 30 fusiones, y en todas las islas salvo la de Calma. La isla 8 ocupó la mitad del tiempo y todas las repeticiones. Guardó dos acciones en el cuaderno y no recuperó ninguna.")
d.p("**Límite.** Es una sola partida y de quien conoce el juego por dentro. No indica cuánto le costaría a otra persona.")

d.h1("15. Conclusiones", True)
for titulo, puntos in CONCLUSIONES:
    d.h3(titulo); d.lista(puntos)
d.h1("Anexo. Cómo repetir las pruebas")
d.p("Los datos están en `Pruebas/datos`, un directorio por experimento; las figuras, en `Pruebas/figuras`; y los programas, en `Pruebas/arnes`. `config.json` reúne los parámetros. Cada fila de eventos incluye condición, semilla, isla, tiempo real y tiempo de juego. En `A2` los campos se separan con punto y coma.")
