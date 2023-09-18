using Nexion.API.Models.Bills;
using Nexion.Data.Models.Bills;

namespace Nexion.API.Services.Bills
{
    public partial class BillService: IBillService
    {
        public static Bill ToBill(int billId, BillDTO? billDTO)
        {
            if (billDTO == null) { return new Bill(); }
            return new Bill
            {
                Id = billId,
                Period = billDTO.Period,
                Category = billDTO.Category
            };
        }
    }
}
