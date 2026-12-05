using System.Collections.Generic;
using UnityEngine;

namespace Netologia.Tactics
{
    public class Battlefield : MonoBehaviour
    {
        public const int Width = 8;
        public const int Height = 8;

        [SerializeField] private CellPaletteSettings _palette;

        private readonly List<Cell> _cells = new List<Cell>();
        private readonly List<Unit> _units = new List<Unit>();
        private Cell[,] _grid;

        public IReadOnlyList<Cell> Cells => _cells;

        public IReadOnlyList<Unit> Units
        {
            get
            {
                // Убираем уничтоженные читами или взятием шашки, чтобы не держать битые ссылки
                _units.RemoveAll(unit => unit == null);
                return _units;
            }
        }

        public CellPaletteSettings Palette => _palette;

        private void Awake()
        {
            _grid = new Cell[Width, Height];

            foreach (var cell in FindObjectsOfType<Cell>())
            {
                var position = cell.transform.position;
                var boardPosition = new Vector2Int(
                    Mathf.RoundToInt(position.x + (Width - 1) * 0.5f),
                    Mathf.RoundToInt(position.z + (Height - 1) * 0.5f));

                cell.Init(boardPosition);
                _cells.Add(cell);

                if (boardPosition.x >= 0 && boardPosition.x < Width &&
                    boardPosition.y >= 0 && boardPosition.y < Height)
                    _grid[boardPosition.x, boardPosition.y] = cell;
            }

            foreach (var unit in FindObjectsOfType<Unit>())
            {
                var cell = FindNearestCell(unit.transform.position);
                unit.Cell = cell;
                if (cell != null)
                    cell.Unit = unit;
                _units.Add(unit);
            }
        }

        public Cell GetCell(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Width || y >= Height)
                return null;
            return _grid[x, y];
        }

        public Cell FindNearestCell(Vector3 position)
        {
            Cell nearest = null;
            var nearestDistance = float.MaxValue;

            foreach (var cell in _cells)
            {
                var distance = (cell.transform.position - position).sqrMagnitude;
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = cell;
                }
            }

            return nearest;
        }

        // Все доступные ходы шашки: тихие ходы вперёд и взятия во все диагонали
        public List<MoveOption> GetMoveOptions(Unit unit)
        {
            var result = new List<MoveOption>();
            if (unit.Cell == null)
                return result;

            var start = unit.Cell.BoardPosition;
            var captures = new List<MoveOption>();

            foreach (var direction in Diagonals)
            {
                var options = unit.IsKing
                    ? GetKingOptions(unit, start, direction)
                    : GetCheckerOptions(unit, start, direction);

                foreach (var option in options)
                {
                    if (option.Capture != null)
                        captures.Add(option);
                    else
                        result.Add(option);
                }
            }

            // Взятия всегда приоритетнее обычных ходов
            if (captures.Count > 0)
            {
                captures.AddRange(result);
                return captures;
            }

            return result;
        }

        private List<MoveOption> GetCheckerOptions(Unit unit, Vector2Int start, Vector2Int direction)
        {
            var result = new List<MoveOption>();
            var forward = unit.Team == Team.Player1 ? 1 : -1;
            var middle = GetCell(start.x + direction.x, start.y + direction.y);
            var landing = GetCell(start.x + direction.x * 2, start.y + direction.y * 2);

            if (middle != null && middle.Unit != null && middle.Unit.Team != unit.Team &&
                landing != null && landing.Unit == null)
            {
                result.Add(new MoveOption(landing, middle));
                return result;
            }

            // Тихий ход только вперёд, без взятия
            if (direction.y == forward && middle != null && middle.Unit == null)
                result.Add(new MoveOption(middle, null));

            return result;
        }

        private List<MoveOption> GetKingOptions(Unit unit, Vector2Int start, Vector2Int direction)
        {
            var result = new List<MoveOption>();
            var x = start.x + direction.x;
            var y = start.y + direction.y;
            Cell captured = null;

            while (true)
            {
                var cell = GetCell(x, y);
                if (cell == null)
                    break;

                if (cell.Unit == null)
                {
                    // Клетка свободна: ход возможен, если до этого не было препятствия,
                    // либо это клетка сразу за вражеской шашкой — её дамка занимает при взятии
                    if (captured == null)
                    {
                        result.Add(new MoveOption(cell, null));
                    }
                    else
                    {
                        result.Add(new MoveOption(cell, captured));
                        break;
                    }
                }
                else
                {
                    if (cell.Unit.Team == unit.Team)
                        break; // союзная шашка блокирует всё направление

                    if (captured != null)
                        break; // за вражеской шашкой уже стоит другая — направление блокировано

                    captured = cell; // первая вражеская шашка на пути
                }

                x += direction.x;
                y += direction.y;
            }

            return result;
        }

        public void ClearSelection()
        {
            foreach (var cell in _cells)
                cell.SetSelect(false);
        }

        public void ClearTargets()
        {
            foreach (var cell in _cells)
                cell.SetTarget(false);
        }

        public void ShowTargets(IEnumerable<MoveOption> options)
        {
            foreach (var option in options)
                option.Destination.SetTarget(true);
        }

        private static readonly Vector2Int[] Diagonals =
        {
            new Vector2Int(1, 1),
            new Vector2Int(1, -1),
            new Vector2Int(-1, 1),
            new Vector2Int(-1, -1),
        };
    }
}
