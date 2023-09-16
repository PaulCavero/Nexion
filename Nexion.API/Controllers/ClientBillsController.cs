using Microsoft.AspNetCore.Mvc;
using Nexion.API.Models.Bills;
using Nexion.API.Models.ClientBills;
using Nexion.API.Services.ClienBills;
using Nexion.Data.Models.Bills;
using Nexion.Data.Models.ClientBills;
using RESTFulSense.Controllers;

namespace Nexion.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class ClientBillsController:RESTFulController
    {
        private readonly IClientBillService clientBillService;

        public ClientBillsController(IClientBillService clientBillService)
        {
            this.clientBillService = clientBillService;
        }

        [HttpGet]
        public ActionResult<IQueryable<ClientBillDTO>> GetAllClientBills()
        {
            try
            {
                IQueryable ClientBills =
                    this.clientBillService.RetrieveAllClientBill();

                return Ok(ClientBills);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async ValueTask<ActionResult<ClientBill>> GetCLientBill(int id)
        {
            try
            {
                ClientBill clientBill =
                    await this.clientBillService.RetrieveClientBillByIdAsync(id);
                return Ok(clientBill);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutClientBill(int id, ClientBillDTO clientBill)
        {
            try
            {
                await this.clientBillService.ModifyClientBillAsync(id, clientBill);
                return Ok();
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult<ClientBillDTO>> PostClientBill(ClientBillDTO clientBill)
        {
            try
            {
                await this.clientBillService.AddClientBillAsync(clientBill);
                return Ok();
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteClientBill(int id)
        {
            try
            {
                await this.clientBillService.RemoveClientBillByIdAsync(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

    }
}
