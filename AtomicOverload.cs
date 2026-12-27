using System;
using Pair = Il2Cpp.FilterEntitySet.FilterEntityPair;
using Filters = Il2CppInterop.Runtime.InteropTypes.Arrays.Il2CppReferenceArray<Il2Cpp.FilterEntitySet.FilterEntityPair>;
using HarmonyLib;
using Il2Cpp;
using Il2CppSleepyNodes;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(AtomicOverload.Mod), "Atomic Overload", "1.3.0", "V1_Enigma")]
[assembly: MelonGame("Iron Nest", "Iron Nest Heavy Turret Simulator")]

namespace AtomicOverload;

public sealed class Mod : MelonMod
{
    internal const float Radius = 15f;
    internal static bool FriendlyFire { get; private set; }
    private long visibleUntil;
    private string Status => FriendlyFire
        ? "ATMC friendly fire ON - allies vulnerable"
        : "ATMC friendly fire OFF - allies protected";

    public override void OnInitializeMelon()
    {
        FriendlyFire = false;
        MelonLogger.Msg(Status + " (press O to toggle)");
    }

    public override void OnUpdate()
    {
        if (!Application.isFocused || UnityEngine.InputSystem.Keyboard.current?.oKey?.wasPressedThisFrame != true)
            return;
        FriendlyFire = !FriendlyFire;
        visibleUntil = Environment.TickCount64 + 3000;
        MelonLogger.Msg(Status);
    }

    public override void OnGUI()
    {
        if (Environment.TickCount64 < visibleUntil)
            GUI.Box(new Rect((Screen.width - 340f) / 2f, 32f, 340f, 32f), Status);
    }

    internal static bool Apply(ShellDefinition shell)
    {
        if (shell == null || !string.Equals(shell.ShellId, "ATMC", StringComparison.Ordinal))
            return false;
        float previous = shell.ImpactRadius;
        if (previous != Radius)
        {
            shell.ImpactRadius = Radius;
            MelonLogger.Msg($"[Atomic Overload] ATMC radius {previous} -> {shell.ImpactRadius} km");
        }
        return true;
    }

    public override void OnSceneWasInitialized(int buildIndex, string sceneName)
    {
        // Update already loaded assets for systems that read the radius before impact.
        foreach (var shell in Resources.FindObjectsOfTypeAll<ShellDefinition>())
            Apply(shell);
    }
}

// MelonLoader applies Harmony annotations automatically. This also covers late loads.
[HarmonyPatch(typeof(State_ImpactStart), nameof(State_ImpactStart.StartImpact))]
internal static class OnImpact
{
    // Replace only this impact's filter set, never the original array or unit data.
    internal sealed class Scope
    {
        internal FilterEntitySet Original;
        internal FilterEntitySet Active;
    }

    static FilterEntitySet ExcludeAllies(FilterEntitySet original, FilterEntity.OperationTypes op)
    {
        var old = original?.FilterEntitys;
        int count = old?.Length ?? 0;
        var items = new Filters(count + 1);
        for (int i = 0; i < count; ++i) items[i] = old[i];
        items[count] = new Pair {
            operation = count == 0 ? Pair.Operation.Base : Pair.Operation.And,
            FilterEntity = new FilterEntity {
                FilterEntityType = FilterEntity.FilterEntityTypes.Role,
                Operation = op, RoleValue = EntityRoles.Ally
            }
        };
        return new FilterEntitySet { FilterEntitys = items };
    }

    // Check the game's own role comparison, including combined role flags.
    static FilterEntity.OperationTypes? verified;
    static FilterEntity.OperationTypes Verify(StateNode.NodeExecutionState context)
    {
        if (verified.HasValue) return verified.Value;
        var sample = new MapEntity();
        foreach (var op in new[] { FilterEntity.OperationTypes.NotContains, FilterEntity.OperationTypes.NotEquals })
        {
            var set = ExcludeAllies(null, op);
            bool Pass(EntityRoles role)
            {
                sample.Role = role;
                return set.Resolve(sample, context);
            }
            if (!Pass(EntityRoles.Ally) && !Pass(EntityRoles.Spotter) &&
                !Pass(EntityRoles.AllyGroup1 | EntityRoles.Infantry) &&
                !Pass(EntityRoles.AllyGroup2 | EntityRoles.Tank) &&
                Pass(EntityRoles.Enemy) && Pass(EntityRoles.EnemyGroup1 | EntityRoles.Artillery) &&
                Pass(EntityRoles.Target) && Pass(EntityRoles.None))
            {
                verified = op;
                return op;
            }
        }
        throw new InvalidOperationException("No matching role comparison");
    }

    internal static bool Prefix(State_ImpactStart __instance, StateNode.NodeExecutionState __0, ShellDefinition __1, out Scope __state, ref Il2CppSystem.Collections.Generic.List<MapEntity> __result)
    {
        __state = null;
        try
        {
            if (__1 == null || __1.ShellId != "ATMC") return true;
            Mod.Apply(__1);
            if (__instance.OverrideRadius && __instance.graph == __1.Graph)
            {
                __instance.MinRadius = Mod.Radius;
                __instance.MaxRadius = Mod.Radius;
            }
            if (Mod.FriendlyFire)
            {
                MelonLogger.Msg("[Atomic Overload] ATMC friendly fire ON - using original target rules");
                return true;
            }
            var original = __instance.EntityConditions;
            var op = Verify(__0);
            var active = ExcludeAllies(original, op);
            __state = new Scope { Original = original, Active = active };
            __instance.EntityConditions = active;
            MelonLogger.Msg($"[Atomic Overload] ATMC radius={__1.ImpactRadius}, ally exclusion active ({op})");
            return true;
        }
        catch (Exception ex)
        {
            MelonLogger.Warning($"[Atomic Overload] ATMC impact skipped to protect allies: {ex.Message}");
            __result = new Il2CppSystem.Collections.Generic.List<MapEntity>();
            return false;
        }
    }

    internal static void Finalizer(State_ImpactStart __instance, Scope __state)
    {
        if (__state != null && __instance.EntityConditions?.Pointer == __state.Active.Pointer)
            __instance.EntityConditions = __state.Original;
    }
}


