using Nexion.API.Models.ClientBills;
using Nexion.Data.Models.ClientBills;

namespace Nexion.API.Services.ClienBills
{
    public partial class ClientBillService : IClientBillService
    {
        private static void ValidateClientBillIsNull(ClientBillDTO? clientBillDTO)
        {
            if (clientBillDTO is null)
            {
                throw new ArgumentNullException
                            ("ClientBill", "The Instance of Bill cannot be null.");
            }
        }

        private static void ValidateClientBillIsAlreadyExist(ClientBill? clientBillDTO)
        {
            if (clientBillDTO is not null)
            {
                throw new ArgumentNullException
                            ("ClientBill", "This pending Bill exist in dataBase.");
            }
        }

        private static void ValidatePayBillIsNull(PayDTO? payDTO)
        {
            if (payDTO is null)
            {
                throw new ArgumentNullException
                            ("PayBill", "The Instance of Pay cannot be null.");
            }
        }

        private static void ValidateToPayBillIsNull(ToPayDTO? toPayDTO)
        {
            if (toPayDTO is null)
            {
                throw new ArgumentNullException
                            ("PayBill", "The Instance of ToPay cannot be null.");
            }
        }

        private static void ValidateClientBillExist(ClientBill? clientBill)
        {

            if (clientBill is null)
            {
                throw new ArgumentNullException
                            ("ClientBill", "The Instance of Bill cannot befound on DataBase.");
            }
        }
    }
}
