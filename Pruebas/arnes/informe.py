import csv, os, statistics
from analisis import *
from documento import Documento
from lienzo import es
from registros import *
from lecturas import *

RAIZ = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..")
G = lambda n: os.path.join(RAIZ, "figuras", "graficos", n + ".png")
C = lambda n: os.path.join(RAIZ, "figuras", "comentadas", n + ".png")
AUTOR = "Jesús David Angarita Ibarbuen"
def leer_pc(ruta):
    with open(os.path.join(RAIZ, "datos", ruta), encoding="utf-8-sig") as archivo:
        return list(csv.DictReader(archivo, delimiter=";"))

m = lambda filas, campo: media(filas, campo)

d = Documento("Informe de pruebas de MiddleSlash", "Verificación técnica y efectos mecánicos del prototipo de pensamientos",
              [AUTOR, "Trabajo final de máster · UOC", "Diciembre de 2026", "Línea base: revisión b84d4c9 con cambios locales (huella 4b961b0). Unity 6000.3.5f2."], AUTOR)

def experimento(codigo, pregunta, comparacion, intento):
    d.h2(codigo)
    d.p(f"**Pregunta.** {pregunta}")
    d.p(f"**Comparación.** {comparacion}")
    d.p(f"**Cómo se midió.** {intento}")

def resultado(texto): d.p(f"**Resultado.** {texto}")
def lectura(texto, limite):
    d.p(f"**Qué significa para el diseño.** {texto}")
    d.p(f"**Límite.** {limite}")

exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "informe_texto.py"), encoding="utf-8").read())
d.guardar(os.path.join(RAIZ, "Informe_de_pruebas_MiddleSlash.docx"))
