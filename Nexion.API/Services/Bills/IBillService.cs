using Nexion.API.Models.Bills;
using Nexion.Data.Models.Bills;

namespace Nexion.API.Services.Bills
{
    public interface IBillService
    {
        Task AddBillAsync(BillDTO billDTO);
        Task ModifyBillAsync(int id,BillDTO billDTO);
        Task RemoveBillByIdAsync(int billId);
        IQueryable<Bill> RetrieveAllBill();
        ValueTask<Bill> RetrieveBillByIdAsync(int billId);
    }
}