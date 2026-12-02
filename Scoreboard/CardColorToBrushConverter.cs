using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Scoreboard
{
    public class CardColorToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is CardColor cardColor)
            {
                switch (cardColor)
                {
                    case CardColor.Green:
                        return new SolidColorBrush(Color.FromArgb(0xFF, 0x3A, 0xC8, 0x2B));
                    case CardColor.Yellow:
                        return new SolidColorBrush(Color.FromArgb(0xFF, 0xF7, 0xCA, 0x16));
                    case CardColor.Red:
                        return new SolidColorBrush(Color.FromArgb(0xFF, 0xD3, 0x26, 0x28));
                    case CardColor.Black:
                        return new SolidColorBrush(Color.FromArgb(0xFF, 0x8B, 0x00, 0x00));
                }
            }

            return new SolidColorBrush(Colors.White);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
