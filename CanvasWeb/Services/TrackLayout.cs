using BlockSystemLib.Model;
using BlockSystemLib.Model.Block;
using CanvasWeb.Components;
namespace CanvasWeb.Services;

public static class TrackLayout
{
    private sealed record Position(BlockSegment Block, int Column, int Row);
    public static List<TrackTileModel> Create(IEnumerable<BlockSegment> startBlocks)
    {
        var positions = new List<Position>();
        // Identisch zur WPF-BerechnePositionen: Nachfolger 0 Mitte, 1 unten, 2 oben.
        var artificial = new BlockSegment { Name = "StartBlock" };
        artificial.BlocksNext.AddRange(startBlocks);
        Visit(artificial, 0, 0, positions);
        positions.RemoveAll(p => ReferenceEquals(p.Block, artificial));
        var lookup = positions.ToDictionary(p => p.Block);
        return positions.Select(p => new TrackTileModel
        {
            Name = p.Block.Name,
            Column = p.Column,
            Row = p.Row,
            IsOccupied = !p.Block.IstFrei,
            IsEnd = p.Block.BlocksNext.Count == 0 || p.Block.BlocksPrevious.Count == 0,
            // Übernimmt die vorhandene CanvasTest-Zuordnung unverändert.
            FlipTrain = p.Block.Train?.Richtung.RichtungTyp == BewegungsRichtungTyp.VORWÄRTS,
            TrainName = p.Block.Train?.Name,
            Connections = p.Block.BlocksPrevious.Concat(p.Block.BlocksNext)
                .Where(lookup.ContainsKey)
                .Select(other => Endpoint(p, lookup[other])).ToList()
        }).ToList();
    }
    private static void Visit(BlockSegment block, int col, int row, List<Position> positions)
    {
        if (positions.Any(p => ReferenceEquals(p.Block, block))) return;
        positions.Add(new Position(block, col, row));
        if (block.BlocksNext.Count > 3)
            throw new InvalidOperationException($"Abschnitt {block.Name} hat mehr als drei Nachfolger.");
        for (var i = 0; i < block.BlocksNext.Count; i++)
            Visit(block.BlocksNext[i], col + 1, row + (i == 1 ? 1 : i == 2 ? -1 : 0), positions);
    }
    private static TrackPoint Endpoint(Position current, Position other)
    {
        var dx = Math.Sign(other.Column - current.Column);
        var dy = Math.Sign(other.Row - current.Row);
        return new TrackPoint(50 + 50 * dx, 50 + 50 * dy);
    }
}