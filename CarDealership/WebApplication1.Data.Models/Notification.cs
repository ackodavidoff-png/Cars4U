using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using static WebApplication1.GCommon.EntityConstants;

namespace WebApplication1.Data.Models
{
    public class Notification
    {
        [Key]
        public Guid Id { get; set; }
        [Required]
        [ForeignKey(nameof(Receiver))]
        public string ReceiverId { get; set; } = null!;
        [Required]
        public virtual ApplicationUser Receiver { get; set; } = null!;
        [Required]
        [StringLength(NotificationMessageMaxLength, MinimumLength = NotificationMessageMinLength)]
        public string Message { get; set; } = null!;
        [StringLength(NotificationCommentMaxLength, MinimumLength = NotificationCommentMinLength)]
        public string? Comment { get; set; }
        [Required]
        public DateTime SentAt { get; set; }
    }
}
