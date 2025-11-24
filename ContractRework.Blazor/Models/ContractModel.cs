namespace ContractRework.Models;

public sealed record ContractModel(IReadOnlyList<ContractCategory> Categories, IReadOnlyList<ContractProvider> Providers);