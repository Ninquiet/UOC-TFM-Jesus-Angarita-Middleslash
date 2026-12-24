import os, re, struct, zipfile
from xml.sax.saxutils import escape

EMU = 9525
ANCHO_TEXTO = 9638
NS = ('xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships" '
      'xmlns:wp="http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing" xmlns:a="http://schemas.openxmlformats.org/drawingml/2006/main" '
      'xmlns:pic="http://schemas.openxmlformats.org/drawingml/2006/picture"')

def medidas(ruta):
    with open(ruta, "rb") as archivo:
        return struct.unpack(">II", archivo.read(24)[16:24])

def tramos(texto, tam=None, color=None):
    salida = ""
    for parte in re.split(r"(\*\*.+?\*\*|`.+?`|_[^_ ][^_]*_(?=\W|$))", texto):
        if not parte:
            continue
        estilo = ""
        if parte.startswith("**"):
            parte, estilo = parte[2:-2], "<w:b/>"
        elif parte.startswith("`"):
            parte, estilo = parte[1:-1], '<w:rFonts w:ascii="Consolas" w:hAnsi="Consolas" w:cs="Consolas"/>'
        elif parte.startswith("_") and parte.endswith("_"):
            parte, estilo = parte[1:-1], "<w:i/>"
        if color:
            estilo += f'<w:color w:val="{color}"/>'
        if tam:
            estilo += f'<w:sz w:val="{tam}"/>'
        salida += f'<w:r><w:rPr>{estilo}</w:rPr><w:t xml:space="preserve">{escape(parte)}</w:t></w:r>'
    return salida

