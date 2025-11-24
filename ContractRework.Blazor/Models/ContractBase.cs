namespace ContractRework.Models;

public abstract record ContractBase(string Title, string Icon, bool AutoExpand = false)
{
  public IReadOnlyCollection<Contract>? Contracts { get; init; }
  
  public virtual bool IsAccepted => false;

  public virtual bool IsSelected => false;
}