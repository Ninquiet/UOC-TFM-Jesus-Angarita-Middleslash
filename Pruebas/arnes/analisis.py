import csv, math, os, random, statistics as st
from collections import defaultdict

RAIZ = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "datos")

def leer(ruta):
    with open(os.path.join(RAIZ, ruta), encoding="utf-8-sig") as archivo:
        return list(csv.DictReader(archivo))

def num(valor):
    return float(valor) if valor not in ("", None) else math.nan

def grupos(filas, *claves):
    salida = defaultdict(list)
    for fila in filas:
        salida[tuple(fila[c] for c in claves)].append(fila)
    return salida

def media(filas, campo):
    return st.fmean(num(f[campo]) for f in filas)

def cuantil(valores, q):
    orden = sorted(valores)
    posicion = (len(orden) - 1) * q
    bajo = int(posicion)
    alto = min(bajo + 1, len(orden) - 1)
    return orden[bajo] + (orden[alto] - orden[bajo]) * (posicion - bajo)

def intervalo(valores, repeticiones=4000):
    azar = random.Random(7)
    medias = [st.fmean(azar.choices(valores, k=len(valores))) for _ in range(repeticiones)]
    return cuantil(medias, .025), cuantil(medias, .975)

def pareada(a, b, campo):
    indice = {f["semilla"]: num(f[campo]) for f in a}
    diferencias = [num(f[campo]) - indice[f["semilla"]] for f in b]
    return st.fmean(diferencias), intervalo(diferencias), diferencias
