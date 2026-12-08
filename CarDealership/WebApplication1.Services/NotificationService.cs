using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Text;
using WebApplication1.Data.Models;
using WebApplication1.Data.Repository.Contracts;
using WebApplication1.Services.Core;

namespace WebApplication1.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository notificationRepository;
        private readonly IUserRepository userRepository;
        public NotificationService(INotificationRepository notificationRepository, IUserRepository userRepository)
        {
            this.notificationRepository = notificationRepository;
            this.userRepository = userRepository;
        }
        public IEnumerable<Notification> GetNotificationsForUser(string userId)
        {
            return notificationRepository.GetAllAsNoTracking().Where(n => n.ReceiverId == userId).OrderByDescending(n => n.SentAt).ToList();
        }

        public async Task<bool> SendNotificationAsync(string receiverId, string message, string? comment)
        {
            if (string.IsNullOrWhiteSpace(receiverId) || string.IsNullOrWhiteSpace(message))
            {
                return false;
            }

            Notification notification = new Notification()
            {
                Id = Guid.NewGuid(),
                ReceiverId = receiverId,
                Message = message.Trim(),
                Comment = string.IsNullOrWhiteSpace(comment) ? null : comment.Trim(),
                SentAt = DateTime.Now
            };

            try
            {
                notificationRepository.Add(notification);
                await notificationRepository.SaveChangesAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteNotification(string userId, Guid notificationId)
        {
            Notification? notification = notificationRepository.GetAllAsNoTracking().FirstOrDefault(n => n.Id == notificationId);
            if (notification == null || notification.ReceiverId != userId)
            {
                return false;
            }

            notificationRepository.Remove(notification);
            notificationRepository.SaveChanges();
            return true;
        }

        public bool DeleteAllNotificationForUser(string userId)
        {
            IEnumerable<Notification> notifications = notificationRepository.GetAllAsNoTracking().Where(n => n.ReceiverId == userId).ToList();
            if (!notifications.Any())
            {
                return false;
            }

            foreach (var notification in notifications)
            {
                notificationRepository.Remove(notification);
            }
            notificationRepository.SaveChanges();
            return true;
        }

        public bool SendNotificationToUser(string receiverId, string message, string? comment)
        {
            ApplicationUser? receiver = userRepository.GetAllAsNoTracking().FirstOrDefault(u => u.Id == receiverId);
            if (receiver == null)
            {
                return false;
            }

            notificationRepository.Add(new Notification
            {
                Id = Guid.NewGuid(),
                ReceiverId = receiver.Id,
                Message = message,
                Comment = comment,
                SentAt = DateTime.Now
            });
            notificationRepository.SaveChanges();
            return true;
        }

        public bool SendNotificationToAllUsers(string message, string? comment)
        {
            if (string.IsNullOrWhiteSpace(message))
            {
                return false;
            }
            foreach (ApplicationUser user in userRepository.GetAllAsNoTracking())
            {
                notificationRepository.Add(new Notification
                {
                    Id = Guid.NewGuid(),
                    ReceiverId = user.Id,
                    Message = message,
                    Comment = comment,
                    SentAt = DateTime.Now
                });
            }
            notificationRepository.SaveChanges();
            return true;
        }
    }
}