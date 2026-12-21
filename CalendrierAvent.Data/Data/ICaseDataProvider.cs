using CalendrierAvent.Data.Models;

namespace CalendrierAvent.Data.Data
{
    public interface ICaseDataProvider
    {
        /// <summary>
        /// Retourne toutes les cases, triées par jour
        /// </summary>
        List<Case> GetCases();

        /// <summary>
        /// Ajoute une case dans la base de données, seulement si aucune case n'existe déjà pour son jour
        /// </summary>
        // J'ai changé le retour de la fonction de bool en void.
        void AjouterCase(Case nouvelleCase);

        /// <summary>
        /// Enregistre l'ouverture d'une case par un participant, s'il ne l'a pas déjà ouverte
        /// </summary>
        bool OuvrirCase(int participantId, int caseId);

        /// <summary>
        /// Retourne les identifiants des cases déjà ouvertes par un participant
        /// </summary>
        List<int> GetIdsCasesOuvertes(int participantId);

        /// <summary>
        /// Retourne le total des points des cases ouvertes par un participant
        /// </summary>
        int GetTotalPoints(int participantId);
    }
}
