using HarmonyLib;

namespace DungreedGoldBoon
{
    internal static class PlayerUseMoneyPatch
    {
        [HarmonyPatch(typeof(Player), nameof(Player.UseMoney))]
        [HarmonyPrefix]
        private static bool Prefix(Player __instance, int m, ref bool __result)
        {
            // Keep unusual zero/negative calls on the original path.
            if (m <= 0)
            {
                return true;
            }

            if (!__instance.HasMoney(m))
            {
                __result = false;
                return false;
            }

            __instance.money = AddClamped(__instance.money, m);
            __instance.lastMoney = __instance.money;

            if (StageManager.Instance != null)
            {
                StageManager.Instance.acquiredGold =
                    AddClamped(StageManager.Instance.acquiredGold, m);
            }

            __result = true;
            return false;
        }

        internal static int AddClamped(int value, int increase)
        {
            long result = (long)value + increase;
            return result > int.MaxValue ? int.MaxValue : (int)result;
        }
    }
}

