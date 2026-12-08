using System;
using System.Collections.Generic;
using System.Text;

namespace WebApplication1.GCommon
{
    public class NotificationMessages
    {
        //Assignment messages
        public const string UserNotExists = "The user you are trying to modify no longer exist!";
        public const string RoleAssignNotEists = "The role you are trying to assign no longer exist!";
        public const string UserAlreadyinRole = "User is already in role!";
        public const string UnexpectedError = "Unexpected error occurred! Please try again later!";
        public const string RoleAssigned = "User role assigned successfully!";
        public const string RoleRemoveNotExists = "The role you are trying to remove no longer exist!";
        public const string UserNotInRole = "User was not in the role that you tried to remove!";
        public const string RoleRemoved = "User role removed successfully!";

        //Car messages
        public const string CarCreatedSuccessfully = "Car created successfully!";
        public const string CarCreationFailed = "Car creation failed! Please try again later!";
        public const string CarUpdatedSuccessfully = "Car updated successfully!";
        public const string CarUpdateFailed = "Car update failed! Please try again later!";
        public const string CarDeletedSuccessfully = "Car deleted successfully!";
        public const string CarDeleteFailed = "Car delete failed! Please try again later!";

        //Favorites messages
        public const string FavoriteAddedSuccessfully = "Car added to favorites successfully!";
        public const string FavoriteAddFailed = "Failed to add car to favorites! Please try again later!";
        public const string FavoriteRemovedSuccessfully = "Car removed from favorites successfully!";
        public const string FavoriteRemoveFailed = "Failed to remove car from favorites! Please try again later!";

        //Notification messages
        public const string NotificationSentSuccessfully = "Notification sent successfully!";
        public const string NotificationSendFailed = "Failed to send notification! Please try again later!";
        public const string NotificationDeletedSuccessfully = "Notification deleted successfully!";
        public const string NotificationDeleteFailed = "Failed to delete notification! Please try again later!";
        public const string NotificationDeletedAllSuccessfully = "All notifications deleted successfully!";
        public const string NotificationDeleteAllFailed = "Failed to delete all notifications! Please try again later!";
    }
}
