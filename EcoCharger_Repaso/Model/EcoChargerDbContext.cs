using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EcoCharger_Repaso.Model
{
    public class EcoChargerDbContext : DbContext
    {
        public virtual DbSet<Station> Stations { get; set; }
        public virtual DbSet<Charger> Chargers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=EcoCharger_Repaso");
        }
    }
}
