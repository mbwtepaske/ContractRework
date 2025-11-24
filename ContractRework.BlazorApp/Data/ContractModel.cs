namespace ContractRework.Models;

public sealed record ContractModel(IReadOnlyList<Contract> Categories, IReadOnlyDictionary<string, ContractProvider> Providers);