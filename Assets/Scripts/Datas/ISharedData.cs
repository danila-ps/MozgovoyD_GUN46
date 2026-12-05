namespace Netologia.Tactics
{
    public interface ISharedData
    {
        Team CurrentTeam { get; set; }
        Cell Target { get; set; }
        GameEvent Event { get; set; }
    }
}
