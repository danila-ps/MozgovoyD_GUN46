using System.Reflection;
using UnityEditor;
using UnityEngine.InputSystem;
using Netologia.Tactics.Editor.Cheats;
using Debug = UnityEngine.Debug;

namespace Netologia.Tactics.Editor
{
    /// <summary>
    /// Кастомное окно без собственной отрисовки состояния игры.
    /// Служит точкой входа для чит-кодов в плеймоде: 1 — передать ход, 2 — убить выбранную вражескую шашку.
    /// </summary>
    public class EditorCheatWindow : EditorWindow
    {
        // Контролс живёт только в редакторе (папка Editor)
        private EditorControls _controls;

        [MenuItem("Netologia/Windows/Editor Cheat Window", priority = 1)]
        public static void ShowWindow()
            => GetWindow<EditorCheatWindow>(false, "Editor Cheat Window", true);

        // Выводим список читов — это не отрисовка состояния игры, поэтому окно всё ещё "без отрисовки"
        private void OnGUI()
        {
            EditorGUILayout.HelpBox(
                "Cheats (play mode only):\n1 — Next Turn\n2 — Kill selected enemy unit",
                MessageType.Info);
        }

        // Вызывается при переходе в плеймод и при открытии редактора
        private void OnEnable()
            => EditorApplication.playModeStateChanged += OnPlayModeStateChanged;

        // Вызывается при выходе из плеймода и при закрытии редактора
        private void OnDisable()
            => EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;

        private void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            switch (state)
            {
                // Вход в плеймод (происходит после выхода из EditMode)
                case PlayModeStateChange.EnteredPlayMode:
                    _controls = new EditorControls();
                    _controls.Cheats.Enable();
                    _controls.Cheats.NextTurn.performed += OnNextTurnPerformed;
                    _controls.Cheats.Kill.performed += OnKillPerformed;
                    break;
                // Выход из плеймода (происходит перед входом в EditMode)
                case PlayModeStateChange.ExitingPlayMode:
                    _controls.Cheats.NextTurn.performed -= OnNextTurnPerformed;
                    _controls.Cheats.Kill.performed -= OnKillPerformed;
                    _controls.Dispose();
                    _controls = null;
                    break;
            }
        }

        // Чит на смену хода: меняет состояние через ISharedData
        private void OnNextTurnPerformed(InputAction.CallbackContext context)
        {
            if (!EditorApplication.isPlaying)
                return;

            if (!FindControllerAndData(out var data))
                return;

            // Напрямую: data.Event = GameEvent.NewTurn;
            // Через рефлексию, чтобы не нарушать закрытость-открытость:
            var property = data.GetType().GetProperty(nameof(ISharedData.Event));
            property.SetValue(data, GameEvent.NewTurn);
        }

        // Чит на убийство выбранной вражеской шашки
        private void OnKillPerformed(InputAction.CallbackContext context)
        {
            if (!EditorApplication.isPlaying)
                return;

            if (!FindControllerAndData(out var data))
                return;

            var dataType = data.GetType();
            var target = dataType.GetProperty(nameof(ISharedData.Target)).GetValue(data) as Cell;
            if (target == null)
            {
                Debug.LogError("Can't destroy non selected target");
                return;
            }

            if (target.Unit == null)
            {
                Debug.LogError("Can't kill non selected unit");
                return;
            }

            if (target.Unit.Team == data.CurrentTeam)
            {
                Debug.LogError("Can't kill friendly unit");
                return;
            }

            Destroy(target.Unit.gameObject);
            target.Unit = null;

            // После убийства передаём ход следующему игроку
            dataType.GetProperty(nameof(ISharedData.Event)).SetValue(data, GameEvent.NewTurn);
        }

        // Единственное место, где рефлексия действительно необходима:
        // ISharedData спрятан в приватном поле BattleController
        private bool FindControllerAndData(out ISharedData data)
        {
            var controller = FindObjectOfType<BattleController>();
            if (controller == null)
            {
                Debug.LogError($"Can't find <b>{nameof(BattleController)}</b>");
                data = default;
                return false;
            }

            var field = controller.GetType().GetField("_data",
                BindingFlags.Instance | BindingFlags.NonPublic);
            data = field.GetValue(controller) as ISharedData;
            if (data == null)
            {
                Debug.LogError($"Field <b>{nameof(BattleController)}._data</b> is null");
                return false;
            }

            return true;
        }
    }
}