class Documento:
    def __init__(self, titulo, subtitulo, lineas, autor):
        self.titulo, self.autor, self.cuerpo, self.imagenes = titulo, autor, [], []
        self.figura = self.cuadro = 0
        self.p(titulo, "Title")
        self.p(subtitulo, "Subtitle")
        for linea in lineas:
            self.p(linea, "Portada")

    def p(self, texto, estilo="Cuerpo", extra=""):
        self.cuerpo.append(f'<w:p><w:pPr><w:pStyle w:val="{estilo}"/>{extra}</w:pPr>{tramos(texto)}</w:p>')

    def indice(self, niveles=2):
        self.p("Contenido", "TituloIndice")
        self.cuerpo.append('<w:p><w:r><w:fldChar w:fldCharType="begin"/></w:r><w:r><w:instrText xml:space="preserve"> TOC \\o "1-' + str(niveles) + '" \\h \\z \\u </w:instrText></w:r>'
                           '<w:r><w:fldChar w:fldCharType="separate"/></w:r><w:r><w:t>Actualizar índice</w:t></w:r><w:r><w:fldChar w:fldCharType="end"/></w:r></w:p>')

    def h1(self, texto, salto=False): self.p(texto, "Heading1", "<w:pageBreakBefore/>" if salto else "")
    def h2(self, texto): self.p(texto, "Heading2")
    def h3(self, texto): self.p(texto, "Heading3")

    def lista(self, elementos, numerada=False):
        for elemento in elementos:
            self.p(elemento, "Numerada" if numerada else "Vineta")

    def aviso(self, titulo, texto, color="257DE0", fondo="EEF5FD"):
        extra = f'<w:pBdr><w:left w:val="single" w:sz="24" w:space="8" w:color="{color}"/></w:pBdr><w:shd w:val="clear" w:color="auto" w:fill="{fondo}"/>'
        self.p(f"**{titulo}** {texto}", "Aviso", extra)

    def tabla(self, titulo, cabecera, filas, anchos=None, tam=18):
        self.cuadro += 1
        self.p(f"**Tabla {self.cuadro}.** {titulo}", "TituloTabla")
        total = sum(anchos) if anchos else len(cabecera)
        anchos = [round(ANCHO_TEXTO * a / total) for a in (anchos or [1] * len(cabecera))]
        def celda(texto, ancho, cab, unida):
            fondo = '<w:shd w:val="clear" w:color="auto" w:fill="E9EEF5"/>' if cab else ""
            contenido = tramos(f"**{texto}**" if cab else str(texto), tam)
            return f'<w:tc><w:tcPr><w:tcW w:w="{ancho}" w:type="dxa"/>{fondo}</w:tcPr><w:p><w:pPr><w:pStyle w:val="Celda"/>{"<w:keepNext/>" if unida else ""}</w:pPr>{contenido}</w:p></w:tc>'
        xml = f'<w:tbl><w:tblPr><w:tblW w:w="{sum(anchos)}" w:type="dxa"/><w:tblBorders>' + "".join(
            f'<w:{lado} w:val="single" w:sz="4" w:space="0" w:color="C9CFD8"/>' for lado in ("top", "bottom", "insideH")) + \
            '</w:tblBorders><w:tblLayout w:type="fixed"/><w:tblCellMar><w:top w:w="50" w:type="dxa"/><w:left w:w="80" w:type="dxa"/><w:bottom w:w="50" w:type="dxa"/><w:right w:w="80" w:type="dxa"/></w:tblCellMar></w:tblPr><w:tblGrid>' + \
            "".join(f'<w:gridCol w:w="{a}"/>' for a in anchos) + "</w:tblGrid>"
        for indice, fila in enumerate([cabecera] + filas):
            xml += '<w:tr><w:trPr><w:cantSplit/>' + ("<w:tblHeader/>" if indice == 0 else "") + "</w:trPr>" + "".join(celda(t, a, indice == 0, indice < (len(filas) if len(filas) <= 9 else 2)) for t, a in zip(fila, anchos)) + "</w:tr>"
        self.cuerpo.append(xml + "</w:tbl>")
        self.p("", "Espacio")

    def imagen(self, ruta, pie, ancho_cm=17.0, alternativo=None):
        self.figura += 1
        numero = len(self.imagenes) + 1
        self.imagenes.append(ruta)
        w, h = medidas(ruta)
        cx = int(ancho_cm * 360000)
        cy = int(cx * h / w)
        texto = escape(alternativo or re.sub(r"[*`]", "", pie), {'"': "&quot;"})
        self.cuerpo.append(f'<w:p><w:pPr><w:pStyle w:val="Imagen"/></w:pPr><w:r><w:drawing><wp:inline distT="0" distB="0" distL="0" distR="0"><wp:extent cx="{cx}" cy="{cy}"/>'
                           f'<wp:docPr id="{numero}" name="Figura {numero}" descr="{texto}"/><a:graphic><a:graphicData uri="http://schemas.openxmlformats.org/drawingml/2006/picture"><pic:pic><pic:nvPicPr>'
                           f'<pic:cNvPr id="{numero}" name="Figura {numero}"/><pic:cNvPicPr/></pic:nvPicPr><pic:blipFill><a:blip r:embed="img{numero}"/><a:stretch><a:fillRect/></a:stretch></pic:blipFill>'
                           f'<pic:spPr><a:xfrm><a:off x="0" y="0"/><a:ext cx="{cx}" cy="{cy}"/></a:xfrm><a:prstGeom prst="rect"><a:avLst/></a:prstGeom></pic:spPr></pic:pic></a:graphicData></a:graphic></wp:inline></w:drawing></w:r></w:p>')
        self.p(f"**Figura {self.figura}.** {pie}", "Pie")

    def guardar(self, ruta):
        def estilo(id_, nombre, base="", tam=22, antes=0, despues=120, color="191919", negrita=False, extra="", nivel=None, linea=276):
            return (f'<w:style w:type="paragraph" w:styleId="{id_}"><w:name w:val="{nombre}"/><w:qFormat/><w:pPr>{extra}<w:spacing w:before="{antes}" w:after="{despues}" w:line="{linea}" w:lineRule="auto"/>'
                    + (f'<w:outlineLvl w:val="{nivel}"/>' if nivel is not None else "") + f'</w:pPr><w:rPr><w:rFonts w:ascii="Calibri" w:hAnsi="Calibri" w:cs="Calibri"/>{"<w:b/>" if negrita else ""}<w:color w:val="{color}"/><w:sz w:val="{tam}"/></w:rPr></w:style>')
        num = lambda n: f'<w:numPr><w:ilvl w:val="0"/><w:numId w:val="{n}"/></w:numPr>'
        estilos = (f'<w:styles {NS}><w:docDefaults><w:rPrDefault><w:rPr><w:rFonts w:ascii="Calibri" w:hAnsi="Calibri" w:cs="Calibri"/><w:sz w:val="22"/><w:lang w:val="es-ES"/></w:rPr></w:rPrDefault></w:docDefaults>'
                   + estilo("Cuerpo", "Cuerpo") + estilo("Title", "Title", tam=52, antes=1200, despues=80, negrita=True, color="24324A", linea=240) + estilo("Subtitle", "Subtitle", tam=28, despues=360, color="5C5C5C")
                   + estilo("Portada", "Portada", tam=21, despues=40, color="444444") + estilo("TituloIndice", "Titulo de indice", tam=30, antes=480, despues=120, negrita=True, color="24324A")
                   + estilo("Heading1", "heading 1", tam=34, antes=360, despues=140, negrita=True, color="24324A", extra="<w:keepNext/>", nivel=0)
                   + estilo("Heading2", "heading 2", tam=27, antes=280, despues=100, negrita=True, color="2D4C7C", extra="<w:keepNext/>", nivel=1)
                   + estilo("Heading3", "heading 3", tam=23, antes=200, despues=80, negrita=True, color="2D4C7C", extra="<w:keepNext/>", nivel=2)
                   + estilo("Vineta", "Vineta", despues=60, extra=num(1)) + estilo("Numerada", "Numerada", despues=60, extra=num(2))
                   + estilo("Aviso", "Aviso", antes=120, despues=200, extra='<w:ind w:left="200" w:right="120"/>')
                   + estilo("Celda", "Celda", tam=18, despues=0, linea=245) + estilo("TituloTabla", "Titulo de tabla", tam=20, antes=160, despues=80, extra="<w:keepNext/>") + estilo("Espacio", "Espacio", tam=8, despues=100)
                   + estilo("Imagen", "Imagen", antes=140, despues=60, extra='<w:keepNext/><w:jc w:val="center"/>', linea=240) + estilo("Pie", "Pie de figura", tam=19, despues=240, color="444444")
                   + estilo("TOC1", "toc 1", despues=60, negrita=True, extra='<w:tabs><w:tab w:val="right" w:leader="dot" w:pos="9638"/></w:tabs>') + estilo("TOC2", "toc 2", tam=21, despues=30, extra='<w:tabs><w:tab w:val="right" w:leader="dot" w:pos="9638"/></w:tabs><w:ind w:left="240"/>') + "</w:styles>")
        nivel = lambda i, formato, texto: f'<w:abstractNum w:abstractNumId="{i}"><w:lvl w:ilvl="0"><w:start w:val="1"/><w:numFmt w:val="{formato}"/><w:lvlText w:val="{texto}"/><w:pPr><w:ind w:left="500" w:hanging="280"/></w:pPr></w:lvl></w:abstractNum>'
        numeracion = f'<w:numbering {NS}>{nivel(1, "bullet", "•")}{nivel(2, "decimal", "%1.")}<w:num w:numId="1"><w:abstractNumId w:val="1"/></w:num><w:num w:numId="2"><w:abstractNumId w:val="2"/></w:num></w:numbering>'
        pie = f'<w:ftr {NS}><w:p><w:pPr><w:jc w:val="right"/></w:pPr>{tramos(self.titulo + "  ·  ", 17, "777777")}<w:r><w:rPr><w:sz w:val="17"/></w:rPr><w:fldChar w:fldCharType="begin"/></w:r><w:r><w:instrText> PAGE </w:instrText></w:r><w:r><w:fldChar w:fldCharType="end"/></w:r></w:p></w:ftr>'
        seccion = '<w:sectPr><w:footerReference w:type="default" r:id="pie"/><w:pgSz w:w="11906" w:h="16838"/><w:pgMar w:top="1300" w:right="1134" w:bottom="1200" w:left="1134" w:header="600" w:footer="560" w:gutter="0"/><w:titlePg/></w:sectPr>'
        tipo = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/"
        relaciones = "".join(f'<Relationship Id="img{i}" Type="{tipo}image" Target="media/img{i}.png"/>' for i in range(1, len(self.imagenes) + 1))
        with zipfile.ZipFile(ruta, "w", zipfile.ZIP_DEFLATED) as z:
            cab = '<?xml version="1.0" encoding="UTF-8" standalone="yes"?>'
            principal = "application/vnd.openxmlformats-officedocument.wordprocessingml."
            z.writestr("[Content_Types].xml", cab + '<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Default Extension="png" ContentType="image/png"/>'
                       + "".join(f'<Override PartName="/word/{n}.xml" ContentType="{principal}{c}+xml"/>' for n, c in (("document", "document.main"), ("styles", "styles"), ("numbering", "numbering"), ("footer1", "footer")))
                       + '<Override PartName="/docProps/core.xml" ContentType="application/vnd.openxmlformats-package.core-properties+xml"/></Types>')
            z.writestr("_rels/.rels", cab + f'<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="r1" Type="{tipo}officeDocument" Target="word/document.xml"/><Relationship Id="r2" Type="http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties" Target="docProps/core.xml"/></Relationships>')
            z.writestr("docProps/core.xml", cab + f'<cp:coreProperties xmlns:cp="http://schemas.openxmlformats.org/package/2006/metadata/core-properties" xmlns:dc="http://purl.org/dc/elements/1.1/"><dc:title>{escape(self.titulo)}</dc:title><dc:creator>{escape(self.autor)}</dc:creator></cp:coreProperties>')
            z.writestr("word/_rels/document.xml.rels", cab + f'<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="est" Type="{tipo}styles" Target="styles.xml"/><Relationship Id="num" Type="{tipo}numbering" Target="numbering.xml"/><Relationship Id="pie" Type="{tipo}footer" Target="footer1.xml"/>{relaciones}</Relationships>')
            z.writestr("word/styles.xml", cab + estilos)
            z.writestr("word/numbering.xml", cab + numeracion)
            z.writestr("word/footer1.xml", cab + pie)
            z.writestr("word/document.xml", cab + f'<w:document {NS}><w:body>{"".join(self.cuerpo)}{seccion}</w:body></w:document>')
            for i, imagen in enumerate(self.imagenes, 1):
                z.write(imagen, f"word/media/img{i}.png")
