using System;
using HarmonyLib;
using Il2Cpp;
using Il2CppArchiveDef;
using MelonLoader;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityObject = UnityEngine.Object;

namespace UrsulaForm
{
    public sealed class UrsulaFormMod : MelonMod
    {
        private const string DodgeFireAddress = "def961e2ea0a3c64eb1983a366fd7ede";
        private const int ShieldPlaceholderId = 1002;

        private static UrsulaFormMod _instance;
        private static bool _selected;
        private static MagicInfo _placeholder;

        private Player _player;
        private Player _hiddenPlayer;
        private GameObject _loopEffect;
        private bool _active;
        private int _generation;
        private float _nextErrorLogTime;

        internal static bool IsSelected => _selected;

        public override void OnInitializeMelon()
        {
            _instance = this;
            HarmonyInstance.PatchAll(typeof(UrsulaFormMod).Assembly);
            LoggerInstance.Msg("Ursula Fire Form 0.1.0 initialized. 5 selects; hold Ctrl to maintain.");
            LoggerInstance.Msg("Infinite throwables enabled for Envenomed Needle (11) and Phosphorous Dart (12).");
        }

        public override void OnUpdate()
        {
            try
            {
                UpdateSelection();
                UpdatePlayer();
                UpdateForm();
            }
            catch (Exception exception)
            {
                LogThrottled(exception);
            }
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            ExitForm(false);
            _player = null;
            _hiddenPlayer = null;
        }

        public override void OnDeinitializeMelon()
        {
            ExitForm(false);
            _placeholder = null;
            _selected = false;
            _instance = null;
        }

        internal static MagicInfo GetPlaceholder()
        {
            if (_placeholder == null)
            {
                _placeholder = new MagicInfo
                {
                    DefineId = ShieldPlaceholderId,
                    UniqueId = -5,
                };
            }

            return _placeholder;
        }

        internal static void SelectNativeSkill()
        {
            if (_instance == null)
                return;

            _instance.ExitForm(true);
            _selected = false;
        }

        private void UpdateSelection()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.digit5Key.wasPressedThisFrame)
                return;

            Player player = GetPlayer();
            if (player == null)
                return;

