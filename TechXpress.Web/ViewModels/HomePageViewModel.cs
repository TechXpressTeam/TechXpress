using System.Collections.Generic;
using TechXpress.Data.Models;

namespace TechXpress.Web.ViewModels
{
    public class HomePageViewModel
    {
        public IEnumerable<ProductViewModel> FeaturedProducts { get; set; } = new List<ProductViewModel>();
        public IEnumerable<ProductViewModel> NewArrivals { get; set; } = new List<ProductViewModel>();
        public IEnumerable<Category> Categories { get; set; } = new List<Category>();
    }
}
