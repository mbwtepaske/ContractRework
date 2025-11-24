namespace ContractRework.Models;

public sealed record Contract(string Title, string Icon, string? Provider = null)
{
  public IReadOnlyCollection<Contract> Contracts { get; init; } = [];

  public IReadOnlyCollection<ContractCommand>? Commands { get; init; } = [];
  
  public bool IsAccepted { get; init; }

  public bool IsCategory { get; init; }

  public bool IsExpanded { get; init; }

  public bool IsSelected { get; init; }

  public IReadOnlyCollection<ContractTerm> Terms { get; set; } = [];
}