using Nexion.API.Models.ClientBills;
using Nexion.Data.Models.ClientBills;

namespace Nexion.API.Services.ClienBills
{
    public partial class ClientBillService:IClientBillService
    {
        public static ClientBill ToClientBill(int clientBillid, ClientBillDTO? clienBillDTO)
        {
            if (clienBillDTO == null) { return new ClientBill(); }
            return new ClientBill
            {
                Id = clientBillid,
                IdBill = clienBillDTO.IdBill,
                IdClient = clienBillDTO.IdClient,
                Amount = clienBillDTO.Amount,
                State = clienBillDTO.State,
                InvoicePaid = clienBillDTO.InvoicePaid,
            };
        }

        public static ClientBill ToPayBill(int clientBillid, PayDTO? payDTO, int billId, decimal amount)
        {
            if (payDTO == null) { return new ClientBill(); }
            return new ClientBill
            {
                Id = clientBillid,
                IdBill = billId,
                IdClient = payDTO.ClientId,
                Amount = amount,
                State = "Paid",
                InvoicePaid = DateTime.Now,
            };
        }

        public static ClientBill ToPendingBill(int clientBillid, ToPayDTO? toPayDTO, int billId)
        {
            if (toPayDTO == null) { return new ClientBill(); }
            return new ClientBill
            {
                Id = clientBillid,
                IdBill = billId,
                IdClient = toPayDTO.ClientId,
                Amount = toPayDTO.Amount,
                State = "Pending",
                InvoicePaid = null,
            };
        }
    }
}
