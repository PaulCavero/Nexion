using Nexion.Data.Models.ClientBills;
using System.Text.Json.Serialization;

namespace Nexion.Data.Models.Clients;

public partial class Client
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    [JsonIgnore]
    public virtual ICollection<ClientBill> ClientBills { get; set; } = new List<ClientBill>();
}
