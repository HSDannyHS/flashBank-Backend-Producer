namespace FlashBank.Infrastructure.Transfer.Messaging;

public sealed class OpcionesKafka
{
    public const string NombreSeccion = "Kafka";

    public string ServidoresBootstrap { get; set; } = string.Empty;
    public string TopicoSaga { get; set; } = "transaction.saga";
    public string TopicoTransactionInicio { get; set; } = "transaction.inicio";
    public string TopicoTransactionCompletado { get; set; } = "transaction.completado";
    public string TopicoTransactionFailed { get; set; } = "transaction.failed";
    public string TopicoTransactionRevertir { get; set; } = "transaction.revertir";
    public string ConsumerGroupTransacciones { get; set; } = "transactions-service";
    public string ProtocoloSeguridad { get; set; } = string.Empty;
    public string MecanismoSasl { get; set; } = string.Empty;
    public string UsuarioSasl { get; set; } = string.Empty;
    public string ContrasenasSasl { get; set; } = string.Empty;
}
