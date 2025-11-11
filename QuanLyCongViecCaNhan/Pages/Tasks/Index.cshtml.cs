
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using QuanLyCongViecCaNhan.Data;
using QuanLyCongViecCaNhan.Models; 
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering; 
using System; 
using System.Reflection; 

namespace QuanLyCongViecCaNhan.Pages.Tasks
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public IndexModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IList<Models.Task> Tasks { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; } 

        [BindProperty(SupportsGet = true)]
        public StatusLevel? FilterStatus { get; set; } 

        [BindProperty(SupportsGet = true)]
        public PriorityLevel? FilterPriority { get; set; } 

        [BindProperty(SupportsGet = true)]
        public string? SortOrder { get; set; } 

        public SelectList StatusFilterOptions { get; set; }
        public SelectList PriorityFilterOptions { get; set; }


        private string GetEnumDisplayName(Enum enumValue)
        {
            var memberInfo = enumValue.GetType().GetMember(enumValue.ToString()).FirstOrDefault();
            if (memberInfo == null) return enumValue.ToString();

            var displayAttribute = memberInfo
                .GetCustomAttributes(typeof(System.ComponentModel.DataAnnotations.DisplayAttribute), false)
                .FirstOrDefault() as System.ComponentModel.DataAnnotations.DisplayAttribute;

            return displayAttribute?.GetName() ?? enumValue.ToString();
        }

        private void PopulateFilterDropdowns()
        {
            var statusValues = Enum.GetValues(typeof(StatusLevel)).Cast<StatusLevel>()
                                .Select(s => new SelectListItem { Value = s.ToString(), Text = GetEnumDisplayName(s) })
                                .ToList();
            statusValues.Insert(0, new SelectListItem { Value = "", Text = "Tất cả Trạng thái" }); 
            StatusFilterOptions = new SelectList(statusValues, "Value", "Text", FilterStatus?.ToString());

            var priorityValues = Enum.GetValues(typeof(PriorityLevel)).Cast<PriorityLevel>()
                                .Select(p => new SelectListItem { Value = p.ToString(), Text = GetEnumDisplayName(p) })
                                .ToList();
            priorityValues.Insert(0, new SelectListItem { Value = "", Text = "Tất cả Ưu tiên" }); 
            PriorityFilterOptions = new SelectList(priorityValues, "Value", "Text", FilterPriority?.ToString());
        }


        public async System.Threading.Tasks.Task OnGetAsync()
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                Tasks = new List<Models.Task>(); 
                PopulateFilterDropdowns();
                return;
            }

            IQueryable<Models.Task> tasksIQ = _context.Tasks
                                                      .Where(t => t.UserId == currentUser.Id);

            // 1. Lọc theo SearchString (Tên công việc)
            if (!string.IsNullOrEmpty(SearchString))
            {
                tasksIQ = tasksIQ.Where(s => s.Title.Contains(SearchString));
            }

            // 2. Lọc theo Trạng thái
            if (FilterStatus.HasValue)
            {
                tasksIQ = tasksIQ.Where(x => x.Status == FilterStatus.Value);
            }

            // 3. Lọc theo Mức độ ưu tiên
            if (FilterPriority.HasValue)
            {
                tasksIQ = tasksIQ.Where(x => x.Priority == FilterPriority.Value);
            }

            // 4. Sắp xếp
            ViewData["CurrentSort"] = SortOrder; 
            ViewData["TitleSortParm"] = string.IsNullOrEmpty(SortOrder) || SortOrder != "title_asc" ? "title_asc" : "title_desc";
            ViewData["DateSortParm"] = SortOrder == "Date" ? "date_desc" : "Date";
            ViewData["PrioritySortParm"] = SortOrder == "Priority" ? "priority_desc" : "Priority";
            ViewData["StatusSortParm"] = SortOrder == "Status" ? "status_desc" : "Status";


            switch (SortOrder)
            {
                case "title_desc":
                    tasksIQ = tasksIQ.OrderByDescending(s => s.Title);
                    break;
                case "title_asc": 
                    tasksIQ = tasksIQ.OrderBy(s => s.Title);
                    break;
                case "Date": // Sắp xếp theo Ngày hết hạn tăng dần
                    tasksIQ = tasksIQ.OrderBy(s => s.DueDate);
                    break;
                case "date_desc": // Sắp xếp theo Ngày hết hạn giảm dần
                    tasksIQ = tasksIQ.OrderByDescending(s => s.DueDate);
                    break;
                case "Priority": // Sắp xếp theo Ưu tiên tăng dần (Low -> High)
                    tasksIQ = tasksIQ.OrderBy(s => s.Priority);
                    break;
                case "priority_desc": // Sắp xếp theo Ưu tiên giảm dần (High -> Low)
                    tasksIQ = tasksIQ.OrderByDescending(s => s.Priority);
                    break;
                case "Status": // Sắp xếp theo Trạng thái tăng dần
                    tasksIQ = tasksIQ.OrderBy(s => s.Status);
                    break;
                case "status_desc": // Sắp xếp theo Trạng thái giảm dần
                    tasksIQ = tasksIQ.OrderByDescending(s => s.Status);
                    break;
                default: // Mặc định sắp xếp theo Ngày tạo giảm dần (công việc mới nhất lên đầu)
                    tasksIQ = tasksIQ.OrderByDescending(s => s.CreatedAt);
                    break;
            }

            Tasks = await tasksIQ.AsNoTracking().ToListAsync(); 
            PopulateFilterDropdowns(); 
        }
    }
}