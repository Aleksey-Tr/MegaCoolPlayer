using System.Drawing;

namespace Player.Services
{
    public enum ThemeType
    {
        Light,
        Dark
    }

    public class ThemeColors
    {
        public Color Background { get; set; }
        public Color PanelBackground { get; set; }
        public Color ButtonBackground { get; set; }
        public Color ButtonHoverBackground { get; set; }
        public Color TextPrimary { get; set; }
        public Color TextSecondary { get; set; }
        public Color TrackBarBackground { get; set; }
        public Color TrackBarThumb { get; set; }
    }

    public class ThemeManager
    {
        private ThemeType _currentTheme = ThemeType.Dark;

        public ThemeType CurrentTheme
        {
            get => _currentTheme;
            set
            {
                if (_currentTheme != value)
                {
                    _currentTheme = value;
                    ThemeChanged?.Invoke();
                }
            }
        }

        public event Action? ThemeChanged;

        public ThemeColors GetCurrentThemeColors()
        {
            return _currentTheme == ThemeType.Dark ? GetDarkTheme() : GetLightTheme();
        }

        public void ToggleTheme()
        {
            CurrentTheme = CurrentTheme == ThemeType.Dark ? ThemeType.Light : ThemeType.Dark;
        }

        private ThemeColors GetDarkTheme()
        {
            return new ThemeColors
            {
                Background = Color.FromArgb(18, 18, 18),
                PanelBackground = Color.FromArgb(30, 30, 30),
                ButtonBackground = Color.FromArgb(50, 50, 50),
                ButtonHoverBackground = Color.FromArgb(70, 70, 70),
                TextPrimary = Color.White,
                TextSecondary = Color.FromArgb(200, 200, 200),
                TrackBarBackground = Color.FromArgb(40, 40, 40),
                TrackBarThumb = Color.FromArgb(100, 100, 100)
            };
        }

        private ThemeColors GetLightTheme()
        {
            return new ThemeColors
            {
                Background = Color.FromArgb(245, 245, 245),
                PanelBackground = Color.FromArgb(255, 255, 255),
                ButtonBackground = Color.FromArgb(240, 240, 240),
                ButtonHoverBackground = Color.FromArgb(220, 220, 220),
                TextPrimary = Color.FromArgb(30, 30, 30),
                TextSecondary = Color.FromArgb(100, 100, 100),
                TrackBarBackground = Color.FromArgb(220, 220, 220),
                TrackBarThumb = Color.FromArgb(150, 150, 150)
            };
        }
    }
}

