using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using Game.Nights;
using Game.Player;
using HarmonyLib;

namespace LucidCarsSurviveAt6AM.Patches;

[HarmonyPatch(typeof(NightManager), nameof(NightManager.ForceRemainingDreamersOut))]
internal static class NightManager_ForceRemainingDreamersOut
{
    private static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions
    )
    {
        return new CodeMatcher(instructions)
            .MatchForward(true, new CodeMatch(OpCodes.Ldftn))
            .SetInstruction(
                new CodeInstruction(
                    OpCodes.Ldftn,
                    AccessTools.Method(
                        typeof(NightManager_ForceRemainingDreamersOut),
                        nameof(ForEachPlayerReplacement)
                    )
                )
            )
            .InstructionEnumeration();
    }

    private static void ForEachPlayerReplacement(NightManager __instance, PlayerManager player)
    {
        if (player.SleepManager.IsDreaming)
        {
#if DEBUG
            try
            {
                LucidCarsSurviveAt6AM.Logger.LogInfo(
                    $"Player {player.PlayerName.DisplayName} saved from death :3"
                );
            }
            catch (Exception e)
            {
                LucidCarsSurviveAt6AM.Logger.LogError(e);
            }
#endif
            player.SleepManager.LeaveDream(DreamExitReason.Escaped);
        }
    }
}
