using Microsoft.AspNetCore.Mvc;
using Nexion.API.Models.Clients;
using Nexion.API.Services.Clients;
using Nexion.Data.Models.Clients;
using RESTFulSense.Controllers;

namespace Nexion.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ClientsController : RESTFulController
    {
        private readonly IClientService clientService;

        public ClientsController(IClientService clientService)
        {
            this.clientService = clientService;
        }

        [HttpGet]
        public ActionResult<IQueryable<Client>> GetAllClients()
        {
            try
            {
                IQueryable clients =
                    this.clientService.RetrieveAllClient();

                return Ok(clients);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async ValueTask<ActionResult<Client>> GetClientbyId(int id)
        {
            try
            {
                Client client =
                    await this.clientService.RetrieveClientByIdAsync(id);
                return Ok(client);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> PutClient(int id, ClientDTO clientDTO)
        {
            try
            {
                await this.clientService.ModifyClientAsync(id,clientDTO);
                return Ok();
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult<Client>> PostClient(ClientDTO client)
        {
            try
            {
                await this.clientService.AddClientAsync(client);
                return Created(client);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClient(int id)
        {
            try
            {
                await this.clientService.RemoveClientByIdAsync(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }
    }
}
