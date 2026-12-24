using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Aberracion;
using Aberracion.Thoughts;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

public static class Juego
{
    const string Raiz = "Pruebas/";
    const string LineaBase = "b84d4c9+4b961b0";
    const float Celda = .5f;
    static readonly Dictionary<string, string> Nombres = new Dictionary<string, string>
    {
        { "pensamiento_generado", "thought_spawned" }, { "accion_insertada", "thought_inserted" }, { "accion_desplazada", "thought_displaced" },
        { "accion_presionada", "sector_pressed" }, { "pensamiento_expirado", "thought_expired" }, { "accion_utilizada", "thought_used" },
        { "accion_rota", "thought_spent" }, { "acciones_combinadas", "thought_combined" }, { "cuaderno_guardado", "thought_stored" },
        { "cuaderno_recuperado", "thought_restored" }, { "accion_rango_descendido", "rank_lost" }, { "accion_pateada", "thought_kicked" },
        { "pensamiento_retirado", "thought_removed" }, { "pensamiento_fuera", "thought_outside" }
    };

    static ThoughtSession sesion;
    static ThoughtInteraction interfaz;
    static StageProgression nivel;
    static Mouse raton, ratonReal;
    static Keyboard teclado, tecladoReal;
    static InputSettings.EditorInputBehaviorInPlayMode entradaPrevia;
    static InputSettings.BackgroundBehavior fondoPrevio;
    static Vector2 cursor;
    static bool pulsado, pulsadoDerecho;
    static readonly StringBuilder eventos = new StringBuilder();
    static readonly List<string> errores = new List<string>();
    static string experimento, condicion;
    static int semilla;
    static float inicioReal, inicioJuego;
    static bool calmaPrevia, enfoquePrevio, hiperPrevio, revisionPrevia;
    static int energiaPrevia, sincronia, cuadros;

