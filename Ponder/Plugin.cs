using System;
using MelonLoader;
using Ponder.Runtime;
using StellarWorks.API;
using StellarWorks.Gameplay;
using UnityEngine;

[assembly: MelonInfo(typeof(Ponder.Plugin), "Ponder", "2.0.0", "StriderDev")]
[assembly: MelonGame("CuriousOwlGames", "StellarDrive")]
[assembly: MelonAdditionalDependencies("StellarWorks")]
namespace Ponder
{
    public sealed class Plugin : MelonMod
    {
        private static ModContext _mod;
        private bool _ready;
        internal static bool WorldReady => _mod?.World.Current?.State == WorldState.Loaded;
        public override void OnInitializeMelon()
        {
            PonderRegistry.MainThread();
            PonderRegistry.Create("ponder", typeof(Plugin).Assembly);
            try
            {
                _mod = StellarWorksApi.RegisterMod("ponder");
                BuildMenuHooks.Install(HarmonyInstance);
                Application.focusChanged += GuideViewer.FocusChanged;
                _ready = true;
                LoggerInstance.Msg("Ponder ready. Hold Z for one second on a supported part in the build menu to view its guides.");
            }
            catch (Exception error)
            {
                HarmonyInstance.UnpatchSelf();
                LoggerInstance.Error("Ponder initialization failed: " + error);
            }
        }

        public override void OnUpdate()
        {
            if (!_ready)
            {
                return;
            }

            GuideViewer.Update();
            BuildMenuHooks.Update();
        }

        public override void OnLateUpdate()
        {
            if (_ready)
            {
                GuideViewer.LateUpdate();
            }
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            GuideViewer.Close();
            BuildMenuHooks.Clear();
        }

        public override void OnDeinitializeMelon()
        {
            _ready = false;
            _mod = null;
            Application.focusChanged -= GuideViewer.FocusChanged;
            GuideViewer.Close();
            BuildMenuHooks.Clear();
            HarmonyInstance.UnpatchSelf();
        }
    }
}
