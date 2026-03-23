using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Application.Transfer.DTO
{
    public sealed record TransactionRecordDTO(
    string SagaId,
    string Account,
    decimal Amount,
    string Currency,
    string Description,
    DateTime CreatedAtUtc);


}
