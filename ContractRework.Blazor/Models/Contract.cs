using System.Drawing;

namespace ContractRework.Models;

public sealed record Contract(string Title, string Icon, string Provider = "Crusader Industries") : ContractBase(Title, Icon)
{
  public IReadOnlyCollection<ContractCommand>? Commands { get; init; } = [ new ContractCommand("Accept", Color.LimeGreen) ];

  public ContractFlags Flags { get; init; } = ContractFlags.Offered;

  public IReadOnlyCollection<ContractTermBase> Terms { get; set; } = [];
  
  public override bool IsAccepted => Flags.HasFlag(ContractFlags.Accepted);

  public override bool IsSelected => Flags.HasFlag(ContractFlags.Selected);
}