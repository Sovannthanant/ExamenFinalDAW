using CalendrierAvent.Data.Models;

namespace CalendrierAvent.Data.Data
{
    public interface IEquipeDataProvider
    {
        /// <summary>
        /// Retourne les équipes avec leurs participants, triées par nom
        /// </summary>
        List<Equipe> GetEquipes();

        /// <summary>
        /// Supprime une équipe. Ses participants restent dans la base de données, sans équipe.
        /// </summary>
        bool SupprimerEquipe(int equipeId);
    }
}
