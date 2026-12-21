using CalendrierAvent.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CalendrierAvent.Data.Data
{
    public class CaseDataProvider : ICaseDataProvider
    {
        private readonly CalendrierAventDbContext _context;

        /// <summary>
        /// Crée le fournisseur de données des cases
        /// </summary>
        /// <param name="context">Le contexte de la base de données</param>
        public CaseDataProvider(CalendrierAventDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retourne toutes les cases, triées par jour
        /// </summary>
        /// <returns>La liste des cases</returns>
        public List<Case> GetCases()
        {
            // Q2. Retourne directement depuis la base de données.
            return _context.Cases
                .OrderBy(c => c.Jour)
                .ToList();
        }

        /// <summary>
        /// Ajoute une case dans la base de données. L'ajout est refusé si une case existe déjà
        /// pour ce jour : un jour ne peut avoir qu'une seule case.
        /// </summary>
        /// <param name="nouvelleCase">La case à ajouter</param>
        /// <returns>Vrai si la case a été ajoutée, faux si son jour a déjà une case</returns>
        public void AjouterCase(Case nouvelleCase)
        {
            // Ajout de la case dans la base de données et sauvegarde.
            _context.Cases.Add(nouvelleCase);
            _context.SaveChanges();
        }

        /// <summary>
        /// Enregistre l'ouverture d'une case par un participant, avec la date et l'heure actuelles.
        /// L'ouverture est refusée si le participant a déjà ouvert la case.
        /// </summary>
        /// <param name="participantId">L'identifiant du participant</param>
        /// <param name="caseId">L'identifiant de la case</param>
        /// <returns>Vrai si l'ouverture a été enregistrée, faux si elle est refusée</returns>
        public bool OuvrirCase(int participantId, int caseId)
        {
            // Ouvrir la case le rendrera "EsOuvert="true"" pour le "participandId".
            // Fonction non termin.
            Case? caseSelectionee = _context.Cases.Find(caseId);

            _context.SaveChanges();
            return true;
        }

        /// <summary>
        /// Retourne les identifiants des cases déjà ouvertes par un participant
        /// </summary>
        /// <param name="participantId">L'identifiant du participant</param>
        /// <returns>La liste des identifiants des cases ouvertes</returns>
        public List<int> GetIdsCasesOuvertes(int participantId)
        {
            return new List<int>();
        }

        /// <summary>
        /// Retourne le total des points des cases ouvertes par un participant
        /// </summary>
        /// <param name="participantId">L'identifiant du participant</param>
        /// <returns>Le total des points</returns>
        public int GetTotalPoints(int participantId)
        {
            // Les identifiants viennent de GetIdsCasesOuvertes (question 8)
            List<int> idsCasesOuvertes = GetIdsCasesOuvertes(participantId);

            return _context.Cases
                .Where(c => idsCasesOuvertes.Contains(c.Id))
                .Sum(c => c.Points);
        }
    }
}