            _selected = true;
            RefreshSpecialSkillIcon();
            LoggerInstance.Msg("Ursula Fire Form selected.");
        }

        private void UpdatePlayer()
        {
            if (_player != null)
                return;

            _player = UnityObject.FindObjectOfType<Player>();
        }

        private void UpdateForm()
        {
            Player player = GetPlayer();
            bool controlHeld = IsControlHeld();

            if (!_selected)
            {
                if (_active)
                    ExitForm(true);
                return;
            }

            if (_active)
            {
                if (!controlHeld || player == null || player != _hiddenPlayer)
                    ExitForm(player != null);
                return;
            }

            if (!controlHeld || player == null || player.IsHide())
                return;

            EnterForm(player);
        }

        private void EnterForm(Player player)
        {
            AddressGameObjectPool pool = AddressGameObjectPool.Instance;
            if (pool == null)
                return;

            _player = player;
            _hiddenPlayer = player;
            _active = true;
            int generation = ++_generation;

            try
            {
                player.Hide(false);
                pool.GetGameObject(
                    DodgeFireAddress,
                    player.transform.position,
                    new Il2CppSystem.Nullable<Quaternion>(player.transform.rotation),
                    new Il2CppSystem.Nullable<Vector3>(Vector3.one),
                    new Action<GameObject, Il2CppSystem.Object>((effect, state) => OnLoopEffectReady(effect, generation)),
                    null);
                LoggerInstance.Msg("Entered Ursula Fire Form.");
            }
            catch (Exception exception)
            {
                ExitForm(false);
                LoggerInstance.Error($"Could not enter fire form: {exception}");
            }
        }

        private void OnLoopEffectReady(GameObject effect, int generation)
        {
            if (effect == null)
                return;

            if (!_active || generation != _generation || _hiddenPlayer == null)
            {
                ReleaseEffect(effect);
                return;
            }

            _loopEffect = effect;
            effect.transform.SetParent(_hiddenPlayer.transform, false);
            effect.transform.localPosition = Vector3.zero;
            effect.transform.localRotation = Quaternion.identity;

            TimeObjectRecovery recovery = effect.GetComponent<TimeObjectRecovery>();
            if (recovery != null)
            {
                recovery.Self_Control = true;
                recovery.TimeOut = 3600f;
                recovery.enabled = false;
            }
        }

        private void ExitForm(bool spawnExitEffect)
        {
            if (!_active && _loopEffect == null)
                return;

            Player player = _hiddenPlayer;
            _active = false;
            _generation++;

            if (spawnExitEffect && player != null)
                SpawnExitEffect(player);

            ReleaseEffect(_loopEffect);
            _loopEffect = null;

            if (player != null)
            {
                try
                {
                    player.Show();
                }
                catch (Exception exception)
                {
                    LoggerInstance.Warning($"Could not restore player visibility cleanly: {exception.Message}");
                }
            }

            _hiddenPlayer = null;
            LoggerInstance.Msg("Exited Ursula Fire Form.");
        }

        private void SpawnExitEffect(Player player)
        {
            AddressGameObjectPool pool = AddressGameObjectPool.Instance;
            if (pool == null)
                return;

            pool.GetGameObject(
                DodgeFireAddress,
                player.transform.position,
                new Il2CppSystem.Nullable<Quaternion>(player.transform.rotation),
                new Il2CppSystem.Nullable<Vector3>(Vector3.one),
                null,
                null);
        }

        private static void ReleaseEffect(GameObject effect)
        {
            if (effect == null)
                return;

            AddressGameObjectPool pool = AddressGameObjectPool.Instance;
            if (pool != null)
                pool.ReleaseGameObject(effect);
            else
                UnityObject.Destroy(effect);
        }

        private static bool IsControlHeld()
        {
            Keyboard keyboard = Keyboard.current;
            return keyboard != null && (keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed);
        }

        private Player GetPlayer()
        {
            if (_player == null)
                _player = UnityObject.FindObjectOfType<Player>();
            return _player;
        }

        private static void RefreshSpecialSkillIcon()
        {
            UI_SlotSpecialMagic slot = UnityObject.FindObjectOfType<UI_SlotSpecialMagic>();
            if (slot != null)
                slot.ShowSpecialMagic();
        }

        private void LogThrottled(Exception exception)
        {
            if (Time.realtimeSinceStartup < _nextErrorLogTime)
                return;

            _nextErrorLogTime = Time.realtimeSinceStartup + 5f;
            LoggerInstance.Error(exception.ToString());
        }
    }

    [HarmonyPatch(typeof(MagicSystem), "get_CurrentSpecialMagic")]
    internal static class CurrentSpecialMagicPatch
    {
        private static bool Prefix(ref MagicInfo __result)
        {
            if (!UrsulaFormMod.IsSelected)
                return true;

            __result = UrsulaFormMod.GetPlaceholder();
            return false;
        }
    }

    [HarmonyPatch(typeof(MagicSystem), "SetCurrentSpecialMagic")]
    internal static class SetCurrentSpecialMagicPatch
    {
        private static void Prefix()
        {
            UrsulaFormMod.SelectNativeSkill();
        }
    }

    [HarmonyPatch(typeof(Il2Cpp.InputManager), "PlayerUseSpecialMagicDownInput")]
    internal static class SpecialMagicDownPatch
    {
        private static bool Prefix()
        {
            return !UrsulaFormMod.IsSelected;
        }
    }

    [HarmonyPatch(typeof(Il2Cpp.InputManager), "PlayerUseSpecialMagicUpInput")]
    internal static class SpecialMagicUpPatch
    {
        private static bool Prefix()
        {
            return !UrsulaFormMod.IsSelected;
        }
    }
}
