using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;

namespace Projecte1_WPF_
{
    // Help window (Help in the title bar, or F1): how to use the app, its features and keys. Text only, in the XAML.
    // Non-modal, so it can stay open beside the map; Esc closes it. Contents on the left (Nav), always shown; the entry
    // of the part being read is bold
    public partial class HelpWindow : Window
    {
        private static readonly Brush CurrentInk = new SolidColorBrush(Color.FromRgb(0x0E, 0x3B, 0x39));

        private readonly List<Hyperlink> _nav = new List<Hyperlink>();   // contents entries, top to bottom
        private Hyperlink _current;
        private string _jumpedTo;      // entry clicked last: stays bold while the window rests where the jump left it
        private double _jumpOffset = -1;

        public HelpWindow()
        {
            InitializeComponent();
            Charts.UseSoftwareRendering(this);   // as the other windows: over the ArcGIS scene it sometimes stayed blank
            foreach (TextBlock line in Nav.Children.OfType<TextBlock>())
                _nav.AddRange(line.Inlines.OfType<Hyperlink>());
            Loaded += (s, e) => { Scroll.Focus(); MarkCurrent(); };  // the arrow keys and Page Up / Down scroll it at once
        }

        private double TopOf(FrameworkElement target) =>
            target.TransformToAncestor(Body).Transform(new Point(0, 0)).Y + Body.Margin.Top;

        // A link's Tag names a heading or item: scroll so it sits at the top of the window (BringIntoView would only
        // make it visible, often at the bottom)
        private void Link_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is Hyperlink link) || !(FindName(link.Tag as string) is FrameworkElement target))
                return;
            double offset = Math.Min(Math.Max(0, TopOf(target) - 8), Scroll.ScrollableHeight);
            _jumpedTo = link.Tag as string;
            _jumpOffset = offset;
            Scroll.ScrollToVerticalOffset(offset);
            MarkCurrent();

            // Near the end the window cannot scroll that far, so the line reached is tinted for a moment (app teal tint)
            if (target is TextBlock text)
            {
                var tint = new SolidColorBrush(Color.FromRgb(0xDC, 0xEB, 0xE9));
                text.Background = tint;
                tint.BeginAnimation(Brush.OpacityProperty,
                    new System.Windows.Media.Animation.DoubleAnimation(1, 0, TimeSpan.FromSeconds(1.6))
                    { BeginTime = TimeSpan.FromSeconds(0.4) });
            }
        }

        private void Scroll_ScrollChanged(object sender, ScrollChangedEventArgs e)
        {
            if (_jumpOffset >= 0 && Math.Abs(Scroll.VerticalOffset - _jumpOffset) > 1)
                _jumpedTo = null;   // scrolled by hand since the jump
            MarkCurrent();
        }

        // The entry of the part at the top of the window (the last one whose target starts above it); after a jump, the
        // entry clicked, which near the end may not reach the top
        private void MarkCurrent()
        {
            Hyperlink current = _jumpedTo == null ? null : _nav.FirstOrDefault(l => (string)l.Tag == _jumpedTo);
            if (current == null)
            {
                double line = Scroll.VerticalOffset + 24;
                foreach (Hyperlink link in _nav)
                    if (FindName(link.Tag as string) is FrameworkElement target && target.IsLoaded && TopOf(target) <= line)
                        current = link;
                current = current ?? _nav.FirstOrDefault();
            }
            if (current == _current)
                return;
            if (_current != null)
            {
                _current.FontWeight = FontWeights.Normal;
                _current.ClearValue(TextElement.ForegroundProperty);
            }
            _current = current;
            if (_current != null)
            {
                _current.FontWeight = FontWeights.Bold;
                _current.Foreground = CurrentInk;
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.Key == Key.Escape || e.Key == Key.F1)
            {
                Close();
                e.Handled = true;
                return;
            }
            base.OnKeyDown(e);
        }
    }
}
