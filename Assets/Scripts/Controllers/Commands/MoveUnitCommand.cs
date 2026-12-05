using System.Collections.Generic;

namespace Netologia.Tactics
{
    // Команда хода выбранной шашки: клик по подсвеченной клетке назначения
    // ставит её на подтверждение, Confirm выполняет ход
    public class MoveUnitCommand : IGameplayCommand
    {
        private readonly Battlefield _battlefield;
        private readonly BattleController _battle;
        private readonly Unit _unit;
        private readonly List<MoveOption> _options;
        private Cell _pending;

        public MoveUnitCommand(Battlefield battlefield, BattleController battle,
            Unit unit, List<MoveOption> options)
        {
            _battlefield = battlefield;
            _battle = battle;
            _unit = unit;
            _options = options;
        }

        public bool HasPendingTarget => _pending != null;

        public void Interact(Cell cell)
        {
            var option = _options.Find(o => o.Destination == cell);
            if (option == null)
                return;

            if (_pending != null)
                _pending.SetSelect(false);

            _pending = cell;
            _pending.SetSelect(true);
        }

        // Отмена выбранной клетки назначения (сама шашка остаётся выбранной)
        public void ClearPending()
        {
            if (_pending != null)
            {
                _pending.SetSelect(false);
                _pending = null;
            }
        }

        public bool TryConfirm()
        {
            if (_pending == null)
                return false;

            var option = _options.Find(o => o.Destination == _pending);
            if (option == null)
                return false;

            _battle.ExecuteMove(_unit, option);
            return true;
        }
    }
}
