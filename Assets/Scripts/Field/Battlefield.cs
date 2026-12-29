using System.Collections.Generic;
using UnityEngine;

namespace Tactics
{
    public class Battlefield : MonoBehaviour
    {
        public const int Size = 8;
        private const int RowsPerTeam = 3;

        [SerializeField] private Cell _cellPrefab;
        [SerializeField] private Unit _whiteUnitPrefab;
        [SerializeField] private Unit _blackUnitPrefab;
        [SerializeField] private Material _darkCellMaterial;
        [SerializeField] private Material _lightCellMaterial;
        [SerializeField] private CellPaletteSettings _palette;

        private readonly Cell[,] _cells = new Cell[Size, Size];
        private readonly List<Unit> _units = new List<Unit>();

        private static readonly Vector2Int[] Directions =
        {
            new Vector2Int(1, 1),
            new Vector2Int(-1, 1),
            new Vector2Int(1, -1),
            new Vector2Int(-1, -1)
        };

        public Cell[,] Cells => _cells;

        private void Awake()
        {
            CreateCells();
            CreateUnits();
        }

        private void CreateCells()
        {
            for (int x = 0; x < Size; x++)
                {
                    for (int y = 0; y < Size; y++)
                    {
                        Vector3 position = new Vector3(x, 0f, y);
                        Cell cell = Instantiate(_cellPrefab, position,
                        Quaternion.identity, transform);
                        cell.name = "Cell " + x + " " + y;

                        Material material = IsDarkCell(x, y)
                        ? _darkCellMaterial
                        : _lightCellMaterial;
                        cell.Init(x, y, material, _palette);

                    _cells[x, y] = cell;
                    }
                }
        }

        private void CreateUnits()
        {
            for (int x = 0; x < Size; x++)
            {
                for (int y = 0; y < Size; y++)
                {
                    if (!IsDarkCell(x, y))
                    {
                        continue;
                    }

                    if (y < RowsPerTeam)
                    {
                        SpawnUnit(_whiteUnitPrefab, _cells[x, y]);
                    }
                    else if (y >= Size - RowsPerTeam)
                    {
                        SpawnUnit(_blackUnitPrefab, _cells[x, y]);
                    }
                }
            }
        }

        private void SpawnUnit(Unit prefab, Cell cell)
        {
            Unit unit = Instantiate(prefab, cell.UnitPosition,
            Quaternion.identity, transform);
            unit.Cell = cell;
            cell.Unit = unit;
            _units.Add(unit);
        }

        private bool IsDarkCell(int x, int y)
        {
            return (x + y) % 2 == 0;
        }

        public Cell GetCell(int x, int y)
        {
            if (x < 0 || x >= Size || y < 0 || y >= Size)
            {
                return null;
            }

            return _cells[x, y];
        }

        public void MoveUnit(Unit unit, Cell destination)
        {
            unit.Cell.Unit = null;
            destination.Unit = unit;
            unit.Cell = destination;
        }

        public void RemoveUnit(Unit unit)
        {
            unit.Cell.Unit = null;
            _units.Remove(unit);
            Destroy(unit.gameObject);
        }

        public bool IsLastRow(Unit unit)
        {
            if (unit.Team == Team.White)
            {
                return unit.Cell.Y == Size - 1;
            }

            return unit.Cell.Y == 0;
        }

        public List<MoveOption> GetMoves(Unit unit)
        {
            List<MoveOption> moves = new List<MoveOption>();

            foreach (Vector2Int direction in Directions)
            {
                if (unit.IsKing)
                {
                    AddKingMoves(unit, direction, moves);
                }
                else
                {
                    AddCheckerMoves(unit, direction, moves);
                }
            }

            return moves;
        }

        public List<MoveOption> GetCaptureMoves(Unit unit)
        {
            List<MoveOption> captures = new List<MoveOption>();

            foreach (MoveOption move in GetMoves(unit))
            {
                if (move.IsCapture)
                {
                    captures.Add(move);
                 }
            }

            return captures;
        }

        public List<Unit> GetUnitsThatCanCapture(Team team)
        {
            List<Unit> result = new List<Unit>();

            foreach (Unit unit in _units)
            {
                if (unit.Team == team && GetCaptureMoves(unit).Count > 0)
                {
                    result.Add(unit);
                }
            }

            return result;
        }

        private void AddCheckerMoves(Unit unit, Vector2Int direction,
        List<MoveOption> moves)
        {
            Cell next = GetCell(unit.Cell.X + direction.x, unit.Cell.Y + direction.y);

            if (next == null)
            {
                return;
            }

            if (next.Unit == null)
            {
                if (direction.y == GetForward(unit.Team))
                {
                    moves.Add(new MoveOption(next, null));
                }

                return;
            }

            if (next.Unit.Team == unit.Team)
            {
                return;
            }

            Cell behind = GetCell(next.X + direction.x, next.Y + direction.y);
            if (behind != null && behind.Unit == null)
            {
                moves.Add(new MoveOption(behind, next.Unit));
            }
        }

        private void AddKingMoves(Unit unit, Vector2Int direction,
        List<MoveOption> moves)
        {
            int x = unit.Cell.X + direction.x;
            int y = unit.Cell.Y + direction.y;
            Unit enemy = null;

            while (true)
            {
                Cell cell = GetCell(x, y);

                if (cell == null)
                {
                    return;
                }

                if (cell.Unit == null)
                {
                    moves.Add(new MoveOption(cell, enemy));

                    if (enemy != null)
                    {
                        return;
                    }
                }
                else
                {
                    if (cell.Unit.Team == unit.Team || enemy != null)
                    {
                        return;
                    }

                enemy = cell.Unit;
                }

            x += direction.x;
            y += direction.y;
            }
        }

        private int GetForward(Team team)
        {
            if (team == Team.White)
            {
                return 1;
            }

            return -1;
        }

        public void ClearHighlights()
        {
            foreach (Cell cell in _cells)
        {
            cell.SetSelected(false);
            cell.SetTarget(false);
        }
        }

        public void HighlightMoves(List<MoveOption> moves)
        {
            foreach (MoveOption move in moves)
            {
                 move.Destination.SetTarget(true);
            }
        }
    }
}