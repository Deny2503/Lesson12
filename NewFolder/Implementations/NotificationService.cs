using Lesson12.NewFolder.Interfaces;

namespace Lesson12.NewFolder.Implementations
{
    public class NotificationService : INotificationService
    {
        public IEnumerable<string> GetUnread() => new[] { "Нове замовлення", "Повідомлення від адміністратора" };
    }
}
