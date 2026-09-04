using System;
using System.Linq;
using System.Reflection;
using FairEnemyAI;
using HutongGames.PlayMaker.Actions;

internal static class Program
{
    private static int Main()
    {
        try
        {
            RequireMethod(typeof(SpawnObjectFromGlobalPoolDelay), "SpawnObject");
            RequireMethod(typeof(FlingObjectsFromGlobalPoolV3), "DoSpawn");

            RequireField(typeof(FlingObjectsFromGlobalPoolV3), "spawns");
            RequireField(typeof(SpawnObjectFromGlobalPoolOverTime), "timer");
            RequireField(typeof(SpawnObjectFromGlobalPoolOverTimeV2), "timer");
            RequireField(typeof(FlingObjectsFromGlobalPoolTime), "timer");
            RequireField(typeof(FlingObjectsFromGlobalPoolTime), "delayTimer");
            RequireField(typeof(FlingObjectsFromGlobalPoolVelTime), "timer");
            RequireField(typeof(FlingObjectsFromGlobalPoolVelTime), "delayTimer");

            RequireMethod(typeof(DistanceFly), "DoBuzz");
            RequireMethod(typeof(DistanceFlyV2), "DoBuzz");
            RequireMethod(typeof(DistanceFlyV3), "DoBuzz");
            RequireMethod(typeof(DistanceFlyHorizontal), "DoBuzz");
            RequireMethod(typeof(DistanceFlySmooth), "DoChase");

            string[] forbiddenLifecyclePatches =
            {
                "SetDamageHeroPatch",
                "SetDamageHeroAndRecordPatch",
                "SetDamageHeroOnExitPatch",
                "ActivateGameObjectPatch",
                "ActivateGameObjectDelayPatch",
                "ActivateAllChildrenPatch",
                "ActivateAllChildrenV2Patch",
                "SetColliderPatch",
                "ActivateBoxCollider2DPatch",
            };
            Type[] pluginTypes = typeof(Plugin).Assembly.GetTypes();
            foreach (string forbidden in forbiddenLifecyclePatches)
            {
                if (pluginTypes.Any(type => type.Name == forbidden))
                {
                    throw new InvalidOperationException($"Persistent lifecycle patch '{forbidden}' must not return.");
                }
            }

            Console.WriteLine("Current game assembly patch-target contract passed.");
            return 0;
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine(exception);
            return 1;
        }
    }

    private static void RequireMethod(Type type, string name)
    {
        MethodInfo? method = type.GetMethod(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (method == null)
        {
            throw new MissingMethodException(type.FullName, name);
        }
    }

    private static void RequireField(Type type, string name)
    {
        FieldInfo? field = type.GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (field == null)
        {
            throw new MissingFieldException(type.FullName, name);
        }
    }
}
