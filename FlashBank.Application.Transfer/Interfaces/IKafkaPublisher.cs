using FlashBank.Application.Transfer.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Application.Transfer.Interfaces
{
    public interface IKafkaPublisher
    {
        Task PublicTransactionInitAsync(TransactionRecordDTO evento, CancellationToken cancellationToken);
        Task PublicTransactionCancelAsync(TransactionRecordDTO evento, CancellationToken cancellationToken);
        Task PublicTransactionConfirmAsync(TransactionRecordDTO evento, CancellationToken cancellationToken);
    }
}
