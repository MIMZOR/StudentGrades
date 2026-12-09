using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace StudentGrades.Converters;

public class GradeToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        => value is int g
            ? g switch
            {
                2 => Brushes.IndianRed,
                3 => Brushes.Orange,
                4 => Brushes.Goldenrod,
                5 => Brushes.SeaGreen,
                _ => Brushes.Gray
            }
            : Brushes.Gray;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}