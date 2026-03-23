using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Application.Transfer.DTO
{
    public class TransferRequest
    {
        public string NumnerAccount { get; set; }
        public long Amount { get; set; }
        public string Money { get; set; }
        public string Description { get; set; }
    }
}
