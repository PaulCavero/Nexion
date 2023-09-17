namespace Nexion.API.Models.ClientBills
{
    public class ToPayDTO
    {
        public int ClientId { get; set; }
        public string Period { get; set; } = null!;
        public string Category { get; set; } = null!;
        public decimal Amount { get; set; }
    }
}
