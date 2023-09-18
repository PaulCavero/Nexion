using Nexion.Data.Models.Bills;
using Nexion.Data.Models.Clients;
using Nexion.Data.Models.Common;
using System.Text.Json.Serialization;

namespace Nexion.Data.Models.ClientBills;

public partial class ClientBill : BaseEntity
{
    public int Id { get; set; }
    public int IdClient { get; set; }

    public int IdBill { get; set; }

    public decimal Amount { get; set; }

    public string State { get; set; } = null!;

    public DateTime? InvoicePaid { get; set; }
    [JsonIgnore]
    public virtual Bill IdBillNavigation { get; set; } = null!;
    [JsonIgnore]

    public virtual Client IdClientNavigation { get; set; } = null!;
}
