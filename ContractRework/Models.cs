namespace ContractRework;

public abstract record ContractBase(string Title, MaterialIconKind IconName, bool AutoExpand = false)
{
  public IReadOnlyCollection<ContractBase>? Contracts { get; init; }
}

public sealed record Contract(string Title, MaterialIconKind IconName, string Provider = "Crusader Industries") : ContractBase(Title, IconName)
{
  public IReadOnlyCollection<ContractCommand>? Commands { get; init; } = [ new ContractCommand("Accept", Colors.LimeGreen) ];

  public ContractFlags Flags { get; init; } = ContractFlags.Offered;

  public IReadOnlyCollection<ContractTermBase> Terms { get; set; } = [];
}

[Flags]
public enum ContractFlags
{
  Abandoned,
  Accepted,
  Offered,
  Historical,
  Withdrawn,
}

public sealed record ContractCategory(string Title, MaterialIconKind IconName, bool AutoExpand = false) : ContractBase(Title, IconName, AutoExpand);

public sealed record ContractCommand(string Title, Color Color);

public abstract record ContractTermBase(string Title, Color Color);

public abstract record ContractFeeTermBase(double Cost, Color Color) : ContractTermBase("Fee", Color);

public sealed record ContractOneTimeFeeOTerm(double Cost) : ContractFeeTermBase(Cost, Colors.OrangeRed);

public sealed record ContractPeriodicFeeTerm(double Cost, TimeSpan Period) : ContractFeeTermBase(Cost, Colors.OrangeRed);

public sealed record ContractRewardTerm(double Reward) : ContractTermBase("Reward", Colors.DodgerBlue);