using System.Drawing;

namespace ContractRework.Models;

public sealed record ContractRewardTerm(double Reward) : ContractTermBase("Reward", Color.LightGreen);