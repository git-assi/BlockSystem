using BlockSystemLib.Factories;
using BlockSystemLib.Model;
using BlockSystemLib.Model.Location;
using BlockSystemLib.Model.Train;
using CanvasWeb.Components;
namespace CanvasWeb.Services;

public sealed class SimulationService : IDisposable
{
    private readonly TrainCollection trains = new();
    private readonly SchattenBahnhof shadow = new();
    private readonly System.Threading.Timer timer;
    private readonly object gate = new();
    private bool running;
    public event Action? Changed;
    public bool IsRunning => running;
    public List<TrackTileModel> Tiles { get; private set; } = new();
    public int MinRow => Tiles.Count == 0 ? 0 : Tiles.Min(t => t.Row);
    public int Width => Tiles.Count == 0 ? 900 : (Tiles.Max(t => t.Column) + 2) * 100;
    public int Height => Tiles.Count == 0 ? 400 : (Tiles.Max(t => t.Row) - MinRow + 3) * 100;

    public SimulationService()
    {
        ExampleStreckenFactory.CreateExampleStrecke3in1();
        Refresh();
        timer = new System.Threading.Timer(_ => { if (running) Tick(); }, null, Timeout.Infinite, Timeout.Infinite);
    }
    public void Toggle()
    {
        lock (gate)
        {
            running = !running;
            timer.Change(running ? 500 : Timeout.Infinite, running ? 500 : Timeout.Infinite);
        }
        Changed?.Invoke();
    }
    public void Step() => Tick();
    private void Tick()
    {
        lock (gate)
        {
            InsertFromShadow();
            foreach (var train in trains.NewTrains().ToList()) train.FindRichtung();
            foreach (var train in trains.ArrviedTrains().ToList())
                if (train.SetDestinationReached() == BewegungsRichtungTyp.STOP) trains.Remove(train);
            foreach (var train in trains.RollingTrains().OrderByDescending(t => t.CanTMoveCounter))
            {
                train.Move();

                if (train.IsStuck)
                {
                    if (train.CurrentBlockSegment.Train.StartLocation.BlockSegments.Contains(train.CurrentBlockSegment))
                    {
                        trains.Remove(train);
                        foreach (var atrain in trains.RollingTrains())
                        {
                            atrain.ResetStuck();
                        }
                        break;
                    }
                }

            }
            Refresh();
        }
        Changed?.Invoke();
    }
    public void AddRb80()
    {
        Add("RB80", Plan(true, ExampleStreckenFactory.WestBahnhof, ExampleStreckenFactory.Gueterbahnhof,
            ExampleStreckenFactory.WestBahnhof, ExampleStreckenFactory.OstBahnhof), ExampleStreckenFactory.OstBahnhof, 2);
    }
    public void AddFreight()
    {
        Add("Güterzeug", Plan(false, ExampleStreckenFactory.WestBahnhof, ExampleStreckenFactory.Gueterbahnhof),
            ExampleStreckenFactory.OstBahnhof, 5);
    }
    public void AddS07()
    {
        Add("S 07", Plan(false, ExampleStreckenFactory.OstBahnhof), ExampleStreckenFactory.WestBahnhof, 1);
    }
    private void Add(string name, StreckenplanAbschnitt plan, Haltestelle start, int priority)
    {
        lock (gate)
        {
            trains.Add(shadow.CreateTrain(name, plan, start, priority));
            InsertFromShadow();
            Refresh();
        }
        Changed?.Invoke();
    }
    private static StreckenplanAbschnitt Plan(bool circular, params Haltestelle[] destinations)
    {
        var parts = destinations.Select(d => new StreckenplanAbschnitt { Ziel = d }).ToList();
        for (var i = 0; i < parts.Count - 1; i++) parts[i].NächsterAbschnitt = parts[i + 1];
        if (circular) parts[^1].NächsterAbschnitt = parts[0];
        return parts[0];
    }
    private void InsertFromShadow()
    {
        foreach (var train in shadow.Trains().ToList())
        {
            var next = train.StartLocation?.BlockSegments.FirstOrDefault(s => s.IstFrei);
            if (next != null) shadow.ExitSchattenBahnhof(train, next);
        }
    }
    private void Refresh() => Tiles = TrackLayout.Create(ExampleStreckenFactory.WestBahnhof.BlockSegments);
    public void Dispose() => timer.Dispose();
}