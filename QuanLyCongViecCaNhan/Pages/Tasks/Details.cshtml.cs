using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuanLyCongViecCaNhan.Data;
using QuanLyCongViecCaNhan.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace QuanLyCongViecCaNhan.Pages.Tasks
{
    [Authorize]
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DetailsModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Models.Task Task { get; set; } 

        public async System.Threading.Tasks.Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                return Challenge(); 
            }

            Task = await _context.Tasks
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == currentUser.Id);

            if (Task == null)
            {
                return NotFound(); 
            }
            return Page();
        }
    }
}