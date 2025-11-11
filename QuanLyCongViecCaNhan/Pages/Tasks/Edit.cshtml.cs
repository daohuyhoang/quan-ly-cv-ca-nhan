
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuanLyCongViecCaNhan.Data;
using QuanLyCongViecCaNhan.Models;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace QuanLyCongViecCaNhan.Pages.Tasks 
{
    [Authorize]
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public EditModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Models.Task TaskToEdit { get; set; } = new Models.Task();

        public SelectList PriorityLevels { get; set; }
        public SelectList StatusLevels { get; set; }

        private string GetEnumDisplayName(Enum enumValue)
        {
            var displayAttribute = enumValue.GetType()
                                            .GetMember(enumValue.ToString())
                                            .First()
                                            .GetCustomAttribute<System.ComponentModel.DataAnnotations.DisplayAttribute>();
            return displayAttribute?.GetName() ?? enumValue.ToString();
        }

        private void PopulateSelectLists(PriorityLevel selectedPriority, StatusLevel selectedStatus)
        {
            PriorityLevels = new SelectList(Enum.GetValues(typeof(PriorityLevel))
                                                .Cast<PriorityLevel>()
                                                .Select(p => new SelectListItem { Value = p.ToString(), Text = GetEnumDisplayName(p) }),
                                            "Value", "Text", selectedPriority);

            StatusLevels = new SelectList(Enum.GetValues(typeof(StatusLevel))
                                              .Cast<StatusLevel>()
                                              .Select(s => new SelectListItem { Value = s.ToString(), Text = GetEnumDisplayName(s) }),
                                          "Value", "Text", selectedStatus);
        }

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

            var taskFromDb = await _context.Tasks
                                 .FirstOrDefaultAsync(m => m.Id == id && m.UserId == currentUser.Id);

            if (taskFromDb == null)
            {
              
                return NotFound();
            }
          
            TaskToEdit = taskFromDb;

            PopulateSelectLists(TaskToEdit.Priority, TaskToEdit.Status);
            return Page();
        }

        public async System.Threading.Tasks.Task<IActionResult> OnPostAsync()
        {

            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                ModelState.AddModelError(string.Empty, "Không thể xác thực người dùng.");
                if (TaskToEdit != null && TaskToEdit.Id != 0) PopulateSelectLists(TaskToEdit.Priority, TaskToEdit.Status);
                return Page();
            }

            var taskFromDb = await _context.Tasks
                                     .FirstOrDefaultAsync(t => t.Id == TaskToEdit.Id && t.UserId == currentUser.Id);

            if (taskFromDb == null)
            {
                ModelState.AddModelError(string.Empty, "Không tìm thấy công việc hoặc bạn không có quyền sửa công việc này.");
                if (TaskToEdit != null && TaskToEdit.Id != 0) PopulateSelectLists(TaskToEdit.Priority, TaskToEdit.Status);
                return Page();
            }

            ModelState.Remove(nameof(TaskToEdit) + "." + nameof(TaskToEdit.User));
            ModelState.Remove(nameof(TaskToEdit) + "." + nameof(TaskToEdit.UserId));
            ModelState.Remove(nameof(TaskToEdit) + "." + nameof(TaskToEdit.CreatedAt));


            if (!ModelState.IsValid)
            {
                System.Diagnostics.Debug.WriteLine("--- EditModel ModelState is INVALID ---");
                foreach (var modelStateKey in ModelState.Keys)
                {
                    var modelStateVal = ModelState[modelStateKey];
                    foreach (var error in modelStateVal.Errors)
                    {
                        System.Diagnostics.Debug.WriteLine($"Key: {modelStateKey}, Error: {error.ErrorMessage}");
                    }
                }
                System.Diagnostics.Debug.WriteLine("--- End EditModel ModelState Errors ---");

                PopulateSelectLists(TaskToEdit.Priority, TaskToEdit.Status);
                return Page(); 
            }

            taskFromDb.Title = TaskToEdit.Title;
            taskFromDb.Description = TaskToEdit.Description;
            taskFromDb.DueDate = TaskToEdit.DueDate;
            taskFromDb.Priority = TaskToEdit.Priority;
            taskFromDb.Status = TaskToEdit.Status;
            taskFromDb.UpdatedAt = DateTime.Now; 

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TaskExists(TaskToEdit.Id))
                {
                    return NotFound();
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Dữ liệu đã bị thay đổi bởi người khác. Vui lòng tải lại trang và thử lại.");
                    PopulateSelectLists(taskFromDb.Priority, taskFromDb.Status); 
                    return Page();
                }
            }
            catch (Exception ex) 
            {
                System.Diagnostics.Debug.WriteLine($"Error saving changes: {ex.Message}");
                ModelState.AddModelError(string.Empty, "Có lỗi xảy ra khi lưu thay đổi. Vui lòng thử lại.");
                PopulateSelectLists(TaskToEdit.Priority, TaskToEdit.Status);
                return Page();
            }


            TempData["SuccessMessage"] = "Công việc đã được cập nhật thành công!";
            return RedirectToPage("./Index");
        }

        private bool TaskExists(int id)
        {
            return _context.Tasks.Any(e => e.Id == id);
        }
    }
}