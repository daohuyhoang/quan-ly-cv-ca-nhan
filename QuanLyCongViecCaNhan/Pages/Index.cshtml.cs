using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;

namespace QuanLyCongViecCaNhan.Pages
{
    public class IndexModel : PageModel
    {
        private readonly SignInManager<IdentityUser> _signInManager;

        public IndexModel(SignInManager<IdentityUser> signInManager)
        {
            _signInManager = signInManager;
        }

        public IActionResult OnGet()
        {
            // Nếu người dùng đã đăng nhập, chuyển hướng họ đến trang danh sách công việc
            if (_signInManager.IsSignedIn(User))
            {
                return RedirectToPage("/Tasks/Index");
            }

            // Nếu chưa đăng nhập, hiển thị trang landing page này
            return Page();
        }
    }
}