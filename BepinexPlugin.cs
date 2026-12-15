global using static DreamStartOfTurnMod_TopDeck.BepinexPlugin;

using BepInEx;
using BepInEx.Configuration;
using HarmonyLib;
using LBoL.Base;
using LBoLEntitySideloader.ModConfigs;
using LBoLEntitySideloader.Resource;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;


namespace DreamStartOfTurnMod_TopDeck
{
    /// <summary>
    /// Bepinex Plugin
    /// </summary>
    [BepInPlugin(PInfo.GUID, PInfo.Name, PInfo.version)]
    [BepInDependency(AddWatermark.API.GUID, BepInDependency.DependencyFlags.SoftDependency)]
    [BepInProcess("LBoL.exe")]
    public class BepinexPlugin : BaseUnityPlugin
    {
        /// <summary>
        ///  The Unique mod ID of the mod.
        ///  If defined, this is also the ID used by the Act 1 boss.
        ///  WARNING: It is mandatory to rename it to avoid issues.
        /// </summary>
        public static string modUniqueID = "DreamStartOfTurn_TopDeck";

        private static readonly Harmony harmony = PInfo.harmony;

        internal static BepInEx.Logging.ManualLogSource log;

        internal static EmbeddedSource embeddedSource = new(Assembly.GetExecutingAssembly());

        /// <summary>
        /// Replaces Koishi's theme to Invisible Paranoia instead Heartfelt Impulses
        /// </summary>
        public static ConfigEntry<bool> OverrideKoishiTheme;

        /// <summary>
        /// Toggle Koishi Booster Pack Cards Individually
        /// </summary>
        public static ConfigEntry<bool> ShowDetailedTooltipForCards;

        /// <summary>
        /// Developer debug logging (Also known as Developer Mode)
        /// </summary>
        public static ConfigEntry<bool> EnableDevLogging;


        private void Awake()
        {
            log = Logger;

            // very important. Without this the entry point MonoBehaviour gets destroyed
            DontDestroyOnLoad(gameObject);
            gameObject.hideFlags = HideFlags.HideAndDontSave;

            log.LogInfo("Running Harmony patches for DreamStartOfTurnMod_TopDeck");
            SetupModConfig();

            harmony.PatchAll();
            log.LogInfo("Harmony patches for DreamStartOfTurnMod_TopDeck run");

            if (BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey(AddWatermark.API.GUID))
            {

                WatermarkWrapper.ActivateWatermark();
            }
        }

        private void SetupModConfig()
        {
            // // ! `ConfigDescription`'s `description` is
            // // ! mainly for the .cfg file that Entity Sideloader automatically generates
            // // ! if there is no .yaml provided, it will use these settings below
            // // ! for the in-game mod config menu.
            // // ! just make sure that `ConfigDefinition`'s `section` and `key` arguments match
            // OverrideKoishiTheme = Config.Bind(
            //     new ConfigDefinition("Music", "ChangeKoishiTheme"), true,
            //     new ConfigDescription("Replaces Koishi's theme from `Heartfelt Impulses` to `Invisible Paranoia`.", null)
            // );

            ShowDetailedTooltipForCards = Config.Bind(
                new ConfigDefinition("UI", "ShowDetailedTooltipForCards"), true,
                new ConfigDescription("Toggle Koishi Booster Pack Cards Individually", null,
                    new ConfigurationManagerAttributes
                    {
                        RequiresRestart = true
                    }
                )
            );

            EnableDevLogging = Config.Bind(
                new ConfigDefinition("Debugging", "EnableDevLogging"), false,
                new ConfigDescription("Enable debug logging for troubleshooting", null)
            );

            // ! example standalone button logging
            // ModConfigButtons.Register(PInfo.GUID,
            //     section: "Buttons",
            //     key: "HelloButton",
            //     onClick: () => log.LogInfo("Hello world"),
            //     description: "Prints hello world",
            //     buttonText: "click me!");

            // ! we shouldn't need to init this
            // since sideloader is supposed to do this for us.
            // ModConfigPanelL10n.Init(embeddedSource);

            ModConfigL10n.Register(PInfo.GUID, embeddedSource);
        }

        void OnDestroy()
        {
            if (harmony != null)
            {
                harmony.UnpatchSelf();
            }
        }
    }
}
