using System.Collections.Generic;

namespace Tactics
{
    public class SelectUnitCommand : IGameplayCommand
    {
        private readonly BattleController _battleController;
        private readonly Battlefield _battlefield;
        private readonly Team _team;
        private readonly List<Unit> _unitsThatMustCapture;

        public SelectUnitCommand(BattleController battleController,
            Battlefield battlefield, Team team)
        {
            _battleController = battleController;
            _battlefield = battlefield;
            _team = team;

            _unitsThatMustCapture = battlefield.GetUnitsThatCanCapture(team);

            battlefield.ClearHighlights();
            foreach (Unit unit in _unitsThatMustCapture)
            {
                unit.Cell.SetTarget(true);
            }
        }

        public void Interact(Cell cell)
        {
            Unit unit = cell.Unit;

            if (unit == null || unit.Team != _team)
            {
                return;
            }

            List<MoveOption> moves;

            if (_unitsThatMustCapture.Count > 0)
            {
                if (!_unitsThatMustCapture.Contains(unit))
                {
                    return;
                }

                moves = _battlefield.GetCaptureMoves(unit);
            }
            else
            {
                moves = _battlefield.GetMoves(unit);
            }

            if (moves.Count == 0)
            {
                return;
            }

            _battleController.SelectUnit(unit, moves);
        }
    }
}