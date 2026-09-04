using System.Runtime.CompilerServices;
using HarmonyLib;
using HutongGames.PlayMaker;
using HutongGames.PlayMaker.Actions;
using UnityEngine;

namespace FairEnemyAI;

internal static class RetreatDelayRuntime
{
    private static readonly ConditionalWeakTable<FsmStateAction, RetreatDelayState> States = new();

    internal static VelocityRestoreState Begin(
        FsmStateAction action,
        FsmOwnerDefault controlledObject,
        FsmGameObject target,
        float retreatDistance,
        bool restoreY)
    {
        if (!Plugin.RetreatDelayEnabled.Value)
        {
            return default;
        }

        GameObject self = action.Fsm.GetOwnerDefaultTarget(controlledObject);
        GameObject? targetObject = target?.Value;
        if (self == null || targetObject == null)
        {
            return default;
        }

        Vector2 delta = self.transform.position - targetObject.transform.position;
        RetreatDelayState delayState = States.GetValue(action, _ => new RetreatDelayState());
        bool suppress = RetreatDelayPolicy.ShouldSuppressRetreat(
            delayState,
            delta.sqrMagnitude,
            retreatDistance,
            Time.time,
            Plugin.RetreatActivationDelay.Value,
            Plugin.RetreatResetHysteresis.Value);
        if (!suppress)
        {
            return default;
        }

        Rigidbody2D body = self.GetComponent<Rigidbody2D>();
        return body != null ? new VelocityRestoreState(body, restoreX: true, restoreY) : default;
    }
}

internal readonly struct VelocityRestoreState
{
    private readonly Rigidbody2D? body;
    private readonly Vector2 velocity;
    private readonly bool restoreX;
    private readonly bool restoreY;

    internal VelocityRestoreState(Rigidbody2D body, bool restoreX, bool restoreY)
    {
        this.body = body;
        velocity = body.linearVelocity;
        this.restoreX = restoreX;
        this.restoreY = restoreY;
    }

    internal void Restore()
    {
        if (body == null)
        {
            return;
        }

        Vector2 current = body.linearVelocity;
        if (restoreX)
        {
            current.x = velocity.x;
        }
        if (restoreY)
        {
            current.y = velocity.y;
        }
        body.linearVelocity = current;
    }
}

[HarmonyPatch(typeof(DistanceFly), "DoBuzz")]
internal static class DistanceFlyRetreatDelayPatch
{
    private static void Prefix(DistanceFly __instance, out VelocityRestoreState __state)
    {
        bool restoreY = !__instance.targetsHeight && __instance.minAboveHero.IsNone;
        __state = RetreatDelayRuntime.Begin(
            __instance,
            __instance.gameObject,
            __instance.target,
            __instance.distance.Value,
            restoreY);
    }

    private static void Postfix(VelocityRestoreState __state)
    {
        __state.Restore();
    }
}

[HarmonyPatch(typeof(DistanceFlyV2), "DoBuzz")]
internal static class DistanceFlyV2RetreatDelayPatch
{
    private static void Prefix(DistanceFlyV2 __instance, out VelocityRestoreState __state)
    {
        __state = RetreatDelayRuntime.Begin(
            __instance,
            __instance.gameObject,
            __instance.target,
            __instance.distance.Value,
            restoreY: !__instance.targetsHeight);
    }

    private static void Postfix(VelocityRestoreState __state)
    {
        __state.Restore();
    }
}

[HarmonyPatch(typeof(DistanceFlyV3), "DoBuzz")]
internal static class DistanceFlyV3RetreatDelayPatch
{
    private static void Prefix(DistanceFlyV3 __instance, out VelocityRestoreState __state)
    {
        __state = RetreatDelayRuntime.Begin(
            __instance,
            __instance.gameObject,
            __instance.target,
            __instance.distance.Value,
            restoreY: !__instance.targetsHeight);
    }

    private static void Postfix(VelocityRestoreState __state)
    {
        __state.Restore();
    }
}

[HarmonyPatch(typeof(DistanceFlyHorizontal), "DoBuzz")]
internal static class DistanceFlyHorizontalRetreatDelayPatch
{
    private static void Prefix(DistanceFlyHorizontal __instance, out VelocityRestoreState __state)
    {
        __state = RetreatDelayRuntime.Begin(
            __instance,
            __instance.gameObject,
            __instance.target,
            __instance.distance.Value,
            restoreY: false);
    }

    private static void Postfix(VelocityRestoreState __state)
    {
        __state.Restore();
    }
}

[HarmonyPatch(typeof(DistanceFlySmooth), "DoChase")]
internal static class DistanceFlySmoothRetreatDelayPatch
{
    private static void Prefix(DistanceFlySmooth __instance, out VelocityRestoreState __state)
    {
        float retreatDistance = Mathf.Max(0f, __instance.distance.Value - __instance.targetRadius.Value);
        __state = RetreatDelayRuntime.Begin(
            __instance,
            __instance.gameObject,
            __instance.target,
            retreatDistance,
            restoreY: true);
    }

    private static void Postfix(VelocityRestoreState __state)
    {
        __state.Restore();
    }
}
