using System.Globalization;

namespace DancePracticeTracker.Converters;

public class MinutesToTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is int minutes)
            return $"{minutes} perc";

        return "0 perc";
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotSupportedException();
}