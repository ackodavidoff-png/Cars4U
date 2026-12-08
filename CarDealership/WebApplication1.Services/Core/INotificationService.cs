using System;
using System.Collections.Generic;
using System.Text;
using WebApplication1.Data.Models;

namespace WebApplication1.Services.Core
{
    public interface INotificationService
    {
        IEnumerable<Notification> GetNotificationsForUserAsync(string userId);
        Task<bool> SendNotificationAsync(string receiverId, string message, string? comment);
        bool DeleteNotification(string userId, Guid notificationId);
        bool DeleteAllNotificationForUser(string userId);
        bool SendNotificationToUser(string receiverId, string message, string? comment);
        bool SendNotificationToAllUsers(string message, string? comment);
    }
}