using Lesson12.Models;
using Lesson12.NewFolder.Interfaces;

namespace Lesson12.NewFolder.Implementations
{
    public class PostService : IPostService
    {
        public IEnumerable<Post> GetLatest(int count) => Enumerable.Range(1, 5).Select(i => new Post
        {
            Id = i,
            Title = $"Пост {i}",
            Content = $"Контент поста {i}"
        });
    }
}
