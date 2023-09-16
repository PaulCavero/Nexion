using Nexion.API.Models.ClientBills;
using Nexion.Data.Models.ClientBills;

namespace Nexion.API.Services.ClienBills
{
    public interface IClientBillService
    {
        Task AddClientBillAsync(ClientBillDTO clientBillDTO);
        Task ModifyClientBillAsync(int clientBillId, ClientBillDTO clientBillDTO);
        Task RemoveClientBillByIdAsync(int clientBillId);
        IQueryable<ClientBill> RetrieveAllClientBill();
        ValueTask<ClientBill> RetrieveClientBillByIdAsync(int clientBillId);
    }
}