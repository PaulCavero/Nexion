using Microsoft.AspNetCore.Mvc;
using Nexion.API.Models.Bills;
using Nexion.API.Services.Bills;
using Nexion.Data.Models.Bills;
using RESTFulSense.Controllers;

namespace Nexion.API.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class BillsController : RESTFulController
    {
        private readonly IBillService billService;

        public BillsController(IBillService billService)
        {
            this.billService = billService;
        }

        [HttpGet]
        public ActionResult<IQueryable<BillDTO>> GetAllBills()
        {
            try
            {
                IQueryable Bills =
                    this.billService.RetrieveAllBill();

                return Ok(Bills);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async ValueTask<ActionResult<Bill>> GetBill(int id)
        {
            try
            {
                Bill Bill =
                    await this.billService.RetrieveBillByIdAsync(id);
                return Ok(Bill);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutBill(int id,BillDTO bill)
        {
            try
            {
                await this.billService.ModifyBillAsync(id,bill);
                return Ok();
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult<BillDTO>> PostBill(BillDTO bill)
        {
            try
            {
                await this.billService.AddBillAsync(bill);
                return Ok();
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBill(int id)
        {
            try
            {
                await this.billService.RemoveBillByIdAsync(id);
                return Ok();
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }
    }
}
