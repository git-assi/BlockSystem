using BlockSystemLib.Factories;
using BlockSystemLib.Model;
using BlockSystemLib.Model.Location;
using BlockSystemLib.Model.Streckenplan;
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
            SchattenBahnhof.InsertTrainFromSchattenBahnhof(shadow);
            TrainCollection.Tick(trains);            
            Refresh();
        }
        Changed?.Invoke();
    }
    public void AddRb80()
    {
        var streckenplanStart = StreckenplanController.ErstelleStreckenplan(true,
                                                            ExampleStreckenFactory.OstBahnhof,
                                                            ExampleStreckenFactory.WestBahnhof,
                                                            ExampleStreckenFactory.Gueterbahnhof,
                                                            ExampleStreckenFactory.WestBahnhof,
                                                            ExampleStreckenFactory.OstBahnhof
                                                        );

        SchattenBahnhof.ErzeugeZug(streckenplanStart, "Regio", shadow, trains);
    }
    public void AddFreight()
    {
        var streckenplanStart = StreckenplanController.ErstelleStreckenplan(false,
                                                             ExampleStreckenFactory.OstBahnhof,
                                                             ExampleStreckenFactory.WestBahnhof,
                                                             ExampleStreckenFactory.Gueterbahnhof
                                                         );

        SchattenBahnhof.ErzeugeZug(streckenplanStart, "Güterzeug", shadow, trains);
    }
    public void AddS07()
    {
        var streckenplanStart = StreckenplanController.ErstelleStreckenplan(false,
                                                            ExampleStreckenFactory.WestBahnhof,
                                                            ExampleStreckenFactory.OstBahnhof
                                                        );

        SchattenBahnhof.ErzeugeZug(streckenplanStart, "S-Bahn", shadow, trains);
    }
    
    private void Refresh() => Tiles = TrackLayout.Create(ExampleStreckenFactory.WestBahnhof.BlockSegments);
    public void Dispose() => timer.Dispose();
}