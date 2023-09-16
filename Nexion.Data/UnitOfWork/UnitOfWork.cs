using Nexion.Data.Models.Bills;
using Nexion.Data.Models.ClientBills;
using Nexion.Data.Models.Clients;
using Nexion.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nexion.Data.UnitOfWork
{
    public class UnitOfWork : IDisposable, IUnitOfWork
    {
        private readonly NexionContext context;
        private Repository<Client> clientRepository;
        private Repository<Bill> billRepository;
        private Repository<ClientBill> clientBillRepository;

        public UnitOfWork(NexionContext context)
        {
            this.context = context;
        }
        public Repository<Client> ClientRepository
        {
            get
            {
                if (this.clientRepository == null)
                {
                    this.clientRepository = new Repository<Client>(context);
                }
                return clientRepository;
            }
        }

        public Repository<Bill> BillRepository
        {
            get
            {
                if (this.billRepository == null)
                {
                    this.billRepository = new Repository<Bill>(context);
                }
                return billRepository;
            }
        }

        public Repository<ClientBill> ClientBillRepository
        {
            get
            {
                if (this.clientBillRepository == null)
                {
                    this.clientBillRepository = new Repository<ClientBill>(context);
                }
                return clientBillRepository;
            }
        }
        public void Save()
        {
            context.SaveChanges();
        }

        private bool disposed = false;


        protected virtual void Dispose(bool disposing)
        {
            if (!this.disposed)
            {
                if (disposing)
                {
                    context.Dispose();
                }
            }
            this.disposed = true;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}
