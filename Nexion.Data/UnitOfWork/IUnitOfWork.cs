using Nexion.Data.Models.Bills;
using Nexion.Data.Models.ClientBills;
using Nexion.Data.Models.Clients;
using Nexion.Data.Repository;

namespace Nexion.Data.UnitOfWork
{
    public interface IUnitOfWork
    {
        Repository<Bill> BillRepository { get; }
        Repository<ClientBill> ClientBillRepository { get; }
        Repository<Client> ClientRepository { get; }

        void Dispose();
        void Save();
    }
}