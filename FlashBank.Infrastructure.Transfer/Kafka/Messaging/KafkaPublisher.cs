using FlashBank.Application.Transfer.DTO;
using FlashBank.Application.Transfer.Interfaces;
using MassTransit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlashBank.Infrastructure.Transfer.Kafka.Messaging
{
    public class KafkaPublisher : IKafkaPublisher
    {
        private readonly ITopicProducer<TransactionRecordDTO> _transactionInitiatedProducer;
        public KafkaPublisher(ITopicProducer<TransactionRecordDTO> transactionInitiatedProducer)
        {
            _transactionInitiatedProducer = transactionInitiatedProducer;
        }

        public Task PublicTransactionCancelAsync(TransactionRecordDTO evento, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task PublicTransactionConfirmAsync(TransactionRecordDTO evento, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task PublicTransactionInitAsync(TransactionRecordDTO evento, CancellationToken cancellationToken)
        {
            await _transactionInitiatedProducer.Produce(evento, cancellationToken);
        }
    }
}
