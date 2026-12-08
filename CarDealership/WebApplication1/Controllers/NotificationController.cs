using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data.Models;
using WebApplication1.Services.Core;
using WebApplication1.ViewModels.NotificationViewModels;
using static WebApplication1.GCommon.ApplicationConstants;
using static WebApplication1.GCommon.NotificationMessages;

namespace WebApplication1.Controllers
{
    public class NotificationController : BaseController
    {
        private readonly INotificationService notificationService;
        private readonly UserManager<ApplicationUser> userManager;
        public NotificationController(INotificationService notificationService, UserManager<ApplicationUser> userManager)
        {
            this.notificationService = notificationService;
            this.userManager = userManager;
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            string? userId = GetUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "User");
            }
            IEnumerable<NotificationIndexViewModel> notifications = notificationService.GetNotificationsForUserAsync(userId).Select(n => new NotificationIndexViewModel
            {
                Id = n.Id,
                Message = n.Message,
                Comment = n.Comment,
                SentAt = n.SentAt
            });
            return View(notifications);
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Delete(Guid notificationId)
        {
            string? userId = GetUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "User");
            }
            bool isDeleted = notificationService.DeleteNotification(userId, notificationId);
            if (!isDeleted)
            {
                TempData[ErrorNotificationKey] = NotificationDeleteFailed;
                return BadRequest();
            }
            TempData[SuccessNotificationKey] = NotificationDeletedSuccessfully;
            return RedirectToAction("Index");
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> DeleteAll()
        {
            string? userId = GetUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "User");
            }
            bool isDeleted = notificationService.DeleteAllNotificationForUser(userId);
            if (!isDeleted)
            {
                TempData[ErrorNotificationKey] = NotificationDeleteAllFailed;
                return BadRequest();
            }
            TempData[SuccessNotificationKey] = NotificationDeletedAllSuccessfully;
            return RedirectToAction("Index");
        }
        [HttpGet]
        [Authorize(Roles = AdminDefaultRole)]
        public IActionResult SendNotification()
        {
            SendNotificationViewModel model = new SendNotificationViewModel
            {
                Users = userManager.Users.ToList()
            };
            return View(model);
        }
        [HttpPost]
        [Authorize(Roles = AdminDefaultRole)]
        public IActionResult SendNotification(string receiverId, string message, string? comment)
        {
            string? userId = GetUserId();
            if (userId == null)
            {
                return RedirectToAction("Login", "User");
            }
            bool isSent = notificationService.SendNotificationToUser(receiverId, message, comment);
            if (!isSent)
            {
                TempData[ErrorNotificationKey] = NotificationSendFailed;
                return BadRequest();
            }
            TempData[SuccessNotificationKey] = NotificationSentSuccessfully;
            return RedirectToAction("SendNotification", "Notification");
        }
        [HttpPost]
        [Authorize(Roles = AdminDefaultRole)]
        public IActionResult SendNotificationToAllUsers(string message, string? comment)
        {
            string? userId = GetUserId();
            if (userId == null)
            {
                return RedirectToAction("SendNotification", "Admin");
            }
            bool isSent = notificationService.SendNotificationToAllUsers(message, comment);
            if (!isSent)
            {
                TempData[ErrorNotificationKey] = NotificationSendFailed;
                return BadRequest();
            }
            TempData[SuccessNotificationKey] = NotificationSentSuccessfully;
            return RedirectToAction("SendNotification", "Notification");
        }
    }
}
