namespace ContractRework;

public abstract record ContractBase(string Title, MaterialIconKind IconName, bool AutoExpand = false)
{
  public IReadOnlyCollection<ContractBase>? Contracts { get; init; }
  
  public virtual bool IsAccepted => false;

  public virtual bool IsSelected => false;
}

public sealed record Contract(string Title, MaterialIconKind IconName, string Provider = "Crusader Industries") : ContractBase(Title, IconName)
{
  public IReadOnlyCollection<ContractCommand>? Commands { get; init; } = [ new ContractCommand("Accept", Colors.LimeGreen) ];

  public ContractFlags Flags { get; init; } = ContractFlags.Offered;

  public IReadOnlyCollection<ContractTermBase> Terms { get; set; } = [];
  
  public override bool IsAccepted => Flags.HasFlag(ContractFlags.Accepted);

  public override bool IsSelected => Flags.HasFlag(ContractFlags.Selected);
}

[Flags]
public enum ContractFlags
{
  None        = 0b0000_0000,
  Abandoned   = 0b0000_0010,
  Accepted    = 0b0000_0101,
  Offered     = 0b0000_0001,
  Historical  = 0b0000_1000,
  Selected    = 0b0010_0000,
  Tracked     = 0b0100_0000,
  Withdrawn   = 0b0001_0000,
}

public sealed record ContractCategory(string Title, MaterialIconKind IconName, bool AutoExpand = false) : ContractBase(Title, IconName, AutoExpand);

public sealed record ContractCommand(string Title, Color Color);

public abstract record ContractTermBase(string Title, Color Color);

public abstract record ContractFeeTermBase(double Cost, Color Color) : ContractTermBase("Fee", Color);

public sealed record ContractPeriodicFeeTerm(double Cost, TimeSpan Period) : ContractFeeTermBase(Cost, Colors.Orange);

public sealed record ContractRewardTerm(double Reward) : ContractTermBase("Reward", Colors.LightGreen);

public sealed record ContractTimeRemainingTerm(double Percentage, string Title = "Progress") : ContractTermBase(Title, Colors.MediumSeaGreen);