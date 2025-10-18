using Lesson12.NewFolder.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lesson12.ViewComponents
{
    public class LatestPostsViewComponent : ViewComponent
    {
        private readonly IPostService _postService;
        public LatestPostsViewComponent(IPostService postService) => _postService = postService;

        public IViewComponentResult Invoke(bool compact = false)
        {
            var posts = _postService.GetLatest(5);
            return View(compact ? "Compact" : "Default", posts);
        }
    }
}
