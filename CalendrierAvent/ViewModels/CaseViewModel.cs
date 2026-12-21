using CalendrierAvent.Data.Models;
using CalendrierAvent.Data.Models.EnumPersonnalises;

namespace CalendrierAvent.ViewModels
{
    public class CaseViewModel : BaseViewModel
    {
        private readonly Case _case;

        /// <summary>
        /// Crée le ViewModel d'une case (liste des cases et formulaire d'ajout)
        /// </summary>
        /// <param name="uneCase">La case du modèle</param>
        public CaseViewModel(Case uneCase)
        {
            _case = uneCase;
        }

        public int Id => _case.Id;

        public int Jour
        {
            get => _case.Jour;
            set
            {
                if (_case.Jour != value)
                {
                    _case.Jour = value;
                    RaisePropertyChanged();
                }
            }
        }

        public string Titre
        {
            get => _case.Titre;
            set
            {
                if (_case.Titre != value)
                {
                    _case.Titre = value;
                    RaisePropertyChanged();
                }
            }
        }

        public string Description
        {
            get => _case.Description;
            set
            {
                if (_case.Description != value)
                {
                    _case.Description = value;
                    RaisePropertyChanged();
                }
            }
        }

        public TypeSurprise Type
        {
            get => _case.Type;
            set
            {
                if (_case.Type != value)
                {
                    _case.Type = value;
                    RaisePropertyChanged();
                }
            }
        }

        public int Points
        {
            get => _case.Points;
            set
            {
                if (_case.Points != value)
                {
                    _case.Points = value;
                    RaisePropertyChanged();
                }
            }
        }

        /// <summary>
        /// Type de surprise sous forme de texte, pour l'affichage dans la liste des cases
        /// </summary>
        public string TypeTexte => _case.Type.ToString();
    }
}
