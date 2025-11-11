
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace QuanLyCongViecCaNhan.Models 
{
    public class Task
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên công việc là bắt buộc.")]
        [StringLength(200, ErrorMessage = "Tên công việc không được vượt quá 200 ký tự.")]
        [Display(Name = "Tên Công Việc")]
        public string Title { get; set; }

        [StringLength(1000, ErrorMessage = "Mô tả không được vượt quá 1000 ký tự.")]
        [Display(Name = "Mô Tả")]
        public string? Description { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Ngày Tạo")]
        public DateTime CreatedAt { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Ngày Hết Hạn")]
        public DateTime? DueDate { get; set; }

        [Required(ErrorMessage = "Mức độ ưu tiên là bắt buộc.")]
        [Display(Name = "Mức Độ Ưu Tiên")]
        public PriorityLevel Priority { get; set; }

        [Required(ErrorMessage = "Trạng thái là bắt buộc.")]
        [Display(Name = "Trạng Thái")]
        public StatusLevel Status { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Ngày Cập Nhật")]
        public DateTime? UpdatedAt { get; set; }

        [Required(ErrorMessage = "UserId là bắt buộc.")]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual IdentityUser User { get; set; } 
    }

    public enum PriorityLevel
    {
        [Display(Name = "Thấp")]
        Low = 0,
        [Display(Name = "Trung bình")]
        Medium = 1,
        [Display(Name = "Cao")]
        High = 2
    }

    public enum StatusLevel
    {
        [Display(Name = "Chưa bắt đầu")]
        NotStarted = 0,
        [Display(Name = "Đang thực hiện")]
        InProgress = 1,
        [Display(Name = "Hoàn thành")]
        Completed = 2,
        [Display(Name = "Tạm hoãn")]
        OnHold = 3,
        [Display(Name = "Đã hủy")]
        Cancelled = 4
    }
}