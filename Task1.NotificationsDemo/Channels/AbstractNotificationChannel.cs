public abstract class AbstractNotificationChannel
{
  private readonly string _channelName;
  private bool ChannelIsAvailable = true;
  public bool IsAvailable => ChannelIsAvailable;

  protected AbstractNotificationChannel(string channelName)
  {
    _channelName = channelName;
  }

  public void SendNotification(string header, string message)
  {
    try {
      Connect();
      Send(header, message);
    }
    finally
    {
      Disconnect();
    }
  }

  private void Send(string header, string message)
  {
    // Simulate sending notification
    Console.WriteLine($"Sending notification through {_channelName} channel: {header} - {message}");
  }

  protected void CloseChannel() => ChannelIsAvailable = false;
  private void OpenChannel() => ChannelIsAvailable = true;

  protected abstract void Connect();

  protected void Disconnect()
  {
    if (ChannelIsAvailable)
    {
      throw new InvalidOperationException($"Channel {_channelName} is not connected.");
    }
    Console.WriteLine($"Disconnecting from {_channelName} channel...");
    OpenChannel();
  }
}