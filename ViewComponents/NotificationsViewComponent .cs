using Lesson12.NewFolder.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lesson12.ViewComponents
{
    public class NotificationsViewComponent : ViewComponent
    {
        private readonly INotificationService _service;
        public NotificationsViewComponent(INotificationService service) => _service = service;

        public IViewComponentResult Invoke()
        {
            var notifications = _service.GetUnread();
            return View(notifications);
        }
    }
}
