import html, os, subprocess, tempfile

TINTA, TINTA2, REJILLA, FONDO = "#191919", "#5c5c5c", "#e3e3e3", "#ffffff"
SERIES = ["#257de0", "#f47230", "#00b894", "#f2a600", "#ee7fac", "#008a17", "#6a4ce2"]
NAVEGADOR = r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe"

class Lienzo:
    def __init__(self, ancho, alto):
        self.ancho, self.alto, self.partes = ancho, alto, []

    def texto(self, x, y, contenido, tam=14, color=TINTA, ancla="start", peso=400, giro=None, tope=None):
        tam = round(tam * 1.14, 1)
        if tope:
            tam = round(min(tam, tope / (max(1, len(str(contenido))) * (.55 if peso > 500 else .515))), 1)
        rot = f' transform="rotate({giro} {x} {y})"' if giro else ""
        self.partes.append(f'<text x="{x:.1f}" y="{y:.1f}" font-size="{tam}" fill="{color}" text-anchor="{ancla}" font-weight="{peso}"{rot}>{html.escape(str(contenido))}</text>')

    def linea(self, x1, y1, x2, y2, color=REJILLA, grosor=1, guion=""):
        self.partes.append(f'<line x1="{x1:.1f}" y1="{y1:.1f}" x2="{x2:.1f}" y2="{y2:.1f}" stroke="{color}" stroke-width="{grosor}"{" stroke-dasharray=" + chr(34) + guion + chr(34) if guion else ""}/>')

    def rect(self, x, y, w, h, color, r=0, borde=None, opacidad=1):
        self.partes.append(f'<rect x="{x:.1f}" y="{y:.1f}" width="{max(0, w):.1f}" height="{max(0, h):.1f}" rx="{r}" fill="{color}" fill-opacity="{opacidad}"{f" stroke={chr(34)}{borde}{chr(34)} stroke-width={chr(34)}1.5{chr(34)}" if borde else ""}/>')

    def circulo(self, x, y, r, color, borde=FONDO, grosor=2):
        self.partes.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="{r}" fill="{color}" stroke="{borde}" stroke-width="{grosor}"/>')

    def trazo(self, puntos, color, grosor=2.5, relleno="none", opacidad=1):
        d = "M" + "L".join(f"{x:.1f} {y:.1f}" for x, y in puntos)
        self.partes.append(f'<path d="{d}" fill="{relleno}" fill-opacity="{opacidad}" stroke="{color}" stroke-width="{grosor}" stroke-linejoin="round" stroke-linecap="round"/>')

    def crudo(self, svg):
        self.partes.append(svg)

    def svg(self):
        return (f'<svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" width="{self.ancho}" height="{self.alto}" viewBox="0 0 {self.ancho} {self.alto}" '
                f'font-family="Segoe UI, Arial, sans-serif"><rect width="100%" height="100%" fill="{FONDO}"/>' + "".join(self.partes) + "</svg>")

    def guardar(self, ruta):
        ruta = os.path.abspath(ruta)
        os.makedirs(os.path.dirname(ruta), exist_ok=True)
        with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as carpeta:
            pagina = os.path.join(carpeta, "figura.html")
            with open(pagina, "w", encoding="utf-8") as archivo:
                archivo.write(f'<!doctype html><meta charset="utf-8"><style>body{{margin:0;overflow:hidden}}svg{{display:block}}</style>{self.svg()}')
            subprocess.run([NAVEGADOR, "--headless=new", "--disable-gpu", "--hide-scrollbars", "--allow-file-access-from-files", "--force-device-scale-factor=2",
                            f"--user-data-dir={carpeta}/perfil", f"--window-size={self.ancho},{self.alto}", f"--screenshot={ruta}", "file:///" + pagina.replace("\\", "/")],
                           check=True, capture_output=True, timeout=60)

def cabecera(l, titulo, subtitulo=""):
    l.texto(24, 34, titulo, 19, peso=600)
    if subtitulo:
        l.texto(24, 57, subtitulo, 14, TINTA2)

def leyenda(l, x, y, nombres, colores=SERIES):
    for nombre, color in zip(nombres, colores):
        l.rect(x, y - 10, 12, 12, color, 3)
        l.texto(x + 18, y, nombre, 14, TINTA)
        x += 44 + len(nombre) * 8.2

class Panel:
    def __init__(self, l, x, y, w, h, xmax, ymax, xticks, yticks, titulo="", ejex="", ejey="", xmin=0, sufijo=""):
        self.l, self.x, self.y, self.w, self.h, self.xmax, self.ymax, self.xmin = l, x, y, w, h, xmax, ymax, xmin
        if titulo:
            l.texto(x, y - 14, titulo, 15, peso=600)
        for v in yticks:
            l.linea(x, self.py(v), x + w, self.py(v), "#9a9a9a" if v == 0 else REJILLA)
            l.texto(x - 8, self.py(v) + 5, f"{v:g}{sufijo}".replace(".", ","), 13, TINTA2, "end")
        for v in xticks:
            l.texto(self.px(v), y + h + 20, f"{v:g}".replace(".", ","), 13, TINTA2, "middle")
        if ejex:
            l.texto(x + w / 2, y + h + 42, ejex, 13, TINTA2, "middle")
        if ejey:
            l.texto(x - 46, y + h / 2, ejey, 13, TINTA2, "middle", giro=-90)

    def px(self, v): return self.x + (v - self.xmin) / (self.xmax - self.xmin) * self.w
    def py(self, v): return self.y + self.h - v / self.ymax * self.h

    def serie(self, puntos, color, puntos_visibles=False):
        coords = [(self.px(a), self.py(b)) for a, b in puntos]
        self.l.trazo(coords, color)
        if puntos_visibles:
            for a, b in coords:
                self.l.circulo(a, b, 5, color)

    def referencia(self, v, nombre):
        self.l.linea(self.x, self.py(v), self.x + self.w, self.py(v), TINTA2, 1.5, "6 4")
        self.l.texto(self.x + self.w, self.py(v) - 6, nombre, 13, TINTA2, "end")

def barra(l, x, base, w, alto, color):
    alto = max(alto, 0)
    if alto < 5:
        l.rect(x, base - alto, w, alto, color)
        return
    l.crudo(f'<path d="M{x:.1f} {base:.1f}V{base - alto + 4:.1f}q0 -4 4 -4H{x + w - 4:.1f}q4 0 4 4V{base:.1f}Z" fill="{color}"/>')

def es(valor, decimales=1):
    return f"{valor:.{decimales}f}".replace(".", ",")

def barras_agrupadas(panel, categorias, series, colores=SERIES, decimales=0, sufijo="", grosor=24, tope=None):
    hueco = panel.w / len(categorias)
    n = len(series)
    for i, categoria in enumerate(categorias):
        centro = panel.x + hueco * (i + .5)
        for j, valores in enumerate(series):
            valor = valores[i]
            x = centro + (j - n / 2) * (grosor + 2) + 1
            barra(panel.l, x, panel.y + panel.h, grosor, panel.h * valor / panel.ymax, colores[j])
            panel.l.texto(x + grosor / 2, panel.py(valor) - 6, (f">{tope}" if tope and valor >= tope else es(valor, decimales) + sufijo), 12.5, TINTA, "middle")
        for k, renglon in enumerate(categoria.split("|")):
            panel.l.texto(centro, panel.y + panel.h + 20 + k * 17, renglon, 13, TINTA2, "middle")
