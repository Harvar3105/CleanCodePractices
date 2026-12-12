public class NotificationService
{
  private readonly IEnumerable<AbstractNotificationChannel> _channels;
  public NotificationService(IEnumerable<AbstractNotificationChannel> channels)
  {
    _channels = channels;
  }

  public bool TrySendNotification<T>(string header, string message, out string? errorMessage) where T : AbstractNotificationChannel
  {
    var channelToUse = _channels.FirstOrDefault(c => c.GetType() == typeof(T));
    if (channelToUse is null)
    {
      errorMessage = $"Channel of type {typeof(T).Name} is not registered.";
      return false;
    }

    try
    {
      channelToUse.SendNotification(header, message);
      errorMessage = null;
      return true;
    }
    catch (Exception ex)
    {
      errorMessage = $"Failed to send notification: {ex.Message}";
      return false;
    }
  }
}