using BlockSystemLib.Factories;
using BlockSystemLib.Model;
using BlockSystemLib.Model.Block;
using BlockSystemLib.Model.Location;
using CanvasTest.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace CanvasTest
{
    public partial class MainWindow : Window
    {

        private TrainCollection _trainCollection;
        private SchattenBahnhof _schattenBahnhof = new();

        public MainWindow()
        {
            InitializeComponent();
            _trainCollection = new();
            _trainCollection.TrainAdded += _trainCollection_TrainAdded;

            ExampleStreckenFactory.CreateExampleStrecke3in1();

            Refresh();
        }

        private void _trainCollection_TrainAdded(object? sender, TrainChangedEventArgs e)
        {

        }




        private void Refresh()
        {
            TrackCanvas.Children.Clear();

            var positionen = new List<AbschnittPosition>();

            // künstlicher Startabschnitt:
            var start = new BlockSegment() { Name = "StartBlock" };
            start.BlocksNext.AddRange(ExampleStreckenFactory.WestBahnhof.BlockSegments);

            Controller.BerechnePositionen(start, 0, 0, positionen);

            //Startabschnitt entfernen
            positionen.Remove(positionen.First(p => p.BlockSeg == start));


            foreach (var position in positionen)
            {
                var track = Controller.ErzeugeTrackControl(position.BlockSeg, positionen);

                Canvas.SetLeft(track, 50 + position.Spalte * 100);

                Canvas.SetTop(track, 100 + position.Ebene * 100);

                TrackCanvas.Children.Add(track);
            }
        }


        private void TestButton_Click(object sender, RoutedEventArgs e)
        {
            var timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(500)
            };

            timer.Tick += (sender, e) =>
            {
                InsertTrainFromSchattenBahnhof();

                foreach (var train in _trainCollection.NewTrains())
                {
                    train.FindRichtung();
                }

                foreach (var train in _trainCollection.ArrviedTrains())
                {
                    WriteLine($"Angekommen{train.Name}");
                    if (train.SetDestinationReached() == BewegungsRichtungTyp.STOP)
                    {
                        _trainCollection.Remove(train);
                    }

                }

                foreach (var train in _trainCollection.RollingTrains().OrderByDescending(t => t.CanTMoveCounter))
                {
                    train.Move();

                    if (train.IsStuck)
                    {                        
                        if (train.CurrentBlockSegment.Train.StartLocation.BlockSegments.Contains(train.CurrentBlockSegment))
                        {
                            WriteLine($"{train.Name} ausgefallen");
                            _trainCollection.Remove(train);
                            foreach (var atrain in _trainCollection.RollingTrains())
                            {
                                atrain.ResetStuck();
                            }
                            break;
                        }
                    }
                }

                Refresh();
            };

            timer.Start();


        }

        private void WriteLine(string v)
        {
            txtStatus.Text = v + Environment.NewLine + txtStatus.Text;
        }

        private void InsertTrainFromSchattenBahnhof()
        {
            foreach (var train in _schattenBahnhof.Trains())
            {
                if (train.StartLocation.BlockSegments.Any(s => s.IstFrei))
                {
                    _schattenBahnhof.ExitSchattenBahnhof(train, train.StartLocation.BlockSegments.First(s => s.IstFrei));
                    WriteLine($"{train.Name} verläßt SB");
                }
                else
                {
                    WriteLine($"{train.Name} verbleibt im SB");
                }
            }
        }

        private static StreckenplanAbschnitt ErstelleStreckenplan(bool kreisVerkehr, params Haltestelle[] ziele)
        {
            var abschnitte = ziele
                .Select(ziel => new StreckenplanAbschnitt
                {
                    Ziel = ziel
                })
                .ToList();

            for (int i = 0; i < abschnitte.Count - 1; i++)
            {
                abschnitte[i].NächsterAbschnitt = abschnitte[i + 1];
            }

            if (kreisVerkehr) // Kreis schließen
            {
                abschnitte[^1].NächsterAbschnitt = abschnitte[0];
            }
            return abschnitte[0];
        }

        private void NetzButton_Click(object sender, RoutedEventArgs e)
        {
            var streckenplanStart = ErstelleStreckenplan(true,
                                                            ExampleStreckenFactory.OstBahnhof,
                                                            ExampleStreckenFactory.WestBahnhof,
                                                            ExampleStreckenFactory.Gueterbahnhof,
                                                            ExampleStreckenFactory.WestBahnhof,
                                                            ExampleStreckenFactory.OstBahnhof
                                                        );          

            ErzeugeZug(streckenplanStart, "Regio");
        }

        private void ErzeugeZug(StreckenplanAbschnitt streckenplan, string name)
        {
            int prio = Random.Shared.Next(1, 101);
            string zugName = $"{name} {_trainCollection.TrainCount} {prio}";
            var train = _schattenBahnhof.CreateTrain(zugName, streckenplan, prio);
            WriteLine($"Added {name} Startlocation: {streckenplan.Ziel.Name} to Schattenbahnhof {train.CurrentBlockSegment.Name}");
            _trainCollection.Add(train);         
        }

        private void TickButton_Click(object sender, RoutedEventArgs e)
        {
            /*var streckenplanStart = ErstelleStreckenplan(false,
                                                            ExampleStreckenFactory.OstBahnhof,
                                                            ExampleStreckenFactory.WestBahnhof,                                                            
                                                            ExampleStreckenFactory.OstBahnhof
                                                        );*/

            var streckenplanStart = ErstelleStreckenplan(false,
                                                            ExampleStreckenFactory.WestBahnhof,
                                                            ExampleStreckenFactory.OstBahnhof
                                                        );

            ErzeugeZug(streckenplanStart, "S-Bahn");
        }

        private void NetzGüt_Click(object sender, RoutedEventArgs e)
        {
            var streckenplanStart = ErstelleStreckenplan(false,
                                                            ExampleStreckenFactory.OstBahnhof,
                                                            ExampleStreckenFactory.WestBahnhof,
                                                            ExampleStreckenFactory.Gueterbahnhof
                                                        );

            ErzeugeZug(streckenplanStart, "Güterzeug");           
        }
    }
}