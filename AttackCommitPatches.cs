using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace FairEnemyAI;

[HarmonyPatch]
internal static class DirectDamagePatch
{
    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(DamageHeroDirectly), nameof(DamageHeroDirectly.OnEnter));
        yield return AccessTools.Method(typeof(DamageHeroDirectlyV2), nameof(DamageHeroDirectlyV2.OnEnter));
    }

    private static bool Prefix(FsmStateAction __instance)
    {
        return IsWebGrabRelease(__instance) || AttackGate.AllowOrFinish(__instance, "direct damage");
    }

    // The web has already caught Hornet. This hit releases control or starts death.
    internal static bool IsWebGrabRelease(FsmStateAction action) =>
        action is DamageHeroDirectly && action.State?.Name == "Slash End" &&
        action.Fsm.Name == "Attack Control" && action.Fsm.Variables.FindFsmBool("Hornet Caught") != null;
}

[HarmonyPatch]
internal static class SpawnProjectilePatch
{
    private static IEnumerable<MethodBase> TargetMethods()
    {
        yield return AccessTools.Method(typeof(SpawnProjectile), nameof(SpawnProjectile.OnEnter));
        yield return AccessTools.Method(typeof(SpawnProjectileV2), nameof(SpawnProjectileV2.OnEnter));
    }

    private static bool Prefix(FsmStateAction __instance)
    {
        return AttackGate.AllowOrFinish(__instance, "projectile spawn");
    }
}

[HarmonyPatch(typeof(SpawnObjectFromGlobalPool), nameof(SpawnObjectFromGlobalPool.OnEnter))]
internal static class SpawnObjectFromGlobalPoolPatch
{
    private static bool Prefix(SpawnObjectFromGlobalPool __instance)
    {
        return !AttackGate.HasHostilePayload(__instance.gameObject?.Value) ||
               AttackGate.AllowOrFinish(__instance, "hostile pooled spawn");
    }
}

[HarmonyPatch(typeof(SpawnObjectFromGlobalPoolV2), nameof(SpawnObjectFromGlobalPoolV2.OnEnter))]
internal static class SpawnObjectFromGlobalPoolV2Patch
{
    private static bool Prefix(SpawnObjectFromGlobalPoolV2 __instance)
    {
        return !AttackGate.HasHostilePayload(__instance.gameObject?.Value) ||
               AttackGate.AllowOrFinish(__instance, "hostile pooled spawn");
    }
}

[HarmonyPatch(typeof(SpawnObjectFromGlobalPoolDelay), "SpawnObject")]
internal static class SpawnObjectFromGlobalPoolDelayPatch
{
    private static bool Prefix(SpawnObjectFromGlobalPoolDelay __instance)
    {
        return !AttackGate.HasHostilePayload(__instance.gameObject?.Value) ||
               AttackGate.AllowOrFinish(__instance, "delayed hostile spawn");
    }
}

[HarmonyPatch(typeof(FlingObjectsFromGlobalPool), nameof(FlingObjectsFromGlobalPool.OnEnter))]
internal static class FlingObjectsFromGlobalPoolPatch
{
    private static bool Prefix(FlingObjectsFromGlobalPool __instance)
    {
        return !AttackGate.HasHostilePayload(__instance.gameObject?.Value) ||
               AttackGate.AllowOrFinish(__instance, "hostile fling");
    }
}

[HarmonyPatch(typeof(FlingObjectsFromGlobalPoolV2), nameof(FlingObjectsFromGlobalPoolV2.OnEnter))]
internal static class FlingObjectsFromGlobalPoolV2Patch
{
    private static bool Prefix(FlingObjectsFromGlobalPoolV2 __instance)
    {
        return !AttackGate.HasHostilePayload(__instance.GameObjects) ||
               AttackGate.AllowOrFinish(__instance, "hostile fling");
    }
}

[HarmonyPatch(typeof(FlingObjectsFromGlobalPoolV3), "DoSpawn")]
internal static class FlingObjectsFromGlobalPoolV3Patch
{
    private static readonly AccessTools.FieldRef<FlingObjectsFromGlobalPoolV3, int> Spawns =
        AccessTools.FieldRefAccess<FlingObjectsFromGlobalPoolV3, int>("spawns");

    private static bool Prefix(FlingObjectsFromGlobalPoolV3 __instance)
    {
        if (!AttackGate.HasHostilePayload(__instance.GameObjects) ||
            !AttackGate.ShouldBlock(__instance, "staggered hostile fling"))
        {
            return true;
        }

        Spawns(__instance) = 0;
        return false;
    }
}

[HarmonyPatch(typeof(FlingObjectsFromGlobalPoolVel), nameof(FlingObjectsFromGlobalPoolVel.OnEnter))]
internal static class FlingObjectsFromGlobalPoolVelPatch
{
    private static bool Prefix(FlingObjectsFromGlobalPoolVel __instance)
    {
        return !AttackGate.HasHostilePayload(__instance.gameObject?.Value) ||
               AttackGate.AllowOrFinish(__instance, "hostile velocity fling");
    }
}

