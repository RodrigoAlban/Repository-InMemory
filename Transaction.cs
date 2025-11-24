using System;

namespace Repository_In_Memory
{
  public class Transaction
  {
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime Date { get; set; }
  }
}
