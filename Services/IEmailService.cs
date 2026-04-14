namespace TangerineAuction.Services;

    public interface IEmailService
    {
        public Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken);
    }
