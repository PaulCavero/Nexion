using Nexion.API.Models.ClientBills;
using Nexion.Broker.Loggings;
using Nexion.Data.Models.ClientBills;
using Nexion.Data.UnitOfWork;

namespace Nexion.API.Services.ClienBills
{
    public partial class ClientBillService : IClientBillService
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

                IEnumerable<ClientBill> clientsBills = unitOfWork.ClientBillRepository
                    .Get(x => x.IdBill == clientBillDTO.IdBill && x.IdClient == clientBillDTO.IdClient && x.State == "Pending");

                ValidateClientBillIsAlreadyExist(clientsBills.FirstOrDefault());

                unitOfWork.ClientBillRepository.Insert(ToClientBill(0, clientBillDTO));
                unitOfWork.Save();
            }
            catch (ArgumentException ex) {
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

        public IQueryable<ClientBill> RetrieveAllClientBill()
        {
            try
            {
                IEnumerable<ClientBill> clientsBills = unitOfWork.ClientBillRepository.Get();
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

        public ValueTask<ClientBill> RetrieveClientBillByIdAsync(int clientBillId)
        {
            try
            {
                ClientBill clientBill = unitOfWork.ClientBillRepository.GetByID(clientBillId);

                return new ValueTask<ClientBill>(clientBill);
            }
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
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
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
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
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using RemoveClientBillByIdAsync.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
            return Task.CompletedTask;
        }
    }
}
