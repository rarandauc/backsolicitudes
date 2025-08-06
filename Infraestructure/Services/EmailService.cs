using Application.Common.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Infraestructure.Services;
public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public async Task EnviarEmailAsync(string destinatario, string asunto, string cuerpo, CancellationToken cancellationToken = default)
    {
        // Pendienete implementación real del servicio de email usando Microsoft Graph API
        
        _logger.LogInformation("Enviando email a {Destinatario} con asunto: {Asunto}", destinatario, asunto);

        await Task.Delay(100, cancellationToken); // Simular envío

        _logger.LogInformation("Email enviado exitosamente");
    }

    public async Task EnviarEmailHtmlAsync(string destinatario, string asunto, string cuerpoHtml, CancellationToken cancellationToken = default)
    {
        // Pendiente implementación real del servicio de email usando Microsoft Graph API
        _logger.LogInformation("Enviando email HTML a {Destinatario} con asunto: {Asunto}", destinatario, asunto);

        await Task.Delay(100, cancellationToken); // Simular envío

        _logger.LogInformation("Email HTML enviado exitosamente");
    }
}
