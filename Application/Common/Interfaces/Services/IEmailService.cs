namespace Application.Common.Interfaces.Services;

public interface IEmailService
{
    Task EnviarEmailAsync(string destinatario, string asunto, string cuerpo, CancellationToken cancellationToken = default);
    Task EnviarEmailHtmlAsync(string destinatario, string asunto, string cuerpoHtml, CancellationToken cancellationToken = default);  
}
