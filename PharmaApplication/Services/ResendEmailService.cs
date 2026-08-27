using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace PharmaApplication.Services
{
    public class ResendEmailService : IEmailService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly ILogger<ResendEmailService> _logger;

        public ResendEmailService(HttpClient httpClient, IConfiguration configuration, ILogger<ResendEmailService> logger)
        {
            _httpClient = httpClient;
            _configuration = configuration;
            _logger = logger;
            
            _httpClient.BaseAddress = new Uri("https://api.resend.com/");
        }

        public async Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetLink)
        {
            try
            {
                var apiKey = _configuration["Resend:ApiKey"];
                var fromEmail = _configuration["Resend:FromEmail"];

                if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(fromEmail))
                {
                    _logger.LogWarning("Resend configuration is missing. Email not sent.");
                    return; // Fail gracefully
                }

                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

                var htmlBody = $@"
                    <div style='font-family: Arial, sans-serif; max-width: 600px; margin: 0 auto;'>
                        <h2 style='color: #0056b3;'>PharmaCare</h2>
                        <p>Hi {userName},</p>
                        <p>We received a request to reset your password for your PharmaCare account.</p>
                        <p>Click the button below to set up a new password:</p>
                        <div style='text-align: center; margin: 30px 0;'>
                            <a href='{resetLink}' style='background-color: #0056b3; color: white; padding: 12px 24px; text-decoration: none; border-radius: 4px; font-weight: bold;'>Reset Password</a>
                        </div>
                        <p>If you didn't request this, you can safely ignore this email.</p>
                        <hr style='border-top: 1px solid #eee; margin-top: 30px;' />
                        <p style='color: #888; font-size: 12px;'>PharmaCare Inventory & Prescription System</p>
                    </div>";

                var payload = new
                {
                    from = fromEmail,
                    to = new[] { toEmail },
                    subject = "Reset your PharmaCare password",
                    html = htmlBody
                };

                var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync("emails", content);

                if (!response.IsSuccessStatusCode)
                {
                    var responseString = await response.Content.ReadAsStringAsync();
                    _logger.LogError("Failed to send email via Resend. Status: {StatusCode}, Response: {Response}", response.StatusCode, responseString);
                }
                else
                {
                    _logger.LogInformation("Password reset email successfully requested to Resend for {Email}", toEmail);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while sending password reset email to {Email}", toEmail);
            }
        }
    }
}
