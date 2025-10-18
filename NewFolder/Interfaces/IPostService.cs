using Lesson12.Models;

namespace Lesson12.NewFolder.Interfaces
{
    public interface IPostService
    {
        IEnumerable<Post> GetLatest(int count);
    }
}
