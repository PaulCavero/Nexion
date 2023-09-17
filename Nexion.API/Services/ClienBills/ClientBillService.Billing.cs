using Nexion.API.Models.ClientBills;
using Nexion.API.Services.Bills;
using Nexion.Data.Models.Bills;
using Nexion.Data.Models.ClientBills;
using System.Linq;

namespace Nexion.API.Services.ClienBills
{
    public partial class ClientBillService : IClientBillService
    {
        public IQueryable<ClientBill> RetrieveAllClientBillByClient(int clientId)
        {
            try
            {
                IEnumerable<ClientBill> clientsBills = unitOfWork.ClientBillRepository
                    .Get(x => x.IdClient == clientId && x.State == "Pending");
                return clientsBills.AsQueryable<ClientBill>();
            }
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using RetrieveAllBill.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
        }

        public IQueryable<ClientBill> RetrieveAllClientBillByCategory(string category)
        {
            try
            {
                IEnumerable<Bill> bills = unitOfWork.BillRepository.Get
                    (x => x.Category == category);
                BillService.ValidateBillExist(bills.FirstOrDefault());

                IEnumerable<ClientBill> clientsBills = unitOfWork.ClientBillRepository
                    .Get(x => bills.Select(x => x.Id).ToList().Contains(x.IdBill));
                return clientsBills.AsQueryable<ClientBill>();
            }
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using RetrieveAllBill.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
        }
        public Task PayBillAsync(PayDTO payDTO)
        {
            try
            {
                ValidatePayBillIsNull(payDTO);
                IEnumerable<Bill> bills = unitOfWork.BillRepository.Get
                    (x => x.Category == payDTO.Category && x.Period == payDTO.Period);
                BillService.ValidateBillExist(bills.FirstOrDefault());

                IEnumerable<ClientBill> clientsBills = unitOfWork.ClientBillRepository
                    .Get(x => x.IdBill == bills.FirstOrDefault().Id
                    && x.IdClient == payDTO.ClientId
                    && x.State == "Pending");
                ValidateClientBillExist(clientsBills.FirstOrDefault());

                unitOfWork.ClientBillRepository
                    .Update(ToPayBill(clientsBills.FirstOrDefault().Id,
                    payDTO,
                    bills.FirstOrDefault().Id,
                    clientsBills.FirstOrDefault().Amount));
                unitOfWork.Save();
            }
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using insert a AddBillAsync.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
            return Task.CompletedTask;
        }

        public Task ToPayBillAsync(ToPayDTO toPayDTO)
        {
            try
            {
                ValidateToPayBillIsNull(toPayDTO);
                IEnumerable<Bill> bills = unitOfWork.BillRepository.Get
                    (x => x.Category == toPayDTO.Category && x.Period == toPayDTO.Period);
                BillService.ValidateBillExist(bills.FirstOrDefault());

                IEnumerable<ClientBill> clientsBills = unitOfWork.ClientBillRepository
                    .Get(x => x.IdBill == bills.FirstOrDefault().Id
                    && x.IdClient == toPayDTO.ClientId
                    && x.State == "Pending");
                ValidateClientBillIsAlreadyExist(clientsBills.FirstOrDefault());

                unitOfWork.ClientBillRepository
                    .Insert(ToPayPendingBill(0
                    , toPayDTO
                    , bills.FirstOrDefault().Id));
                unitOfWork.Save();
            }
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using insert a AddBillAsync.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
            return Task.CompletedTask;
        }
    }
}
