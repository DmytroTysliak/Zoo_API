using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using ZooAPI.Models;

namespace ZooAPI_2._0.ZooDb
{
    public class ZooDbContext : DbContext
    {
        public ZooDbContext(DbContextOptions<ZooDbContext> options) : base(options) { }

        public DbSet<Animal> Animals { get; set; }
    }
}
