using Nexion.API.Models.Bills;
using Nexion.API.Models.ClientBills;
using Nexion.Broker.Loggings;
using Nexion.Data.Models.Bills;
using Nexion.Data.Models.ClientBills;
using Nexion.Data.UnitOfWork;

namespace Nexion.API.Services.ClienBills
{
    public class ClientBillService : IClientBillService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ILoggingBroker loggingBroker;

        public ClientBillService(IUnitOfWork unitOfWork, ILoggingBroker loggingBroker)
        {
            this.unitOfWork = unitOfWork;
            this.loggingBroker = loggingBroker;
        }

        public Task AddClientBillAsync(ClientBillDTO clientBillDTO)
        {
            try
            {
                ValidateClientBillIsNull(clientBillDTO);

                unitOfWork.ClientBillRepository.Insert(ToClientBill(0, clientBillDTO));
                unitOfWork.Save();
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using insert a AddBillAsync.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
            return Task.CompletedTask;
        }

        public IQueryable<ClientBill> RetrieveAllClientBill()
        {
            try
            {
                IEnumerable<ClientBill> clientsBills = unitOfWork.ClientBillRepository.Get();
                return clientsBills.AsQueryable<ClientBill>();
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using RetrieveAllBill.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
        }

        public ValueTask<ClientBill> RetrieveClientBillByIdAsync(int clientBillId)
        {
            try
            {
                ClientBill clientBill = unitOfWork.ClientBillRepository.GetByID(clientBillId);

                return new ValueTask<ClientBill>(clientBill);
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using RetrieveClientBillByIdAsync.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
        }

        public Task ModifyClientBillAsync(int clientBillId, ClientBillDTO clientBillDTO)
        {
            try
            {
                ValidateClientBillIsNull(clientBillDTO);

                ClientBill clientBill = unitOfWork.ClientBillRepository.GetByID(clientBillId);
                ValidateClientBillExist(clientBill);

                unitOfWork.ClientBillRepository.Update(ToClientBill(clientBillId, clientBillDTO));
                unitOfWork.Save();
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using ModifyBillAsync.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
            return Task.CompletedTask;
        }

        public Task RemoveClientBillByIdAsync(int clientBillId)
        {
            try
            {
                ClientBill clientBill = unitOfWork.ClientBillRepository.GetByID(clientBillId);

                ValidateClientBillExist(clientBill);

                unitOfWork.ClientBillRepository.Delete(clientBill);
                unitOfWork.Save();

            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using RemoveClientBillByIdAsync.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
            return Task.CompletedTask;
        }

        public static ClientBill ToClientBill(int clientBillid, ClientBillDTO clienBillDTO)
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

        private static void ValidateClientBillIsNull(ClientBillDTO clientBillDTO)
        {
            if (clientBillDTO is null)
            {
                throw new ArgumentNullException
                            ("ClientBill", "The Instance of Bill cannot be null.");
            }
        }

        private static void ValidateClientBillExist(ClientBill clientBill)
        {

            if (clientBill is null)
            {
                throw new ArgumentNullException
                            ("ClientBill", "The Instance of Bill cannot befound on DataBase.");
            }
        }
    }
}
