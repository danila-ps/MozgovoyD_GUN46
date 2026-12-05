using UnityEngine;
using Zenject;

namespace Netologia.Tactics
{
    public class BattleController : MonoBehaviour
    {
        [Inject] private Battlefield _battlefield;
        [Inject] private PlayerController _playerController;
        [Inject] private IHUDHandler _hud;
        [Inject] private Controls _controls;
        [Inject] private ISharedData _data;

        private IGameplayCommand _currentCommand;
        private bool _busy;
        private bool _continuation;
        private MoveOption _executedOption;

        private void Start()
        {
            foreach (var cell in _battlefield.Cells)
                cell.PointerClickEvent += HandleCellClicked;

            foreach (var unit in _battlefield.Units)
                unit.PointerClickEvent += HandleUnitClicked;

            _controls.Game.Enable();
            _hud.SetTurn(_data.CurrentTeam);
            ResetSelection();
        }

        private void OnDestroy()
        {
            foreach (var cell in _battlefield.Cells)
                cell.PointerClickEvent -= HandleCellClicked;

            foreach (var unit in _battlefield.Units)
                unit.PointerClickEvent -= HandleUnitClicked;

            _controls.Game.Disable();
        }

        private void Update()
        {
            if (_busy)
                return;

            // События из чит-кодов редактора
            if (_data.Event == GameEvent.NewTurn)
            {
                _data.Event = GameEvent.None;
                SwitchTurn();
                return;
            }

            if (_controls.Game.Cancel.WasPressedThisFrame())
                HandleCancel();

            if (_controls.Game.Confirm.WasPressedThisFrame())
                HandleConfirm();
        }

        private void HandleCellClicked(Cell cell)
        {
            if (_busy || cell == null)
                return;

            _data.Target = cell;
            _currentCommand.Interact(cell);
        }

        private void HandleUnitClicked(Unit unit)
        {
            if (unit != null)
                HandleCellClicked(unit.Cell);
        }

        public void SwitchCommand(IGameplayCommand command)
        {
            _currentCommand = command;
        }

        public void ExecuteMove(Unit unit, MoveOption option)
        {
            if (_busy)
                return;

            _busy = true;
            _executedOption = option;
            _battlefield.ClearSelection();
            _battlefield.ClearTargets();
            _playerController.Move(unit, option, OnMoveComplete);
        }

        private void OnMoveComplete(Unit unit)
        {
            TryPromote(unit);
            _busy = false;

            // Рекурсивные ходы: сделав взятие, шашка обязана продолжить серию,
            // если с новой клетки доступно ещё одно взятие. Превращение в дамку
            // серию завершает.
            if (_executedOption != null && _executedOption.HasCapture && !unit.IsKing && unit.Cell != null)
            {
                var continuations = _battlefield.GetMoveOptions(unit).FindAll(o => o.HasCapture);
                if (continuations.Count > 0)
                {
                    _continuation = true;
                    _battlefield.ClearSelection();
                    _battlefield.ClearTargets();
                    unit.Cell.SetSelect(true);
                    _battlefield.ShowTargets(continuations);
                    SwitchCommand(new MoveUnitCommand(_battlefield, this, unit, continuations));
                    return;
                }
            }

            SwitchTurn();
        }

        private void SwitchTurn()
        {
            _continuation = false;
            _executedOption = null;
            _data.CurrentTeam = _data.CurrentTeam == Team.Player1 ? Team.Player2 : Team.Player1;
            _hud.SetTurn(_data.CurrentTeam);
            ResetSelection();
        }

        private void TryPromote(Unit unit)
        {
            if (unit == null || unit.IsKing || unit.Cell == null)
                return;

            var y = unit.Cell.BoardPosition.y;
            var isLastRow = (unit.Team == Team.Player1 && y == Battlefield.Height - 1) ||
                            (unit.Team == Team.Player2 && y == 0);

            if (!isLastRow)
                return;

            unit.Type = UnitType.King;
            var palette = _battlefield.Palette;
            if (palette != null)
                unit.SetKingMaterial(unit.Team == Team.Player1 ? palette.KingPlayer1 : palette.KingPlayer2);
        }

        private void HandleCancel()
        {
            if (_currentCommand is MoveUnitCommand moveCommand && moveCommand.HasPendingTarget)
            {
                // Отмена только выбранной клетки назначения
                moveCommand.ClearPending();
                return;
            }

            // В середине серии взятий сброс выбранной шашки запрещён —
            // игрок обязан завершить рекурсивный ход
            if (_continuation)
                return;

            // Сброс выбранной фишки (список обязательных взятий сохраняется,
            // т.к. SelectUnitCommand пересчитывает его заново)
            ResetSelection();
        }

        private void HandleConfirm()
        {
            if (_currentCommand is MoveUnitCommand moveCommand)
                moveCommand.TryConfirm();
        }

        private void ResetSelection()
        {
            _battlefield.ClearSelection();
            _battlefield.ClearTargets();
            _currentCommand = new SelectUnitCommand(_battlefield, this, _data.CurrentTeam);
        }
    }
}
