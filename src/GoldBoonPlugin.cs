using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace DungreedGoldBoon
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public sealed class GoldBoonPlugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.github.123412-nertz.dungreed.goldboon";
        public const string PluginName = "Dungreed Gold Boon";
        public const string PluginVersion = "1.0.0";

        private Harmony harmony;

        private void Awake()
        {
            harmony = new Harmony(PluginGuid);
            harmony.PatchAll(typeof(PlayerUseMoneyPatch));
            Logger.LogInfo("Gold Boon enabled: successful purchases now increase gold.");
        }

        private void OnDestroy()
        {
            harmony?.UnpatchSelf();
        }
    }
}

