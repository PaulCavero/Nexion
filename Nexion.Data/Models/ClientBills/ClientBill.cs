using Nexion.Data.Models.Bills;
using Nexion.Data.Models.Clients;

namespace Nexion.Data.Models.ClientBills;

public partial class ClientBill
{
    public int Id { get; set; }

    public int IdClient { get; set; }

    public int IdBill { get; set; }

    public decimal Amount { get; set; }

    public string State { get; set; } = null!;

    public DateTime? InvoicePaid { get; set; }

    public virtual Bill IdBillNavigation { get; set; } = null!;

    public virtual Client IdClientNavigation { get; set; } = null!;
}
