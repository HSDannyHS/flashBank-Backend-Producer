using FlashBank.Domain.Transfer.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Application.Transfer.Interfaces
{
    public interface ITransferService
    {
        Task<ResultService> PostTransfer(string account, long amount, string money, string description, CancellationToken cancellationToken);
    }
}
