using GymManagementSystemMVC02.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagementSystemMVC02.DAL.DbContexts
{
    internal class GymDbContext:DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer($"Server=.;Database=GymManagementSystemMVC02;Trust_Connection=True; TrustServerCertificate=True");
        }
        #region DbSets
        public DbSet<Plan> Plans { get; set; }
        #endregion

    }
}
