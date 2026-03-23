using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Domain.Transfer.DTO
{
    public class HistoryQueryDTO
    {
        public string NumberAccount { get; set; }
        public long Amount { get; set; }
        public string Money { get; set; }
        public string Description { get; set; }

        public HistoryQueryDTO(string numberAccount, long amount, string money, string description)
        {
            NumberAccount = numberAccount;
            Amount = amount;
            Money = money;
            Description = description;
            
        }
    }
}
