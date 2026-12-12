public class SmsNotificationChannel : AbstractNotificationChannel
{
  private readonly string _phoneNumber;
  private readonly string _smsGateway;
  public SmsNotificationChannel(string phoneNumber, string smsGateway) : base("SMS")
  {
    _phoneNumber = phoneNumber;
    _smsGateway = smsGateway;
  }

  protected override void Connect()
  {
    if (string.IsNullOrWhiteSpace(_phoneNumber))
    {
      throw new InvalidOperationException("Phone number is not configured.");
    }
    if (string.IsNullOrWhiteSpace(_smsGateway))
    {
      throw new InvalidOperationException("SMS gateway is not configured.");
    }
    if (!IsAvailable)
    {
      throw new InvalidOperationException($"Channel SMS is not available.");
    }
    Console.WriteLine($"Connecting to SMS gateway for phone number {_phoneNumber}...");
    CloseChannel();
  }
}