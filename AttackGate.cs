using HutongGames.PlayMaker;
using UnityEngine;

namespace FairEnemyAI;

internal static class AttackGate
{
    internal static bool AllowOrFinish(FsmStateAction action, string commitKind)
    {
        if (!ShouldBlock(action, commitKind))
        {
            return true;
        }

        action.Finish();
        return false;
    }

    internal static bool ShouldBlock(FsmStateAction action, string commitKind)
    {
        if (!Plugin.AttackGuardEnabled.Value || !EnemyVisibility.TryGetEnemy(action, out HealthManager enemy))
        {
            return false;
        }

        if (EnemyVisibility.IsCompleteBodyInsideCamera(enemy))
        {
            return false;
        }

        if (Plugin.LogBlockedAttacks.Value)
        {
            string stateName = action.State != null ? action.State.Name : "<no state>";
            Plugin.Log.LogDebug($"Blocked {commitKind}: enemy='{enemy.name}', fsm='{action.Fsm?.Name}', state='{stateName}', action='{action.GetType().Name}'.");
        }

        return true;
    }

    internal static bool ShouldBlock(GameObject? source, string commitKind)
    {
        if (!Plugin.AttackGuardEnabled.Value || !EnemyVisibility.TryGetEnemy(source, out HealthManager enemy))
        {
            return false;
        }

        if (EnemyVisibility.IsCompleteBodyInsideCamera(enemy))
        {
            return false;
        }

        if (Plugin.LogBlockedAttacks.Value)
        {
            Plugin.Log.LogDebug($"Blocked {commitKind}: enemy='{enemy.name}', source='{source?.name}'.");
        }

        return true;
    }

    internal static bool HasHostilePayload(GameObject? value)
    {
        if (value == null)
        {
            return false;
        }

        return value.GetComponentInChildren<DamageHero>(includeInactive: true) != null;
    }

    internal static bool HasHostilePayload(FsmArray values)
    {
        if (values?.Values == null)
        {
            return false;
        }

        foreach (object value in values.Values)
        {
            if (value is GameObject gameObject && HasHostilePayload(gameObject))
            {
                return true;
            }
        }

        return false;
    }

    internal static bool TargetContainsDamage(GameObject? target)
    {
        if (target == null)
        {
            return false;
        }

        return target.GetComponent<DamageHero>() != null ||
               target.GetComponentInChildren<DamageHero>(includeInactive: true) != null;
    }
}
