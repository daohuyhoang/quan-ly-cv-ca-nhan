
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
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
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CreateModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [BindProperty]
        public Models.Task TaskInput { get; set; } = new Models.Task(); 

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

        
        private void PopulateSelectLists()
        {
            PriorityLevels = new SelectList(Enum.GetValues(typeof(PriorityLevel))
                                                .Cast<PriorityLevel>()
                                                .Select(p => new SelectListItem { Value = p.ToString(), Text = GetEnumDisplayName(p) }),
                                            "Value", "Text", TaskInput.Priority); 

            StatusLevels = new SelectList(Enum.GetValues(typeof(StatusLevel))
                                              .Cast<StatusLevel>()
                                              .Select(s => new SelectListItem { Value = s.ToString(), Text = GetEnumDisplayName(s) }),
                                          "Value", "Text", TaskInput.Status); 
        }

        public void OnGet()
        {
           
            TaskInput.Priority = PriorityLevel.Medium;
            TaskInput.Status = StatusLevel.NotStarted;
            PopulateSelectLists(); 
        }

        public async System.Threading.Tasks.Task<IActionResult> OnPostAsync()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                ModelState.AddModelError(string.Empty, "Không thể xác thực người dùng. Vui lòng đăng nhập lại.");
                PopulateSelectLists();
                return Page();
            }

            TaskInput.UserId = currentUser.Id;
            TaskInput.CreatedAt = DateTime.Now;

            ModelState.Remove(nameof(TaskInput) + "." + nameof(TaskInput.User)); 
            ModelState.Remove(nameof(TaskInput) + "." + nameof(TaskInput.UserId)); 

            if (!ModelState.IsValid)
            {
               
                System.Diagnostics.Debug.WriteLine("--- CreateModel ModelState is INVALID ---");
                foreach (var modelStateKey in ModelState.Keys)
                {
                    var modelStateVal = ModelState[modelStateKey];
                    foreach (var error in modelStateVal.Errors)
                    {
                        System.Diagnostics.Debug.WriteLine($"Key: {modelStateKey}, Error: {error.ErrorMessage}");
                    }
                }
                System.Diagnostics.Debug.WriteLine("--- End CreateModel ModelState Errors ---");

                PopulateSelectLists(); 
                return Page();
            }

            _context.Tasks.Add(TaskInput);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Công việc đã được tạo thành công!";
            return RedirectToPage("./Index");
        }
    }
}