using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace CanvasTest.Controls
{
    public partial class TrackControlGeneric
    {

        // Norden
        public bool N
        {
            get => (bool)GetValue(NProperty);
            set => SetValue(NProperty, value);
        }

        public static readonly DependencyProperty NProperty =
            DependencyProperty.Register(
                nameof(N),
                typeof(bool),
                typeof(TrackControlGeneric),
                new PropertyMetadata(false, OnTrackChanged));


        // Nordost
        public bool NO
        {
            get => (bool)GetValue(NOProperty);
            set => SetValue(NOProperty, value);
        }

        public static readonly DependencyProperty NOProperty =
            DependencyProperty.Register(
                nameof(NO),
                typeof(bool),
                typeof(TrackControlGeneric),
                new PropertyMetadata(false, OnTrackChanged));


        // Ost
        public bool O
        {
            get => (bool)GetValue(OProperty);
            set => SetValue(OProperty, value);
        }

        public static readonly DependencyProperty OProperty =
            DependencyProperty.Register(
                nameof(O),
                typeof(bool),
                typeof(TrackControlGeneric),
                new PropertyMetadata(false, OnTrackChanged));


        // Südost
        public bool SO
        {
            get => (bool)GetValue(SOProperty);
            set => SetValue(SOProperty, value);
        }

        public static readonly DependencyProperty SOProperty =
            DependencyProperty.Register(
                nameof(SO),
                typeof(bool),
                typeof(TrackControlGeneric),
                new PropertyMetadata(false, OnTrackChanged));


        // Süden
        public bool S
        {
            get => (bool)GetValue(SProperty);
            set => SetValue(SProperty, value);
        }

        public static readonly DependencyProperty SProperty =
            DependencyProperty.Register(
                nameof(S),
                typeof(bool),
                typeof(TrackControlGeneric),
                new PropertyMetadata(false, OnTrackChanged));


        // Südwest
        public bool SW
        {
            get => (bool)GetValue(SWProperty);
            set => SetValue(SWProperty, value);
        }

        public static readonly DependencyProperty SWProperty =
            DependencyProperty.Register(
                nameof(SW),
                typeof(bool),
                typeof(TrackControlGeneric),
                new PropertyMetadata(false, OnTrackChanged));


        // West
        public bool W
        {
            get => (bool)GetValue(WProperty);
            set => SetValue(WProperty, value);
        }

        public static readonly DependencyProperty WProperty =
            DependencyProperty.Register(
                nameof(W),
                typeof(bool),
                typeof(TrackControlGeneric),
                new PropertyMetadata(false, OnTrackChanged));


        // Nordwest
        public bool NW
        {
            get => (bool)GetValue(NWProperty);
            set => SetValue(NWProperty, value);
        }

        public static readonly DependencyProperty NWProperty =
            DependencyProperty.Register(
                nameof(NW),
                typeof(bool),
                typeof(TrackControlGeneric),
                new PropertyMetadata(false, OnTrackChanged));


        private void DrawTrack()
        {
            if (TrackCanvas == null)
                return;

            TrackCanvas.Children.Clear();

            const double centerX = 50;
            const double centerY = 50;

            if (N)
                AddLine(centerX, centerY, 50, 0);

            if (NO)
                AddLine(centerX, centerY, 100, 0);

            if (O)
                AddLine(centerX, centerY, 100, 50);

            if (SO)
                AddLine(centerX, centerY, 100, 100);

            if (S)
                AddLine(centerX, centerY, 50, 100);

            if (SW)
                AddLine(centerX, centerY, 0, 100);

            if (W)
                AddLine(centerX, centerY, 0, 50);

            if (NW)
                AddLine(centerX, centerY, 0, 0);

            if (IstEndstueck)
            {
                DrawEndMarker();
            }

            // Ganz zum Schluss zeichnen,
            // damit das Icon über den Gleislinien liegt.
            if (IstBelegt)
            {
                DrawTrain();
            }
        }

        private void DrawTrain()
        {
            // Zug-Icon
            var train = new TextBlock
            {
                Text = "🚂",
                FontSize = 28,
                Foreground = Brushes.Black,
                RenderTransformOrigin = new Point(0.5, 0.5)
            };

            if (ZugFaehrtRueckwaerts)
            {
                train.RenderTransform = new ScaleTransform(-1, 1);
            }

            Canvas.SetLeft(train, 35);
            Canvas.SetTop(train, 25);

            Panel.SetZIndex(train, 100);
            TrackCanvas.Children.Add(train);


            // Zugname
            if (!string.IsNullOrWhiteSpace(ZugName))
            {
              
                var name = new TextBlock
                {
                    Text = ZugName,
                    FontSize = 11,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.Black,
                    Background = Brushes.Gray,
                    TextAlignment = TextAlignment.Center,                    
                };

                Canvas.SetLeft(name, 25);
                Canvas.SetTop(name, 65);

                Panel.SetZIndex(name, 101);
                TrackCanvas.Children.Add(name);
            }
        }

        private void DrawEndMarker()
        {
            const double markerSize = 10;


            AddLine(
                50,
                50 - markerSize,
                50,
                50 + markerSize);

        }

        private void AddLine(
     double x1,
     double y1,
     double x2,
     double y2)
        {
            Brush farbe = Brushes.Black;

            if (IstBelegt)
                farbe = Brushes.Orange;

            if (IstStoerung)
                farbe = Brushes.Red;

            Line line = new Line
            {
                X1 = x1,
                Y1 = y1,
                X2 = x2,
                Y2 = y2,

                Stroke = farbe,
                StrokeThickness = 6,

                StrokeStartLineCap = PenLineCap.Round,
                StrokeEndLineCap = PenLineCap.Round
            };

            TrackCanvas.Children.Add(line);
        }

    }
}
