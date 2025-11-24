using static System.Drawing.Color;

namespace ContractRework.Models;

public sealed record ContractPeriodicFeeTerm(double Cost, TimeSpan Period) : ContractFeeTermBase(Cost, Orange);