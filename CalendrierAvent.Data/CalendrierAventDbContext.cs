using CalendrierAvent.Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace CalendrierAvent.Data
{
    public class CalendrierAventDbContext : DbContext
    {
        /// <summary>
        /// Crée un contexte avec des options fournies (ex. une base de données en mémoire pour les tests)
        /// </summary>
        /// <param name="options">Les options de configuration du contexte</param>
        public CalendrierAventDbContext(DbContextOptions<CalendrierAventDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Crée un contexte qui utilise la base de données SQLite de l'application (voir OnConfiguring)
        /// </summary>
        public CalendrierAventDbContext() : base()
        {
        }

        public DbSet<Equipe> Equipes { get; set; }
        public DbSet<Participant> Participants { get; set; }
        public DbSet<Case> Cases { get; set; }

        // TODO: Question 7 : ensemble des ouvertures

        /// <summary>
        /// Configure la base de données SQLite et la journalisation des requêtes,
        /// seulement si le contexte n'a pas déjà été configuré (ex. par les tests)
        /// </summary>
        /// <param name="optionsBuilder">Le constructeur d'options du contexte</param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Chemin : C:\Users\<nom>\CalendrierAvent\calendrieravent.db
                //      Le même fichier est utilisé par la console (Update-Database)
                //      et par l'application empaquetée.
                string dossier = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    "CalendrierAvent");

                // Crée le dossier si nécessaire
                Directory.CreateDirectory(dossier);

                string dbPath = Path.Combine(dossier, "calendrieravent.db");

                optionsBuilder
                    .UseSqlite($"Data Source={dbPath}")
                    .LogTo(
                    // Indiquer la sortie utilisée
                    delegate (string text) { Debug.WriteLine(text); },
                    // Indiquer les types de messages affichés (Array) si on veut filtrer
                    [DbLoggerCategory.Database.Command.Name],
                    // Filtrer par sévérité (niveau minimum)
                    Microsoft.Extensions.Logging.LogLevel.Information)
                    // Ajouter pour afficher toutes les données
                    .EnableSensitiveDataLogging();
            }
        }

        /// <summary>
        /// Configure les relations entre les entités avec la Fluent API
        /// </summary>
        /// <param name="modelBuilder">Le constructeur du modèle</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relation 1:N Equipe – Participant
            //      SetNull : supprimer une équipe garde ses participants, sans équipe (EquipeId devient null).
            modelBuilder.Entity<Equipe>()
                .HasMany(e => e.Participants)
                .WithOne(p => p.Equipe)
                .HasForeignKey(p => p.EquipeId)
                .OnDelete(DeleteBehavior.SetNull);

            // TODO: Question 7 : relation N:M Participant – Case
            /* Je me souvient plus trop comment faire une relation N:M.
            modelBuilder.Entity<Participant>()
                .HasKey(c => new {c.Id});
            modelBuilder.Entity<Case>()
                .HasKey(p => new {p.Id});

            modelBuilder.Entity<Case>()
                .HasMany(p => p.Participants)
                .WithOne(c => c.Participant)
                .HasForeignKey(p => p.ParticipantId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Participant>()
                .HasMany(c => c.Cases)
                .WithOne(p => p.Jour)
                .HasForeignKey(p => p.CaseId)
                .OnDelete(DeleteBehavior.Cascade);  */

        }
    }
}
