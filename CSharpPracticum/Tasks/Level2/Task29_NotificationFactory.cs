using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 29. Паттерн «Фабрика» (уведомления)</summary>
[TaskInfo(29, "enum, switch-выражение")]
public class Task29_NotificationFactory : ITask
{
    /// <inheritdoc />
    public string Title => "Паттерн «Фабрика» (уведомления)";

    /// <inheritdoc />
    public string Description => "Реализовать фабрику уведомлений.";

    /// <inheritdoc />
    public string[] Requirements => ["INotification.Send", "Email, Sms, Push", "NotificationFactory.Create(type)", "enum NotificationType"];

    /// <inheritdoc />
    public void Run()
    {
        foreach (NotificationType type in Enum.GetValues<NotificationType>())
        {
            NotificationFactory.Create(type).Send("Практикум готов к проверке");
        }
    }
}

/// <summary>Тип уведомления.</summary>
public enum NotificationType
{
    /// <summary>Письмо.</summary>
    Email,

    /// <summary>SMS.</summary>
    Sms,

    /// <summary>Push.</summary>
    Push,
}

/// <summary>Уведомление.</summary>
public interface INotification
{
    /// <summary>Отправляет сообщение (имитация выводом в консоль).</summary>
    /// <param name="message">Текст.</param>
    void Send(string message);
}

/// <summary>Email-уведомление.</summary>
public class EmailNotification : INotification
{
    /// <inheritdoc />
    public void Send(string message) => Console.WriteLine($"[Email] {message}");
}

/// <summary>SMS-уведомление.</summary>
public class SmsNotification : INotification
{
    /// <inheritdoc />
    public void Send(string message) => Console.WriteLine($"[SMS] {message}");
}

/// <summary>Push-уведомление.</summary>
public class PushNotification : INotification
{
    /// <inheritdoc />
    public void Send(string message) => Console.WriteLine($"[Push] {message}");
}

/// <summary>Фабрика уведомлений.</summary>
public static class NotificationFactory
{
    /// <summary>Создаёт уведомление нужного типа.</summary>
    /// <param name="type">Тип.</param>
    public static INotification Create(NotificationType type) => type switch
    {
        NotificationType.Email => new EmailNotification(),
        NotificationType.Sms => new SmsNotification(),
        NotificationType.Push => new PushNotification(),
        _ => throw new ArgumentOutOfRangeException(nameof(type)),
    };
}
