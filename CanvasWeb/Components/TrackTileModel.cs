namespace CanvasWeb.Components;
public sealed record TrackPoint(int X, int Y);
public sealed class TrackTileModel
{
    public required string Name { get; init; }
    public int Column { get; init; }
    public int Row { get; init; }
    public bool IsOccupied { get; init; }
    public bool IsEnd { get; init; }
    public bool FlipTrain { get; init; }
    public string? TrainName { get; init; }
    public List<TrackPoint> Connections { get; init; } = new();
}