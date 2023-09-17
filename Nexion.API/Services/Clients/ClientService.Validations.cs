using Nexion.API.Models.Clients;
using Nexion.Data.Models.Clients;

namespace Nexion.API.Services.Clients
{
    public partial class ClientService:IClientService
    {
        public static void ValidateClientIsNull(ClientDTO? clientDTO)
        {
            if (clientDTO is null)
            {
                throw new ArgumentNullException
                            ("Client", "The Instance of Client cannot be null.");
            }
        }

        public static void ValidateClientExist(Client? client)
        {
            if (client is null)
            {
                throw new ArgumentNullException
                            ("Client", "The Instance of Client cannot befound on DataBase.");
            }
        }
    }
}
