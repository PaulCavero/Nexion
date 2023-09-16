using Nexion.API.Models.Clients;
using Nexion.Data.Models.Clients;

namespace Nexion.API.Services.Clients
{
    public interface IClientService
    {
        Task AddClientAsync(ClientDTO clientDTO);
        Task ModifyClientAsync(int id,ClientDTO clientDTO);
        Task RemoveClientByIdAsync(int clientId);
        IQueryable<Client> RetrieveAllClient();
        ValueTask<Client> RetrieveClientByIdAsync(int clientId);
    }
}