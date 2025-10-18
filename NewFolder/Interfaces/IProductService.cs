using Lesson12.Models;

namespace Lesson12.NewFolder.Interfaces
{
    public interface IProductService
    {
        IEnumerable<Product> GetAll();
        IEnumerable<Product> GetTopProducts(int count);
    }
}
