using BancoDigital.Domain.Messages;

namespace BancoDigital.Infrastructure.Messaging;

public interface IContratacaoPublisher
{
    Task PublishAsync(ContratacaoSolicitadaMessage mensagem, CancellationToken ct = default);
}
