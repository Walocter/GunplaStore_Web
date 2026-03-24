using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Webthoitrang_2485.Models;
using Webthoitrang_2485.Repositories;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Webthoitrang_2485.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        // Thêm IProductRepository và ICategoryRepository vào Constructor
        public HomeController(ILogger<HomeController> logger, IProductRepository productRepository, ICategoryRepository categoryRepository)
        {
            _logger = logger;
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        // Cập nhật hàm Index để nhận tham số tìm kiếm và lọc
        public async Task<IActionResult> Index(string searchString, int? categoryId, decimal? minPrice, decimal? maxPrice)
        {
            var products = await _productRepository.GetAllAsync();
            var query = products.AsQueryable();

            // Lọc theo tên
            if (!string.IsNullOrEmpty(searchString))
            {
                query = query.Where(p => p.Name.ToLower().Contains(searchString.ToLower()));
            }

            // Lọc theo danh mục (Series/Loại)
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            // Lọc theo khoảng giá
            if (minPrice.HasValue)
            {
                query = query.Where(p => p.Price >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                query = query.Where(p => p.Price <= maxPrice.Value);
            }

            // Đổ dữ liệu ra ViewBag để làm Dropdown List trên View
            var categories = await _categoryRepository.GetAllAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            ViewData["CurrentFilter"] = searchString;

            return View(query.ToList());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}