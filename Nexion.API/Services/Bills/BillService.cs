using Nexion.API.Models.Bills;
using Nexion.Broker.Loggings;
using Nexion.Data.Models.Bills;
using Nexion.Data.UnitOfWork;

namespace Nexion.API.Services.Bills
{
    public class BillService : IBillService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly ILoggingBroker loggingBroker;

        public BillService(IUnitOfWork unitOfWork, ILoggingBroker loggingBroker)
        {
            this.unitOfWork = unitOfWork;
            this.loggingBroker = loggingBroker;
        }

        public Task AddBillAsync(BillDTO billDTO)
        {
            try
            {
                ValidateBillIsNull(billDTO);

                unitOfWork.BillRepository.Insert(ToBill(0,billDTO));
                unitOfWork.Save();
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using insert a AddBillAsync.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }

            return Task.CompletedTask;
        }

        public IQueryable<Bill> RetrieveAllBill()
        {
            try
            {
                IEnumerable<Bill> permissions = unitOfWork.BillRepository.Get();
                return permissions.AsQueryable<Bill>();
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using RetrieveAllBill.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
        }

        public ValueTask<Bill> RetrieveBillByIdAsync(int billId)
        {
            try
            {
                Bill bill = unitOfWork.BillRepository.GetByID(billId);

                return new ValueTask<Bill>(bill);
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using RetrieveBillByIdAsync.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
        }

        public Task ModifyBillAsync(int billId, BillDTO billDTO)
        {
            try
            {
                ValidateBillIsNull(billDTO);

                Bill bill = unitOfWork.BillRepository.GetByID(billId);
                ValidateBillExist(bill);
                
                unitOfWork.BillRepository.Update(ToBill(billId, billDTO));
                unitOfWork.Save();
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using ModifyBillAsync.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
            return Task.CompletedTask;
        }

        public Task RemoveBillByIdAsync(int billId)
        {
            try
            {
                Bill bill = unitOfWork.BillRepository.GetByID(billId);

                ValidateBillExist(bill);

                unitOfWork.BillRepository.Delete(bill);
                unitOfWork.Save();

            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using RemoveBillByIdAsync.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
            return Task.CompletedTask;
        }

        //public static BillDTO ToBillDTO(Bill bill)
        //{
        //    if (bill == null) { return new BillDTO(); }
        //    return new BillDTO
        //    {
        //        Period = bill.Period,
        //        Category = bill.Category
        //    };
        //}

        public static Bill ToBill(int billId, BillDTO billDTO)
        {
            if (billDTO == null) { return new Bill(); }
            return new Bill
            {
                Id=billId,
                Period = billDTO.Period,
                Category = billDTO.Category
            };
        }

        private static void ValidateBillIsNull(BillDTO billDTO)
        {
            if (billDTO is null)
            {
                throw new ArgumentNullException
                            ("Bill", "The Instance of Bill cannot be null.");
            }
        }

        private static void ValidateBillExist(Bill bill)
        {

            if (bill is null)
            {
                throw new ArgumentNullException
                            ("Bill", "The Instance of Bill cannot befound on DataBase.");
            }
        }

    }
}