    static string N(double valor) => double.IsNaN(valor) || double.IsInfinity(valor) ? "" : valor.ToString("0.###", CultureInfo.InvariantCulture);
    static Vector3 Yo => sesion.actions.transform.position;
    static float Ahora => Time.time - inicioJuego;
    static object Privado(object origen, string campo) =>
        origen.GetType().GetField(campo, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(origen);
    static ThoughtActionDefinition Def(ThoughtActionKind accion) =>
        UnityEditor.AssetDatabase.LoadAssetAtPath<ThoughtActionDefinition>("Assets/Prototype/Thoughts/" + accion + ".asset");

    static async Task Cuadro(int cantidad = 1)
    {
        for (int i = 0; i < cantidad; i++)
        {
            Enviar();
            await Awaitable.NextFrameAsync();
            if (sesion) Vigilar();
        }
    }

    static async Task Esperar(float segundos) { float fin = Time.time + segundos; while (Time.time < fin) await Cuadro(); }

    static void Enviar()
    {
        if (raton == null) return;
        Vector2 paso = interfaz && interfaz.PointerActive ? (cursor - interfaz.Pointer) / interfaz.Layout.Scale : Vector2.zero;
        var estado = new MouseState { position = new Vector2(cursor.x, Screen.height - cursor.y), delta = new Vector2(paso.x, -paso.y) };
        if (pulsado) estado = estado.WithButton(MouseButton.Left);
        if (pulsadoDerecho) estado = estado.WithButton(MouseButton.Right);
        InputSystem.QueueStateEvent(raton, estado);
    }

    static void Mantener(params Key[] teclas) => InputSystem.QueueStateEvent(teclado, new KeyboardState(teclas));
    static async Task Tecla(Key tecla) { Mantener(tecla); await Cuadro(2); Mantener(); await Cuadro(2); }

    static void Conectar()
    {
        foreach (var viejo in InputSystem.devices.Where(d => d.name.StartsWith("Prueba")).ToArray()) InputSystem.RemoveDevice(viejo);
        entradaPrevia = InputSystem.settings.editorInputBehaviorInPlayMode;
        fondoPrevio = InputSystem.settings.backgroundBehavior;
        InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        ratonReal = Mouse.current; tecladoReal = Keyboard.current;
        raton = InputSystem.AddDevice<Mouse>("PruebaRaton"); teclado = InputSystem.AddDevice<Keyboard>("PruebaTeclado");
        if (ratonReal != null) InputSystem.DisableDevice(ratonReal);
        if (tecladoReal != null) InputSystem.DisableDevice(tecladoReal);
        raton.MakeCurrent(); teclado.MakeCurrent();
        Application.logMessageReceived += AnotarError;
        Time.captureDeltaTime = 1f / 60;
        sincronia = QualitySettings.vSyncCount; QualitySettings.vSyncCount = 0;
        cuadros = Application.targetFrameRate; Application.targetFrameRate = -1;
    }

    static void Desconectar()
    {
        Application.logMessageReceived -= AnotarError;
        Time.captureDeltaTime = 0;
        QualitySettings.vSyncCount = sincronia; Application.targetFrameRate = cuadros;
        InputSystem.RemoveDevice(raton); InputSystem.RemoveDevice(teclado);
        raton = null; teclado = null;
        if (ratonReal != null) { InputSystem.EnableDevice(ratonReal); ratonReal.MakeCurrent(); }
        if (tecladoReal != null) { InputSystem.EnableDevice(tecladoReal); tecladoReal.MakeCurrent(); }
        InputSystem.settings.editorInputBehaviorInPlayMode = entradaPrevia;
        InputSystem.settings.backgroundBehavior = fondoPrevio;
    }

    static void AnotarError(string mensaje, string traza, LogType tipo)
    {
        if (tipo == LogType.Error || tipo == LogType.Exception || tipo == LogType.Assert) errores.Add(tipo + ": " + mensaje + " | " + traza.Split('\n')[0]);
    }

    static async Task Cargar(string nombreExperimento, string nombreCondicion, int nuevaSemilla)
    {
        experimento = nombreExperimento; condicion = nombreCondicion; semilla = nuevaSemilla;
        sesion = null; interfaz = null; pulsado = pulsadoDerecho = false; cursor = new Vector2(50, 50);
        Mantener();
        GameOpening.SkipNext();
        SceneManager.LoadScene("PrototypePEC2");
        await Cuadro(3);
        UnityEngine.Random.InitState(semilla);
        sesion = Object.FindFirstObjectByType<ThoughtSession>();
        interfaz = Object.FindFirstObjectByType<ThoughtInteraction>();
        nivel = sesion.progression;
        sesion.Inventory.Recorded += (ficha, suceso) => Evento(Nombres.TryGetValue(suceso, out var nombre) ? nombre : suceso, ficha);
        inicioReal = Time.realtimeSinceStartup; inicioJuego = Time.time;
        calmaPrevia = enfoquePrevio = hiperPrevio = revisionPrevia = false;
        energiaPrevia = sesion.Energy.Current;
        await Cuadro(5);
    }

    const string CabeceraEventos = "run_id,experiment_id,condition,seed,build_commit,level_id,real_time_s,game_time_s,event_type,action_id,action_type,action_rank,action_uses,wheel_count,sector_angle_deg,energy,focus_state,calm_state,details\n";

    static void Evento(string tipo, ThoughtToken ficha = null, string detalle = "")
    {
        float anchura = float.NaN;
        if (ficha != null && ficha.Location == ThoughtLocation.Wheel) sesion.Inventory.Wheel.Sector(ficha, out _, out anchura);
        eventos.Append(string.Join(",", experimento + "-" + condicion + "-" + semilla, experimento, condicion, semilla, LineaBase, nivel.CurrentStage + 1,
            N(Time.realtimeSinceStartup - inicioReal), N(Ahora), tipo, ficha?.Id, ficha?.Definition.action, ficha?.Rank, ficha?.UsesRemaining,
            sesion.Inventory.Wheel.Count, N(anchura), sesion.Energy.Current, nivel.focus.IsHyper ? "hyperfocus" : N(nivel.focus.Progress), N(sesion.calm.ChargeProgress), detalle)).Append('\n');
    }

    static void Vigilar()
    {
        bool calma = sesion.calm.ChargeProgress >= .999f, enfoque = nivel.focus.IsEngaged(3), hiper = nivel.focus.IsHyper, revision = interfaz.Reviewing;
        if (calma != calmaPrevia) Evento(calma ? "calm_started" : "calm_ended");
        if (enfoque != enfoquePrevio) Evento(enfoque ? "focus_entered" : "focus_exited");
        if (hiper != hiperPrevio) Evento(hiper ? "hyperfocus_entered" : "hyperfocus_exited");
        if (revision != revisionPrevia) Evento(revision ? "review_opened" : "review_closed");
        if (sesion.Energy.Current != energiaPrevia) Evento("energy_changed", null, energiaPrevia + ">" + sesion.Energy.Current);
        calmaPrevia = calma; enfoquePrevio = enfoque; hiperPrevio = hiper; revisionPrevia = revision; energiaPrevia = sesion.Energy.Current;
    }

    static async Task Foto(string nombre)
    {
        await Cuadro(1);
        Directory.CreateDirectory(Raiz + "figuras/capturas");
        ScreenCapture.CaptureScreenshot(Raiz + "figuras/capturas/" + nombre + ".png");
        await Cuadro(2);
    }

    static void Guardar(string ruta, string texto)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Raiz + "datos/tras_correcciones/" + ruta));
        File.WriteAllText(Raiz + "datos/tras_correcciones/" + ruta, texto);
    }

    static async void Lanzar(string nombre, Func<Task> prueba)
    {
        string estado = Raiz + "datos/estado_" + nombre + ".txt";
        File.WriteAllText(estado, "en curso");
        eventos.Clear().Append(CabeceraEventos); errores.Clear();
        Conectar();
        string final = "terminado";
        try { await prueba(); } catch (Exception error) { final = "excepcion: " + error; }
        Desconectar();
        File.WriteAllText(estado, final + "\nerrores de consola: " + errores.Count + "\n" + string.Join("\n", errores.Distinct().Take(10)));
    }

    static ThoughtToken Ficha(ThoughtActionKind accion) =>
        sesion.Inventory.Tokens.Where(f => f.Location == ThoughtLocation.Wheel && f.Definition.action == accion).OrderByDescending(f => f.UsesRemaining).FirstOrDefault();

    static ThoughtToken Dar(ThoughtActionKind accion, float angulo)
    {
        var ficha = sesion.Inventory.Spawn(Def(accion), Vector2.zero, angulo);
        sesion.Inventory.Insert(ficha, angulo);
        return ficha;
    }

    static void Vaciar() { foreach (var ficha in sesion.Inventory.Tokens.ToArray()) sesion.Inventory.Discard(ficha); }

    static async Task Usar(ThoughtToken ficha, float carga = 0)
    {
        var plano = interfaz.Layout;
        cursor = plano.Center; pulsado = true; await Cuadro(2);
        cursor = Vector2.Lerp(plano.Center, plano.WheelPosition(ficha.Angle), .6f); await Cuadro(3);
        if (carga > 0) await Esperar(carga);
        pulsado = false; await Cuadro(2);
        Evento(ficha.Location == ThoughtLocation.Gone || !sesion.actions.CanUseFreeAction ? "thought_selected" : "selection_failed", ficha, sesion.Message);
    }

    static async Task Arrastrar(Vector2 desde, Vector2 hasta)
    {
        cursor = desde; await Cuadro(2); pulsado = true; await Cuadro(2);
        for (int i = 1; i <= 12; i++) { cursor = Vector2.Lerp(desde, hasta, i / 12f); await Cuadro(); }
        await Cuadro(2); pulsado = false; await Cuadro(3);
    }

    static async Task Libre() { float inicio = Time.time; while (!sesion.actions.CanUseFreeAction && Time.time - inicio < 6 && !sesion.Blocked) await Cuadro(); }

    static async Task Situar(Vector3 punto)
    {
        var cuerpo = sesion.actions.GetComponent<CharacterController>();
        cuerpo.enabled = false; sesion.actions.transform.position = punto; cuerpo.enabled = true;
        Physics.SyncTransforms(); await Cuadro(3);
    }

    static async Task IrAIsla(int numero)
    {
        if (nivel.CurrentStage == 0) nivel.stages[0].lesson.Achieve();
        await Cuadro(2);
        typeof(StageProgression).GetMethod("Activate", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(nivel, new object[] { numero - 1 });
        await Situar(nivel.stages[numero - 1].checkpoint.position);
        sesion.ResetSession();
        await Cuadro(5);
    }

    static Key[] Teclas(Vector3 direccion)
    {
        Vector3 derecha = Vector3.ProjectOnPlane(sesion.input.viewCamera.transform.right, Vector3.up).normalized;
        Vector3 frente = Vector3.Cross(derecha, Vector3.up);
        float grados = Mathf.Atan2(Vector3.Dot(direccion, frente), Vector3.Dot(direccion, derecha)) * Mathf.Rad2Deg;
        int octante = Mathf.RoundToInt(Mathf.Repeat(grados, 360) / 45) % 8;
        return new[] { new[] { Key.D }, new[] { Key.D, Key.W }, new[] { Key.W }, new[] { Key.W, Key.A }, new[] { Key.A }, new[] { Key.A, Key.S }, new[] { Key.S }, new[] { Key.S, Key.D } }[octante];
    }

    static bool Pisable(Vector3 punto, float margen = .3f)
    {
        if (!nivel.arena.Supports(punto, margen)) return false;
        foreach (var obstaculo in Physics.OverlapSphere(new Vector3(punto.x, .9f, punto.z), .36f, Physics.AllLayers, QueryTriggerInteraction.Ignore))
            if (!obstaculo.transform.IsChildOf(sesion.actions.transform) && !obstaculo.GetComponentInParent<ArenaTile>()) return false;
        return true;
    }

    struct Tramo { public Vector3 Destino; public bool Salto; }

    static List<Tramo> Ruta(Vector3 meta, float tolerancia)
    {
        Vector2Int A(Vector3 p) => new Vector2Int(Mathf.RoundToInt(p.x / Celda), Mathf.RoundToInt(p.z / Celda));
        Vector3 P(Vector2Int c) => new Vector3(c.x * Celda, .1f, c.y * Celda);
        var inicio = A(Yo);
        var coste = new Dictionary<Vector2Int, float> { { inicio, 0 } };
        var previo = new Dictionary<Vector2Int, (Vector2Int celda, bool salto)>();
        var pisable = new Dictionary<Vector2Int, bool>();
        bool Sirve(Vector2Int c) { if (!pisable.TryGetValue(c, out bool v)) pisable[c] = v = Pisable(P(c)); return v; }
        var abiertos = new SortedSet<(float f, int x, int y)> { (0, inicio.x, inicio.y) };
        while (abiertos.Count > 0 && coste.Count < 9000)
        {
            var primero = abiertos.Min; abiertos.Remove(primero);
            var actual = new Vector2Int(primero.x, primero.y);
            if (Vector3.Distance(P(actual), new Vector3(meta.x, .1f, meta.z)) <= tolerancia)
            {
                var camino = new List<Tramo>();
                while (previo.TryGetValue(actual, out var origen)) { camino.Insert(0, new Tramo { Destino = P(actual), Salto = origen.salto }); actual = origen.celda; }
                return camino;
            }
            void Probar(Vector2Int siguiente, float paso, bool salto)
            {
                float nuevo = coste[actual] + paso;
                if (coste.TryGetValue(siguiente, out float viejo) && viejo <= nuevo || !Sirve(siguiente)) return;
                coste[siguiente] = nuevo; previo[siguiente] = (actual, salto);
                abiertos.Add((nuevo + Vector3.Distance(P(siguiente), meta), siguiente.x, siguiente.y));
            }
            for (int x = -1; x <= 1; x++) for (int y = -1; y <= 1; y++)
                if ((x != 0 || y != 0) && (x == 0 || y == 0 || Sirve(actual + new Vector2Int(x, 0)) && Sirve(actual + new Vector2Int(0, y))))
                    Probar(actual + new Vector2Int(x, y), Celda * Mathf.Sqrt(x * x + y * y), false);
            foreach (var eje in new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right })
            {
                if (nivel.arena.Supports(P(actual + eje * 2))) continue;
                for (int largo = 5; largo <= 9; largo++) if (Sirve(actual + eje * largo)) { Probar(actual + eje * largo, 12 + largo, true); break; }
            }
        }
        return null;
    }

    static List<Tramo> camino;
    static float proximaRuta;

    static void Caminar(Vector3 meta, float tolerancia)
    {
        Vector3 plano = meta - Yo; plano.y = 0;
        if (plano.magnitude <= tolerancia) { Mantener(); camino = null; return; }
        if (camino == null || Time.time >= proximaRuta) { camino = Ruta(meta, tolerancia); proximaRuta = Time.time + .3f; }
        if (camino == null || camino.Count == 0) { Mantener(); return; }
        while (camino.Count > 1 && !camino[0].Salto && Vector3.Distance(new Vector3(Yo.x, .1f, Yo.z), camino[0].Destino) < .45f) camino.RemoveAt(0);
        Vector3 rumbo = camino[Mathf.Min(1, camino.Count - 1)].Salto ? camino[0].Destino - Yo : camino[Mathf.Min(1, camino.Count - 1)].Destino - Yo;
        rumbo.y = 0;
        Mantener(Teclas(rumbo));
    }

    static bool TocaSaltar(out Vector3 direccion)
    {
        direccion = Vector3.zero;
        if (camino == null || camino.Count == 0 || !camino[0].Salto) return false;
        direccion = camino[0].Destino - Yo; direccion.y = 0; direccion.Normalize();
        return true;
    }

    sealed class Tanteo { public int Caidas, Ataques, Usos, Combinadas, Esperas; public float Inicio, EsperaSalto; public bool Bloqueado; public string Nota = ""; }

    static async Task<bool> PasoComun(Tanteo t)
    {
        if (!sesion.Blocked) { t.Bloqueado = false; return false; }
        if (!t.Bloqueado && !nivel.Completed) { t.Caidas++; Evento("checkpoint_restored", null, "posicion " + N(Yo.x) + " " + N(Yo.z)); }
        t.Bloqueado = true; pulsado = false; camino = null; Mantener();
        await Cuadro();
        return true;
    }

    static async Task Saltar(Vector3 direccion, Tanteo t)
    {
        Mantener();
        var ficha = Ficha(ThoughtActionKind.Jump);
        if (ficha == null) { t.EsperaSalto += Time.deltaTime; await Cuadro(); return; }
        await Libre();
        Mantener(Teclas(direccion)); await Cuadro(2);
        var plano = interfaz.Layout;
        cursor = plano.Center; pulsado = true; await Cuadro();
        cursor = Vector2.Lerp(plano.Center, plano.WheelPosition(ficha.Angle), .6f); Mantener(); await Cuadro(2);
        Mantener(Teclas(direccion)); await Cuadro(1); pulsado = false; await Cuadro(3);
        t.Usos++;
        float inicio = Time.time;
        while (Time.time - inicio < 1.6f && !sesion.Blocked && (Time.time - inicio < .2f || nivel.player.Jump.IsAirborne)) await Cuadro();
        camino = null; Mantener();
    }

    static async Task Ir(Vector3 meta, float tolerancia, Tanteo t)
    {
        Caminar(meta, tolerancia);
        if (TocaSaltar(out Vector3 direccion)) await Saltar(direccion, t); else await Cuadro();
    }

    static async Task Pelear(DamageableActor rival, Tanteo t)
    {
        float distancia = Vector3.Distance(rival.transform.position, Yo);
        var ataque = Ficha(ThoughtActionKind.Attack);
        if (organiza)
        {
            if (nivel.arena.TimeUntilCollapse(Yo) < 1.8f && Huida(rival.transform.position) is var salida && salida != Vector3.zero) { Mantener(Teclas(salida)); await Cuadro(6); return; }
            if (distancia > 4.5f && await Ordenar(t)) return;
            if (ataque == null && distancia > 4.5f) { t.Esperas++; Mantener(); await Cuadro(); return; }
        }
        if (ataque == null)
        {
            t.Esperas++;
            bool peligroso = rival.GetComponent<EnemyTaskBrain>() || rival.GetComponent<StoneRunner>();
            if (peligroso && distancia < 6) Mantener(Teclas(Huida(rival.transform.position)));
            else if (distancia > (peligroso ? 9 : 4)) { Caminar(rival.transform.position, 4); }
            else Mantener();
            await Cuadro();
            return;
        }
        if (distancia > 2.7f) { Caminar(rival.transform.position, 2.4f); if (TocaSaltar(out Vector3 d)) await Saltar(d, t); else await Cuadro(); return; }
        Mantener();
        if (!sesion.actions.CanUseFreeAction) { await Cuadro(); return; }
        await Usar(ataque, ataque.UsesRemaining >= 3 ? 1.6f : 0);
        t.Ataques++; t.Usos++;
        await Libre();
    }

    static bool organiza;

    static async Task<bool> Ordenar(Tanteo t)
    {
        var ataques = sesion.Inventory.Tokens.Where(f => f.Location == ThoughtLocation.Wheel && f.Definition.action == ThoughtActionKind.Attack).OrderByDescending(f => f.Rank).ToArray();
        if (ataques.Length < 2 || ataques[0].Rank + ataques[1].Rank > sesion.growth.combinationLimit || !sesion.actions.CanUseFreeAction) return false;
        Mantener(); await Tecla(Key.E); await Esperar(.4f);
        if (!interfaz.Reviewing) return true;
        await Arrastrar(interfaz.Layout.Position(ataques[1]), interfaz.Layout.Position(ataques[0]));
        if (ataques[1].Location == ThoughtLocation.Gone) t.Combinadas++;
        await Esperar(.3f);
        if (interfaz.Reviewing) await Tecla(Key.E);
        return true;
    }

    static Vector3 Huida(Vector3 peligro)
    {
        Vector3 lejos = Yo - peligro; lejos.y = 0; lejos.Normalize();
        Vector3 mejor = Vector3.zero; float puntos = float.NegativeInfinity;
        for (int i = 0; i < 8; i++)
        {
            Vector3 rumbo = Quaternion.Euler(0, i * 45, 0) * Vector3.forward;
            if (!Pisable(Yo + rumbo * 1.2f) || !Pisable(Yo + rumbo * 2)) continue;
            float valor = Vector3.Dot(rumbo, lejos);
            if (valor > puntos) { puntos = valor; mejor = rumbo; }
        }
        return mejor;
    }

    static async Task Mente(Tanteo t)
    {
        var leccion = Object.FindFirstObjectByType<MindLesson>();
        var esfera = nivel.stages[0].enemies[0];
        switch (leccion.Step)
        {
            case MindLessonStep.Act:
                Mantener();
                var primera = Ficha(ThoughtActionKind.Attack);
                if (primera == null) { await Cuadro(); return; }
                if (condicion == "recorrido1") await Foto("a1_isla1_actuar");
                await Usar(primera); t.Usos++; await Libre();
                break;
            case MindLessonStep.Open:
                if (Ficha(ThoughtActionKind.Attack) == null || !leccion.FindPair(out _, out _)) { await Cuadro(); return; }
                await Tecla(Key.E); await Esperar(.5f);
                break;
            case MindLessonStep.Combine:
                if (!leccion.FindPair(out var destino, out var origen)) { await Cuadro(); return; }
                if (condicion == "recorrido1") await Foto("a1_isla1_combinar");
                await Arrastrar(interfaz.Layout.Position(origen), interfaz.Layout.Position(destino)); t.Combinadas++; await Esperar(.5f);
                break;
            case MindLessonStep.Return:
                await Tecla(Key.E); await Esperar(.4f);
                break;
            default:
                await Pelear(esfera, t);
                break;
        }
    }

    static async Task TramoFragil(FragileTileRun tramo, Tanteo t)
    {
        if (!tramo.Started && sesion.actions.Phase == CharacterActionPhase.Drawn && Ficha(ThoughtActionKind.Sheathe) is ThoughtToken enfundar) { Mantener(); await Usar(enfundar); t.Usos++; await Libre(); return; }
        if (!tramo.Started && sesion.actions.WeaponIsSheathed && Vector3.Distance(Yo, tramo.startLine) < 2.5f && Ficha(ThoughtActionKind.Run) is ThoughtToken correr) { await Usar(correr); t.Usos++; }
        if (!tramo.Started && sesion.actions.Phase == CharacterActionPhase.Drawn && Vector3.Distance(Yo, tramo.startLine) < 2) { Mantener(); await Cuadro(); return; }
        await Ir(tramo.finishArea.center, .6f, t);
    }

    static async Task Isla(Tanteo t)
    {
        var isla = nivel.stages[nivel.CurrentStage];
        if (isla.gate.IsOpen)
        {
            Vector3 meta = nivel.CurrentStage + 1 < nivel.stages.Length ? nivel.stages[nivel.CurrentStage + 1].checkpoint.position : isla.exitArea.center;
            await Ir(meta, .7f, t);
            return;
        }
        var vivo = isla.enemies.Where(e => e.gameObject.activeInHierarchy && e.IsAlive).OrderBy(e => Vector3.Distance(e.transform.position, Yo)).FirstOrDefault();
        if (nivel.chaos.Progress > .8f && !nivel.chaos.AccumulationPaused && (vivo == null || Vector3.Distance(vivo.transform.position, Yo) > 6)) { Mantener(); await Cuadro(); return; }
        switch (isla.lesson.kind)
        {
            case StageLessonKind.Mind: await Mente(t); return;
            case StageLessonKind.Calm:
                Vector3 centro = isla.lesson.sanctuary.transform.position;
                if (isla.lesson.sanctuary.Contains(Yo) && Vector3.Distance(new Vector3(centro.x, Yo.y, centro.z), Yo) < .8f) { Mantener(); await Cuadro(); }
                else await Ir(centro, .5f, t);
                return;
            case StageLessonKind.SheatheAndRun:
                if (vivo) await Pelear(vivo, t); else await TramoFragil(isla.lesson.sheathingTrial.crossing, t);
                return;
            case StageLessonKind.CorridorTraversal:
                var tramo = isla.lesson.corridor.sections.FirstOrDefault(s => !s.IsComplete);
                if (tramo && tramo.Started) { await TramoFragil(tramo, t); return; }
                if (vivo && (!tramo || tramo.entryGate && !tramo.entryGate.IsOpen)) { await Pelear(isla.enemies.Where(e => e.IsAlive).OrderBy(e => tramo ? Vector3.Distance(e.transform.position, tramo.startLine) : 0).First(), t); return; }
                if (tramo) await TramoFragil(tramo, t); else if (vivo) await Pelear(vivo, t); else await Cuadro();
                return;
            default:
                if (vivo) await Pelear(vivo, t); else { Mantener(); await Cuadro(); }
                return;
        }
    }

    static async Task Recorrido(int numero)
    {
        organiza = numero > 1;
        await Cargar("A1", "recorrido" + numero, numero);
        var tabla = new StringBuilder("recorrido,isla,tipo,superada,duracion_s,reapariciones,ataques,acciones_usadas,combinaciones,dano_recibido,energia_al_salir,pensamientos_generados,desplazadas,nota\n");
        float dano = 0;
        sesion.actor.Damaged += cantidad => dano += cantidad;
        int generados = 0, desplazadas = 0;
        sesion.Inventory.Recorded += (f, suceso) => { if (suceso == "pensamiento_generado") generados++; if (suceso == "accion_desplazada") desplazadas++; };
        for (int isla = 0; isla < nivel.stages.Length && !nivel.Completed; isla++)
        {
            var t = new Tanteo { Inicio = Time.time };
            dano = 0; generados = desplazadas = 0; bool foto = false;
            while (nivel.CurrentStage == isla && !nivel.Completed && Time.time - t.Inicio < 300)
            {
                if (await PasoComun(t)) continue;
                if (!foto && numero == 1 && isla > 0 && Time.time - t.Inicio > 6) { foto = true; await Foto("a1_isla" + (isla + 1)); }
                await Isla(t);
            }
            bool superada = nivel.CurrentStage > isla || nivel.Completed;
            Evento(superada ? "objective_completed" : "time_limit_reached", null, "isla " + (isla + 1) + " posicion " + N(Yo.x) + " " + N(Yo.z));
            tabla.AppendLine(string.Join(",", numero, isla + 1, nivel.stages[isla].lesson.kind, superada ? 1 : 0, N(Time.time - t.Inicio), t.Caidas, t.Ataques, t.Usos, t.Combinadas, N(dano), sesion.Energy.Current, generados, desplazadas,
                (t.EsperaSalto > 0 ? "espera de Saltar " + N(t.EsperaSalto) + " s " : "") + (superada ? "" : "posicion " + N(Yo.x) + " " + N(Yo.z) + " fase " + sesion.actions.Phase)));
            Guardar("A1/recorrido" + numero + ".csv", tabla.ToString());
            Guardar("A1/eventos_recorrido" + numero + ".csv", eventos.ToString());
            if (!superada) { await Foto("a1_bloqueo_recorrido" + numero); break; }
        }
        if (nivel.Completed) { Evento("level_completed"); await Esperar(1.5f); if (numero == 1) await Foto("a1_final"); }
        Guardar("A1/eventos_recorrido" + numero + ".csv", eventos.ToString());
    }

    static async Task CierreDeCampana()
    {
        organiza = false;
        await Cargar("A1", "cierre_isla8", 1);
        await IrAIsla(8);
        var tabla = new StringBuilder("suceso,tiempo_s,rivales_vivos,puerta_abierta,campana_completada\n");
        var t = new Tanteo { Inicio = Time.time };
        var final = nivel.stages[7]; var oleadas = Object.FindFirstObjectByType<StageEncounterWaves>(FindObjectsInactive.Include);
        void Anotar(string suceso)
        {
            tabla.AppendLine(string.Join(",", suceso, N(Time.time - t.Inicio), final.enemies.Count(r => r && r.gameObject.activeInHierarchy && r.IsAlive), final.gate.IsOpen ? 1 : 0, nivel.Completed ? 1 : 0));
            Guardar("A1/cierre_isla8.csv", tabla.ToString());
        }
        Anotar("inicio"); await Esperar(1);
        foreach (var rival in oleadas.opening) rival.Defeat();
        Anotar("primer rival retirado");
        foreach (var rival in oleadas.reinforcement)
        {
            float espera = Time.time;
            while (!(rival.gameObject.activeInHierarchy && rival.IsAlive) && Time.time - espera < 12) await Cuadro();
            Anotar("llega un refuerzo"); await Esperar(1.5f); rival.Defeat(); Anotar("refuerzo retirado");
        }
        while (!nivel.Completed && Time.time - t.Inicio < 60) if (!await PasoComun(t)) await Isla(t);
        Anotar(nivel.Completed ? "campana completada" : "sin completar");
        Mantener();
        float[] momentos = { 1.2f, 3.4f, 5.4f, 7.3f, 8.6f, 10.5f, 12.5f, 14.5f, 17 }; float final0 = Time.time;
        for (int i = 0; i < momentos.Length; i++) { while (Time.time - final0 < momentos[i]) { Enviar(); await Awaitable.NextFrameAsync(); } await Foto("final_" + (i + 1)); }
        sesion = null; interfaz = null; Mantener(Key.Space); await Cuadro(2); Mantener(); float salida = Time.time;
        while (SceneManager.GetActiveScene().name != "Title" && Time.time - salida < 8) await Cuadro();
        tabla.AppendLine("escena al pulsar una tecla," + SceneManager.GetActiveScene().name + ",,,"); Guardar("A1/cierre_isla8.csv", tabla.ToString());
    }

    static async Task Correcciones()
    {
        var tabla = new StringBuilder("id;regla;esperado;observado;resultado\n");
        int numero = 0;
        void Comprobar(string regla, string esperado, string observado, bool correcto)
        {
            tabla.AppendLine("C" + (++numero).ToString("00") + ";" + regla + ";" + esperado + ";" + observado + ";" + (correcto ? "Correcto" : "NO CUMPLE"));
            Guardar("A2/correcciones_juego.csv", tabla.ToString());
        }
        await Cargar("A2", "correcciones", 1);
        await IrAIsla(5); Callar(true); nivel.arena.CollapsePaused = true;
        var vitales = sesion.actor.GetComponent<PlayerCombatVitals>();
        Vector3 centro = nivel.stages[4].collapseArea.center + Vector3.up * .35f;
        await Situar(centro);
        float salud = sesion.actor.Health;
        int Firmes() => Object.FindObjectsByType<ArenaTile>(FindObjectsInactive.Include, FindObjectsSortMode.None).Count(b => b.IsSolid && Vector3.Distance(new Vector3(b.OriginalPosition.x, 0, b.OriginalPosition.z), new Vector3(Yo.x, 0, Yo.z)) < 3.4f);
        vitales.ReceivePunch(18, Yo + Vector3.forward); await Cuadro(3);
        Comprobar("Un golpe enemigo derriba y no quita salud", "derribado, 100", (sesion.actions.IsKnockedDown ? "derribado" : "en pie") + ", " + N(sesion.actor.Health), sesion.actor.Health == salud && sesion.actions.IsKnockedDown);
        while (sesion.actions.Phase == CharacterActionPhase.Knockdown) await Cuadro();
        await Cuadro(2);
        int hundidas = Object.FindObjectsByType<ArenaTile>(FindObjectsInactive.Include, FindObjectsSortMode.None).Count(b => !b.IsSolid && nivel.stages[4].collapseArea.Contains(b.OriginalPosition));
        Comprobar("Al caer al suelo se hunden tres baldosas vecinas", "3", hundidas.ToString(), hundidas == 3);
        await Esperar(.35f); await Foto("derribo_baldosas"); await Libre();
        while (sesion.Energy.Current < sesion.Energy.Maximum) sesion.Energy.Grant(1);
        sesion.ReleaseEnergy(1, Yo + Vector3.up, "Prueba"); await Cuadro(3);
        Comprobar("La energía que no cabe se pierde", "energía al máximo", "energía " + sesion.Energy.Current + " de " + sesion.Energy.Maximum, sesion.Energy.Current == sesion.Energy.Maximum);
        Vaciar(); await Cuadro(2);
        var guardada = Dar(ThoughtActionKind.Attack, 90); sesion.Inventory.Merge(guardada, Dar(ThoughtActionKind.Attack, 200));
        sesion.Inventory.Store(guardada);
        int energia = sesion.Energy.Current;
        var relleno = new[] { ThoughtActionKind.Dodge, ThoughtActionKind.Jump, ThoughtActionKind.Run, ThoughtActionKind.Break, ThoughtActionKind.Gather, ThoughtActionKind.Sheathe };
        for (int i = 0; i < 6; i++) Dar(relleno[i], i * 60);
        sesion.Inventory.Retrieve(guardada, 90, .7f, true, false); await Cuadro(2);
        Comprobar("Lo recuperado entra aunque el círculo esté lleno", "Atacar x4 en el círculo de 6", "Atacar x" + guardada.UsesRemaining + " en " + guardada.Location + ", " + sesion.Inventory.Wheel.Count + " acciones", guardada.Location == ThoughtLocation.Wheel && sesion.Inventory.Wheel.Count == 6);
        sesion.Energy.Grant(2); sesion.Inventory.Store(guardada); energia = sesion.Energy.Current;
        for (int golpe = 0; golpe < 8; golpe++) { await Situar(centro); await Libre(); nivel.arena.Restore(); await Situar(centro); vitales.ReceivePunch(18, Yo + Vector3.forward); await Cuadro(3); }
        Comprobar("Ocho golpes seguidos no matan", "vivo, isla 5", (sesion.actor.IsAlive ? "vivo" : "muerto") + ", isla " + (nivel.CurrentStage + 1), sesion.actor.IsAlive && !sesion.Blocked);
        await Situar(centro + Vector3.right * 40); float inicio = Time.time;
        while (!sesion.Blocked && Time.time - inicio < 3) await Cuadro();
        bool cayo = sesion.Blocked;
        while (sesion.Blocked && Time.time - inicio < 10) await Cuadro();
        await Cuadro(5);
        Comprobar("Caer al vacío repite la isla", "cae y vuelve", cayo ? "cae y vuelve" : "no cae", cayo && nivel.CurrentStage == 4);
        Comprobar("El cuaderno sobrevive y no devuelve la energía gastada", "Atacar x4 guardado, energía no mayor que " + energia, "guardadas " + sesion.Inventory.Count(ThoughtLocation.Notebook) + ", energía " + sesion.Energy.Current, sesion.Inventory.Count(ThoughtLocation.Notebook) == 1 && sesion.Energy.Current <= energia);
    }

    static void Callar(bool tambienRivales)
    {
        foreach (var fuente in Object.FindObjectsByType<ThoughtEmitter>(FindObjectsInactive.Include, FindObjectsSortMode.None)) fuente.enabled = false;
        foreach (var tipo in new[] { typeof(EnemyThoughtStimulus), typeof(ProximityThoughtStimulus), typeof(TerrainThoughtStimulus), typeof(SheatheThoughtStimulus), typeof(WanderingThoughtStimulus) })
            foreach (Behaviour estimulo in Object.FindObjectsByType(tipo, FindObjectsInactive.Include, FindObjectsSortMode.None)) estimulo.enabled = false;
        if (tambienRivales) Inmovilizar();
    }

    static void Inmovilizar()
    {
        foreach (var rival in Object.FindObjectsByType<EnemyTaskBrain>(FindObjectsInactive.Include, FindObjectsSortMode.None)) rival.enabled = false;
        foreach (var rival in Object.FindObjectsByType<StoneRunner>(FindObjectsInactive.Include, FindObjectsSortMode.None)) rival.enabled = false;
    }

    static async Task CalmaEnJuego(float distancia, string archivo)
    {
        var tabla = new StringBuilder("condicion,distancia_m,semilla,tiempo_mundo_s,tiempo_encuentro_s,derribos,primer_derribo_s,salud_final,segundos_en_calma,pensamientos_generados,duracion_objetivo_s,objetivo_disponible,usos_objetivo,salud_minima,reinicio_s\n");
        var curva = new StringBuilder("condicion,distancia_m,semilla,tiempo_s,escala_encuentro,progreso_calma,revision\n");
        foreach (string caso in new[] { "A_en_movimiento", "B_quieto", "C_quieto_con_revision" })
            for (int s = 1; s <= 4; s++)
            {
                await Cargar("E3", caso + "_" + N(distancia) + "m", s);
                await IrAIsla(5);
                nivel.arena.CollapsePaused = true;
                var rival = nivel.stages[4].enemies[0];
                Vector3 rumbo = Quaternion.Euler(0, 225 + (s - 2.5f) * 14, 0) * Vector3.forward;
                rival.transform.position = nivel.stages[4].collapseArea.center + new Vector3(5.6f, .35f, 5.6f); Physics.SyncTransforms();
                await Situar(rival.transform.position + rumbo * distancia);
                Vaciar();
                var objetivo = Dar(ThoughtActionKind.Attack, 90); var duplicada = Dar(ThoughtActionKind.Attack, 210);
                Dar(ThoughtActionKind.Dodge, 330); var flor = Dar(ThoughtActionKind.Flower, 270);
                int generados = 0, derribos = 0; float encuentro = 0, enCalma = 0, primero = float.NaN, reinicio = float.NaN; int saludMinima = 100; bool caido = false, unida = false;
                sesion.Inventory.Recorded += (f, suceso) => { if (suceso == "pensamiento_generado") generados++; };
                float inicio = Time.time;
                bool Hueco(float a, float b) => Time.time - inicio >= a && Time.time - inicio < b;
                while (Time.time - inicio < 16)
                {
                    if (caso[0] == 'A') Mantener(Mathf.FloorToInt((Time.time - inicio) / .6f) % 2 == 0 ? Key.A : Key.D); else Mantener();
                    if (caso[0] == 'C' && Hueco(1, 9))
                    {
                        if (!interfaz.Reviewing && !sesion.Blocked) { await Tecla(Key.E); await Esperar(.4f); }
                        if (interfaz.Reviewing && !unida && objetivo.Location == ThoughtLocation.Wheel && duplicada.Location == ThoughtLocation.Wheel)
                        {
                            await Arrastrar(interfaz.Layout.Position(duplicada), interfaz.Layout.Position(objetivo));
                            unida = duplicada.Location == ThoughtLocation.Gone;
                            if (s == 1 && unida && distancia > 5) await Foto("e3_revision");
                        }
                    }
                    if (caso[0] == 'C' && Hueco(9, 16) && interfaz.Reviewing) await Tecla(Key.E);
                    await Cuadro();
                    if (sesion.Blocked && nivel.IsTransitioning && float.IsNaN(reinicio)) { reinicio = Time.time - inicio; Evento("checkpoint_restored"); }
                    saludMinima = Mathf.Min(saludMinima, Mathf.RoundToInt(sesion.actor.Health));
                    encuentro += Time.deltaTime * sesion.actions.EncounterTimeScale;
                    if (sesion.calm.ChargeProgress >= .999f) enCalma += Time.deltaTime;
                    bool ahora = sesion.actions.IsKnockedDown;
                    if (ahora && !caido) { derribos++; if (float.IsNaN(primero)) primero = Time.time - inicio; Evento("knocked_down"); }
                    caido = ahora;
                    if (Time.frameCount % 12 == 0) curva.AppendLine(string.Join(",", caso, N(distancia), s, N(Time.time - inicio), N(sesion.actions.EncounterTimeScale), N(sesion.calm.ChargeProgress), interfaz.Reviewing ? 1 : 0));
                    if (s == 1 && distancia > 5 && caso[0] == 'B' && Mathf.Abs(Time.time - inicio - 5) < .009f) await Foto("e3_calma");
                }
                float medido = Time.time - inicio;
                tabla.AppendLine(string.Join(",", caso, N(distancia), s, N(medido), N(encuentro), derribos, N(primero), N(sesion.actor.Health), N(enCalma), generados, N(objetivo.Remaining), float.IsNaN(reinicio) && objetivo.Location == ThoughtLocation.Wheel ? 1 : 0, objetivo.UsesRemaining, saludMinima, N(reinicio)));
                Guardar("E3/juego_" + archivo + ".csv", tabla.ToString());
            }
        Guardar("E3/juego_" + archivo + "_curva.csv", curva.ToString());
        Guardar("E3/juego_" + archivo + "_eventos.csv", eventos.ToString());
    }

    static async Task Enemigos()
    {
        var tabla = new StringBuilder("enemigo,isla,situacion,semilla,segundos,pensamientos_atacar,pensamientos_esquivar,por_minuto,intervalo_medio_s,primer_pensamiento_s\n");
        foreach (var (nombre, isla) in new[] { ("Esfera de practica", 2), ("Resistente", 5), ("Lanzador de piedras", 7) })
            foreach (var (situacion, segundos, semillas) in new[] { ("quieto", 30f, 2), ("en revision", 10f, 1), ("fuera de alcance", 10f, 1) })
                for (int s = 1; s <= semillas; s++)
                {
                    await Cargar("A3", nombre.Split(' ')[0] + "_" + situacion.Replace(' ', '_'), s);
                    await IrAIsla(isla);
                    nivel.arena.CollapsePaused = true;
                    Inmovilizar();
                    var rival = nivel.stages[isla - 1].enemies[0];
                    Vector3 lado = new[] { Vector3.back, Vector3.left, Vector3.right, Vector3.forward }.First(v => Pisable(rival.transform.position + v * 5));
                    await Situar(rival.transform.position + lado * 5);
                    if (situacion == "fuera de alcance") foreach (var e in rival.GetComponentsInChildren<EnemyThoughtStimulus>()) e.awarenessRange = 4;
                    Vaciar();
                    int ataques = 0, esquivas = 0; float primero = float.NaN, inicio = Time.time;
                    Action<ThoughtToken, string> contar = (f, suceso) =>
                    {
                        if (suceso != "pensamiento_generado") return;
                        if (f.Definition.action == ThoughtActionKind.Attack) ataques++;
                        if (f.Definition.action == ThoughtActionKind.Dodge) esquivas++;
                        if (float.IsNaN(primero)) primero = Time.time - inicio;
                    };
                    if (situacion == "en revision") { await Tecla(Key.E); inicio = Time.time; }
                    sesion.Inventory.Recorded += contar;
                    while (Time.time - inicio < segundos)
                    {
                        foreach (var f in sesion.Inventory.Tokens.Where(f => f.Location == ThoughtLocation.Wheel).ToArray()) sesion.Inventory.Discard(f);
                        await Cuadro();
                        if (s == 1 && situacion == "quieto" && Mathf.Abs(Time.time - inicio - 8) < .009f) await Foto("a3_isla" + isla);
                    }
                    int total = ataques + esquivas;
                    tabla.AppendLine(string.Join(",", nombre, isla, situacion, s, N(segundos), ataques, esquivas, N(total * 60 / segundos), N(total > 1 ? (segundos - primero) / total : double.NaN), N(primero)));
                    Guardar("A3/estimulos.csv", tabla.ToString());
                }
        Guardar("A3/eventos.csv", eventos.ToString());
    }

    static async Task CasosLimite()
    {
        var tabla = new StringBuilder("id;regla;esperado;observado;resultado\n");
        int numero = 0;
        void Comprobar(string regla, string esperado, string observado, bool correcto)
        {
            tabla.AppendLine("J" + (++numero).ToString("00") + ";" + regla + ";" + esperado.Replace("; ", ", ") + ";" + observado.Replace("; ", ", ") + ";" + (correcto ? "Correcto" : "NO CUMPLE"));
            Guardar("A2/casos_limite_juego.csv", tabla.ToString());
        }
        await Cargar("A2", "casos_limite", 1);
        await IrAIsla(5); Callar(true); nivel.arena.CollapsePaused = true;
        await Esperar(3);
        float lenta = sesion.actions.EncounterTimeScale;
        Comprobar("Calma completa ralentiza a los rivales y no el tiempo del juego", "Rivales al 15 %; Time.timeScale 1", N(lenta * 100) + " %; Time.timeScale " + N(Time.timeScale), Mathf.Abs(lenta - .15f) < .01f && Time.timeScale == 1);
        float inicio = Time.time; Key ida = Key.A;
        while (sesion.actions.EncounterTimeScale < .999f && Time.time - inicio < 15) { if ((int)((Time.time - inicio) / .8f) % 2 == 0) ida = Key.A; else ida = Key.D; Mantener(ida); await Cuadro(); }
        Mantener();
        Comprobar("Al moverse, los rivales recuperan su ritmo de forma gradual", "De 15 % a 100 % sin quedarse bloqueado", N(Time.time - inicio) + " s hasta el 100 %", sesion.actions.EncounterTimeScale >= .999f);

        Vaciar(); await Cuadro(2);
        var a = Dar(ThoughtActionKind.Attack, 90); var b = Dar(ThoughtActionKind.Attack, 200); var c = Dar(ThoughtActionKind.Dodge, 320);
        await Tecla(Key.E); await Esperar(.5f);
        int energia = sesion.Energy.Current;
        await Arrastrar(interfaz.Layout.Position(c), interfaz.Layout.Notebook.center);
        Comprobar("Guardar con el raton durante la revision", "Esquivar en el cuaderno y 2 menos de energia", c.Location + ", energia " + energia + " a " + sesion.Energy.Current, c.Location == ThoughtLocation.Notebook && sesion.Energy.Current == energia - 2);
        sesion.actor.ApplyDamage(5); await Cuadro(2);
        Comprobar("Un golpe interrumpe la revision", "Revision cerrada y generacion reanudada", "revision " + interfaz.Reviewing + ", meditando " + sesion.Meditating, !interfaz.Reviewing && !sesion.Meditating);

        var llega = sesion.Inventory.Spawn(Def(ThoughtActionKind.Hum), Vector2.zero, 90); typeof(ThoughtToken).GetProperty("Flight").SetValue(llega, .999f);
        sesion.Inventory.Merge(a, b);
        typeof(StageProgression).GetMethod("Activate", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(nivel, new object[] { 5 });
        await Cuadro(5);
        var ids = sesion.Inventory.Tokens.Select(f => f.Id).ToArray();
        bool integra = ids.Distinct().Count() == ids.Length && a.UsesRemaining == 4 && b.Location == ThoughtLocation.Gone && c.Location == ThoughtLocation.Notebook && llega.Location == ThoughtLocation.Wheel;
        Comprobar("Fusionar, llegar un pensamiento y cambiar de isla a la vez, con una accion guardada", "Sin duplicados ni perdidas", ids.Length + " acciones unicas; Atacar x" + a.UsesRemaining + "; guardada: " + c.Location + "; recien llegada: " + llega.Location, integra);

        await Situar(nivel.stages[5].checkpoint.position); await Cuadro(5);
        int antes = sesion.Energy.Current;
        nivel.PlayerFell(); await Cuadro(5); inicio = Time.time;
        while (sesion.Blocked && Time.time - inicio < 10) await Cuadro();
        await Cuadro(5);
        Comprobar("Caer conserva lo guardado en el cuaderno", "Esquivar sigue guardada", "cuaderno con " + sesion.Inventory.Count(ThoughtLocation.Notebook) + " acciones; energia " + antes + " a " + sesion.Energy.Current, sesion.Inventory.Count(ThoughtLocation.Notebook) == 1);
        Comprobar("Tras caer se restablece el estado inicial", "2 acciones en el circulo, sin Focus, tiempo normal", sesion.Inventory.Wheel.Count + " acciones, Focus " + N(nivel.focus.Progress) + ", Time.timeScale " + N(Time.timeScale), sesion.Inventory.Wheel.Count == 2 && nivel.focus.Progress == 0 && Time.timeScale == 1);

        Callar(true); Vaciar(); var pausa = Dar(ThoughtActionKind.Attack, 90); await Cuadro(3); float vida = pausa.Remaining;
        await Tecla(Key.Escape); float real = Time.realtimeSinceStartup; while (Time.realtimeSinceStartup - real < 2) await Cuadro();
        float escala = Time.timeScale, tras = pausa.Remaining; await Tecla(Key.Escape); await Cuadro(3);
        Comprobar("La pausa detiene el desgaste y se reanuda", "Time.timeScale 0 y luego 1; sin desgaste", N(escala) + " y " + N(Time.timeScale) + "; " + N(vida - tras) + " s gastados", escala == 0 && Time.timeScale == 1 && vida - tras < .1f);

        nivel.focus.Hit(nivel.stages[5].enemies[0], 1); sesion.actions.RequestAttack(3); await Esperar(.3f); float durante = Time.timeScale;
        await Cargar("A2", "casos_limite", 2);
        Comprobar("Reiniciar a mitad de un combo a camara lenta", "Tiempo, energia, limites, Focus y Calma en su valor inicial", "camara lenta " + N(durante) + " a " + N(Time.timeScale) + "; energia " + sesion.Energy.Current + "; limite " + sesion.growth.combinationLimit + "; Focus " + N(nivel.focus.Progress) + "; isla " + (nivel.CurrentStage + 1),
            Time.timeScale == 1 && sesion.Energy.Current == 2 && sesion.growth.combinationLimit == 3 && nivel.focus.Progress == 0 && nivel.CurrentStage == 0);
        Guardar("A2/casos_limite_eventos.csv", eventos.ToString());
    }

    static async Task SaturacionEnJuego()
    {
        var tabla = new StringBuilder("ocupacion_inicial,semilla,evento,tiempo_s,accion,anchura_objetivo_grados,ocupacion\n");
        var rivales = new[] { ThoughtActionKind.Dodge, ThoughtActionKind.Jump, ThoughtActionKind.Run, ThoughtActionKind.Break, ThoughtActionKind.Gather, ThoughtActionKind.Flower, ThoughtActionKind.Insect, ThoughtActionKind.Hum };
        foreach (int inicial in new[] { 2, 6 })
        {
            await Cargar("E1", "juego_ocupacion" + inicial, 4);
            await IrAIsla(5); Callar(true); nivel.arena.CollapsePaused = true; Vaciar(); await Cuadro(2);
            var objetivo = Dar(ThoughtActionKind.Attack, 90);
            for (int i = 1; i < inicial; i++) Dar(rivales[i - 1], 90 + i * 360f / inicial);
            await Esperar(1);
            cursor = interfaz.Layout.Center; pulsado = true; await Cuadro(2);
            cursor = Vector2.Lerp(interfaz.Layout.Center, interfaz.Layout.WheelPosition(90), .6f); await Esperar(.25f);
            await Foto("e1_ocupacion" + inicial); cursor = interfaz.Layout.Center; await Cuadro(2); pulsado = false; await Cuadro(3);
            float inicio = Time.time; var azar = new System.Random(4); bool dentro = true;
            float Pausa() => 2 * (.5f + (float)azar.NextDouble());
            float siguiente = Pausa();
            Vector3 origen = nivel.stages[4].enemies[0].transform.position + Vector3.up;
            while (Time.time - inicio < 28)
            {
                float t = Time.time - inicio;
                if (t >= siguiente)
                {
                    sesion.Inventory.SpawnFromWorld(Def(rivales[azar.Next(rivales.Length)]), origen, (float)azar.NextDouble() * 360);
                    siguiente += Pausa();
                }
                await Cuadro();
                if (dentro && objetivo.Location != ThoughtLocation.Wheel)
                {
                    dentro = false; Evento("target_lost", objetivo);
                    tabla.AppendLine(string.Join(",", inicial, 4, "objetivo_perdido", N(t), "Attack", 0, sesion.Inventory.Wheel.Count));
                    await Esperar(.25f); await Foto("e1_perdida_ocupacion" + inicial);
                }
                if (Time.frameCount % 60 == 0)
                {
                    float anchura = 0; if (dentro) sesion.Inventory.Wheel.Sector(objetivo, out _, out anchura);
                    tabla.AppendLine(string.Join(",", inicial, 4, "muestra", N(t), "Attack", N(anchura), sesion.Inventory.Wheel.Count));
                }
            }
            Guardar("E1/juego.csv", tabla.ToString());
        }
        Guardar("E1/juego_eventos.csv", eventos.ToString());
    }

    static async Task Secuencias()
    {
        await Cargar("figuras", "secuencias", 1);
        await IrAIsla(5); Callar(true); nivel.arena.CollapsePaused = true; Vaciar(); await Cuadro(2);
        var tipos = new[] { ThoughtActionKind.Attack, ThoughtActionKind.Jump, ThoughtActionKind.Dodge, ThoughtActionKind.Run, ThoughtActionKind.Break, ThoughtActionKind.Sheathe };
        for (int i = 0; i < 6; i++) Dar(tipos[i], 90 + i * 60);
        await Esperar(1);
        Vector3 origen = nivel.stages[4].enemies[0].transform.position + Vector3.up;
        async Task Llegar(ThoughtActionKind accion, float angulo, string prefijo)
        {
            var ficha = sesion.Inventory.SpawnFromWorld(Def(accion), origen, angulo);
            while (ficha.Location == ThoughtLocation.Traveling && ficha.Flight < .86f) await Cuadro();
            await Foto(prefijo + "_antes");
            while (ficha.Location == ThoughtLocation.Traveling) await Cuadro();
            await Esperar(.3f); await Foto(prefijo + "_despues"); await Esperar(1.5f);
        }
        await Llegar(ThoughtActionKind.Gather, 90, "e2_desplaza");
        foreach (var f in sesion.Inventory.Tokens.Where(f => f.Location != ThoughtLocation.Wheel).ToArray()) sesion.Inventory.Discard(f);
        Vaciar(); await Cuadro(2);
        var doble = Dar(ThoughtActionKind.Attack, 90); var otra = Dar(ThoughtActionKind.Attack, 200); sesion.Inventory.Merge(doble, otra);
        for (int i = 1; i < 6; i++) Dar(tipos[i], 90 + i * 60);
        await Esperar(1);
        await Llegar(ThoughtActionKind.Observe, doble.Angle, "e2_resiste");

        Vaciar(); await Cuadro(2);
        var a = Dar(ThoughtActionKind.Attack, 90); var b = Dar(ThoughtActionKind.Attack, 200); Dar(ThoughtActionKind.Dodge, 320); await Esperar(1);
        await Tecla(Key.E); await Esperar(.6f); await Foto("e4_antes");
        cursor = interfaz.Layout.Position(b); await Cuadro(2); pulsado = true; await Cuadro(2);
        for (int i = 1; i <= 10; i++) { cursor = Vector2.Lerp(interfaz.Layout.WheelPosition(200), interfaz.Layout.Position(a), i / 10f); await Cuadro(); }
        await Cuadro(3); await Foto("e4_arrastre"); pulsado = false; await Esperar(.7f); await Foto("e4_despues");

        await Foto("e5_antes");
        await Arrastrar(interfaz.Layout.Position(a), interfaz.Layout.Notebook.center); await Esperar(.35f); await Foto("e5_guardando"); await Esperar(1.2f); await Foto("e5_despues");
        await Tecla(Key.E); await Esperar(1); await Foto("e5_cerrado");

        Vaciar(); await Cuadro(2);
        for (int i = 0; i < 6; i++) Dar(new[] { ThoughtActionKind.Attack, ThoughtActionKind.Flower, ThoughtActionKind.Dodge, ThoughtActionKind.Insect, ThoughtActionKind.Jump, ThoughtActionKind.Hum }[i], 90 + i * 60);
        sesion.actions.RequestAttack(1); await Libre(); await Esperar(.3f); await Foto("e3_distracciones_antes");
        while (!sesion.CalmReached) await Cuadro();
        await Esperar(.5f); await Foto("e3_distracciones_disipandose"); await Esperar(1.4f); await Foto("e3_distracciones_despues");

        Vaciar(); await Cuadro(2);
        for (int i = 0; i < 6; i++) Dar(new[] { ThoughtActionKind.Attack, ThoughtActionKind.Jump, ThoughtActionKind.Break, ThoughtActionKind.Dodge, ThoughtActionKind.Run, ThoughtActionKind.Gather }[i], 90 + i * 60);
        await Esperar(1); await Foto("e6_impulso_antes");
        for (int i = 0; i < 3; i++) sesion.Momentum.Reinforce(ThoughtCategory.Combat);
        await Esperar(2); await Foto("e6_impulso_despues");
    }

    static async Task FocusEnJuego()
    {
        var tabla = new StringBuilder("semilla,golpe,tiempo_s,intencion,objetivo_golpeado,dano,focus,hiperfoco,multiplicador_velocidad\n");
        for (int s = 1; s <= 4; s++)
        {
            await Cargar("E6", "focus_juego", s);
            await IrAIsla(6); Callar(true); nivel.arena.enabled = false;
            var rivales = nivel.stages[5].enemies;
            Vector3 centro = nivel.stages[5].collapseArea.center; centro.y = .1f;
            foreach (var r in rivales) { r.maxHealth = 5000; r.RestoreHealth(); }
            await Situar(centro); rivales[0].transform.position = centro + Vector3.left * 2.4f; rivales[1].transform.position = centro + Vector3.right * 2.4f; Physics.SyncTransforms();
            await Cuadro(3); Vaciar(); await Cuadro(2);
            int golpe = 0; float inicio = Time.time; string intencion = "izquierda";
            sesion.actions.GetComponentInChildren<MeleeAttack>().Hit += (rival, dano) => tabla.AppendLine(string.Join(",", s, golpe, N(Time.time - inicio), intencion, rival == rivales[0] ? "izquierda" : "derecha", N(dano), N(nivel.focus.Progress), nivel.focus.IsHyper ? 1 : 0, N(sesion.actions.AttackSpeedMultiplier)));
            for (golpe = 1; golpe <= 14; golpe++)
            {
                if (golpe > 9) intencion = "derecha";
                await Libre(); Mantener(Teclas(intencion == "izquierda" ? Vector3.left : Vector3.right)); await Esperar(.08f); Mantener();
                var ficha = Ficha(ThoughtActionKind.Attack) ?? Dar(ThoughtActionKind.Attack, 90);
                await Cuadro(2); await Usar(ficha); await Libre();
                if (s == 1 && (golpe == 2 || golpe == 7)) await Foto("e6_focus_golpe" + golpe);
                Guardar("E6/focus_juego.csv", tabla.ToString());
            }
        }
        Guardar("E6/focus_juego_eventos.csv", eventos.ToString());
    }

    public static string E3_Lejos() { Lanzar("E3_Lejos", () => CalmaEnJuego(8, "lejos")); return "lanzado"; }
    public static string E3_Cerca() { Lanzar("E3_Cerca", () => CalmaEnJuego(4, "cerca")); return "lanzado"; }
    public static string A3() { Lanzar("A3", Enemigos); return "lanzado"; }
    public static string A2() { Lanzar("A2", CasosLimite); return "lanzado"; }
    public static string E1() { Lanzar("E1", SaturacionEnJuego); return "lanzado"; }
    public static string Figuras() { Lanzar("Figuras", Secuencias); return "lanzado"; }
    public static string E6() { Lanzar("E6", FocusEnJuego); return "lanzado"; }

    static async Task Encadenar(params (string nombre, Func<Task> prueba)[] pruebas)
    {
        foreach (var (nombre, prueba) in pruebas)
        {
            string final = "terminado"; eventos.Clear().Append(CabeceraEventos);
            try { await prueba(); } catch (Exception fallo) { final = "fallo " + fallo; }
            pulsado = false; Mantener();
            Guardar("estado_" + nombre + ".txt", final);
        }
    }

    public static string EnVivo()
    {
        Lanzar("EnVivo", () => Encadenar(("Figuras", Secuencias), ("A2", CasosLimite), ("E1", SaturacionEnJuego), ("E6", FocusEnJuego), ("A3", Enemigos), ("E3_Lejos", () => CalmaEnJuego(8, "lejos")), ("E3_Cerca", () => CalmaEnJuego(4, "cerca")), ("A1_2", () => Recorrido(2))));
        return "lanzado";
    }

    public static string EnVivoFinal()
    {
        Lanzar("EnVivoFinal", () => Encadenar(("Figuras", Secuencias), ("E3_Lejos", () => CalmaEnJuego(8, "lejos")), ("E3_Cerca", () => CalmaEnJuego(4, "cerca")), ("A1_2", () => Recorrido(2))));
        return "lanzado";
    }

    public static string Cierre() { Lanzar("Cierre", CierreDeCampana); return "lanzado"; }
    public static string Arreglos() { Lanzar("Arreglos", Correcciones); return "lanzado"; }
    public static string A1_1() { Lanzar("A1_1", () => Recorrido(1)); return "lanzado"; }
    public static string A1_2() { Lanzar("A1_2", () => Recorrido(2)); return "lanzado"; }
    public static string A1_3() { Lanzar("A1_3", () => Recorrido(3)); return "lanzado"; }
}
