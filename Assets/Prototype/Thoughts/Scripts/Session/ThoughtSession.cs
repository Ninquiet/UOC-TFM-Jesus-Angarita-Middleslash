using System;
using System.Collections.Generic;
using UnityEngine;

namespace Aberracion.Thoughts
{
    [DefaultExecutionOrder(-60)]
    public sealed class ThoughtSession : MonoBehaviour
    {
        public ThoughtSettings settings;
        public ThoughtActionDefinition[] startingActions;
        public ThoughtGrowth growth;
        public PrototypePlayer input;
        public CharacterActionStateMachine actions;
        public Calm calm;
        public FocusState focus;
        public DamageableActor actor;
        public StageProgression progression;
        public ThoughtActionExecutor executor;
        public SessionTelemetry telemetry;
        public ThoughtInventory Inventory { get; private set; }
        public ThoughtMomentum Momentum { get; private set; }
        public List<ThoughtTarget> Targets { get; } = new List<ThoughtTarget>();
        public ThoughtEnergy Energy { get; private set; }
        public string Message { get; private set; }
        public float MessageUntil { get; private set; }
        public bool Meditating { get; private set; }
        public bool Guided { get; set; }
        int checkpointEnergy;
        public event Action Reset;
        public event Action MeditationStarting;
        public event Action<Vector3, int, int> EnergyReleased;
        public event Action<ThoughtToken> Used;
        public event Action<ThoughtToken, int> Unleashed;
        public event Action Distilled;
        public bool Blocked => !actor.IsAlive || !input.AcceptInput || (progression && progression.IsTransitioning);
        public bool CanOrganize => !Blocked;
        public bool CalmReached => !Blocked && actions.CanUseFreeAction && calm.Available &&
            calm.IsCharging && calm.ChargeProgress >= settings.organizationThreshold;
        void Awake()
        {
            Energy = new ThoughtEnergy(growth, settings.initialEnergy);
            Momentum = new ThoughtMomentum(settings);
            Inventory = new ThoughtInventory(settings, growth, Energy, Momentum);
            checkpointEnergy = settings.initialEnergy;
            Inventory.Recorded += Record;
        }
        void OnEnable()
        {
            input.ExternalActionsOnly = true;
            actor.Restored += ResetSession;
        }
        void Start() => ResetSession();
        void OnDisable()
        {
            input.ExternalActionsOnly = false;
            actor.Restored -= ResetSession;
        }
        void OnDestroy() { if (Inventory != null) Inventory.Recorded -= Record; }
        void Update()
        {
            if (Blocked) return;
            if (CalmReached && Inventory.Dissolve(ThoughtCategory.Distraction))
            {
                Notify("La calma disipa las distracciones");
                Distilled?.Invoke();
            }
            Inventory.Tick(Time.deltaTime, Meditating);
            if (!Meditating) Momentum.Tick(Time.deltaTime);
        }
        public void ResetSession()
        {
            if (Inventory == null) return;
            Inventory.ClearOutsideNotebook();
            Momentum.Clear();
            Energy.Reset(Mathf.Min(Energy.Current, checkpointEnergy));
            for (int i = 0; i < startingActions.Length; i++)
            {
                float angle = 90 + i * 360f / Mathf.Max(1, startingActions.Length);
                var token = Inventory.Spawn(startingActions[i], Vector2.zero, angle);
                if (token != null) Inventory.Insert(token, angle);
            }
            Reset?.Invoke();
            Notify("Mantén clic, elige una dirección y suelta");
        }
        public void MarkCheckpoint() => checkpointEnergy = Mathf.Max(settings.initialEnergy, Energy.Current);
        public void BeginMeditation()
        {
            MeditationStarting?.Invoke();
            Meditating = true;
        }
        public void EndMeditation() => Meditating = false;
        public void ReleaseEnergy(int amount, Vector3 origin, string reason)
        {
            if (amount <= 0) return;
            int stored = Energy.Grant(amount);
            EnergyReleased?.Invoke(origin, amount, stored);
            Notify(reason + (stored > 0 ? "  +" + stored + " energía" : "  ·  Energía al máximo"));
        }
        public bool Execute(ThoughtToken token, int hits = 1)
        {
            if (Blocked || token == null || token.Location != ThoughtLocation.Wheel) return false;
            if (!executor.TryExecute(token.Definition.action, hits)) { Notify(executor.Refusal(token.Definition)); return false; }
            for (int i = 0; i < hits; i++)
            {
                Inventory.Use(token);
                Momentum.Reinforce(token.Definition.category);
            }
            Used?.Invoke(token);
            Unleashed?.Invoke(token, hits);
            if (token.Definition.category <= ThoughtCategory.Movement) Notify(token.Definition.label + (hits > 1 ? "  ·  " + hits + " golpes" : ""));
            return true;
        }
        public void Notify(string message)
        {
            Message = message;
            MessageUntil = Time.unscaledTime + 2.4f;
        }
        void Record(ThoughtToken token, string kind) =>
            telemetry?.Record(kind, token.Id.ToString(), token.Definition.action + ":rango=" + token.Rank);
    }
}
