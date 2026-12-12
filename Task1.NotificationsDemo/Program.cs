// Program.cs
using Microsoft.Extensions.DependencyInjection;

var services = new ServiceCollection();

// channedls registration
services.AddSingleton<NotificationService>();
services.AddSingleton<AbstractNotificationChannel>(sp => new EmailNotificationChannel("simple@email.com", "smtp.server.com"));
services.AddSingleton<AbstractNotificationChannel>(sp => new SmsNotificationChannel("+1234567890", "sms.gateway.com"));
services.AddSingleton<ConsoleCommandsReader>();

var provider = services.BuildServiceProvider();
var notifier = provider.GetRequiredService<NotificationService>();
var reader = provider.GetRequiredService<ConsoleCommandsReader>();

// TODO: call through email and sms.
while (true)
{
  var command = Console.ReadLine();
  reader.ReadCommand(command);
}

