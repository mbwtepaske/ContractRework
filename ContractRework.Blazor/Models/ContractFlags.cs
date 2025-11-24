namespace ContractRework.Models;

[Flags]
public enum ContractFlags
{
  None        = 0b0000_0000,
  Abandoned   = 0b0000_0010,
  Accepted    = 0b0000_0101,
  Offered     = 0b0000_0001,
  Historical  = 0b0000_1000,
  Selected    = 0b0010_0000,
  Tracked     = 0b0100_0000,
  Withdrawn   = 0b0001_0000,
}