using Nexion.API.Models.Bills;
using Nexion.Broker.Loggings;
using Nexion.Data.Models.Bills;
using Nexion.Data.UnitOfWork;

namespace Nexion.API.Services.Bills
{
    public partial class BillService : IBillService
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

                IEnumerable<Bill> bills = unitOfWork.BillRepository.Get
                    (x => x.Category == billDTO.Category && x.Period==billDTO.Period);

                ValidateBillAlreadyExist(bills.FirstOrDefault());

                unitOfWork.BillRepository.Insert(ToBill(0,billDTO));
                unitOfWork.Save();
            }
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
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
                IEnumerable<Bill> bills = unitOfWork.BillRepository.Get();
                return bills.AsQueryable<Bill>();
            }
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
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
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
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
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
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
            catch (ArgumentException ex)
            {
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(ex.Message, ex);
            }
            catch (Exception ex)
            {
                string errorMessage = $"An error occurred using RemoveBillByIdAsync.";
                this.loggingBroker.LogError(ex);
                throw new ArgumentException(errorMessage, ex);
            }
            return Task.CompletedTask;
        }

        public static Bill ToBill(int billId, BillDTO? billDTO)
        {
            if (billDTO == null) { return new Bill(); }
            return new Bill
            {
                Id=billId,
                Period = billDTO.Period,
                Category = billDTO.Category
            };
        }
    }
}
