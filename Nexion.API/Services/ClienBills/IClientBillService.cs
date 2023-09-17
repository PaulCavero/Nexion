using Nexion.API.Models.ClientBills;
using Nexion.Data.Models.ClientBills;

namespace Nexion.API.Services.ClienBills
{
    public interface IClientBillService
    {
        Task AddClientBillAsync(ClientBillDTO clientBillDTO);
        Task PayBillAsync(PayDTO payDTO);
        Task ToPayBillAsync(ToPayDTO toPayDTO);
        Task ModifyClientBillAsync(int clientBillId, ClientBillDTO clientBillDTO);
        Task RemoveClientBillByIdAsync(int clientBillId);
        IQueryable<ClientBill> RetrieveAllClientBill();
        ValueTask<ClientBill> RetrieveClientBillByIdAsync(int clientBillId);
        IQueryable<ClientBill> RetrieveAllClientBillByClient(int clientId);
        IQueryable<ClientBill> RetrieveAllClientBillByCategory(string category);
    }
}