namespace Netologia.Tactics
{
    public class SharedData : ISharedData
    {
        public Team CurrentTeam { get; set; } = Team.Player1;
        public Cell Target { get; set; }
        public GameEvent Event { get; set; } = GameEvent.None;
    }
}
