namespace Tactics
{
    public class MoveOption
    {
        public Cell Destination { get; private set; }
        public Unit CapturedUnit { get; private set; }

        public bool IsCapture => CapturedUnit != null;

        public MoveOption(Cell destination, Unit capturedUnit)
        {
            Destination = destination;
            CapturedUnit = capturedUnit;
        }
    }
}