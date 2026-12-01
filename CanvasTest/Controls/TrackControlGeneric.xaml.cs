using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace CanvasTest.Controls
{
    public partial class TrackControlGeneric : UserControl
    {
        public TrackControlGeneric()
        {
            InitializeComponent();
            DrawTrack();
        }

        public static readonly DependencyProperty NameProperty =
    DependencyProperty.Register(
        nameof(Name),
        typeof(string),
        typeof(TrackControlGeneric),
        new PropertyMetadata(string.Empty));

        public string Name
        {
            get => (string)GetValue(NameProperty);
            set => SetValue(NameProperty, value);
        }


        public static readonly DependencyProperty BelegtProperty =
    DependencyProperty.Register(
        nameof(IstBelegt),
        typeof(bool),
        typeof(TrackControlGeneric),
        new PropertyMetadata(false, OnTrackChanged));

        public bool IstBelegt
        {
            get => (bool)GetValue(BelegtProperty);
            set => SetValue(BelegtProperty, value);
        }


        public static readonly DependencyProperty StoerungProperty =
            DependencyProperty.Register(
                nameof(IstStoerung),
                typeof(bool),
                typeof(TrackControlGeneric),
                new PropertyMetadata(false, OnTrackChanged));

        public bool IstStoerung
        {
            get => (bool)GetValue(StoerungProperty);
            set => SetValue(StoerungProperty, value);
        }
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


        private static void OnTrackChanged(
            DependencyObject d,
            DependencyPropertyChangedEventArgs e)
        {
            if (d is TrackControlGeneric track)
            {
                track.DrawTrack();
            }
        }

        public static readonly DependencyProperty IstEndstueckProperty =
    DependencyProperty.Register(
        nameof(IstEndstueck),
        typeof(bool),
        typeof(TrackControlGeneric),
        new PropertyMetadata(false, OnTrackChanged));

        public bool IstEndstueck
        {
            get => (bool)GetValue(IstEndstueckProperty);
            set => SetValue(IstEndstueckProperty, value);
        }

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


            // Abschlussmarkierung
            if (IstEndstueck)
            {
                DrawEndMarker();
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