using Microsoft.AspNetCore.Mvc;
using TechXpress.Services.CategoriesService;
using TechXpress.Services.ProductsService;
using TechXpress.Web.Models;
using TechXpress.Web.ViewModels;

namespace TechXpress.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public HomeController(IProductService productService, ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index()
        {
            var featuredProducts = await _productService.GetFeaturedProductsAsync(8);
            var newArrivals = await _productService.GetFilteredAsync(
                filter: product => product.IsActive,
                orderBy: query => query.OrderByDescending(product => product.CreatedDate),
                includeProperties: "Category,Reviews",
                take: 8);

            var model = new HomePageViewModel
            {
                FeaturedProducts = featuredProducts,
                NewArrivals = newArrivals,
                Categories = await _categoryService.GetAllActiveCategoriesAsync()
            };

            return View(model);
        }

        public IActionResult About() => View();
        public IActionResult Contact() => View();
        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        [Route("Error")]
        public IActionResult Error()
        {
            var model = new TechXpress.Web.Models.ErrorViewModel { RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier };
            return View(model);
        }
    }
}

