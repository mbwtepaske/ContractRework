using static Material.Icons.MaterialIconKind;

using File = System.IO.File;

namespace ContractRework;

public partial class MainWindow : Window
{
  private const string SettingsFileName = "settings.yaml";

  public MainWindow()
  {
    InitializeComponent();

    var random = new Random(42);

    DataContext = new[]
    {
      new ContractCategory("Landing Zone Services", Airplane, true)
      {
        Contracts = 
        [
          // The Hanger icon is the jest.
          new Contract("Hangar - Extra Large", Hanger)  { Terms = [ new ContractPeriodicFeeTerm(24_000, TimeSpan.FromHours(8)) ]},
          new Contract("Hangar - Large", Hanger)        { Terms = [ new ContractPeriodicFeeTerm( 8_000, TimeSpan.FromHours(8)) ]},
          new Contract("Hangar - Medium", Hanger)       { Terms = [ new ContractPeriodicFeeTerm( 2_500, TimeSpan.FromHours(8)) ]},
          new Contract("Hangar - Small", Hanger)        { Terms = [ new ContractPeriodicFeeTerm(   600, TimeSpan.FromHours(8)) ]},
          new Contract("Docking - Large", Docker)       { Terms = [ new ContractPeriodicFeeTerm(30_000, TimeSpan.FromMinutes(30)) ]},
          new Contract("Docking - Medium", Docker)      { Terms = [ new ContractPeriodicFeeTerm(12_000, TimeSpan.FromMinutes(30)) ]},
          new Contract("Freight elevator - Zero-G", Forklift)
          { 
            Terms = [ new ContractPeriodicFeeTerm(120_000, TimeSpan.FromMinutes(20)) ]
          },
          new Contract("Freight elevator - Landing Pad", Forklift)
          {
            AutoExpand = true,
            Commands = 
            [
              new ContractCommand("Share", Colors.LightSlateGray),
              new ContractCommand("Abandon", Colors.Red),
            ],
            Contracts  = 
            [
              new Contract("Freight elevator - Landing Pad - Extension", Add)
              {
                Terms = [ new ContractPeriodicFeeTerm(20_000, TimeSpan.FromMinutes(20)) ]
              }
            ],
            Flags = ContractFlags.Accepted | ContractFlags.Selected,
            Terms = [ new ContractTimeRemainingTerm(0.75, "Remaining") ]
          }
        ]
      },
      new ContractCategory("Bounty Hunter v2", Handcuffs, true)
      { 
        Contracts = 
        [
          new Contract("#6931 - Wanted alive: Elllliot \"Koaku\" Maltby", Handcuffs, "Foxwell Enforcement") { Terms = [ new ContractRewardTerm(1_200_000)] },
        ]
      },
      new ContractCategory("Mercenary", Target)
      {
        Contracts = [.. Enumerable
          .Range(0, random.Next(20, 40))
          .Select(index => new Contract($"#{random.Next(1000, 9999)} Merc Mission", Target))]
      },
      new ContractCategory("Hauling - Small Grade", Forklift)
      {
        Contracts = [.. Enumerable
          .Range(0, random.Next(200, 400))
          .Select(index => new Contract($"#{random.Next(1000, 9999)} Merc Mission", Target))]
      },
      new ContractCategory("Hauling - Supply Grade", TruckCargoContainer)
      {
        Contracts = [.. Enumerable
          .Range(0, random.Next(200, 400))
          .Select(index => new Contract($"#{random.Next(1000, 9999)} Merc Mission", Target))]
      },
      new ContractCategory("Hauling - Bulk Grade", GantryCrane)
      {
        Contracts = [.. Enumerable
          .Range(0, random.Next(200, 400))
          .Select(index => new Contract($"#{random.Next(1000, 9999)} Merc Mission", Target))]
      }
    };
  }

  protected override void OnInitialized(EventArgs e)
  {
    base.OnInitialized(e);

    if (File.Exists(SettingsFileName))
    {
      var settingsContent = File.ReadAllText(SettingsFileName);
      var settings = new Serializer().Deserialize<Settings>(settingsContent)!;

      Left = settings.X;
      Top = settings.Y;
      Width = settings.SizeX;
      Height = settings.SizeY;
    }
  }

  protected override void OnClosing(CancelEventArgs e)
  {
    base.OnClosing(e);
    
    if (File.Exists(SettingsFileName))
    { 
      File.Delete(SettingsFileName);
    }

    File.WriteAllText(SettingsFileName, new Serializer().Serialize(new Settings(Left, Top, Width, Height)));
  }
  
  private sealed class Settings
  {
    public Settings()
    {
    }
    
    public Settings(double x, double y, double sizeX, double sizeY)
    {
      X = x;
      Y = y;
      SizeX = sizeX;
      SizeY = sizeY;
    }

    public double X { get; set; }
    public double Y { get; set; }
    public double SizeX { get; set; }
    public double SizeY { get; set; }
  }
}