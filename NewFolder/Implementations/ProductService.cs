using Lesson12.Models;
using Lesson12.NewFolder.Interfaces;

namespace Lesson12.NewFolder.Implementations
{
    public class ProductService : IProductService
    {
        private readonly List<Product> _products = new()
    {
        new() { Id=1, Name="iPhone 15", Description="Смартфон", Price=45999, ImageUrl="/images/iphone.jpg" },
        new() { Id=2, Name="MacBook Air", Description="Ноутбук", Price=59999, ImageUrl="/images/macbook.jpg" },
        new() { Id=3, Name="Apple Watch", Description="Годинник", Price=17999, ImageUrl="/images/watch.jpg" },
        new() { Id=4, Name="AirPods Pro", Description="Навушники", Price=8999, ImageUrl="/images/airpods.jpg" },
        new() { Id=5, Name="iPad Pro", Description="Планшет", Price=38999, ImageUrl="/images/ipad.jpg" }
    };

        public IEnumerable<Product> GetAll() => _products;
        public IEnumerable<Product> GetTopProducts(int count) => _products.OrderByDescending(p => p.Price).Take(count);
    }
}
