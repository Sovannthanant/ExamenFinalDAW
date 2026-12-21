using CalendrierAvent.Data.Data;
using CalendrierAvent.Data.Models;
using CalendrierAvent.Data.Models.EnumPersonnalises;
using System;
using System.Collections.Generic;
using System.Linq;

namespace CalendrierAvent.ViewModels.Pages
{
    public class FormulaireCaseViewModel : BaseViewModel
    {
        private readonly ICaseDataProvider _caseDataProvider;

        /// <summary>
        /// Valeurs de l'enum TypeSurprise, affichées dans le ComboBox du formulaire
        /// </summary>
        public List<TypeSurprise> Types { get; } =
            Enum.GetValues(typeof(TypeSurprise)).Cast<TypeSurprise>().ToList();

        /// <summary>
        /// La case du formulaire d'ajout
        /// </summary>
        // Ajout de la validation.
        public CaseViewModel _nouvelleCase;
        public CaseViewModel NouvelleCase
        {
            get { return _nouvelleCase; }
            set
            {
                if (_nouvelleCase != value)
                {
                    _nouvelleCase = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(TitreCase));
                }
            }
        }

        public string TitreCase
        {
            get
            { 
                if (NouvelleCase.Titre == null)
                {
                    return "Ajouter une titre.";
                }
                else
                {
                    return "";
                }
            }
        }

        /// <summary>
        /// Crée le ViewModel du formulaire avec une nouvelle case vide
        /// </summary>
        /// <param name="caseDataProvider">Le fournisseur de données des cases</param>
        public FormulaireCaseViewModel(ICaseDataProvider caseDataProvider)
        {
            _caseDataProvider = caseDataProvider;
            _nouvelleCase = new CaseViewModel(new Case());
        }

        /// <summary>
        /// Ajoute la nouvelle case dans la base de données, seulement si elle est valide
        /// et si son jour n'a pas déjà une case
        /// </summary>
        /// <returns>Vrai si la case a été ajoutée, faux si elle n'est pas valide ou si l'ajout est refusé</returns>
        public bool Enregistrer()
        {
            // Ajouter une nouvelle case dans la base de données.
            if (!NouvelleCase.EstValide)
            {
                return false;
            }

            Case caseCreer = new Case
            {
                Jour = NouvelleCase.Jour,
                Titre = NouvelleCase.Titre,
                Description = NouvelleCase.Description,
                Type = NouvelleCase.Type,
                Points = NouvelleCase.Points
            };

            if (caseCreer.Id == 0) {
                _caseDataProvider.AjouterCase(caseCreer);
            }

            return true;
        }
    }
}
