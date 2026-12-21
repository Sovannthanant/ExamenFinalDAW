using CalendrierAvent.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace CalendrierAvent.Data.Data
{
    public class EquipeDataProvider : IEquipeDataProvider
    {
        private readonly CalendrierAventDbContext _context;

        /// <summary>
        /// Crée le fournisseur de données des équipes
        /// </summary>
        /// <param name="context">Le contexte de la base de données</param>
        public EquipeDataProvider(CalendrierAventDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retourne les équipes avec leurs participants, triées par nom
        /// </summary>
        /// <returns>La liste des équipes</returns>
        public List<Equipe> GetEquipes()
        {
            return _context.Equipes
                .OrderBy(e => e.Nom)
                .ToList();
        }

        /// <summary>
        /// Supprime une équipe de la base de données. Ses participants restent dans la base de données,
        /// sans équipe (la relation est configurée en SetNull).
        /// </summary>
        /// <param name="equipeId">L'identifiant de l'équipe à supprimer</param>
        /// <returns>Vrai si l'équipe a été supprimée, faux si elle n'existe pas</returns>
        public bool SupprimerEquipe(int equipeId)
        {
            // J'ai pas eu le temps noooon.
            throw new NotImplementedException();
        }
    }
}
