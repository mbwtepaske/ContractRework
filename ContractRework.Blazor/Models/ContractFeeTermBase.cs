using System.Drawing;

namespace ContractRework.Models;

public abstract record ContractFeeTermBase(double Cost, Color Color) : ContractTermBase("Fee", Color);