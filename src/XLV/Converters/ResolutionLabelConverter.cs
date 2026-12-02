using System.Globalization;
using System.Windows.Data;

namespace XLV.Converters;

public sealed class ResolutionLabelConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is double d ? (d >= 2560 ? "Native" : $"{d:0} px") : "";

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
