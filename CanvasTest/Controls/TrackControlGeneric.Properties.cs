using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace CanvasTest.Controls
{
    public partial class TrackControlGeneric
    {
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

        public static readonly DependencyProperty ZugFaehrtRueckwaertsProperty =
    DependencyProperty.Register(
        nameof(ZugFaehrtRueckwaerts),
        typeof(bool),
        typeof(TrackControlGeneric),
        new PropertyMetadata(false, OnTrackChanged));

        public bool ZugFaehrtRueckwaerts
        {
            get => (bool)GetValue(ZugFaehrtRueckwaertsProperty);
            set => SetValue(ZugFaehrtRueckwaertsProperty, value);
        }

        public static readonly DependencyProperty ZugNameProperty =
    DependencyProperty.Register(
        nameof(ZugName),
        typeof(string),
        typeof(TrackControlGeneric),
        new PropertyMetadata(null, OnTrackChanged));

        public string? ZugName
        {
            get => (string?)GetValue(ZugNameProperty);
            set => SetValue(ZugNameProperty, value);
        }

        public static readonly DependencyProperty IstBelegtProperty =
      DependencyProperty.Register(
          nameof(IstBelegt),
          typeof(bool),
          typeof(TrackControlGeneric),
          new PropertyMetadata(false, OnTrackChanged));

        public bool IstBelegt
        {
            get => (bool)GetValue(IstBelegtProperty);
            set => SetValue(IstBelegtProperty, value);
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

    }
}
