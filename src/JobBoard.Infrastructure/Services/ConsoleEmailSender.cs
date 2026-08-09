using JobBoard.Application.Common.Interfaces;

namespace JobBoard.Infrastructure.Services;

public class ConsoleEmailSender : IEmailSender
{
    public Task SendEmailAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"[Email] To:{toEmail} Subject:{subject} Body:{body}");
        return Task.CompletedTask;
    }
}
