using System.Drawing;

namespace ContractRework.Models;

public sealed record ContractTimeRemainingTerm(double Percentage, string Title = "Progress") : ContractTermBase(Title, Color.MediumSeaGreen);