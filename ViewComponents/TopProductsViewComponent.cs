using Lesson12.NewFolder.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lesson12.ViewComponents
{
    public class TopProductsViewComponent : ViewComponent
    {
        private readonly IProductService _productService;
        public TopProductsViewComponent(IProductService productService) => _productService = productService;

        public IViewComponentResult Invoke()
        {
            var products = _productService.GetTopProducts(3);
            return View(products);
        }
    }
}
