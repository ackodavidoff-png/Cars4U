using System;
using System.Collections.Generic;
using System.Text;
using WebApplication1.Data.Models;

namespace WebApplication1.ViewModels.NotificationViewModels
{
    public class SendNotificationViewModel
    {
        public string ReceiverId { get; set; } = null!;
        public string Message { get; set; } = null!;
        public string? Comment { get; set; }
        public IEnumerable<ApplicationUser> Users { get; set; } = null!;
    }
}
