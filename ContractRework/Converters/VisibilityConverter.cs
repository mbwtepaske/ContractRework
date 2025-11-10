namespace ContractRework;

public class VisibilityConverter : MarkupExtension, IValueConverter
{
  public override object? ProvideValue(IServiceProvider serviceProvider) => this;

  public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
  {
    if (value is bool isExpanded)
    {
      return isExpanded ? Visibility.Visible : Visibility.Collapsed;
    }

    return Visibility.Hidden;
  }

  public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
  {
    return null;
  }
}