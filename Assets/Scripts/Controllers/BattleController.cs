using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Tactics
{
    public class BattleController : MonoBehaviour
    {
        [SerializeField] private Battlefield _battlefield;
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private HUD _hud;
        [SerializeField] private InputActionReference _confirmAction;
        [SerializeField] private InputActionReference _cancelAction;

        private IGameplayCommand _currentCommand;
        private Team _currentTeam = Team.White;
        private bool _isCaptureChain;
        private Unit _movingUnit;
        private bool _lastMoveWasCapture;

        private void OnEnable()
        {
            _confirmAction.action.Enable();
            _cancelAction.action.Enable();
        }

        private void OnDisable()
        {
            _confirmAction.action.Disable();
            _cancelAction.action.Disable();
        }

        private void Start()
        {
            foreach (Cell cell in _battlefield.Cells)
            {
                cell.Clicked += OnCellClicked;
            }

            StartTurn();
        }

        private void OnDestroy()
        {
            foreach (Cell cell in _battlefield.Cells)
            {
                if (cell != null)
                {
                    cell.Clicked -= OnCellClicked;
                }
            }
        }

        private void Update()
        {
            if (_playerController.IsBusy)
            {
                return;
            }

            if (_cancelAction.action.WasPressedThisFrame())
            {
                Cancel();
            }

            if (_confirmAction.action.WasPressedThisFrame())
            {
                Confirm();
            }
        }

        private void OnCellClicked(Cell cell)
        {
            if (_playerController.IsBusy)
            {
                return;
            }

            _currentCommand.Interact(cell);
        }

        public void SelectUnit(Unit unit, List<MoveOption> moves)
        {
            _currentCommand = new MoveUnitCommand(this, _battlefield, unit, moves);
        }

        public void ExecuteMove(Unit unit, MoveOption move)
        {
            _battlefield.ClearHighlights();
            _movingUnit = unit;
            _lastMoveWasCapture = move.IsCapture;
            _playerController.PlayMove(unit, move, OnMoveFinished);
        }

        private void OnMoveFinished()
        {
            if (_lastMoveWasCapture)
            {
                List<MoveOption> nextCaptures = _battlefield.GetCaptureMoves(_movingUnit);
                if (nextCaptures.Count > 0)
                {
                    _isCaptureChain = true;
                    _currentCommand = new MoveUnitCommand(this, _battlefield,
                        _movingUnit, nextCaptures);
                    return;
                }
            }

            EndTurn();
        }

        private void StartTurn()
        {
            _isCaptureChain = false;
            _hud.ShowTurn(_currentTeam);
            _currentCommand = new SelectUnitCommand(this, _battlefield, _currentTeam);
        }

        private void EndTurn()
        {
            if (_currentTeam == Team.White)
            {
                _currentTeam = Team.Black;
            }
            else
            {
                _currentTeam = Team.White;
            }

            StartTurn();
        }

        private void Confirm()
        {
            MoveUnitCommand moveCommand = _currentCommand as MoveUnitCommand;
            if (moveCommand != null)
            {
                moveCommand.Confirm();
            }
        }

        private void Cancel()
        {
            MoveUnitCommand moveCommand = _currentCommand as MoveUnitCommand;
            if (moveCommand == null)
            {
                return;
            }

            if (moveCommand.CancelChosenMove())
            {
                return;
            }

            if (_isCaptureChain)
            {
                return;
            }

            _currentCommand = new SelectUnitCommand(this, _battlefield, _currentTeam);
        }
    }
}