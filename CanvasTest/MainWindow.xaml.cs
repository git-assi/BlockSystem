using BlockSystemLib.Factories;
using BlockSystemLib.Model;
using BlockSystemLib.Model.Block;
using CanvasTest.Controls;
using CanvasTest.Model;
using System.Windows;
using System.Windows.Controls;

namespace CanvasTest
{
    public partial class MainWindow : Window
    {
        

        public MainWindow()
        {
            InitializeComponent();            
        }

        

        


        private void Refresh()
        {
            TrackCanvas.Children.Clear();

            var positionen = new List<AbschnittPosition>();

            // Startabschnitt suchen:
            // Ein Startabschnitt hat keinen Vorgänger.
            var start = ExampleStreckenFactory.WestBahnhof.BlockSegments.First();

            if (start == null)
                return;

            start.Train = new BlockSystemLib.Model.Train.Train() {CurrentBlockSegment = start, Name = "RB 80", Richtung = new BlockSystemLib.Model.BewegungsRichtung() { RichtungTyp = BewegungsRichtungTyp.VORWÄRTS } };

            ExampleStreckenFactory.OstBahnhof.BlockSegments.First().Train = new BlockSystemLib.Model.Train.Train() { CurrentBlockSegment = start, Name = "S 07", Richtung = new BlockSystemLib.Model.BewegungsRichtung() { RichtungTyp = BewegungsRichtungTyp.RÜCKWÄRTS } };

            Controller.BerechnePositionen(start, 0, 0, positionen);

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
            ExampleStreckenFactory.CreateExampleStrecke3auf1();
            Refresh();
        }



        private void NetzButton_Click(object sender, RoutedEventArgs e)
        {

            
            

        }

        private void TickButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}