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
using System;
using System.Globalization; 

namespace QuanLyCongViecCaNhan.Pages.Tasks
{
    [Authorize]
    public class CalendarModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public CalendarModel(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public DateTime CurrentMonth { get; set; } 
        public List<DayWithTasks> Days { get; set; } 
        public string[] DayNames { get; private set; } 

        public class DayWithTasks
        {
            public DateTime Date { get; set; }
            public bool IsInCurrentMonth { get; set; } 
            public bool IsToday { get; set; }
            public List<Models.Task> Tasks { get; set; } = new List<Models.Task>();
        }

        public async System.Threading.Tasks.Task OnGetAsync(int? year, int? month)
        {
            var currentUser = await _userManager.GetUserAsync(User);
            if (currentUser == null)
            {
                Days = new List<DayWithTasks>(); 
                return;
            }

            if (year.HasValue && month.HasValue && month.Value >= 1 && month.Value <= 12)
            {
                CurrentMonth = new DateTime(year.Value, month.Value, 1);
            }
            else
            {
                CurrentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); 
            }

            var cultureInfo = CultureInfo.CurrentCulture; 
            DayNames = cultureInfo.DateTimeFormat.AbbreviatedDayNames;
            if (cultureInfo.DateTimeFormat.FirstDayOfWeek != DayOfWeek.Monday)
            {
                
            }
            DayNames = new string[] { "Hai", "Ba", "Tư", "Năm", "Sáu", "Bảy", "CN" };


            var startDateRange = CurrentMonth.AddMonths(-1);
            var endDateRange = CurrentMonth.AddMonths(2).AddDays(-1);

            var userTasks = await _context.Tasks
                                .Where(t => t.UserId == currentUser.Id &&
                                            t.DueDate.HasValue &&
                                            t.DueDate.Value.Date >= startDateRange.Date &&
                                            t.DueDate.Value.Date <= endDateRange.Date)
                                .OrderBy(t => t.DueDate)
                                .ToListAsync();

            Days = new List<DayWithTasks>();
            var firstDayOfMonth = CurrentMonth;
            var daysInMonth = DateTime.DaysInMonth(CurrentMonth.Year, CurrentMonth.Month);

            int offset = (int)firstDayOfMonth.DayOfWeek;
            if (offset == 0) offset = 6; 
            else offset--; 

            var calendarStartDate = firstDayOfMonth.AddDays(-offset);

            for (int i = 0; i < 42; i++) 
            {
                var currentDate = calendarStartDate.AddDays(i);
                var dayWithTasks = new DayWithTasks
                {
                    Date = currentDate,
                    IsInCurrentMonth = currentDate.Month == CurrentMonth.Month,
                    IsToday = currentDate.Date == DateTime.Today.Date,
                    Tasks = userTasks.Where(t => t.DueDate.HasValue && t.DueDate.Value.Date == currentDate.Date).ToList()
                };
                Days.Add(dayWithTasks);

                if (i >= 34 && currentDate.Month > CurrentMonth.Month && currentDate.DayOfWeek == DayOfWeek.Sunday)
                    break;
            }
        }
    }
}