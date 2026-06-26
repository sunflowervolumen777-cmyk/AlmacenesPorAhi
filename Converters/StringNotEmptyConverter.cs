using System.Globalization;

namespace AlmacenesPorAhi.Converters
{
    /// <summary>
    /// Retorna true si el string NO está vacío. Útil para IsVisible.
    /// </summary>
    public class StringNotEmptyConverter : IValueConverter
    {
        public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
            => !string.IsNullOrEmpty(value as string);

        public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
