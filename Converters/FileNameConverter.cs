using System.Globalization;

namespace playground_anon.Converters;

public class FileNameConverter : IValueConverter
{
    public object? Convert(object? value, Type? targetType, object? parameter, CultureInfo? culture)
    {
        if (value is string filePath)
        {
            return Path.GetFileName(filePath);
        }
        return value;
    }

    public object? ConvertBack(object? value, Type? targetType, object? parameter, CultureInfo? culture)
    {
        throw new NotImplementedException();
    }
}
