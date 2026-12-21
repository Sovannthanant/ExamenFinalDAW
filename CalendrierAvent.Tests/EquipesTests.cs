using CalendrierAvent.Data;
using CalendrierAvent.Data.Data;
using CalendrierAvent.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CalendrierAvent.Tests
{
    public class EquipesTests
    {
        /// <summary>
        /// Crée un contexte de base de données SQLite en mémoire pour les tests.
        /// Créez ensuite vos fournisseurs de données avec ce contexte.
        /// </summary>
        /// <returns>Le contexte de base de données en mémoire</returns>
        private CalendrierAventDbContext CreerContexte()
        {
            DbContextOptions<CalendrierAventDbContext> options = new DbContextOptionsBuilder<CalendrierAventDbContext>()
                .UseSqlite("DataSource=:memory:")
                .Options;

            CalendrierAventDbContext context = new CalendrierAventDbContext(options);
            context.Database.OpenConnection();
            context.Database.EnsureCreated();

            return context;
        }

    }
}
