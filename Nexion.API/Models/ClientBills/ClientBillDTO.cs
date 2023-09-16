namespace Nexion.API.Models.ClientBills
{
    public class ClientBillDTO
    {
        public int IdClient { get; set; }

        public int IdBill { get; set; }

        public decimal Amount { get; set; }

        public string State { get; set; } = null!;

        public DateTime? InvoicePaid { get; set; }
    }
}
