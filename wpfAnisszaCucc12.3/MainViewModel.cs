using System.Windows;

namespace wpfAnisszaCucc12._3
{
    public class MainViewModel : ViewModelBase
    {
        private string _text = string.Empty;
        private bool _isBold = false;
        private bool _isUpperCase = false;
        private string _backgroundColor = "White";
        private string _foregroundColor = "Black";

        public string Text
        {
            get { return _text; }
            set
            {
                _text = value;
                OnPropertyChanged(nameof(Text));
                OnPropertyChanged(nameof(TextLength));
            }
        }

        public bool IsBold
        {
            get { return _isBold; }
            set
            {
                _isBold = value;
                OnPropertyChanged(nameof(IsBold));
                OnPropertyChanged(nameof(TextWeight));
            }
        }

        public FontWeight TextWeight
        {
            get { return IsBold ? FontWeights.Bold : FontWeights.Normal; }
        }

        public bool IsUpperCase
        {
            get { return _isUpperCase; }
            set
            {
                _isUpperCase = value;
                OnPropertyChanged(nameof(IsUpperCase));
                OnPropertyChanged(nameof(DisplayText));
            }
        }
        public string DisplayText
        {
            get { return _isUpperCase ? _text.ToUpper() : _text; }
        }
        public bool _isItalic;
        public bool IsItalic 
        {
            get { return _isItalic; }
            set
            {
                _isItalic = value;
                OnPropertyChanged(nameof(IsItalic));
                OnPropertyChanged(nameof(TextStyle));
            }
        }
        public FontStyle TextStyle 
        {
            get { return _isItalic ? FontStyles.Italic : FontStyles.Normal; }
        }
        public bool _isUnderline;
        public bool IsUnderline 
        {
            get { return _isUnderline; }
            set
            {
                _isUnderline = value;
                OnPropertyChanged(nameof(IsUnderline));
                OnPropertyChanged(nameof(TextDecoration));
            }
        }

        public TextDecorationCollection? TextDecoration
        {
            get { return IsUnderline ? TextDecorations.Underline : null; }
        }

        public string BackgroundColor
        {
            get { return _backgroundColor; }
            set
            {
                _backgroundColor = value;
                OnPropertyChanged(nameof(BackgroundColor));
            }
        }
        public string ForegroundColor
        {
            get { return _foregroundColor; }
            set
            {
                _foregroundColor = value;
                OnPropertyChanged(nameof(ForegroundColor));
            }
        }
        private int _fontSize;
        public int FontSize
        {
            get { return _fontSize; }
            set
            {
                _fontSize = value;
                OnPropertyChanged(nameof(FontSize));
            }
        }
        public int TextLength
        {
            get { return _text.Length; }
        }   

    }
}
