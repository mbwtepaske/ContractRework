namespace ContractRework.Models;

public sealed record ContractTerm(ContractTermType Type = ContractTermType.Reward)
{
  public string? Color { get; init; }

  public string? CurrencyComponent { get; init; }

  public decimal? MonetaryComponent { get; init; } 

  public TimeSpan? TimeComponent { get; init; }
}