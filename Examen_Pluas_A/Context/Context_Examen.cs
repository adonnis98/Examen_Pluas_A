using System;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen_Pluas_A.Context
{
    public class Context_Examen : DbContext
    {
        public DbSet<Models.Futbolista> Futbolistas => Set<Models.Futbolista>();
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=PC34_LAB1\\SQLEXPRESS;Database=FUTBOLISTAS;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
