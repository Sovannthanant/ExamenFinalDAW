using CalendrierAvent.Data.Models;
using CalendrierAvent.Data.Models.EnumPersonnalises;

namespace CalendrierAvent.Data
{
    public class DataSeeder
    {
        private readonly CalendrierAventDbContext _context;

        /// <summary>
        /// Crée le seeder qui ajoute les données initiales dans la base de données
        /// </summary>
        /// <param name="context">Le contexte de la base de données</param>
        public DataSeeder(CalendrierAventDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Ajoute toutes les données initiales : équipes, participants et cases
        /// </summary>
        public void Seed()
        {
            SeedEquipes();
            SeedParticipants();
            SeedCases();
        }

        /// <summary>
        /// Ajoute les équipes, seulement si la table des équipes est vide
        /// </summary>
        private void SeedEquipes()
        {
            // Seulement si la table est vide
            if (_context.Equipes.Any())
            {
                return;
            }

            _context.Equipes.AddRange(
                new Equipe { Nom = "Techniques de l'informatique" },
                new Equipe { Nom = "Sciences de la nature" },
                new Equipe { Nom = "Comité des fêtes" });
            _context.SaveChanges();
        }

        /// <summary>
        /// Ajoute les participants et les lie à leur équipe, seulement si la table des participants est vide
        /// </summary>
        private void SeedParticipants()
        {
            // Seulement si la table est vide
            if (_context.Participants.Any())
            {
                return;
            }
            
            // Q1. Ajout des données inititales pour les participants.
            List<Participant> participants = new List<Participant>
            {
                // J'ai attribué "EquipeId = 1" pour l'équipe "Technique de l'informatique".
                new Participant { Prenom = "Sovannthanant", Nom = "Vann", EquipeId = 1},
                new Participant { Prenom = "Samuel", Nom = "Lacombe", EquipeId = 1},
                new Participant { Prenom = "William", Nom = "JeSaisPas", EquipeId = null},
                new Participant { Prenom = "Jespere", Nom = "PasserExam", EquipeId = null},
            };

            _context.Participants.AddRange(participants);
            _context.SaveChanges();
        }

        /// <summary>
        /// Ajoute les cases du calendrier, seulement si la table des cases est vide
        /// </summary>
        private void SeedCases()
        {
            // Seulement si la table est vide
            if (_context.Cases.Any())
            {
                return;
            }

            List<Case> cases = new List<Case>
            {
                new Case { Jour = 1, Titre = "Écrire un mot de remerciement", Description = "Écrivez un mot de remerciement à une personne du cégep.", Type = TypeSurprise.Defi, Points = 10 },
                new Case { Jour = 2, Titre = "Chocolat chaud épicé", Description = "Lait, cacao, cannelle et une pincée de muscade.", Type = TypeSurprise.Recette, Points = 5 },
                new Case { Jour = 3, Titre = "Blague du bonhomme de neige", Description = "Que mange un bonhomme de neige au déjeuner ? Des flocons !", Type = TypeSurprise.Blague, Points = 5 },
                new Case { Jour = 5, Titre = "Un café gratuit", Description = "Présentez ce bon à la cafétéria du cégep.", Type = TypeSurprise.Bon, Points = 15 },
                new Case { Jour = 8, Titre = "Biscuits au gingembre", Description = "Farine, mélasse, gingembre et beaucoup de patience.", Type = TypeSurprise.Recette, Points = 5 },
                new Case { Jour = 10, Titre = "Dix minutes de marche dehors", Description = "Prenez l'air dix minutes entre deux cours.", Type = TypeSurprise.Defi, Points = 10 },
                new Case { Jour = 12, Titre = "Blague du lutin distrait", Description = "Pourquoi le lutin est-il en retard ? Il a perdu le nord !", Type = TypeSurprise.Blague, Points = 5 },
                new Case { Jour = 15, Titre = "Aider au centre d'aide", Description = "Expliquez une notion à quelqu'un pendant 15 minutes.", Type = TypeSurprise.Defi, Points = 20 },
                new Case { Jour = 20, Titre = "Dix pages imprimées", Description = "Ce bon donne dix pages imprimées gratuitement.", Type = TypeSurprise.Bon, Points = 15 },
                new Case { Jour = 24, Titre = "Tire sur la neige", Description = "Faites bouillir le sirop d'érable, puis versez-le sur la neige.", Type = TypeSurprise.Recette, Points = 5 }
            };

            _context.Cases.AddRange(cases);
            _context.SaveChanges();
        }
    }
}
