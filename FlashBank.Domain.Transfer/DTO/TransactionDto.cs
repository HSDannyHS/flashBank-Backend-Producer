using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Domain.Transfer.DTO
{
    public class TransactionDto
    {
        public decimal Amount { get; set; }
        public DateTime DateProcess { get; set; }
    }
}
