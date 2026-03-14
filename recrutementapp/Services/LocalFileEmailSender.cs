namespace recrutementapp.Services;

public class LocalFileEmailSender : IEmailSender
{
    private readonly string _emailFolder;

    public LocalFileEmailSender(IWebHostEnvironment env)
    {
        _emailFolder = Path.Combine(env.ContentRootPath, "Emails");
        
        // Ensure the directory exists
        if (!Directory.Exists(_emailFolder))
        {
            Directory.CreateDirectory(_emailFolder);
        }
    }

    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        var filename = $"{email}_{timestamp}.txt";
        var filePath = Path.Combine(_emailFolder, filename);

        var content = $@"
--------------------------------------------------
TO: {email}
DATE: {DateTime.Now}
SUBJECT: {subject}
--------------------------------------------------
{htmlMessage}
--------------------------------------------------";

        await File.WriteAllTextAsync(filePath, content);
    }
}
