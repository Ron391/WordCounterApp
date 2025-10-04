using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WordCounterApp
{
    // -------------------------------------------------------------------------
    // 1. STATISTIC MODEL CLASS
    // Used to hold and display the data for each of the five tiles.
    // -------------------------------------------------------------------------
    public class StatisticItem : INotifyPropertyChanged
    {
        private string _value = "0";
        public string Value
        {
            get => _value;
            set
            {
                if (_value != value)
                {
                    _value = value;
                    OnPropertyChanged(nameof(Value));
                }
            }
        }

        public string Label { get; set; }
        public string IconGlyph { get; set; } // Segoe MDL2 Assets glyph code
        public SolidColorBrush IconColor { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    // -------------------------------------------------------------------------
    // 2. MAIN WINDOW LOGIC
    // -------------------------------------------------------------------------
    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private string _inputText = "";

        public string InputText
        {
            get => _inputText;
            set
            {
                if (_inputText != value)
                {
                    _inputText = value;
                    OnPropertyChanged(nameof(InputText));
                }
            }
        }

        public List<StatisticItem> Statistics { get; set; }

        public MainWindow()
        {
            // Initialize the list of statistics with their static properties (Labels, Icons, Colors)
            Statistics = new List<StatisticItem>
            {
                new StatisticItem { Label = "WORDS", IconGlyph = "\xE762", IconColor = (SolidColorBrush)new BrushConverter().ConvertFromString("#4CAF50") }, // Green, Chart Icon
                new StatisticItem { Label = "CHARACTERS", IconGlyph = "\xE7C3", IconColor = (SolidColorBrush)new BrushConverter().ConvertFromString("#2196F3") }, // Blue, Document Icon
                new StatisticItem { Label = "SENTENCES", IconGlyph = "\xE8A4", IconColor = (SolidColorBrush)new BrushConverter().ConvertFromString("#9C27B0") }, // Purple, Question/Exclamation Mark Icon
                new StatisticItem { Label = "PARAGRAPHS", IconGlyph = "\xE8E2", IconColor = (SolidColorBrush)new BrushConverter().ConvertFromString("#FF9800") }, // Orange, Text Align Icon
                new StatisticItem { Label = "~MIN READ", IconGlyph = "\xE916", IconColor = (SolidColorBrush)new BrushConverter().ConvertFromString("#00BCD4") } // Teal, Clock/Time Icon
            };

            InitializeComponent();

            // Set the DataContext so XAML bindings work against this object
            DataContext = this;

            // Initialize counts
            UpdateCounts();
        }

        // ---------------------------------------------------------------------
        // DATA COUNTING LOGIC
        // ---------------------------------------------------------------------

        private void InputTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            // The InputText property is already updated via TwoWay binding,
            // so we just need to call the count update method.
            UpdateCounts();
        }

        private void UpdateCounts()
        {
            string text = InputText.Trim();

            // 1. Character Count
            int characterCount = text.Length;

            // 2. Word Count
            // Use regex to find sequences of word characters (\w+) separated by word boundaries (\b)
            int wordCount = Regex.Matches(text, @"\b\w+\b").Count;

            // 3. Sentence Count
            // Find periods, question marks, or exclamation marks followed by a space or the end of the string
            int sentenceCount = Regex.Matches(text, @"[.!?](\s|$)").Count;
            // Handle edge case of completely empty input
            if (string.IsNullOrWhiteSpace(text)) { sentenceCount = 0; }
            // Handle case where text exists but has no punctuation (e.g., a single phrase)
            else if (sentenceCount == 0 && wordCount > 0) { sentenceCount = 1; }


            // 4. Paragraph Count
            // Split by double newline characters, removing empty entries (standard paragraph separation)
            string[] paragraphs = text.Split(new[] { "\r\n\r\n", "\n\n" }, StringSplitOptions.RemoveEmptyEntries);
            int paragraphCount = paragraphs.Length;
            if (string.IsNullOrWhiteSpace(text)) { paragraphCount = 0; } // Ensure empty input is 0

            // 5. Min Read (assuming average reading speed of 200 Words Per Minute)
            double minRead = (double)wordCount / 200.0;
            string minReadDisplay = minRead < 1.0 ? $"{(int)(minRead * 60)} SEC" : $"{minRead:0.0} MIN";
            if (wordCount == 0) { minReadDisplay = "0"; }

            // Update the bound properties
            Statistics[0].Value = wordCount.ToString("N0");
            Statistics[1].Value = characterCount.ToString("N0");
            Statistics[2].Value = sentenceCount.ToString("N0");
            Statistics[3].Value = paragraphCount.ToString("N0");
            Statistics[4].Value = minReadDisplay;
        }

        // ---------------------------------------------------------------------
        // BUTTON EVENT HANDLERS
        // ---------------------------------------------------------------------

        private void ClearText_Click(object sender, RoutedEventArgs e)
        {
            InputText = "";
            InputTextBox.Focus();
        }

        private void CopyText_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrEmpty(InputText))
            {
                Clipboard.SetText(InputText);
            }
        }

        // ---------------------------------------------------------------------
        // INotifyPropertyChanged IMPLEMENTATION
        // ---------------------------------------------------------------------
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}

