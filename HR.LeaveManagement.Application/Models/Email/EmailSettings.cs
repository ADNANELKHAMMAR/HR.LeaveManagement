namespace HR.LeaveManagement.Application.Models.Email
{
    public class EmailSettings
    {
        // "Smtp" (any SMTP server, including a local test inbox such as smtp4dev) or "SendGrid".
        public string Provider { get; set; } = "Smtp";
        public string FromAdress { get; set; } = string.Empty;
        public string FromName { get; set; } = string.Empty;

        // SendGrid only.
        public string? ApiKey { get; set; }

        // Smtp only.
        public SmtpSettings Smtp { get; set; } = new();
    }

    public class SmtpSettings
    {
        public string Host { get; set; } = "localhost";
        public int Port { get; set; } = 25;
        // None, StartTls (usually port 587) or SslOnConnect (usually port 465).
        public string Security { get; set; } = "None";
        // Leave empty for a server that needs no sign-in, such as smtp4dev.
        public string? UserName { get; set; }
        public string? Password { get; set; }
    }
}
