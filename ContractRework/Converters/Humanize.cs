namespace ContractRework;

public sealed class Humanize : MarkupExtension, IValueConverter
{
  public override object ProvideValue(IServiceProvider serviceProvider) => this;

  public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value switch
  {
    double number => number.ToMetric(),
    int number => number.ToMetric(),
    TimeSpan timeSpan => timeSpan.Humanize(),
    _ => value
  };

  public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();
}