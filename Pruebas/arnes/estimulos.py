import csv, os
from analisis import RAIZ, leer, num
eventos = leer("A3/eventos.csv")
filas = leer("A3/estimulos.csv")
for fila in filas:
    condicion = fila["enemigo"].split(" ")[0] + "_" + fila["situacion"].replace(" ", "_")
    propios = [e for e in eventos if e["condition"] == condicion and e["seed"] == fila["semilla"]]
    cuenta = {a: [num(e["game_time_s"]) for e in propios if e["event_type"] == "thought_spawned" and e["action_type"] == a and num(e["game_time_s"]) > 1] for a in ("Attack", "Dodge")}
    todos = sorted(cuenta["Attack"] + cuenta["Dodge"])
    fila["pensamientos_atacar"], fila["pensamientos_esquivar"] = len(cuenta["Attack"]), len(cuenta["Dodge"])
    fila["por_minuto"] = round(len(todos) * 60 / num(fila["segundos"]), 1)
    fila["intervalo_medio_s"] = round((todos[-1] - todos[0]) / (len(todos) - 1), 2) if len(todos) > 1 else ""
    fila.pop("primer_pensamiento_s", None)
with open(os.path.join(RAIZ, "A3", "estimulos.csv"), "w", encoding="utf-8", newline="") as archivo:
    salida = csv.DictWriter(archivo, filas[0].keys()); salida.writeheader(); salida.writerows(filas)
