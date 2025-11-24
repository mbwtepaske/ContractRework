using System.Text;
using Humanizer.Localisation;

namespace ContractRework;

public sealed class Humanize : MarkupExtension, IValueConverter
{
  private static readonly Dictionary<TimeUnit, Func<TimeSpan, (int, char)>> TimeSpanMapping = new()
  {
    [TimeUnit.Hour]   = ts => (ts.Hours, 'h'),
    [TimeUnit.Minute] = ts => (ts.Minutes, 'm'),
    [TimeUnit.Second] = ts => (ts.Seconds, 's'),
  };


  public override object ProvideValue(IServiceProvider serviceProvider) => this;

  public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) => value switch
  {
    double number => number.ToMetric(),
    int number => number.ToMetric(),
    TimeSpan timeSpan => ToShortFormat(timeSpan, culture),
    _ => value
  };

  public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotSupportedException();

  private static string ToShortFormat(TimeSpan timeSpan, CultureInfo cultureInfo)
  {
    var list = new List<string>();

    foreach (var (timeUnit, (timeValue, timeSymbol)) in TimeSpanMapping.Select(pair => (pair.Key, pair.Value(timeSpan))))
    {
      if (timeValue > 0)
      {
        list.Add($"{timeValue}{timeSymbol}");
      }
    }

    return string.Join(':', list);
  }
}