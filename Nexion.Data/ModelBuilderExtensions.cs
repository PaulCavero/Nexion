using Microsoft.EntityFrameworkCore;
using Nexion.Data.Models.Bills;
using Nexion.Data.Models.ClientBills;
using Nexion.Data.Models.Clients;

namespace Nexion.Data
{
    public static class ModelBuilderExtensions
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Client>().HasData(
                new Client{Id = 100, Name = "Joseph Carlton", DateCreated = DateTime.Now},
                new Client { Id = 200, Name = "Maria Juarez", DateCreated = DateTime.Now },
                new Client { Id = 300, Name = "Albert Kenny", DateCreated = DateTime.Now },
                new Client { Id = 400, Name = "Jessica Phillips", DateCreated = DateTime.Now },
                new Client { Id = 500, Name = "Charles Johnson", DateCreated = DateTime.Now }
            );
            modelBuilder.Entity<Bill>().HasData(
                new Bill { Id = 1, Period = "202002", Category="SEWER", DateCreated= DateTime.Now }
            );
            modelBuilder.Entity<ClientBill>().HasData(
                new ClientBill { Id = 1, IdClient=100,IdBill=1,Amount=10,State="Pending",InvoicePaid=null, DateCreated = DateTime.Now },
                new ClientBill { Id = 2, IdClient = 200, IdBill = 1, Amount = 20, State = "Pending", InvoicePaid = null, DateCreated = DateTime.Now },
                new ClientBill { Id = 3, IdClient = 300, IdBill = 1, Amount = 30, State = "Pending", InvoicePaid = null, DateCreated = DateTime.Now },
                new ClientBill { Id = 4, IdClient = 400, IdBill = 1, Amount = 40, State = "Pending", InvoicePaid = null, DateCreated = DateTime.Now },
                new ClientBill { Id = 5, IdClient = 500, IdBill = 1, Amount = 50, State = "Pending", InvoicePaid = null, DateCreated = DateTime.Now }
            );

        }
    }
}
