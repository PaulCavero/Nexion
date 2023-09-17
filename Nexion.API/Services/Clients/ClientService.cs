using Nexion.API.Models.Clients;
using Nexion.Broker.Loggings;
using Nexion.Data.Models.Clients;
using Nexion.Data.UnitOfWork;

namespace Nexion.API.Services.Clients
{
    public partial class ClientService : IClientService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ILoggingBroker loggingBroker;

        public ClientService(IUnitOfWork unitOfWork, ILoggingBroker loggingBroker)
        {
            this.unitOfWork = unitOfWork;
            this.loggingBroker = loggingBroker;
        }

        public Task AddClientAsync(ClientDTO clientDTO)
        {
            try
            {
                ValidateClientIsNull(clientDTO);

                unitOfWork.ClientRepository.Insert(ToClient(0,clientDTO));
                unitOfWork.Save();
            }
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using insert a AddClientAsync.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }

            return Task.CompletedTask;
        }

        public IQueryable<Client> RetrieveAllClient()
        {
            try
            {
                IEnumerable<Client> clients = unitOfWork.ClientRepository.Get();
                return clients.AsQueryable<Client>();
            }
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using RetrieveAllClient.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
        }

        public ValueTask<Client> RetrieveClientByIdAsync(int clientId)
        {
            try
            {
                Client client = unitOfWork.ClientRepository.GetByID(clientId);

                return new ValueTask<Client>(client);
            }
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using RetrieveClientByIdAsync.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
        }

        public Task ModifyClientAsync(int id, ClientDTO clientDTO)
        {
            try
            {
                ValidateClientIsNull(clientDTO);

                unitOfWork.ClientRepository.Update(ToClient(id, clientDTO));
                unitOfWork.Save();
            }
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using ModifyClientAsync.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
            return Task.CompletedTask;
        }

        public Task RemoveClientByIdAsync(int clientId)
        {
            try
            {
                Client client = unitOfWork.ClientRepository.GetByID(clientId);

                ValidateClientExist(client);
                unitOfWork.ClientRepository.Delete(client);
                unitOfWork.Save();

            }
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using RemoveClientByIdAsync.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
            return Task.CompletedTask;
        }

        public static Client ToClient(int id, ClientDTO? clientDTO)
        {
            if (clientDTO == null) { return new Client(); }
            return new Client
            {
                Id= id,
                Name = clientDTO.Name,
            };
        }
    }
}
