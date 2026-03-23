using FlashBank.Domain.Transfer.DTO;
using FlashBank.Domain.Transfer.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Domain.Interfaces.Transfer.Repository
{
    public interface ITransferRepository
    {
        Task PostTransfer(Transactions query);
    }
}
