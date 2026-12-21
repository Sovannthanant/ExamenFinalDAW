using CalendrierAvent.Views;
using CalendrierAvent.Data;
using CalendrierAvent.Data.Data;
using CalendrierAvent.Data.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace CalendrierAvent.ViewModels.Pages
{
    public class GestionCasesViewModel: BaseViewModel
    {
        private readonly ICaseDataProvider _caseDataProvider;
        public ObservableCollection<CaseViewModel> Cases { get; } = new ObservableCollection<CaseViewModel>();
        
        public GestionCasesViewModel(ICaseDataProvider caseDataProvider)
        {
            _caseDataProvider = caseDataProvider;
        }

        public void ChargerCases()
        {
            ChargerCases();
        }
    }
}
