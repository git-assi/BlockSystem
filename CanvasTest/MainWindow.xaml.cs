using BlockSystemLib.Factories;
using BlockSystemLib.Model;
using BlockSystemLib.Model.Block;
using BlockSystemLib.Model.Location;
using BlockSystemLib.Model.Streckenplan;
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

            BerechnePositionen(positionen);

            foreach (var position in positionen)
            {
                var track = Controller.ErzeugeTrackControl(position.BlockSeg, positionen);
                Canvas.SetLeft(track, 50 + position.Spalte * 100);
                Canvas.SetTop(track, 100 + position.Ebene * 100);
                TrackCanvas.Children.Add(track);
            }
        }

        private void BerechnePositionen(List<AbschnittPosition> positionen)
        {
            // künstlicher Startabschnitt:
            var start = new BlockSegment() { Name = "StartBlock" };
            start.BlocksNext.AddRange(ExampleStreckenFactory.WestBahnhof.BlockSegments);

            Controller.BerechnePositionen(start, 0, 0, positionen);

            //Startabschnitt entfernen
            positionen.Remove(positionen.First(p => p.BlockSeg == start));
        }

        private void TestButton_Click(object sender, RoutedEventArgs e)
        {
            var timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(500)
            };

            timer.Tick += (sender, e) =>
            {
                SchattenBahnhof.InsertTrainFromSchattenBahnhof(_schattenBahnhof);
                TrainCollection.Tick(_trainCollection);                
                Refresh();
            };

            timer.Start();


        }

        private void NetzButton_Click(object sender, RoutedEventArgs e)
        {
            var streckenplanStart = StreckenplanController.ErstelleStreckenplan(true,
                                                            ExampleStreckenFactory.OstBahnhof,
                                                            ExampleStreckenFactory.WestBahnhof,
                                                            ExampleStreckenFactory.Gueterbahnhof,
                                                            ExampleStreckenFactory.WestBahnhof,
                                                            ExampleStreckenFactory.OstBahnhof
                                                        );

            SchattenBahnhof.ErzeugeZug(streckenplanStart, "Regio", _schattenBahnhof, _trainCollection);
        }

        

        private void TickButton_Click(object sender, RoutedEventArgs e)
        {
            /*var streckenplanStart = ErstelleStreckenplan(false,
                                                            ExampleStreckenFactory.OstBahnhof,
                                                            ExampleStreckenFactory.WestBahnhof,                                                            
                                                            ExampleStreckenFactory.OstBahnhof
                                                        );*/

            var streckenplanStart = StreckenplanController.ErstelleStreckenplan(false,
                                                            ExampleStreckenFactory.WestBahnhof,
                                                            ExampleStreckenFactory.OstBahnhof
                                                        );

            SchattenBahnhof.ErzeugeZug(streckenplanStart, "S-Bahn", _schattenBahnhof, _trainCollection);
        }

        private void NetzGüt_Click(object sender, RoutedEventArgs e)
        {
            var streckenplanStart = StreckenplanController.ErstelleStreckenplan(false,
                                                            ExampleStreckenFactory.OstBahnhof,
                                                            ExampleStreckenFactory.WestBahnhof,
                                                            ExampleStreckenFactory.Gueterbahnhof
                                                        );

            SchattenBahnhof.ErzeugeZug(streckenplanStart, "Güterzeug", _schattenBahnhof, _trainCollection);
        }
    }
}