using CalendrierAvent.Data.Models;
using CalendrierAvent.Data.Models.EnumPersonnalises;

namespace CalendrierAvent.ViewModels
{
    /// <summary>
    /// Une case affichée sur le calendrier, avec son état pour le participant sélectionné
    /// </summary>
    public class CaseCalendrierViewModel : BaseViewModel
    {
        private readonly Case _case;

        /// <summary>
        /// Crée le ViewModel d'une case du calendrier. La case est verrouillée et non ouverte au départ.
        /// </summary>
        /// <param name="uneCase">La case du modèle</param>
        public CaseCalendrierViewModel(Case uneCase)
        {
            _case = uneCase;
        }

        public int Id => _case.Id;

        public int Jour => _case.Jour;

        public string Titre => _case.Titre;

        public string Description => _case.Description;

        public TypeSurprise Type => _case.Type;

        public int Points => _case.Points;

        private bool _estDebloquee;

        /// <summary>
        /// Vrai si le jour de la case est arrivé (selon la date choisie)
        /// </summary>
        public bool EstDebloquee
        {
            get => _estDebloquee;
            set
            {
                if (_estDebloquee != value)
                {
                    _estDebloquee = value;
                    RaisePropertyChanged();
                    NotifierEtat();
                }
            }
        }

        private bool _estOuverte;

        /// <summary>
        /// Vrai si le participant sélectionné a déjà ouvert la case
        /// </summary>
        public bool EstOuverte
        {
            get => _estOuverte;
            set
            {
                if (_estOuverte != value)
                {
                    _estOuverte = value;
                    RaisePropertyChanged();
                    NotifierEtat();
                }
            }
        }

        /// <summary>
        /// Titre affiché sur la carte : il reste caché (« ? ») tant que la case n'est pas ouverte
        /// </summary>
        public string TitreAffiche
        {
            get
            {
                if (EstOuverte)
                {
                    return Titre;
                }
                else
                {
                    return "?";
                }
            }
        }

        /// <summary>
        /// Vrai si la case est verrouillée : la carte affiche « Verrouillée »
        /// </summary>
        public bool EstVerrouillee => !EstDebloquee;

        /// <summary>
        /// Vrai tant que la case n'est pas ouverte : le bouton Ouvrir est affiché
        /// (activé seulement si la case est débloquée)
        /// </summary>
        public bool BoutonVisible => !EstOuverte;

        /// <summary>
        /// Points de la case, affichés une fois la case ouverte
        /// </summary>
        public string PointsTexte => $"{Points} points";

        /// <summary>
        /// Nom du bouton Ouvrir pour les lecteurs d'écran (ex. « Ouvrir la case du jour 5 »)
        /// </summary>
        public string NomBoutonOuvrir => $"Ouvrir la case du jour {Jour}";

        /// <summary>
        /// Notifie l'interface que les propriétés calculées à partir de l'état ont changé
        /// </summary>
        private void NotifierEtat()
        {
            RaisePropertyChanged(nameof(TitreAffiche));
            RaisePropertyChanged(nameof(EstVerrouillee));
            RaisePropertyChanged(nameof(BoutonVisible));
        }
    }
}
