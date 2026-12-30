using System.Collections.Generic;

namespace Tactics
{
    public class MoveUnitCommand : IGameplayCommand
    {
        private readonly BattleController _battleController;
        private readonly Unit _unit;
        private readonly List<MoveOption> _moves;
        private MoveOption _chosenMove;

        public MoveUnitCommand(BattleController battleController,
            Battlefield battlefield, Unit unit, List<MoveOption> moves)
        {
            _battleController = battleController;
            _unit = unit;
            _moves = moves;

            battlefield.ClearHighlights();
            unit.Cell.SetSelected(true);
            battlefield.HighlightMoves(moves);
        }

        public void Interact(Cell cell)
        {
            MoveOption move = FindMove(cell);

            if (move == null)
            {
                return;
            }

            if (_chosenMove != null)
            {
                _chosenMove.Destination.SetSelected(false);
            }

            _chosenMove = move;
            _chosenMove.Destination.SetSelected(true);
        }

        public void Confirm()
        {
            if (_chosenMove == null)
            {
                return;
            }

            _battleController.ExecuteMove(_unit, _chosenMove);
        }

        public bool CancelChosenMove()
        {
            if (_chosenMove == null)
            {
                return false;
            }

            _chosenMove.Destination.SetSelected(false);
            _chosenMove = null;
            return true;
        }

        private MoveOption FindMove(Cell cell)
        {
            foreach (MoveOption move in _moves)
            {
                if (move.Destination == cell)
                {
                    return move;
                }
            }

            return null;
        }
    }
}