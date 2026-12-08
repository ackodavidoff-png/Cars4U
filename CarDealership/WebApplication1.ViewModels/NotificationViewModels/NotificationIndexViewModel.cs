using System;
using System.Collections.Generic;
using System.Text;

namespace WebApplication1.ViewModels.NotificationViewModels
{
    public class NotificationIndexViewModel
    {
        public Guid Id { get; set; }
        public string Message { get; set; } = null!;
        public string? Comment { get; set; }
        public DateTime SentAt { get; set; }
    }
}
