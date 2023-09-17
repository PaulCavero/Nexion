using Microsoft.AspNetCore.Mvc;
using Nexion.API.Models.Bills;
using Nexion.API.Models.ClientBills;
using Nexion.API.Services.Bills;
using Nexion.API.Services.ClienBills;
using RESTFulSense.Controllers;

namespace Nexion.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class billingController : RESTFulController
    {
        private readonly IBillService billService;
        private readonly IClientBillService clientBillService;

        public billingController(IBillService billService, IClientBillService clientBillService)
        {
            this.billService = billService;
            this.clientBillService = clientBillService;
        }

        [Route("pending")]
        [HttpGet]
        public ActionResult<IQueryable<ClientBillDTO>> GetPending(int clientId)
        {
            try
            {
                IQueryable ClientBills =
                    this.clientBillService.RetrieveAllClientBillByClient(clientId);

                return Ok(ClientBills);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [Route("search")]
        [HttpGet]
        public ActionResult<IQueryable<ClientBillDTO>> GetSearch(string category)
        {
            try
            {
                IQueryable ClientBills =
                    this.clientBillService.RetrieveAllClientBillByCategory(category);

                return Ok(ClientBills);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [Route("bills")]
        [HttpPost]
        public async Task<ActionResult<BillDTO>> CreateBill(ToPayDTO toPayDTO)
        {
            try
            {
                await this.clientBillService.ToPayBillAsync(toPayDTO);
                return Ok();
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [Route("pay")]
        [HttpPost]
        public async Task<ActionResult<ClientBillDTO>> PayBill(PayDTO payDTO)
        {
            try
            {
                await this.clientBillService.PayBillAsync(payDTO);
                return Ok();
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }
    }
}
