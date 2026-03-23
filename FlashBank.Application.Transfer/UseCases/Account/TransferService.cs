
using FlashBank.Application.Exeptions;
using FlashBank.Application.Transfer.Interfaces;
using FlashBank.Domain.Interfaces.Transfer.Repository;
using FlashBank.Domain.Transfer.DTO;
using FlashBank.Domain.Transfer.Entities;

namespace FlashBank.Application.UseCases.Transfer.Account
{
    public class TransferService : ITransferService
    {
        private readonly ITransferRepository _repository;
        private readonly IKafkaPublisher _kafkaPublisher;

        public TransferService(ITransferRepository repository, IKafkaPublisher kafkaPublisher)
        {
            _repository = repository;
            _kafkaPublisher = kafkaPublisher;
        }

        public async Task<ResultService> PostTransfer(string account, long amount, string money, string description, CancellationToken cancellationToken)
        {
            string guid = Guid.NewGuid().ToString();
            Transactions query = new()
            {
                AccountId = account,
                Amount = amount,
                SagaId = guid,
                Money = money,
                Status = "PENDING",
                Description = description,
                DateProcess = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Utc)
            }; ;

            await _repository.PostTransfer(query); // debo ir a insertar a la BD a la tabla transacciones en estado pendiente

            await _kafkaPublisher.PublicTransactionInitAsync(
                new Application.Transfer.DTO.TransactionRecordDTO(
                    guid, //trace ID Identificador del aplicativo!
                    account,
                    amount,
                    money,
                    description,
                    DateTime.Now),
                cancellationToken);

            return new ResultService { success = true, codError = CodeExceptions.COD200, messaje = "Ok."};
        }

    }
}