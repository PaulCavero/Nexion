using Nexion.Data.Models.ClientBills;
using Nexion.Data.Models.Common;
using System.Text.Json.Serialization;

namespace Nexion.Data.Models.Bills;

public partial class Bill : BaseEntity
{
    public int Id { get; set; }
    public string Period { get; set; } = null!;

    public string Category { get; set; } = null!;

    [JsonIgnore]
    public virtual ICollection<ClientBill> ClientBills { get; set; } = new List<ClientBill>();
}
