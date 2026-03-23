using Dapper;
using FlashBank.Domain.Interfaces.Transfer.Repository;
using FlashBank.Domain.Transfer.DTO;
using FlashBank.Domain.Transfer.Entities;
using FlashBank.Infrastructure.Transfer.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Distributed;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;

namespace FlashBank.Infrastructure.Transfer.Repository
{
    public class TransferRepository : ITransferRepository
    {
        private readonly IContextDatabase _context;

        public TransferRepository(IContextDatabase context)
        {
            _context = context;
        }

        public async Task PostTransfer(Transactions query)
        {
            try
            {
                await _context.Transactions.AddAsync(query);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
            }
        }
    }
}