namespace Nexion.API.Models.ClientBills
{
    public class PayDTO
    {
        public int ClientId { get; set; }
        public string Period { get; set; } = null!;
        public string Category { get; set; } = null!;
    }
}
