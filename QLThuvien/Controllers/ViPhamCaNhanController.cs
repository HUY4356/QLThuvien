using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QLThuvien.Data;
using QLThuvien.Models;
using System.Linq;
using System.Threading.Tasks;

namespace QLThuvien.Controllers
{
    [Authorize]
    public class ViPhamCaNhanController : Controller
    {
        private readonly ThuVienDbContext _context;                 // ĐẢM BẢO là ThuVienDbContext
        private readonly UserManager<IdentityUser> _userManager;

        public ViPhamCaNhanController(ThuVienDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var identity = await _userManager.GetUserAsync(User);
            if (identity == null) return Redirect("/Identity/Account/Login");

            // Map email -> Users.Id (int)
            var appUserId = await _context.Users
                .Where(u => u.Email.ToLower() == identity.Email!.ToLower())
                .Select(u => (int?)u.Id)
                .FirstOrDefaultAsync();

            if (appUserId == null)
            {
                // Chưa có user nghiệp vụ khớp với tài khoản Identity
                // Tuỳ nghiệp vụ: tạo mới/mapping hoặc báo không có dữ liệu
                return View(model: null);
            }

            // Bây giờ so sánh int với int => không còn lỗi int vs string
            var viPham = await _context.ViPhamUsers
                .Include(vp => vp.User)
                .FirstOrDefaultAsync(vp => vp.UserId == appUserId.Value);

            return View(viPham);
        }
    }
}
