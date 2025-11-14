using Microsoft.EntityFrameworkCore;
using SportsStore.Models;

namespace SportsStore.Data
{
    public class SportsStoreContext : DbContext
    {
        public SportsStoreContext(DbContextOptions<SportsStoreContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }  // bảng User
    }
}
