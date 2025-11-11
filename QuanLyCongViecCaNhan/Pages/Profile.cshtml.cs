using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations; // Cho DisplayAttribute (nếu dùng)
using System.Threading.Tasks;

namespace QuanLyCongViecCaNhan.Pages
{
    [Authorize]
    public class ProfileModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;

        public ProfileModel(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        public string Username { get; set; }
        public string Email { get; set; }
        // Bạn có thể thêm các thuộc tính khác nếu muốn, ví dụ: số điện thoại nếu có trong IdentityUser

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                // Không nên xảy ra nếu có [Authorize]
                return NotFound($"Không thể tải người dùng với ID '{_userManager.GetUserId(User)}'.");
            }

            Username = user.UserName;
            Email = user.Email;
            // PhoneNumber = user.PhoneNumber; // Ví dụ

            return Page();
        }
    }
}