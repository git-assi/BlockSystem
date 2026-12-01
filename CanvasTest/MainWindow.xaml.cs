using BlockSystemLib.Factories;
using BlockSystemLib.Model;
using BlockSystemLib.Model.Block;
using CanvasTest.Controls;
using CanvasTest.Model;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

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

        private void _trainCollection_TrainAdded(object? sender, TrainAddedEventArgs e)
        {

        }




        private void Refresh()
        {
            TrackCanvas.Children.Clear();

            var positionen = new List<AbschnittPosition>();

            // Startabschnitt suchen:
            // Ein Startabschnitt hat keinen Vorgänger.
          

            
            var start = new BlockSegment() { Name = "StartBlock" };

            start.BlocksNext.AddRange(ExampleStreckenFactory.WestBahnhof.BlockSegments);


            Controller.BerechnePositionen(start, 0, 0, positionen);
            positionen.Remove(positionen.First((p => p.BlockSeg == start)));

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
            InsertTrainFromSchattenBahnhof();

            var newTrains = _trainCollection.NewTrains();
            foreach (var train in newTrains)
            {
                train.FindRichtung();
            }

            foreach (var train in _trainCollection.ArrviedTrains())
            {
                Debug.WriteLine($"Angekommen{train.Name}");
                train.SetDestinationReached();
            }

            foreach (var trainViewModel in _trainCollection.RollingTrains())
            {
                trainViewModel.Move();
            }
            Refresh();
        }

        private void InsertTrainFromSchattenBahnhof()
        {
            foreach (var train in _schattenBahnhof.Trains())
            {
                if (train.StartLocation.BlockSegments.Any(s => s.IstFrei))
                {
                    _schattenBahnhof.ExitSchattenBahnhof(train, train.StartLocation.BlockSegments.First(s => s.IstFrei));
                }
                else
                {
                    Debug.WriteLine($"{train.Name} {train.Prio} verbleibt im SB");
                }
            }
        }

        private void NetzButton_Click(object sender, RoutedEventArgs e)
        {

            var train = _schattenBahnhof.CreateTrain("RB80", ExampleStreckenFactory.WestBahnhof, ExampleStreckenFactory.OstBahnhof);
            _trainCollection.Add(train);
            InsertTrainFromSchattenBahnhof();
            Refresh();
        }

        private void TickButton_Click(object sender, RoutedEventArgs e)
        {
            var train = _schattenBahnhof.CreateTrain("S 07", ExampleStreckenFactory.OstBahnhof, ExampleStreckenFactory.WestBahnhof);
            _trainCollection.Add(train);
            InsertTrainFromSchattenBahnhof();
            Refresh();
        }    
    }
}