using System.Windows;
using System.Windows.Controls;

namespace CanvasTest.Controls
{
    public partial class TrackControlGeneric : UserControl
    {
        public TrackControlGeneric()
        {
            InitializeComponent();
            DrawTrack();
        }



        private static void OnTrackChanged(
            DependencyObject d,
            DependencyPropertyChangedEventArgs e)
        {
            if (d is TrackControlGeneric track)
            {
                track.DrawTrack();
            }
        }

    }
}