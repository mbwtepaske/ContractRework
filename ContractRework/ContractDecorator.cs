namespace ContractRework;

public class ContractDecorator : Border
{
  public static readonly DependencyProperty CommandAreaSizeProperty = DependencyProperty.Register(nameof(CommandAreaSize), typeof(Size), typeof(ContractDecorator), new PropertyMetadata(default(Size)));

  private Geometry _innerGeometry = null!;
  private Geometry _outerGeometry = null!;
  private Size _finalSize;

  public Size CommandAreaSize
  {
    get { return (Size)GetValue(CommandAreaSizeProperty); }
    set { SetValue(CommandAreaSizeProperty, value); }
  }

  protected override Size ArrangeOverride(Size arrangeSize)
  {
    var finalSize = base.ArrangeOverride(arrangeSize);

    if (_finalSize != finalSize)
    {
      var borderThickness = BorderThickness;
      var commandArea = CommandAreaSize;
      var cornerRadius = CornerRadius;
      var outerBoundary = new Rect(finalSize);
      var innerBoundary = new Rect(outerBoundary.TopLeft + new Vector(borderThickness.Left, borderThickness.Top), outerBoundary.BottomRight - new Vector(borderThickness.Right, borderThickness.Bottom));
      var outerGeometry = new StreamGeometry();
      var innerGeometry = new StreamGeometry();

      using (var ctx = outerGeometry.Open())
      {
        GenerateGeometry(ctx, outerBoundary, cornerRadius, commandArea, false);
      }

      using (var ctx = innerGeometry.Open())
      {
        GenerateGeometry(ctx, innerBoundary, cornerRadius, commandArea, false);
      }
      
      _innerGeometry = innerGeometry;
      _innerGeometry.Freeze();
      _outerGeometry = Geometry.Combine(outerGeometry, innerGeometry, GeometryCombineMode.Exclude, Transform.Identity);
      _outerGeometry.Freeze();

      _finalSize = finalSize;
    }

    return finalSize;
  }

  protected override void OnRender(DrawingContext drawingContext)
  {
    if (BorderBrush is { } borderBrush)
    {
      drawingContext.DrawGeometry(borderBrush, null, _outerGeometry);
    }

    if (Background is { } background)
    {
      drawingContext.DrawGeometry(background, null, _innerGeometry);
    }
  }

  private static void GenerateGeometry(StreamGeometryContext ctx, Rect boundary, CornerRadius cornerRadius, Size commandArea, bool isBorder)
  {
    var cursor = new Point(boundary.X, boundary.Y + cornerRadius.TopLeft);

    ctx.BeginFigure(cursor, !isBorder, true);
    
    // Upper left corner.
    ctx.ArcTo(Move(ref cursor, cornerRadius.TopLeft, -cornerRadius.TopLeft), new Size(cornerRadius.TopLeft, cornerRadius.TopLeft), 90D, false, SweepDirection.Clockwise, false, false);

    // Horizontal line to upper right corner.
    ctx.LineTo(Move(ref cursor, boundary.Width - cornerRadius.TopRight, 0), false, false);

    // Upper right corner.
    ctx.ArcTo(Move(ref cursor, cornerRadius.TopRight, cornerRadius.TopRight), new Size(cornerRadius.TopRight, cornerRadius.TopRight), 90D, false, SweepDirection.Clockwise, false, false);

    // Vertical line at right side towards command area.
    ctx.LineTo(Move(ref cursor, 0, boundary.Height - cornerRadius.TopRight - cornerRadius.BottomRight - commandArea.Height), false, false);

    // Corner bottom right.
    ctx.ArcTo(Move(ref cursor, -cornerRadius.BottomRight, cornerRadius.TopRight), new Size(cornerRadius.BottomRight, cornerRadius.BottomRight), 90D, false, SweepDirection.Clockwise, false, false);

    // Horizontal line above command area.
    ctx.LineTo(Move(ref cursor, -commandArea.Width - cornerRadius.TopLeft, 0), false, false);
    
    var cp1 = cursor + new Vector(-cornerRadius.BottomRight, 0); 

    cursor = Move(ref cursor, -commandArea.Height, commandArea.Height);

    var cp2 = cursor + new Vector(cornerRadius.BottomRight, 0);

    // Slanted transition from command area to contract area.
    ctx.BezierTo(cp1, cp2, cursor, false, false);

    // Horizontal line from command area towards the bottom left corner.
    ctx.LineTo(Move(ref cursor, -cursor.X + boundary.X + cornerRadius.BottomLeft, 0), false, false);

    // Bottom left corner.
    ctx.ArcTo(Move(ref cursor, -cornerRadius.BottomLeft, -cornerRadius.BottomLeft), new Size(cornerRadius.BottomRight, cornerRadius.BottomRight), 90D, false, SweepDirection.Clockwise, false, false);

    // Vertical line left side.
    ctx.LineTo(Move(ref cursor, 0, -boundary.Height + cornerRadius.BottomLeft + cornerRadius.TopLeft), false, false);

    ctx.Close();

    return;

    static Point Move(ref Point point, double sizeX, double sizeY)
    {
      point = new Point(point.X + sizeX, point.Y + sizeY);

      return point;
    }
  }
}