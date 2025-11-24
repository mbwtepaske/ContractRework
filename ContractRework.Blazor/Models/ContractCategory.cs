namespace ContractRework.Models;

public sealed record ContractCategory(string Title, string Icon, bool AutoExpand = false) : ContractBase(Title, Icon, AutoExpand);