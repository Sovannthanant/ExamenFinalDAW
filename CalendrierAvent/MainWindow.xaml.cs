using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Linq;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace CalendrierAvent
{
    /// <summary>
    /// Fenêtre principale : menu de navigation (NavigationView) et cadre (Frame) qui affiche les pages
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        /// <summary>
        /// Crée la fenêtre principale
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Affiche la page associée à l'élément choisi dans le menu
        /// </summary>
        private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.SelectedItemContainer != null)
            {
                // Le Tag de l'élément du menu contient le nom complet de la page
                string? nomPage = args.SelectedItemContainer.Tag?.ToString();

                if (nomPage != null)
                {
                    Type? navPageType = Type.GetType(nomPage);
                    NavView_Navigate(navPageType, args.RecommendedNavigationTransitionInfo);
                }
            }
        }

        /// <summary>
        /// Navigue vers une page, seulement si elle n'est pas déjà affichée
        /// </summary>
        /// <param name="navPageType">Le type de la page à afficher</param>
        /// <param name="transitionInfo">L'animation de transition</param>
        private void NavView_Navigate(Type? navPageType, NavigationTransitionInfo transitionInfo)
        {
            // On ne navigue pas si la page est déjà affichée
            if (navPageType is not null && ContentFrame.SourcePageType != navPageType)
            {
                ContentFrame.Navigate(navPageType, null, transitionInfo);
            }
        }

        /// <summary>
        /// Revient à la page précédente lorsque l'utilisateur clique sur le bouton Précédent
        /// </summary>
        private void NavView_BackRequested(NavigationView sender, NavigationViewBackRequestedEventArgs args)
        {
            TryGoBack();
        }

        /// <summary>
        /// Revient à la page précédente, si c'est possible
        /// </summary>
        /// <returns>Vrai si la navigation a eu lieu</returns>
        private bool TryGoBack()
        {
            if (!ContentFrame.CanGoBack)
            {
                return false;
            }
            else
            {
                ContentFrame.GoBack();
                return true;
            }
        }

        /// <summary>
        /// Après une navigation : active le bouton Précédent et sélectionne l'élément du menu de la page affichée
        /// </summary>
        private void ContentFrame_Navigated(object sender, NavigationEventArgs e)
        {
            NavView.IsBackEnabled = ContentFrame.CanGoBack;

            if (ContentFrame.SourcePageType != null)
            {
                // Trouver l'élément du menu qui correspond à la page affichée
                NavigationViewItem? item = NavView.MenuItems
                    .OfType<NavigationViewItem>()
                    .FirstOrDefault(i => Equals(i.Tag, ContentFrame.SourcePageType.FullName));

                // Pour le formulaire, qui n'est pas dans le menu, on garde la sélection actuelle
                if (item != null)
                {
                    NavView.SelectedItem = item;
                }
            }
        }

        /// <summary>
        /// Lance une exception si une page ne peut pas être chargée
        /// </summary>
        private void ContentFrame_NavigationFailed(object sender, NavigationFailedEventArgs e)
        {
            throw new Exception("Impossible de charger la page " + e.SourcePageType.FullName);
        }
    }
}
