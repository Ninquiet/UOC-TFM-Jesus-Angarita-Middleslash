using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using Aberracion.Thoughts;
using UnityEditor;
using UnityEngine;

public static class Nucleo
{
    const string Datos = "Pruebas/datos/tras_correcciones/";
    const string Recursos = "Assets/Prototype/Thoughts/";
    const float Paso = 1f / 60;
    const int Semillas = 100;
    static readonly string[] Rivales = { "Dodge", "Jump", "Run", "Break", "Gather", "Flower", "Insect", "Hum" };

    static ThoughtActionDefinition Def(string nombre) =>
        AssetDatabase.LoadAssetAtPath<ThoughtActionDefinition>(Recursos + nombre + ".asset");
    static ThoughtSettings Ajustes() => AssetDatabase.LoadAssetAtPath<ThoughtSettings>(Recursos + "ThoughtSettings.asset");
    static string N(double valor) => double.IsNaN(valor) ? "" : valor.ToString("0.###", CultureInfo.InvariantCulture);

    struct Llegada { public float Tiempo; public ThoughtActionDefinition Accion; public float Angulo; }

    static List<Llegada> Guion(int semilla, float media, float duracion, float? haciaAngulo = null)
    {
        var azar = new System.Random(semilla);
        var guion = new List<Llegada>();
        for (float t = media * (.5f + (float)azar.NextDouble()); t < duracion; t += media * (.5f + (float)azar.NextDouble()))
        {
            var accion = Def(Rivales[azar.Next(Rivales.Length)]);
            float angulo = (float)azar.NextDouble() * 360;
            guion.Add(new Llegada { Tiempo = t, Accion = accion, Angulo = haciaAngulo ?? angulo });
        }
        return guion;
    }

    sealed class Mente : IDisposable
    {
        readonly GameObject soporte = new GameObject("Mente de prueba") { hideFlags = HideFlags.HideAndDontSave };
        public readonly ThoughtSettings Ajuste;
        public readonly ThoughtGrowth Capacidad;
        public readonly ThoughtEnergy Energia;
        public readonly ThoughtMomentum Impulso;
        public readonly ThoughtInventory Inventario;
        public readonly List<string> Eventos = new List<string>();
        public string Experimento, Condicion;
        public int Semilla;
        public float Tiempo, TiempoReal;
        public bool Revisando;
        public int Desplazadas, Expiradas, Insertadas, Presionadas;
        List<Llegada> pendientes = new List<Llegada>();
        float retraso;

        public Mente(ThoughtSettings ajuste = null, int energia = 2)
        {
            Ajuste = ajuste ? ajuste : Ajustes();
            Capacidad = soporte.AddComponent<ThoughtGrowth>();
            Energia = new ThoughtEnergy(Capacidad, energia);
            Impulso = new ThoughtMomentum(Ajuste);
            Inventario = new ThoughtInventory(Ajuste, Capacidad, Energia, Impulso);
            Inventario.Recorded += Anotar;
        }

        void Anotar(ThoughtToken ficha, string suceso)
        {
            if (suceso == "accion_desplazada") Desplazadas++;
            if (suceso == "pensamiento_expirado") Expiradas++;
            if (suceso == "accion_insertada") Insertadas++;
            if (suceso == "accion_presionada") Presionadas++;
            Inventario.Wheel.Sector(ficha, out _, out float anchura);
            Eventos.Add(string.Join(",", Experimento, Condicion, Semilla, N(TiempoReal), N(Tiempo), suceso, ficha.Id, ficha.Definition.action,
                ficha.Rank, ficha.UsesRemaining, Inventario.Wheel.Count, N(ficha.Location == ThoughtLocation.Wheel ? anchura : 0),
                Energia.Current, Revisando ? 1 : 0));
        }

        public void Programar(List<Llegada> guion) => pendientes = guion;

        public ThoughtToken Colocar(string accion, float angulo)
        {
            var ficha = Inventario.Spawn(Def(accion), Vector2.zero, angulo);
            Inventario.Insert(ficha, angulo);
            return ficha;
        }

        public void Asentar()
        {
            foreach (var ficha in Inventario.Tokens.ToArray()) if (ficha.Location == ThoughtLocation.Wheel) ficha.RestoreDuration();
        }

        public void Avanzar()
        {
            TiempoReal += Paso;
            Tiempo += Paso;
            if (Revisando) retraso += Paso;
            else
            {
                while (pendientes.Count > 0 && pendientes[0].Tiempo + retraso <= Tiempo)
                {
                    Inventario.Spawn(pendientes[0].Accion, Vector2.zero, pendientes[0].Angulo);
                    pendientes.RemoveAt(0);
                }
                Impulso.Tick(Paso);
            }
            Inventario.Tick(Paso, Revisando);
        }

        public void Avanzar(float segundos) { for (float t = 0; t < segundos - Paso * .5f; t += Paso) Avanzar(); }
        public float Anchura(ThoughtToken ficha)
        {
            if (ficha.Location != ThoughtLocation.Wheel) return 0;
            Inventario.Wheel.Sector(ficha, out _, out float anchura);
            return anchura;
        }
        public void Dispose() => UnityEngine.Object.DestroyImmediate(soporte);
    }

