public class ConsoleCommandsReader
{
  private readonly NotificationService _notificationService;

  public ConsoleCommandsReader(NotificationService notificationService)
  {
    _notificationService = notificationService;
  }

  public void ReadCommand(string command)
  {
    if (string.IsNullOrWhiteSpace(command))
    {
      Console.WriteLine("Invalid command. Please use /help");
      return;
    }

    var parts = command.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
    if (parts.Length < 1)
    {
      Console.WriteLine("Invalid command. Please use /help");
      return;
    }
    
    var error = string.Empty;
    switch (parts[0].ToLower())
    {
      case "/help":
        Console.WriteLine("Available commands:");
        Console.WriteLine("/email - Send an email notification");
        Console.WriteLine("\tpass 2 parameters: header and message");
        Console.WriteLine("/sms - Send an SMS notification");
        Console.WriteLine("\tpass 2 parameters: header and message");
        break;
      case "/email":
        if (!CheckCommand(parts)) return;
        _notificationService.TrySendNotification<EmailNotificationChannel>(parts[1], parts[2], out error);
        if (!string.IsNullOrEmpty(error)) Console.WriteLine($"Error sending email notification: {error}");
        break;
      case "/sms":
        if (!CheckCommand(parts)) return;
        _notificationService.TrySendNotification<EmailNotificationChannel>(parts[1], parts[2], out error);
        if (!string.IsNullOrEmpty(error)) Console.WriteLine($"Error sending email notification: {error}");
        break;
      default:
        Console.WriteLine("Unknown command. Please use 'send email' or 'send sms'.");
        break;
    }
  }

  private bool CheckCommand(string[] parts)
  {
    if (parts.Length < 3)
    {
      Console.WriteLine("Invalid command. Please provide header and message for notification.");
      return false;
    }
    return true;
  }
}