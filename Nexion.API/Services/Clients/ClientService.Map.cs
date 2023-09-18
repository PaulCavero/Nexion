using Nexion.API.Models.Clients;
using Nexion.Data.Models.Clients;

namespace Nexion.API.Services.Clients
{
    public partial class ClientService: IClientService
    {
        public static Client ToClient(int id, ClientDTO? clientDTO)
        {
            if (clientDTO == null) { return new Client(); }
            return new Client
            {
                Id = id,
                Name = clientDTO.Name,
            };
        }
    }
}