[HarmonyPatch(typeof(SpawnObjectFromGlobalPoolOverTime), nameof(SpawnObjectFromGlobalPoolOverTime.OnUpdate))]
internal static class SpawnObjectFromGlobalPoolOverTimePatch
{
    private static readonly AccessTools.FieldRef<SpawnObjectFromGlobalPoolOverTime, float> Timer =
        AccessTools.FieldRefAccess<SpawnObjectFromGlobalPoolOverTime, float>("timer");

    private static bool Prefix(SpawnObjectFromGlobalPoolOverTime __instance)
    {
        if (Timer(__instance) + Time.deltaTime < __instance.frequency.Value ||
            !AttackGate.HasHostilePayload(__instance.gameObject?.Value) ||
            !AttackGate.ShouldBlock(__instance, "periodic hostile spawn"))
        {
            return true;
        }

        Timer(__instance) = 0f;
        return false;
    }
}

[HarmonyPatch(typeof(SpawnObjectFromGlobalPoolOverTimeV2), nameof(SpawnObjectFromGlobalPoolOverTimeV2.OnUpdate))]
internal static class SpawnObjectFromGlobalPoolOverTimeV2Patch
{
    private static readonly AccessTools.FieldRef<SpawnObjectFromGlobalPoolOverTimeV2, float> Timer =
        AccessTools.FieldRefAccess<SpawnObjectFromGlobalPoolOverTimeV2, float>("timer");

    private static bool Prefix(SpawnObjectFromGlobalPoolOverTimeV2 __instance)
    {
        if (Timer(__instance) + Time.deltaTime < __instance.frequency.Value ||
            !AttackGate.HasHostilePayload(__instance.gameObject?.Value) ||
            !AttackGate.ShouldBlock(__instance, "periodic hostile spawn"))
        {
            return true;
        }

        Timer(__instance) = 0f;
        return false;
    }
}

[HarmonyPatch(typeof(FlingObjectsFromGlobalPoolTime), nameof(FlingObjectsFromGlobalPoolTime.OnUpdate))]
internal static class FlingObjectsFromGlobalPoolTimePatch
{
    private static readonly AccessTools.FieldRef<FlingObjectsFromGlobalPoolTime, float> Timer =
        AccessTools.FieldRefAccess<FlingObjectsFromGlobalPoolTime, float>("timer");
    private static readonly AccessTools.FieldRef<FlingObjectsFromGlobalPoolTime, float> DelayTimer =
        AccessTools.FieldRefAccess<FlingObjectsFromGlobalPoolTime, float>("delayTimer");

    private static bool Prefix(FlingObjectsFromGlobalPoolTime __instance)
    {
        if (DelayTimer(__instance) > 0f ||
            Timer(__instance) + Time.deltaTime < __instance.frequency.Value ||
            !AttackGate.HasHostilePayload(__instance.gameObject?.Value) ||
            !AttackGate.ShouldBlock(__instance, "periodic hostile fling"))
        {
            return true;
        }

        Timer(__instance) = 0f;
        return false;
    }
}

[HarmonyPatch(typeof(FlingObjectsFromGlobalPoolVelTime), nameof(FlingObjectsFromGlobalPoolVelTime.OnUpdate))]
internal static class FlingObjectsFromGlobalPoolVelTimePatch
{
    private static readonly AccessTools.FieldRef<FlingObjectsFromGlobalPoolVelTime, float> Timer =
        AccessTools.FieldRefAccess<FlingObjectsFromGlobalPoolVelTime, float>("timer");
    private static readonly AccessTools.FieldRef<FlingObjectsFromGlobalPoolVelTime, float> DelayTimer =
        AccessTools.FieldRefAccess<FlingObjectsFromGlobalPoolVelTime, float>("delayTimer");

    private static bool Prefix(FlingObjectsFromGlobalPoolVelTime __instance)
    {
        if (DelayTimer(__instance) > 0f ||
            Timer(__instance) + Time.deltaTime < __instance.frequency.Value ||
            !AttackGate.HasHostilePayload(__instance.gameObject?.Value) ||
            !AttackGate.ShouldBlock(__instance, "periodic hostile velocity fling"))
        {
            return true;
        }

        Timer(__instance) = 0f;
        return false;
    }
}

[HarmonyPatch(typeof(HeroController), nameof(HeroController.TakeDamage))]
internal static class HeroControllerTakeDamagePatch
{
    private static bool Prefix(GameObject go)
    {
        if (FsmExecutionStack.ExecutingAction is DamageHeroDirectly direct &&
            DirectDamagePatch.IsWebGrabRelease(direct) && go == direct.Fsm.GetOwnerDefaultTarget(direct.damager))
            return true;
        return !AttackGate.ShouldBlock(go, "enemy contact damage");
    }
}