    sealed class Tabla
    {
        readonly StringBuilder texto = new StringBuilder();
        public Tabla(string cabecera) => texto.AppendLine(cabecera);
        public void Fila(params object[] celdas) =>
            texto.AppendLine(string.Join(",", celdas.Select(c => c is float f ? N(f) : c is double d ? N(d) : c?.ToString())));
        public void Lineas(IEnumerable<string> lineas) { foreach (string linea in lineas) texto.AppendLine(linea); }
        public void Guardar(string ruta)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Datos + ruta));
            File.WriteAllText(Datos + ruta, texto.ToString());
        }
    }

    static Tabla Registro() => new Tabla("experimento,condicion,semilla,tiempo_real_s,tiempo_juego_s,evento,id_accion,accion,rango,usos,ocupacion,anchura_sector_grados,energia,revision");

    static bool Disponible(ThoughtToken ficha) => ficha.Location == ThoughtLocation.Wheel;

    static string Causa(Mente mente, ThoughtToken ficha) =>
        mente.Eventos.Any(e => e.Contains(",accion_desplazada," + ficha.Id + ",")) ? "desplazada" :
        mente.Eventos.Any(e => e.Contains(",pensamiento_expirado," + ficha.Id + ",")) ? "desgaste" : "conservada";

    static double Normal(System.Random azar) =>
        Math.Sqrt(-2 * Math.Log(1 - azar.NextDouble())) * Math.Cos(2 * Math.PI * azar.NextDouble());

    public static string E1()
    {
        var estatica = new Tabla("ocupacion,semilla,anchura_objetivo_grados,acierto_error_10,acierto_error_20,acierto_error_30");
        for (int ocupacion = 1; ocupacion <= 6; ocupacion++)
            for (int semilla = 1; semilla <= Semillas; semilla++)
            {
                var azar = new System.Random(semilla);
                using var mente = new Mente();
                var objetivo = mente.Colocar("Attack", 90);
                for (int i = 1; i < ocupacion; i++) mente.Colocar(Rivales[azar.Next(Rivales.Length)], (float)azar.NextDouble() * 360);
                mente.Avanzar(1);
                var aciertos = new float[3];
                for (int e = 0; e < 3; e++)
                    for (int i = 0; i < 400; i++)
                        if (mente.Inventario.Wheel.AtAngle(Mathf.Repeat(objetivo.Angle + (float)Normal(azar) * (e + 1) * 10, 360)) == objetivo) aciertos[e] += .25f;
                estatica.Fila(ocupacion, semilla, mente.Anchura(objetivo), aciertos[0], aciertos[1], aciertos[2]);
            }
        estatica.Guardar("E1/anchura_por_ocupacion.csv");

        var resumen = new Tabla("ocupacion_inicial,intervalo_medio_s,semilla,disponibilidad_pct,tiempo_hasta_perdida_s,causa,anchura_media_grados,anchura_minima_grados,insertadas,desplazadas,proporcion_desplazadas_pct,opciones_medias");
        var curva = new Tabla("ocupacion_inicial,intervalo_medio_s,semilla,tiempo_s,disponible,ocupacion,anchura_grados");
        var eventos = Registro();
        foreach (float media in new[] { 4f, 2f })
            foreach (int inicial in new[] { 2, 6 })
                for (int semilla = 1; semilla <= Semillas; semilla++)
                {
                    using var mente = new Mente { Experimento = "E1", Condicion = "ocupacion" + inicial + "_intervalo" + N(media), Semilla = semilla };
                    var objetivo = mente.Colocar("Attack", 90);
                    for (int i = 1; i < inicial; i++) mente.Colocar(Rivales[i - 1], 90 + i * 360f / inicial);
                    mente.Programar(Guion(semilla, media, 60));
                    float suma = 0, minima = 360, opciones = 0, perdida = 60;
                    int pasos = 0, dentro = 0, total = 60 * 60;
                    for (; pasos < total; pasos++)
                    {
                        mente.Avanzar();
                        opciones += mente.Inventario.Wheel.Count;
                        bool disponible = Disponible(objetivo);
                        if (disponible) { dentro++; float a = mente.Anchura(objetivo); suma += a; minima = Mathf.Min(minima, a); }
                        else if (perdida == 60) perdida = mente.Tiempo;
                        if (pasos % 30 == 0) curva.Fila(inicial, media, semilla, mente.Tiempo, disponible ? 1 : 0, mente.Inventario.Wheel.Count, mente.Anchura(objetivo));
                    }
                    int entradas = mente.Insertadas;
                    resumen.Fila(inicial, media, semilla, 100f * dentro / total, perdida, Causa(mente, objetivo), suma / Mathf.Max(1, dentro), minima,
                        entradas - inicial, mente.Desplazadas, 100f * mente.Desplazadas / entradas, opciones / total);
                    eventos.Lineas(mente.Eventos);
                }
        resumen.Guardar("E1/resumen.csv"); curva.Guardar("E1/curva.csv"); eventos.Guardar("E1/eventos.csv");
        return "E1 listo";
    }

    public static string E2_Llegada_cada_5() => Desplazamiento(5);
    public static string E2_Llegada_cada_2_5() => Desplazamiento(2.5f);
    public static string E2_Llegada_cada_1_25() => Desplazamiento(1.25f);

    static string Desplazamiento(float media)
    {
        var resumen = new Tabla("intervalo_medio_s,proteccion,impulso_combate,semilla,umbral_llegadas,tiempo_hasta_desplazamiento_s,desplazada,llegadas_resistidas,desplazamientos_por_minuto");
        var eventos = Registro();
        var ajuste = UnityEngine.Object.Instantiate(Ajustes());
        ajuste.momentumHold = 1000;
        (string nombre, int fusiones, bool organizada)[] protecciones =
            { ("rango1", 0, false), ("rango1_organizada", 0, true), ("rango2", 1, false), ("rango2_organizada", 1, true), ("rango3", 2, false), ("rango3_organizada", 2, true) };
        foreach (var proteccion in protecciones)
                foreach (int impulso in new[] { 0, 1 })
                    for (int semilla = 1; semilla <= Semillas; semilla++)
                    {
                        using var mente = new Mente(ajuste) { Experimento = "E2", Condicion = proteccion.nombre + "_intervalo" + N(media) + "_impulso" + impulso, Semilla = semilla };
                        var objetivo = mente.Colocar("Attack", 90);
                        for (int i = 0; i < proteccion.fusiones; i++) mente.Inventario.Merge(objetivo, mente.Colocar("Attack", 200));
                        if (proteccion.organizada) mente.Inventario.Place(objetivo, 90, .7f, true, false);
                        else Desorganizar(objetivo);
                        for (int i = 1; i < 6; i++) mente.Colocar(Rivales[i - 1], 90 + i * 60);
                        if (impulso == 1) for (int i = 0; i < 3; i++) mente.Impulso.Reinforce(ThoughtCategory.Combat);
                        mente.Programar(Guion(semilla, media, 120));
                        float perdida = float.NaN;
                        int resistidas = 0;
                        for (int i = 0; i < 120 * 60; i++)
                        {
                            float antes = objetivo.Pressure;
                            mente.Avanzar();
                            objetivo.RestoreDuration();
                            if (!float.IsNaN(perdida)) continue;
                            if (!Disponible(objetivo)) perdida = mente.Tiempo;
                            else if (objetivo.Pressure > antes) resistidas++;
                        }
                        float umbral = objetivo.Definition.StabilityFor(proteccion.fusiones + 1) + (proteccion.organizada ? 1 : 0) + impulso * 2.5f;
                        resumen.Fila(media, proteccion.nombre, impulso, semilla, Mathf.CeilToInt(umbral), perdida, float.IsNaN(perdida) ? 0 : 1, resistidas, mente.Desplazadas / 2f);
                        if (semilla <= 10) eventos.Lineas(mente.Eventos);
                    }
        UnityEngine.Object.DestroyImmediate(ajuste);
        resumen.Guardar("E2/resumen_" + N(media) + "s.csv"); eventos.Guardar("E2/eventos_10_semillas_" + N(media) + "s.csv");
        return "E2 listo";
    }

    public static string E2_Direccion()
    {
        var sector = new Tabla("direccion_llegadas,semilla,tiempo_hasta_desplazamiento_s,desplazada");
        foreach (string direccion in new[] { "repartidas", "hacia_objetivo", "hacia_lado_opuesto" })
            for (int semilla = 1; semilla <= Semillas; semilla++)
            {
                using var mente = new Mente();
                var objetivo = mente.Colocar("Attack", 90);
                for (int i = 1; i < 6; i++) mente.Colocar(Rivales[i - 1], 90 + i * 60);
                mente.Programar(Guion(semilla, 2.5f, 60, direccion == "repartidas" ? (float?)null : direccion == "hacia_objetivo" ? 90 : 270));
                float perdida = float.NaN;
                for (int i = 0; i < 60 * 60 && float.IsNaN(perdida); i++)
                {
                    mente.Avanzar(); objetivo.RestoreDuration();
                    if (!Disponible(objetivo)) perdida = mente.Tiempo;
                }
                sector.Fila(direccion, semilla, perdida, float.IsNaN(perdida) ? 0 : 1);
            }
        sector.Guardar("E2/direccion.csv");
        return "E2 listo";
    }

    static void Desorganizar(ThoughtToken ficha) =>
        typeof(ThoughtToken).GetProperty("Organized").SetValue(ficha, false);

    public static string E3()
    {
        var resumen = new Tabla("condicion,semilla,disponibilidad_pct,tiempo_hasta_perdida_s,causa,usos_a_20s,usos_a_40s,usos_a_60s,desplazadas,llegadas_insertadas,segundos_en_revision");
        var curva = new Tabla("condicion,semilla,tiempo_s,usos_atacar,ocupacion,anchura_grados");
        var eventos = Registro();
        foreach (string condicion in new[] { "A_sin_reorganizar", "B_con_revision", "C_sin_coste_temporal" })
            for (int semilla = 1; semilla <= Semillas; semilla++)
            {
                using var mente = new Mente { Experimento = "E3", Condicion = condicion, Semilla = semilla };
                var objetivo = mente.Colocar("Attack", 90);
                var duplicada = mente.Colocar("Attack", 210);
                mente.Colocar("Dodge", 330);
                var distraccion = mente.Colocar("Flower", 270);
                mente.Programar(Guion(semilla, 2.5f, 60));
                void Unir() { if (Disponible(objetivo) && Disponible(duplicada)) mente.Inventario.Merge(objetivo, duplicada); }
                void Reubicar() { if (Disponible(objetivo)) mente.Inventario.Place(objetivo, 90, .7f, true, false); }
                void Patear() { if (Disponible(distraccion)) mente.Inventario.Kick(distraccion, Vector2.right); }
                int dentro = 0, revision = 0;
                float perdida = 60;
                var usos = new int[3];
                for (int i = 1; i <= 60 * 60; i++)
                {
                    if (condicion[0] == 'B')
                    {
                        mente.Revisando = i > 480 && i <= 840;
                        if (i == 570) Unir();
                        if (i == 660) Reubicar();
                        if (i == 750) Patear();
                        if (mente.Revisando) revision++;
                    }
                    else if (condicion[0] == 'C' && i == 481) { Unir(); Reubicar(); Patear(); }
                    mente.Avanzar();
                    int restantes = (Disponible(objetivo) ? objetivo.UsesRemaining : 0) + (Disponible(duplicada) ? duplicada.UsesRemaining : 0);
                    if (restantes > 0) dentro++;
                    else if (perdida == 60) perdida = mente.Tiempo;
                    if (i % 1200 == 0) usos[i / 1200 - 1] = restantes;
                    if (i % 30 == 0) curva.Fila(condicion, semilla, mente.Tiempo, restantes, mente.Inventario.Wheel.Count, mente.Anchura(objetivo));
                }
                resumen.Fila(condicion, semilla, dentro / 36f, perdida, Causa(mente, objetivo), usos[0], usos[1], usos[2], mente.Desplazadas, mente.Insertadas - 4, revision / 60f);
                eventos.Lineas(mente.Eventos);
            }
        resumen.Guardar("E3/resumen_nucleo.csv"); curva.Guardar("E3/curva_nucleo.csv"); eventos.Guardar("E3/eventos_nucleo.csv");
        return "E3 listo";
    }

    public static string E4()
    {
        var resumen = new Tabla("condicion,semilla,usos_iniciales,usos_aprovechados,aprovechamiento_pct,ocupacion_inicial,disponibilidad_pct,desplazadas,presiones_resistidas,otras_opciones_medias");
        var eventos = Registro();
        foreach (string condicion in new[] { "separadas_2_usos", "fusionada_4_usos", "fusionada_control_2_usos" })
            for (int semilla = 1; semilla <= Semillas; semilla++)
            {
                using var mente = new Mente { Experimento = "E4", Condicion = condicion, Semilla = semilla };
                var fichas = new List<ThoughtToken> { mente.Colocar("Attack", 90), mente.Colocar("Attack", 210) };
                if (condicion[0] == 'f')
                {
                    mente.Inventario.Merge(fichas[0], fichas[1]);
                    Desorganizar(fichas[0]);
                    fichas.RemoveAt(1);
                    if (condicion.Contains("control")) { mente.Inventario.Use(fichas[0]); mente.Inventario.Use(fichas[0]); }
                }
                mente.Asentar();
                for (int i = 0; i < 3; i++) mente.Colocar(Rivales[i], 330 + i * 40);
                mente.Programar(Guion(semilla, 2.5f, 60));
                int iniciales = fichas.Sum(f => f.UsesRemaining), ocupacion = mente.Inventario.Wheel.Count, usados = 0, dentro = 0, resistidas = 0;
                float opciones = 0;
                for (int i = 1; i <= 60 * 60; i++)
                {
                    float presion = fichas.Sum(f => f.Pressure);
                    mente.Avanzar();
                    if (fichas.Any(Disponible) && fichas.Sum(f => f.Pressure) > presion && fichas.All(Disponible)) resistidas++;
                    if (i % 600 == 0)
                    {
                        var lista = fichas.FirstOrDefault(Disponible);
                        if (lista != null && mente.Inventario.Use(lista)) usados++;
                    }
                    if (fichas.Any(Disponible)) dentro++;
                    opciones += mente.Inventario.Wheel.Count - fichas.Count(Disponible);
                }
                resumen.Fila(condicion, semilla, iniciales, usados, 100f * usados / iniciales, ocupacion, dentro / 36f, mente.Desplazadas, resistidas, opciones / 3600);
                eventos.Lineas(mente.Eventos);
            }
        resumen.Guardar("E4/resumen.csv"); eventos.Guardar("E4/eventos.csv");
        return "E4 listo";
    }

    public static string E5()
    {
        var resumen = new Tabla("condicion,momento_necesidad_s,semilla,disponible_al_necesitarla,energia_final,segundos_en_revision,causa_perdida");
        var eventos = Registro();
        foreach (string condicion in new[] { "nunca_guardar", "guardar_y_recuperar", "guardar_sin_tiempo_de_recuperar" })
            foreach (float necesidad in new[] { 10f, 20f, 30f, 45f, 60f, 90f })
                for (int semilla = 1; semilla <= Semillas; semilla++)
                {
                    using var mente = new Mente { Experimento = "E5", Condicion = condicion + "_" + N(necesidad), Semilla = semilla };
                    var objetivo = mente.Colocar("Attack", 90);
                    mente.Colocar("Dodge", 270); mente.Colocar("Flower", 180);
                    mente.Programar(Guion(semilla, 2.5f, necesidad));
                    int revision = 0, final = Mathf.RoundToInt(necesidad * 60);
                    for (int i = 1; i <= final; i++)
                    {
                        if (condicion[0] == 'g')
                        {
                            bool recupera = condicion == "guardar_y_recuperar";
                            mente.Revisando = i > 180 && i <= 300 || recupera && i > final - 120;
                            if (i == 240) mente.Inventario.Store(objetivo);
                            if (recupera && i == final - 60) mente.Inventario.Retrieve(objetivo, 90, .7f, true, false);
                            if (mente.Revisando) revision++;
                        }
                        mente.Avanzar();
                    }
                    resumen.Fila(condicion, necesidad, semilla, Disponible(objetivo) ? 1 : 0, mente.Energia.Current, revision / 60f, Causa(mente, objetivo));
                    if (semilla <= 10) eventos.Lineas(mente.Eventos);
                }
        resumen.Guardar("E5/resumen.csv"); eventos.Guardar("E5/eventos_10_semillas.csv");
        return "E5 listo";
    }

    public static string E6()
    {
        var curva = new Tabla("condicion,tiempo_s,familia,impulso,anchura_familia_grados,cadencia,probabilidad,velocidad_viaje,resistencia_extra");
        var familias = new[] { ThoughtCategory.Combat, ThoughtCategory.Movement, ThoughtCategory.Interaction };
        foreach (string condicion in new[] { "sostenida", "alternada" })
        {
            using var mente = new Mente();
            var fichas = new List<ThoughtToken>();
            var nombres = new[] { "Attack", "Jump", "Break", "Dodge", "Run", "Gather" };
            for (int i = 0; i < 6; i++) fichas.Add(mente.Colocar(nombres[i], 90 + i * 60));
            for (int i = 0; i <= 70 * 60; i++)
            {
                if (i % 120 == 0 && i > 0 && i <= 30 * 60) mente.Impulso.Reinforce(condicion == "sostenida" ? familias[0] : familias[i / 120 % 3]);
                if (i % 30 == 0)
                    foreach (var familia in familias)
                        curva.Fila(condicion, mente.Tiempo, familia, mente.Impulso.Of(familia), fichas.Where(f => f.Definition.category == familia).Sum(mente.Anchura),
                            mente.Impulso.Cadence(familia), mente.Impulso.Likelihood(familia), mente.Impulso.FlightSpeed(familia), mente.Impulso.Resistance(familia));
                mente.Avanzar();
                foreach (var ficha in fichas) ficha.RestoreDuration();
            }
        }
        curva.Guardar("E6/impulso_curva.csv");

        var resumen = new Tabla("condicion,semilla,familia,disponibilidad_pct");
        var eventos = Registro();
        foreach (string condicion in new[] { "sostenida", "alternada" })
            for (int semilla = 1; semilla <= Semillas; semilla++)
            {
                using var mente = new Mente { Experimento = "E6", Condicion = condicion, Semilla = semilla };
                var nombres = new[] { "Attack", "Jump", "Break", "Dodge", "Run", "Gather" };
                var fichas = nombres.Select((nombre, i) => mente.Colocar(nombre, 90 + i * 60)).ToList();
                mente.Programar(Guion(semilla, 2.5f, 60));
                var dentro = new float[6];
                for (int i = 1; i <= 60 * 60; i++)
                {
                    if (i % 120 == 0) mente.Impulso.Reinforce(condicion == "sostenida" ? familias[0] : familias[i / 120 % 3]);
                    mente.Avanzar();
                    for (int f = 0; f < 6; f++) { if (Disponible(fichas[f])) { dentro[f]++; fichas[f].RestoreDuration(); } }
                }
                foreach (var familia in familias)
                    resumen.Fila(condicion, semilla, familia, Enumerable.Range(0, 6).Where(f => fichas[f].Definition.category == familia).Average(f => dentro[f]) / 36f);
                eventos.Lineas(mente.Eventos);
            }
        resumen.Guardar("E6/impulso_resumen.csv"); eventos.Guardar("E6/impulso_eventos.csv");
        return "E6 listo";
    }

    public static string E6_Focus()
    {
        var resumen = new Tabla("patron,semilla,golpes,entra_en_hiperfoco,segundo_de_entrada,tiempo_en_hiperfoco_pct,multiplicador_medio,dano_total,focus_medio");
        var curva = new Tabla("patron,semilla,tiempo_s,focus,hiperfoco");
        var modelo = UnityEngine.Object.FindFirstObjectByType<Aberracion.StageProgression>().focus;
        foreach (var (patron, cambio) in new[] { ("sostenido", 0), ("cambia_cada_4_golpes", 4), ("cambia_cada_2_golpes", 2), ("alterna_cada_golpe", 1) })
            for (int semilla = 1; semilla <= 200; semilla++)
            {
                var azar = new System.Random(semilla);
                var soporte = new GameObject("Focus de prueba") { hideFlags = HideFlags.HideAndDontSave };
                var foco = soporte.AddComponent<Aberracion.FocusState>();
                EditorUtility.CopySerialized(modelo, foco);
                foco.telemetry = null;
                var rivales = new Aberracion.DamageableActor[2];
                for (int i = 0; i < 2; i++)
                {
                    rivales[i] = new GameObject("Rival de prueba") { hideFlags = HideFlags.HideAndDontSave }.AddComponent<Aberracion.DamageableActor>();
                    rivales[i].RestoreHealth();
                }
                float entrada = float.NaN, dano = 0, multiplicador = 0, progreso = 0; int enHiper = 0, golpes = 0;
                for (int i = 1; i <= 30 * 60; i++)
                {
                    foco.Tick(Paso);
                    if (i % 60 == 0)
                    {
                        var rival = rivales[cambio == 0 ? 0 : golpes / cambio % 2];
                        float factor = foco.DamageFor(rival);
                        multiplicador += factor; dano += 25 * factor; golpes++;
                        foco.Hit(rival, (float)azar.NextDouble());
                    }
                    if (foco.IsHyper) { enHiper++; if (float.IsNaN(entrada)) entrada = i * Paso; }
                    progreso += foco.Progress;
                    if (semilla <= 3 && i % 15 == 0) curva.Fila(patron, semilla, i * Paso, foco.Progress, foco.IsHyper ? 1 : 0);
                }
                resumen.Fila(patron, semilla, golpes, enHiper > 0 ? 1 : 0, entrada, enHiper / 18f, multiplicador / golpes, dano, progreso / 1800);
                UnityEngine.Object.DestroyImmediate(soporte);
                foreach (var rival in rivales) UnityEngine.Object.DestroyImmediate(rival.gameObject);
            }
        resumen.Guardar("E6/focus_resumen.csv"); curva.Guardar("E6/focus_curva.csv");
        return "Focus listo";
    }

    public static string E7()
    {
        var progreso = UnityEngine.Object.FindFirstObjectByType<ThoughtWorldProgress>();
        var nivel = progreso.session.progression;
        var enemigos = nivel.stages.Select(isla => isla.enemies.SelectMany(e => e.GetComponentsInChildren<ThoughtEnergyReward>(true)).Sum(r => r.amount)).ToArray();
        var puertas = nivel.stages.Select(isla => UnityEngine.Object.FindObjectsByType<ThoughtGateReward>(FindObjectsInactive.Include, FindObjectsSortMode.None).First(r => r.gate == isla.gate)).ToArray();
        var cajas = nivel.stages.Select(isla => isla.GetComponentsInChildren<ThoughtBreakable>(true).Length).ToArray();
        if (cajas.Sum() == 0)
        {
            foreach (var caja in UnityEngine.Object.FindObjectsByType<ThoughtBreakable>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                cajas[Enumerable.Range(0, nivel.stages.Length).OrderBy(i => Vector3.Distance(nivel.stages[i].collapseArea.center, caja.transform.position)).First()]++;
        }
        var fuentes = new Tabla("isla,enemigos,objetivo_puerta,cruce_puerta,cajas_opcionales,capacidad_energia,limite_combinacion,paginas_cuaderno");
        using (var mente = new Mente())
            for (int i = 0; i < nivel.stages.Length; i++)
            {
                fuentes.Fila(i + 1, enemigos[i], puertas[i].objectiveAmount, puertas[i].amount, cajas[i], mente.Capacidad.energyCapacity, mente.Capacidad.combinationLimit, mente.Capacidad.notebookCapacity);
                Crecer(mente, progreso, i);
            }
        fuentes.Guardar("E7/fuentes_por_isla.csv");

        var balance = new Tabla("ruta,politica,isla,energia_inicial,ingresos_ofrecidos,ingresos_aceptados,energia_desbordada,solicitudes_guardado,guardados,rechazos_por_energia,rechazos_por_espacio,energia_final");
        foreach (string ruta in new[] { "solo_obligatorio", "con_cajas" })
            foreach (var (politica, solicitudes) in new[] { ("nunca", 0), ("selectiva", 1), ("frecuente", 3) })
            {
                using var mente = new Mente();
                for (int i = 0; i < nivel.stages.Length; i++)
                {
                    int inicial = mente.Energia.Current, ofrecida = 0, aceptada = 0, guardados = 0, sinEnergia = 0, sinEspacio = 0;
                    void Ganar(int cantidad) { ofrecida += cantidad; aceptada += mente.Energia.Grant(cantidad); }
                    if (ruta == "con_cajas") for (int c = 0; c < cajas[i]; c++) Ganar(1);
                    for (int p = 0; p < solicitudes; p++)
                    {
                        if (mente.Inventario.Count(ThoughtLocation.Notebook) >= mente.Capacidad.notebookCapacity)
                        {
                            var antigua = mente.Inventario.Tokens.First(f => f.Location == ThoughtLocation.Notebook);
                            mente.Inventario.Retrieve(antigua, 0, .7f, true, false);
                            mente.Inventario.Use(antigua);
                            mente.Avanzar();
                        }
                        var ficha = mente.Colocar("Attack", p * 60);
                        if (mente.Energia.Current < mente.Ajuste.storageCost) sinEnergia++;
                        else if (mente.Inventario.Count(ThoughtLocation.Notebook) >= mente.Capacidad.notebookCapacity) sinEspacio++;
                        if (mente.Inventario.Store(ficha)) guardados++; else mente.Inventario.Discard(ficha);
                        mente.Avanzar();
                    }
                    for (int e = 0; e < enemigos[i]; e++) Ganar(1);
                    Ganar(puertas[i].objectiveAmount);
                    Ganar(puertas[i].amount);
                    balance.Fila(ruta, politica, i + 1, inicial, ofrecida, aceptada, ofrecida - aceptada, solicitudes, guardados, sinEnergia, sinEspacio, mente.Energia.Current);
                    Crecer(mente, progreso, i);
                }
            }
        balance.Guardar("E7/balance.csv");
        return "E7 listo; cajas " + string.Join("/", cajas) + " enemigos " + string.Join("/", enemigos);
    }

    static void Crecer(Mente mente, ThoughtWorldProgress progreso, int isla)
    {
        if (isla >= progreso.rewards.Length) return;
        mente.Capacidad.IncreaseCombinations(progreso.rewards[isla].combinations);
        mente.Capacidad.IncreaseEnergy(progreso.rewards[isla].energy);
        mente.Capacidad.IncreaseNotebook(progreso.rewards[isla].notebook);
    }

    public static string Invariantes()
    {
        var tabla = new Tabla("id;regla;esperado;observado;resultado");
        int numero = 0;
        void Comprobar(string regla, string esperado, object observado, bool correcto) =>
            tabla.Lineas(new[] { "N" + (++numero).ToString("00") + ";" + regla + ";" + esperado + ";" + observado + ";" + (correcto ? "Correcto" : "NO CUMPLE") });

        using (var m = new Mente())
        {
            var a = m.Inventario.Spawn(Def("Attack"), Vector2.zero, 90);
            m.Avanzar(4.9f); bool viajando = a.Location == ThoughtLocation.Traveling; m.Avanzar(.2f);
            Comprobar("Un pensamiento generado viaja y se inserta", "En viaje a 4,9 s; en el círculo a 5,1 s", viajando + "/" + a.Location, viajando && Disponible(a));
            float vida = a.Remaining;
            Comprobar("El viaje no consume duración", "28 s menos el tiempo ya insertado", N(vida) + " s", vida > 27.8f);
            bool usada = m.Inventario.Use(a);
            Comprobar("Gastar el único uso rompe la acción", "Desaparece", a.Location, usada && a.Location == ThoughtLocation.Gone);
            Comprobar("Una acción rota no se puede volver a usar", "Rechazo", m.Inventario.Use(a) ? "Aceptada" : "Rechazo", !m.Inventario.Use(a));
        }
        using (var m = new Mente())
        {
            var a = m.Colocar("Attack", 90); m.Avanzar(27.9f); bool viva = Disponible(a); m.Avanzar(.2f);
            Comprobar("Rango 1 expira al agotarse su duración", "Viva a 27,9 s y retirada a 28,1 s", viva + "/" + a.Location, viva && a.Location == ThoughtLocation.Gone);
        }
        using (var m = new Mente())
        {
            var a = m.Colocar("Attack", 90); m.Inventario.Merge(a, m.Colocar("Attack", 200)); float t = 0;
            Comprobar("Fusionar dos acciones normales", "Rango 2, 4 usos, 44 s, una sola instancia", "Rango " + a.Rank + ", " + a.UsesRemaining + " usos, " + N(a.Remaining) + " s, " + m.Inventario.Wheel.Count, a.Rank == 2 && a.UsesRemaining == 4 && m.Inventario.Wheel.Count == 1);
            while (a.Rank == 2 && t < 60) { m.Avanzar(); t += Paso; }
            Comprobar("Al agotarse la duración pierde un rango", "Rango 1 y 2 usos a los 44 s", "Rango " + a.Rank + ", " + a.UsesRemaining + " usos a " + N(t) + " s", a.Rank == 1 && a.UsesRemaining == 2 && Mathf.Abs(t - 44) < .1f);
        }
        using (var m = new Mente())
        {
            var a = m.Colocar("Attack", 90); m.Inventario.Merge(a, m.Colocar("Attack", 200));
            for (int i = 0; i < 3; i++) m.Inventario.Use(a);
            int antes = a.UsesRemaining; var b = m.Colocar("Attack", 200); int otra = b.UsesRemaining; m.Inventario.Merge(a, b);
            Comprobar("Fusionar no recupera usos gastados (4 usos, 3 gastados, más una normal)", "3 usos (1 restante + 2 que aporta la normal)", antes + " + " + otra + " -> " + a.UsesRemaining + " usos", a.UsesRemaining == 3);
        }
        using (var m = new Mente())
        {
            var a = m.Colocar("Attack", 90); m.Inventario.Merge(a, m.Colocar("Attack", 200)); m.Inventario.Merge(a, m.Colocar("Attack", 200));
            var d = m.Colocar("Attack", 200); var veredicto = m.Inventario.Evaluate(a, d); bool unida = m.Inventario.Merge(a, d);
            Comprobar("Superar el límite de combinación (3)", "Rechazo; las dos conservan sus usos", veredicto + ", " + a.UsesRemaining + " y " + d.UsesRemaining, !unida && a.UsesRemaining == 6 && d.UsesRemaining == 1);
            var e = m.Colocar("Dodge", 300);
            Comprobar("Fusionar tipos distintos", "Rechazo", m.Inventario.Evaluate(a, e), !m.Inventario.Merge(a, e) && Disponible(e));
        }
        using (var m = new Mente())
        {
            var a = m.Colocar("Attack", 90); m.Inventario.Merge(a, m.Colocar("Attack", 200)); m.Avanzar(5); float vida = a.Remaining;
            bool guardada = m.Inventario.Store(a);
            Comprobar("Guardar mueve la misma acción y cobra 2 de energía", "En cuaderno, fuera del círculo, energía 0", a.Location + ", círculo " + m.Inventario.Wheel.Count + ", energía " + m.Energia.Current, guardada && m.Inventario.Wheel.Count == 0 && m.Energia.Current == 0 && m.Inventario.Tokens.Count == 1);
            m.Avanzar(60);
            Comprobar("La acción guardada no se degrada", N(vida) + " s tras 60 s", N(a.Remaining) + " s", Mathf.Approximately(a.Remaining, vida));
            Comprobar("Una acción guardada no se puede usar", "Rechazo", m.Inventario.Use(a) ? "Aceptada" : "Rechazo", !m.Inventario.Use(a));
            m.Inventario.Retrieve(a, 90, .7f, true, false);
            Comprobar("Recuperar conserva tipo, rango y usos y renueva la duración", "Attack, rango 2, 4 usos, 44 s", a.Definition.action + ", rango " + a.Rank + ", " + a.UsesRemaining + " usos, " + N(a.Remaining) + " s", a.Rank == 2 && a.UsesRemaining == 4 && Mathf.Approximately(a.Remaining, 44));
            Comprobar("Recuperar dos veces la misma acción", "Rechazo", m.Inventario.Retrieve(a, 0, .7f, true, false) ? "Aceptada" : "Rechazo", m.Inventario.Tokens.Count == 1);
        }
        using (var m = new Mente(null, 1))
        {
            var a = m.Colocar("Attack", 90); bool guardada = m.Inventario.Store(a);
            Comprobar("Guardar con 1 punto por debajo del coste", "Rechazo sin cambios (energía 1, en el círculo)", "energía " + m.Energia.Current + ", " + a.Location, !guardada && m.Energia.Current == 1 && Disponible(a));
        }
        using (var m = new Mente(null, 4))
        {
            m.Capacidad.energyCapacity = 6; m.Energia.Reset(6);
            m.Inventario.Store(m.Colocar("Attack", 90)); m.Inventario.Store(m.Colocar("Dodge", 90)); var c = m.Colocar("Jump", 90); bool guardada = m.Inventario.Store(c);
            Comprobar("Guardar con el cuaderno lleno", "Rechazo sin cobrar (energía 2)", "energía " + m.Energia.Current + ", " + c.Location, !guardada && m.Energia.Current == 2 && Disponible(c));
            Comprobar("La energía no supera el máximo", "6 al sumar 100", m.Energia.Grant(100) + " aceptados, total " + m.Energia.Current, m.Energia.Current == 6);
            Comprobar("La energía no baja de cero", "Rechazo al pagar 7", m.Energia.TrySpend(7) ? "Aceptado" : "Rechazo, total " + m.Energia.Current, m.Energia.Current == 6);
        }
        using (var m = new Mente())
        {
            var a = m.Colocar("Attack", 90); for (int i = 1; i < 6; i++) m.Colocar(Rivales[i - 1], 90 + i * 60);
            m.Inventario.Spawn(Def("Hum"), Vector2.zero, 90); m.Avanzar(6.1f);
            Comprobar("Con el círculo lleno, la llegada sustituye a la acción a la que apunta", "Atacar fuera, 6 en el círculo, sin poder usarse", a.Location + ", " + m.Inventario.Wheel.Count + ", uso " + m.Inventario.Use(a), !Disponible(a) && m.Inventario.Wheel.Count == 6);
            m.Avanzar(3.5f); bool aguanta = a.Location == ThoughtLocation.Floating; m.Avanzar(1.7f);
            Comprobar("Una acción desplazada aguanta y se desvanece", "Sigue fuera casi 4 s y se retira a los 5 s", (aguanta ? "Sigue fuera, " : "Perdida antes, ") + a.Location, aguanta && a.Location == ThoughtLocation.Gone);
        }
        using (var m = new Mente())
        {
            for (int i = 0; i < 30; i++) m.Inventario.Spawn(Def("Hum"), Vector2.zero, i * 12);
            int viajando = m.Inventario.Count(ThoughtLocation.Traveling); m.Avanzar(6.1f);
            Comprobar("Treinta llegadas simultáneas", "Como máximo 12 en viaje y 6 en el círculo", viajando + " en viaje, " + m.Inventario.Wheel.Count + " en el círculo", viajando == 12 && m.Inventario.Wheel.Count == 6);
        }
        using (var m = new Mente())
        {
            var a = m.Colocar("Attack", 90); m.Avanzar(27.5f); var b = m.Colocar("Attack", 200); m.Inventario.Merge(a, b);
            Comprobar("Fusionar medio segundo antes de expirar", "Duración completa del rango 2 (44 s)", N(a.Remaining) + " s", Mathf.Approximately(a.Remaining, 44));
        }
        using (var m = new Mente { Revisando = true })
        {
            var a = m.Colocar("Attack", 90); m.Avanzar(30);
            Comprobar("En revisión no hay desgaste", "28 s tras 30 s de revisión", N(a.Remaining) + " s", Mathf.Approximately(a.Remaining, 28));
        }
        int imposibles = 0, operaciones = 0;
        for (int semilla = 1; semilla <= 50; semilla++)
        {
            var azar = new System.Random(semilla);
            using var m = new Mente(null, 4);
            for (int i = 0; i < 3000; i++)
            {
                var lista = m.Inventario.Tokens; ThoughtToken Una() => lista.Count == 0 ? null : lista[azar.Next(lista.Count)];
                switch (azar.Next(9))
                {
                    case 0: case 1: m.Inventario.Spawn(Def(azar.Next(2) == 0 ? "Attack" : Rivales[azar.Next(Rivales.Length)]), Vector2.zero, azar.Next(360)); break;
                    case 2: m.Inventario.Store(Una()); break;
                    case 3: m.Inventario.Retrieve(Una(), azar.Next(360), .7f, true, false); break;
                    case 4: m.Inventario.Merge(Una(), Una()); break;
                    case 5: m.Inventario.Use(Una()); break;
                    case 6: m.Inventario.Place(Una(), azar.Next(360), 1.5f, azar.Next(2) == 0, azar.Next(2) == 0); break;
                    case 7: m.Inventario.Kick(Una(), Vector2.up); break;
                    case 8: m.Energia.Grant(azar.Next(2)); break;
                }
                m.Revisando = azar.Next(4) == 0;
                m.Avanzar(.1f);
                operaciones++;
                if (m.Inventario.Wheel.Count > 6 || m.Inventario.Count(ThoughtLocation.Notebook) > m.Capacidad.notebookCapacity || m.Energia.Current < 0 || m.Energia.Current > m.Capacidad.energyCapacity ||
                    lista.Select(f => f.Id).Distinct().Count() != lista.Count || lista.Any(f => f.UsesRemaining < 1 || f.UsesRemaining > 6)) imposibles++;
            }
        }
        Comprobar("Secuencias aleatorias de guardar, recuperar, fusionar, usar, patear y llegar (50 semillas)", "0 estados imposibles", imposibles + " estados imposibles en " + operaciones + " operaciones", imposibles == 0);
        tabla.Guardar("A2/invariantes_nucleo.csv");
        return File.ReadAllText(Datos + "A2/invariantes_nucleo.csv");
    }
}
