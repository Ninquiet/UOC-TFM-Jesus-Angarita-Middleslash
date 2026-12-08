using UnityEngine;

namespace Aberracion.Editor
{
    public static class PrototypeSceneWiring
    {
        public static void Connect(PrototypePlayer player, SessionShortcuts shortcuts, Transform swordPivot, MeleeAttack attack)
        {
            FocusState focus = shortcuts.focus;
            var actions = GetOrAdd<CharacterActionStateMachine>(player.gameObject);
            attack.targetTeam = CombatTeam.Enemy;

            var swing = GetOrAdd<SwordSwingVisual>(swordPivot.gameObject);
            swing.actions = actions;
            swing.pivot = swordPivot;

            var focusAttack = GetOrAdd<FocusAttackLink>(focus.gameObject);
            focusAttack.attack = attack;
            focusAttack.focus = focus;
            shortcuts.telemetry.attack = attack;

            var session = shortcuts.gameObject;
            shortcuts.corridor = GetOrAdd<FocusCorridor>(session);
            shortcuts.corridor.focus = focus;
            shortcuts.corridor.viewCamera = player.viewCamera;

            shortcuts.combatAudio = GetOrAdd<CombatAudio>(session);
            shortcuts.combatAudio.attack = attack;
            shortcuts.combatAudio.focus = focus;
            session.GetComponent<AudioSource>().playOnAwake = false;

            var hud = GetOrAdd<PrototypeHud>(session);
            hud.focus = focus;

            foreach (var enemy in shortcuts.enemies)
            {
                enemy.team = CombatTeam.Enemy;
                if (enemy.TryGetComponent(out StoneRunner runner))
                    runner.player = actions;
                var hitVisual = GetOrAdd<TargetHitVisual>(enemy.gameObject);
                hitVisual.actor = enemy;
                hitVisual.body = enemy.GetComponentInChildren<Renderer>();
                hitVisual.focus = focus;
                hitVisual.pulseScale = !runner;

                var numbers = GetOrAdd<FloatingDamageNumbers>(enemy.gameObject);
                numbers.actor = enemy;
                numbers.viewCamera = player.viewCamera;
            }
        }

        static T GetOrAdd<T>(GameObject owner) where T : Component
        {
            return owner.TryGetComponent(out T existing) ? existing : owner.AddComponent<T>();
        }
    }
}



