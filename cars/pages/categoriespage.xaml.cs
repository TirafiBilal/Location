using System.Windows;
using System.Windows.Controls;
using cars;

namespace cars.pages
{
    public partial class categoriespage : Page
    {
        private Utilisateur currentUser;

        public categoriespage(Utilisateur user)
        {
            InitializeComponent();
            currentUser = user;
            RefreshDisponibilite();
        }
        private void Retour_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService.CanGoBack)
                this.NavigationService.GoBack();
        }


        public void RefreshDisponibilite()
        {
            ecoDispo.Text = $"Disponible : {ServiceLocation.Categories[0].Disponible}";
            classicDispo.Text = $"Disponible : {ServiceLocation.Categories[1].Disponible}";
            premiumDispo.Text = $"Disponible : {ServiceLocation.Categories[2].Disponible}";
        }

        private void Eco_Click(object sender, RoutedEventArgs e)
        {
            locationpage locPage = new locationpage(currentUser, ServiceLocation.Categories[0], this);
            this.NavigationService.Navigate(locPage);
        }

        private void Classic_Click(object sender, RoutedEventArgs e)
        {
            locationpage locPage = new locationpage(currentUser, ServiceLocation.Categories[1], this);
            this.NavigationService.Navigate(locPage);
        }

        private void Premium_Click(object sender, RoutedEventArgs e)
        {
            locationpage locPage = new locationpage(currentUser, ServiceLocation.Categories[2], this);
            this.NavigationService.Navigate(locPage);
        }
    }
}
