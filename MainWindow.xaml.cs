using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace GameWPF
{
    public partial class MainWindow : Window
    {
        private const int TotalPairs = 10;
        private readonly Random _random = new();
        private readonly List<string> _animalEmojis = new()
        {
            "🐶","🐶","🐱","🐱","🐻","🐻","🐼","🐼","🐨","🐨",
            "🦁","🦁","🐷","🐷","🐸","🐸","🐵","🐵","🐔","🐔"
        };

        private TextBlock? _lastClicked;
        private bool _findingMatch;

        private readonly DispatcherTimer _timer = new();
        private int _tenthsElapsed;
        private int _matchesFound;

        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
            SetUpGame();
        }

        private void InitializeTimer()
        {
            _timer.Interval = TimeSpan.FromSeconds(0.1);
            _timer.Tick += Timer_Tick;
        }

        private void SetUpGame()
        {
            List<string> emojis = new(_animalEmojis);
            _matchesFound = 0;
            _tenthsElapsed = 0;
            timeTextBlock.Text = "0.0s";

            foreach (var textBlock in mainGrid.Children.OfType<TextBlock>())
            {
                if (textBlock.Name == "timeTextBlock")
                    continue;

                int index = _random.Next(emojis.Count);
                textBlock.Text = emojis[index];
                emojis.RemoveAt(index);

                textBlock.Visibility = Visibility.Visible;
                textBlock.MouseDown += TextBlock_MouseDown;
            }

            _timer.Start();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _tenthsElapsed++;
            timeTextBlock.Text = $"{_tenthsElapsed / 10F:0.0}s";

            if (_matchesFound == TotalPairs)
            {
                _timer.Stop();
                timeTextBlock.Text += " — Play again?";
            }
        }

        private void TextBlock_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is not TextBlock clicked ||
                clicked.Visibility != Visibility.Visible ||
                clicked == _lastClicked)
                return;

            if (!_findingMatch)
            {
                clicked.Visibility = Visibility.Hidden;
                _lastClicked = clicked;
                _findingMatch = true;
                return;
            }

            if (clicked.Text == _lastClicked!.Text)
            {
                clicked.Visibility = Visibility.Hidden;
                _findingMatch = false;
                _matchesFound++;
                return;
            }

            _lastClicked.Visibility = Visibility.Visible;
            _findingMatch = false;
        }

        private void TimeTextBlock_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (_matchesFound == TotalPairs)
                SetUpGame();
        }
    }
}
