using BlockSystemLib.Factories;
using BlockSystemLib.Model.Block;
using CanvasTest.Controls;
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

        public class AbschnittPosition
        {
            public BlockSegment BlockSeg { get; set; }

            public int Spalte { get; set; }

            public int Ebene { get; set; }
        }

        private void BerechnePositionen(BlockSegment blockSeg, int spalte, int ebene, List<AbschnittPosition> positionen)
        {
            if (positionen.Any(x => x.BlockSeg == blockSeg))
                return;

            positionen.Add(new AbschnittPosition
            {
                BlockSeg = blockSeg,
                Spalte = spalte,
                Ebene = ebene
            });

            if (blockSeg.BlocksNext.Count > 3)
            {
                throw new InvalidOperationException(
                    $"Abschnitt {blockSeg.Name} hat mehr als drei Nachfolger.");
            }

            for (int i = 0; i < blockSeg.BlocksNext.Count; i++)
            {
                int neueEbene = i switch
                {
                    0 => ebene,       // Mitte
                    1 => ebene + 1,   // unten
                    2 => ebene - 1,   // oben
                    _ => throw new InvalidOperationException()
                };

                BerechnePositionen(
                    blockSeg.BlocksNext[i],
                    spalte + 1,
                    neueEbene,
                    positionen);
            }
        }

        private void SetzeVerbindung(TrackControlGeneric track, AbschnittPosition eigenePosition, AbschnittPosition anderePosition)
        {
            int deltaSpalte = anderePosition.Spalte - eigenePosition.Spalte;
            int deltaEbene = anderePosition.Ebene - eigenePosition.Ebene;


            // Westen
            if (deltaSpalte < 0 && deltaEbene == 0)
                track.W = true;

            // Nordwesten
            else if (deltaSpalte < 0 && deltaEbene < 0)
                track.NW = true;

            // Südwesten
            else if (deltaSpalte < 0 && deltaEbene > 0)
                track.SW = true;


            // Osten
            else if (deltaSpalte > 0 && deltaEbene == 0)
                track.O = true;

            // Nordosten
            else if (deltaSpalte > 0 && deltaEbene < 0)
                track.NO = true;

            // Südosten
            else if (deltaSpalte > 0 && deltaEbene > 0)
                track.SO = true;


            // Norden
            else if (deltaSpalte == 0 && deltaEbene < 0)
                track.N = true;

            // Süden
            else if (deltaSpalte == 0 && deltaEbene > 0)
                track.S = true;
        }

        private TrackControlGeneric ErzeugeTrackControl(BlockSegment blockSeg, List<AbschnittPosition> positionen)
        {
            var track = new TrackControlGeneric
            {
                Name = blockSeg.Name,
                IstStoerung = false,
                IstBelegt = !blockSeg.IstFrei,                
                IstEndstueck = blockSeg.BlocksNext.Count == 0 || blockSeg.BlocksPrevious.Count == 0,
            };

            var eigenePosition = positionen.First(x => x.BlockSeg == blockSeg);

            // Vorgänger untersuchen
            foreach (var vorgaenger in blockSeg.BlocksPrevious)
            {
                var vorgaengerPosition = positionen.FirstOrDefault(x => x.BlockSeg == vorgaenger);
                if (vorgaengerPosition != null)
                {
                    SetzeVerbindung(track, eigenePosition, vorgaengerPosition);
                }
                else
                {
                    int i = 0;
                }

            }

            // Nachfolger untersuchen
            foreach (var nachfolger in blockSeg.BlocksNext)
            {
                var nachfolgerPosition = positionen.FirstOrDefault(x => x.BlockSeg == nachfolger);
                if (nachfolgerPosition != null)
                {
                    SetzeVerbindung(track, eigenePosition, nachfolgerPosition);
                }
                else
                {
                    int i = 0;
                }
            }

            return track;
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

            start.Train = new BlockSystemLib.Model.Train.Train() {CurrentBlockSegment = start, Name = "Test" };

            BerechnePositionen(start, 0, 0, positionen);

            foreach (var position in positionen)
            {
                var track = ErzeugeTrackControl(position.BlockSeg, positionen);

                Canvas.SetLeft(track, 50 + position.Spalte * 100);

                Canvas.SetTop(track, 100 + position.Ebene * 100);

                TrackCanvas.Children.Add(track);
            }
        }


        private void TestButton_Click(object sender, RoutedEventArgs e)
        {
            Refresh();
        }





        private void NetzButton_Click(object sender, RoutedEventArgs e)
        {

            ExampleStreckenFactory.CreateExampleStrecke3auf1();

            //_trainCollection.Add(new TrainViewModel(ExampleStreckenFactory.weiche5.Train));

            foreach (var akt in ExampleStreckenFactory.WestBahnhof.BlockSegments)
            {
                var x = akt.Name;
            }

        }

        private void TickButton_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}