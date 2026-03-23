using FlashBank.Domain.Transfer.DTO;
using FlashBank.Domain.Transfer.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace FlashBank.Infrastructure.Transfer.Context
{
    public interface IContextDatabase
    {
        public DbSet<Transactions> Transactions { get; set; }
        public DbSet<Account> Account { get; set; }
        public DbSet<TransactionDto> TransactionDtos { get; set; }
        int SaveChanges();
        Task<int> SaveChangesAsync();
        DatabaseFacade Database { get; }
    }
}
