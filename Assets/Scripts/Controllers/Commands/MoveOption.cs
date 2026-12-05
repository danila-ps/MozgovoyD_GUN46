namespace Netologia.Tactics
{
    // Описывает один доступный ход: клетка назначения и (опционально) клетка
    // с вражеской шашкой, которая будет снята с доски
    public class MoveOption
    {
        public Cell Destination { get; }
        public Cell Capture { get; }

        public bool HasCapture => Capture != null;

        public MoveOption(Cell destination, Cell capture)
        {
            Destination = destination;
            Capture = capture;
        }
    }
}
