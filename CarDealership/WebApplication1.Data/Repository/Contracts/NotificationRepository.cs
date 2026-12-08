using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Text;
using WebApplication1.Data.Models;
using WebApplication1.Data.Repository.Common;

namespace WebApplication1.Data.Repository.Contracts
{
    public class NotificationRepository : BaseRepository<Notification>, INotificationRepository
    {
        public NotificationRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<Notification?> GetByIdAsync(Guid id)
        {
            return await DbContext.Set<Notification>().FirstOrDefaultAsync(n => n.Id == id);
        }
    }
}
