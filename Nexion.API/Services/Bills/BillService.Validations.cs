using Nexion.API.Models.Bills;
using Nexion.Data.Models.Bills;

namespace Nexion.API.Services.Bills
{
    public partial class BillService: IBillService
    {
        public static void ValidateBillIsNull(BillDTO? billDTO)
        {
            if (billDTO is null)
            {
                throw new ArgumentNullException
                            ("Bill", "The Instance of Bill cannot be null.");
            }
        }

        public static void ValidateBillExist(Bill? bill)
        {

            if (bill is null)
            {
                throw new ArgumentNullException
                            ("Bill", "The Instance of Bill cannot befound on DataBase.");
            }
        }

        public static void ValidateBillAlreadyExist(Bill? bill)
        {

            if (bill is not null)
            {
                throw new ArgumentNullException
                            ("Bill", "Bill Already exist on DataBase.");
            }
        }
    }
}
