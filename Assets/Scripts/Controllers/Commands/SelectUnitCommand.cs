using System.Collections.Generic;

namespace Netologia.Tactics
{
    // Команда выбора шашки: реагирует на клик по клетке/шашке своей команды,
    // проверяет обязательное взятие и передаёт ход MoveUnitCommand
    public class SelectUnitCommand : IGameplayCommand
    {
        private readonly Battlefield _battlefield;
        private readonly BattleController _battle;
        private readonly Team _team;

        // Все взятия, доступные команде на текущий ход (обязательное взятие)
        private readonly List<MoveOption> _teamCaptures = new List<MoveOption>();

        public SelectUnitCommand(Battlefield battlefield, BattleController battle, Team team)
        {
            _battlefield = battlefield;
            _battle = battle;
            _team = team;

            foreach (var unit in battlefield.Units)
            {
                if (unit.Team != team || unit.Cell == null)
                    continue;

                foreach (var option in battlefield.GetMoveOptions(unit))
                {
                    if (option.HasCapture)
                        _teamCaptures.Add(option);
                }
            }
        }

        public bool HasForcedCapture => _teamCaptures.Count > 0;

        public void Interact(Cell cell)
        {
            var unit = cell.Unit;
            if (unit == null || unit.Team != _team)
                return;

            var moves = _battlefield.GetMoveOptions(unit);
            var captures = moves.FindAll(option => option.HasCapture);

            // Если на доске есть обязательное взятие — этой шашкой можно ходить
            // только если она сама может срубить
            if (HasForcedCapture && captures.Count == 0)
                return;

            _battlefield.ClearSelection();
            _battlefield.ClearTargets();
            cell.SetSelect(true);

            var options = HasForcedCapture ? captures : moves;
            _battlefield.ShowTargets(options);

            _battle.SwitchCommand(new MoveUnitCommand(_battlefield, _battle, unit, options));
        }
    }
}
