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
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public DeleteModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty] 
        public Models.Task TaskToDelete { get; set; }

        
        public Models.Task TaskDisplay { get; set; }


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

            
            TaskDisplay = await _context.Tasks
                                 .FirstOrDefaultAsync(m => m.Id == id && m.UserId == currentUser.Id);

            if (TaskDisplay == null)
            {
                return NotFound(); 
            }

            TaskToDelete = TaskDisplay;

            return Page();
        }

        public async System.Threading.Tasks.Task<IActionResult> OnPostAsync(int? id) 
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

            var taskToDeleteFromDb = await _context.Tasks
                                         .FirstOrDefaultAsync(m => m.Id == id && m.UserId == currentUser.Id);

            if (taskToDeleteFromDb == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy công việc hoặc bạn không có quyền xóa.";
                return RedirectToPage("./Index");
            }

            try
            {
                _context.Tasks.Remove(taskToDeleteFromDb);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Công việc đã được xóa thành công!";
            }
            catch (Exception ex)
            {
                // Log lỗi (nếu cần)
                System.Diagnostics.Debug.WriteLine($"Error deleting task: {ex.Message}");
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi xóa công việc. Vui lòng thử lại.";
            }

            return RedirectToPage("./Index");
        }
    }
}