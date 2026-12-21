using CalendrierAvent.Data;
using CalendrierAvent.Data.Models;
using System.Collections.Generic;
using System.Linq;

namespace CalendrierAvent.ViewModels
{
    public class EquipeViewModel : BaseViewModel
    {
        private readonly Equipe _equipe;
        // J'importe direcement la base de données.
        private readonly CalendrierAventDbContext _context;


        /// <summary>
        /// Crée le ViewModel d'une équipe et de ses membres, triés par prénom
        /// </summary>
        /// <param name="equipe">L'équipe du modèle, avec ses participants (Include)</param>
        public EquipeViewModel(Equipe equipe)
        {
            _equipe = equipe;

            Membres = new List<ParticipantViewModel>();
            foreach (Participant participant in equipe.Participants.OrderBy(p => p.Prenom))
            {
                Membres.Add(new ParticipantViewModel(participant));
            }
        }

        public int Id => _equipe.Id;

        public string Nom => _equipe.Nom;

        public List<ParticipantViewModel> Membres { get; }

        // Ça doit être la raison pourquoi les équipes on toujouts 0 participant et - points.
        public string NombreParticipantsTexte => $"{Membres.Count()} participant(s)";

        private int _totalPoints;

        /// <summary>
        /// Total des points des cases ouvertes par les membres de l'équipe (calculé par EquipesViewModel)
        /// </summary>
        public int TotalPoints
        {
            get => _totalPoints;
            set
            {
                if (_totalPoints != value)
                {
                    _totalPoints = value;
                    RaisePropertyChanged();
                }
            }
        }
    }
}
