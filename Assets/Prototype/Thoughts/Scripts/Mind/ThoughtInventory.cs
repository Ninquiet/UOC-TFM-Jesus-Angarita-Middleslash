using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aberracion.Thoughts
{
    public sealed class ThoughtInventory
    {
        readonly ThoughtSettings settings;
        readonly ThoughtGrowth growth;
        readonly ThoughtTransit transit;
        readonly ThoughtFusion fusion;
        readonly List<ThoughtToken> tokens = new List<ThoughtToken>();
        int nextId;
        public IReadOnlyList<ThoughtToken> Tokens { get; }
        public ThoughtWheel Wheel { get; }
        public ThoughtEnergy Energy { get; }
        public event Action<ThoughtToken, string> Recorded;
        public event Action<ThoughtToken, ThoughtToken, bool> Clashed;
        public event Action<ThoughtToken> Combined;
        public event Action<ThoughtToken> Stored;
        public ThoughtInventory(ThoughtSettings configuration, ThoughtGrowth capacities, ThoughtEnergy energy, ThoughtMomentum families)
        {
            growth = capacities;
            settings = configuration;
            Energy = energy;
            Tokens = tokens.AsReadOnly();
            Wheel = new ThoughtWheel(configuration, families, tokens);
            transit = new ThoughtTransit(configuration, families, Wheel);
            fusion = new ThoughtFusion(capacities);
        }
        public int Count(ThoughtLocation location)
        {
            int count = 0;
            foreach (var token in tokens) if (token.Location == location) count++;
            return count;
        }
        public int Count(ThoughtActionDefinition definition)
        {
            int count = 0;
            foreach (var token in tokens) if (token.Definition == definition && token.Location != ThoughtLocation.Gone) count++;
            return count;
        }
        public ThoughtToken Spawn(ThoughtActionDefinition definition, Vector2 edge, float angle)
        {
            if (!definition || Count(ThoughtLocation.Traveling) + Count(ThoughtLocation.Floating) >= settings.floatingCapacity) return null;
            var token = new ThoughtToken(++nextId, definition, edge, angle) { Location = ThoughtLocation.Traveling };
            tokens.Add(token);
            Recorded?.Invoke(token, "pensamiento_generado");
            return token;
        }
        public void Tick(float delta, bool preserving)
        {
            delta = Mathf.Max(0, delta);
            foreach (var token in tokens)
            {
                if (token.Location == ThoughtLocation.Notebook || token.Location == ThoughtLocation.Gone) continue;
                if (token.Location == ThoughtLocation.Traveling)
                {
                    if (transit.Fly(token, delta)) Insert(token, token.Angle);
                    continue;
                }
                if (token.Kicked)
                {
                    token.KickFlight = Mathf.Min(1, token.KickFlight + delta / settings.kickDuration);
                    if (token.KickFlight >= 1) Discard(token);
                    continue;
                }
                token.Settle(delta / Mathf.Max(.05f, token.Expelled ? settings.expulsionDuration : settings.settleDuration));
                if (token.Fading)
                {
                    if (token.Held) continue;
                    token.LooseAge += delta;
                    if (token.LooseAge >= token.LooseDuration(settings)) Discard(token);
                    continue;
                }
                if (preserving)
                {
                    if (token.Drifting) Drift(token, delta);
                    continue;
                }
                int rank = token.Rank;
                token.Wear(delta);
                if (rank != token.Rank) Recorded?.Invoke(token, "accion_rango_descendido");
                if (token.Location == ThoughtLocation.Gone) { Recorded?.Invoke(token, "pensamiento_expirado"); continue; }
                if (token.Drifting) Drift(token, delta);
            }
            tokens.RemoveAll(token => token.Location == ThoughtLocation.Gone);
        }
        void Drift(ThoughtToken token, float delta)
        {
            if (transit.Drift(token, delta)) Insert(token, token.Angle);
        }
        public ThoughtToken SpawnFromWorld(ThoughtActionDefinition definition, Vector3 origin, float angle)
        {
            var token = Spawn(definition, Vector2.zero, angle);
            if (token != null) { token.SourcePosition = origin; token.HasWorldSource = true; }
            return token;
        }
        bool Owns(ThoughtToken token) => token != null && tokens.Contains(token) && token.Location != ThoughtLocation.Gone;
        public bool Insert(ThoughtToken token, float angle, bool prevails = false)
        {
            if (!Owns(token) || token.Location == ThoughtLocation.Notebook) return false;
            bool wasWheel = token.Location == ThoughtLocation.Wheel;
            bool fromSpirit = token.Location == ThoughtLocation.Traveling;
            token.Location = ThoughtLocation.Floating;
            if (!wasWheel && Wheel.IsFull)
            {
                var rival = transit.RivalOf(token, angle);
                bool resisted = !prevails && Wheel.Withstands(rival);
                Recorded?.Invoke(rival, "accion_presionada");
                Clashed?.Invoke(token, rival, !resisted);
                angle = rival.Angle;
                Expel(resisted ? token : rival, angle);
                if (resisted) return false;
            }
            token.Angle = Wheel.FindAngle(angle);
            token.Location = ThoughtLocation.Wheel;
            token.Remain(false);
            token.BeginSettling(angle, fromSpirit);
            Recorded?.Invoke(token, "accion_insertada");
            return true;
        }
        void Expel(ThoughtToken token, float angle)
        {
            Float(token, angle, 1, true);
            token.Expelled = true;
            token.BeginSettling(angle, false);
        }
        public bool Float(ThoughtToken token, float angle, float distance, bool fading)
        {
            if (!Owns(token) || token.Location == ThoughtLocation.Notebook) return false;
            bool displaced = token.Location == ThoughtLocation.Wheel;
            token.Location = ThoughtLocation.Floating;
            token.Angle = Mathf.Repeat(angle, 360);
            token.Distance = distance;
            token.Contender = null;
            token.Remain(fading);
            Recorded?.Invoke(token, displaced ? "accion_desplazada" : "pensamiento_fuera");
            return true;
        }
        public bool Dissolve(ThoughtCategory family)
        {
            bool dissolved = false;
            foreach (var token in tokens)
            {
                if (token.Definition.category != family || token.Held || (token.Location != ThoughtLocation.Wheel && !token.Drifting)) continue;
                Float(token, token.Angle, token.Drifting ? token.Distance : 1, true);
                token.Dissolving = true;
                dissolved = true;
            }
            return dissolved;
        }
        public bool Store(ThoughtToken token)
        {
            if (!Owns(token) || token.Location == ThoughtLocation.Notebook || token.Location == ThoughtLocation.Traveling ||
                Count(ThoughtLocation.Notebook) >= growth.notebookCapacity || !Energy.TrySpend(settings.storageCost)) return false;
            token.Location = ThoughtLocation.Notebook;
            token.Remain(false);
            Recorded?.Invoke(token, "cuaderno_guardado");
            Stored?.Invoke(token);
            return true;
        }
        public bool Retrieve(ThoughtToken token, float angle, float distance, bool inWheel, bool fading)
        {
            if (!Owns(token) || token.Location != ThoughtLocation.Notebook) return false;
            token.RestoreDuration();
            token.Location = ThoughtLocation.Floating;
            token.Pressure = 0;
            token.Organized = true;
            Float(token, angle, distance, fading);
            if (inWheel) Insert(token, angle, true);
            Recorded?.Invoke(token, "cuaderno_recuperado");
            return true;
        }
        public bool Place(ThoughtToken token, float angle, float distance, bool inWheel, bool fading)
        {
            if (!Owns(token)) return false;
            if (token.Location == ThoughtLocation.Notebook) return Retrieve(token, angle, distance, inWheel, fading);
            token.Organized = true;
            return inWheel ? Insert(token, angle) : Float(token, angle, distance, fading);
        }
        public int CombinationLimit(ThoughtActionDefinition definition) =>
            fusion.Limit(definition);
        public bool Kick(ThoughtToken token, Vector2 origin)
        {
            if (!Owns(token) || token.Kicked || token.Location == ThoughtLocation.Traveling) return false;
            token.Location = ThoughtLocation.Floating;
            token.Contender = null;
            token.Remain(true);
            token.Launch(origin);
            Recorded?.Invoke(token, "accion_pateada");
            return true;
        }
        public ThoughtMerge Evaluate(ThoughtToken target, ThoughtToken source) =>
            Owns(target) && Owns(source) ? fusion.Evaluate(target, source) : ThoughtMerge.Incompatible;
        public bool Merge(ThoughtToken target, ThoughtToken source)
        {
            if (Evaluate(target, source) != ThoughtMerge.Allowed) return false;
            fusion.Combine(target, source);
            Recorded?.Invoke(target, "acciones_combinadas");
            Combined?.Invoke(target);
            return true;
        }
        public bool Use(ThoughtToken token)
        {
            if (!Owns(token) || token.Location != ThoughtLocation.Wheel) return false;
            token.ConsumeUse();
            Recorded?.Invoke(token, "accion_utilizada");
            if (token.Location == ThoughtLocation.Gone) Recorded?.Invoke(token, "accion_rota");
            return true;
        }
        public bool Discard(ThoughtToken token)
        {
            if (!Owns(token) || token.Location == ThoughtLocation.Notebook) return false;
            token.Location = ThoughtLocation.Gone;
            Recorded?.Invoke(token, "pensamiento_retirado");
            return true;
        }
        public void ClearOutsideNotebook() => tokens.RemoveAll(token => token.Location != ThoughtLocation.Notebook);
    }
}
