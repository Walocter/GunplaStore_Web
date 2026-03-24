using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Webthoitrang_2485.Models;
using Webthoitrang_2485.Repositories;
using Webthoitrang_2485.Extensions; // Bắt buộc phải có để dùng Session

namespace Webthoitrang_2485.Controllers
{
    [Authorize] // Bắt buộc khách hàng phải đăng nhập mới được dùng giỏ hàng và thanh toán
    public class ShoppingCartController : Controller
    {
        private readonly IProductRepository _productRepository;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        // Constructor đã được cập nhật để tiêm (inject) đủ 3 công cụ cần thiết
        public ShoppingCartController(
            ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IProductRepository productRepository)
        {
            _context = context;
            _userManager = userManager;
            _productRepository = productRepository;
        }

        // Action 1: Xử lý khi khách bấm nút "Thêm vào giỏ"
        [AllowAnonymous] // Cho phép thêm vào giỏ hàng ngay cả khi chưa đăng nhập (tùy chọn)
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null) return NotFound();

            var cartItem = new CartItem
            {
                ProductId = productId,
                Name = product.Name,
                Price = product.Price,
                Quantity = quantity
            };

            // Lấy giỏ hàng từ Session, nếu chưa có thì tạo mới
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart") ?? new ShoppingCart();
            cart.AddItem(cartItem);

            // Lưu ngược lại vào Session
            HttpContext.Session.SetObjectAsJson("Cart", cart);

            // Thêm xong thì quay về trang chủ
            return RedirectToAction("Index", "Home");
        }

        // Action 2: Mở trang xem Giỏ hàng
        public IActionResult Index()
        {
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart") ?? new ShoppingCart();
            return View(cart);
        }

        // Action 3: Xóa 1 món khỏi Giỏ hàng
        public IActionResult RemoveFromCart(int productId)
        {
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart");
            if (cart != null)
            {
                cart.RemoveItem(productId);
                HttpContext.Session.SetObjectAsJson("Cart", cart);
            }
            return RedirectToAction("Index");
        }

        // =======================================================
        // --- PHẦN MỚI: CHỨC NĂNG THANH TOÁN (CHECKOUT) ---
        // =======================================================

        // Action 4: Hiển thị form nhập địa chỉ giao hàng
        public IActionResult Checkout()
        {
            return View(new Order());
        }

        // Action 5: Xử lý lưu hóa đơn vào Database khi bấm "Xác nhận đặt hàng"
        [HttpPost]
        public async Task<IActionResult> Checkout(Order order)
        {
            var cart = HttpContext.Session.GetObjectFromJson<ShoppingCart>("Cart");
            if (cart == null || !cart.Items.Any())
            {
                // Nếu giỏ hàng trống thì từ chối thanh toán, đẩy về trang chủ
                return RedirectToAction("Index", "Home");
            }

            // Lấy thông tin user đang đăng nhập
            var user = await _userManager.GetUserAsync(User);
            order.UserId = user.Id;
            order.OrderDate = DateTime.UtcNow;
            order.TotalPrice = cart.Items.Sum(i => i.Price * i.Quantity);

            // Chuyển dữ liệu từ Giỏ hàng tạm (Session) sang Chi tiết hóa đơn (Database)
            order.OrderDetails = cart.Items.Select(i => new OrderDetail
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                Price = i.Price
            }).ToList();

            // Lưu đơn hàng mới vào Database
            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            // Đặt hàng thành công thì xóa Giỏ hàng đi
            HttpContext.Session.Remove("Cart");

            // Chuyển tới trang thông báo thành công, truyền theo mã đơn hàng (Id)
            return View("OrderCompleted", order.Id);
        }
    }
}