public class EmailNotificationChannel : AbstractNotificationChannel
{
  private readonly string _address;
  private readonly string _smtpServer;
  public EmailNotificationChannel(string address, string smtpServer) : base("Email")
  {
    _address = address;
    _smtpServer = smtpServer;
  }

  protected override void Connect()
  {
    if (string.IsNullOrWhiteSpace(_address))
    {
      throw new InvalidOperationException("Email address is not configured.");
    }
    if (string.IsNullOrWhiteSpace(_smtpServer))
    {
      throw new InvalidOperationException("SMTP server is not configured.");
    }
    if (!IsAvailable)
    {
      throw new InvalidOperationException($"Channel Email is not available.");
    }
    Console.WriteLine($"Connecting to email server for address {_address}...");
    CloseChannel();
  }
}