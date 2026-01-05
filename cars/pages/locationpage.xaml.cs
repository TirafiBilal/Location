using System;
using System.Windows;
using System.Windows.Controls;
using cars;

namespace cars.pages
{
    public partial class locationpage : Page
    {
        private Utilisateur user;
        private CategorieVoiture categorie;
        private int joursLoues = 0;
        private categoriespage parentPage;

        public locationpage(Utilisateur u, CategorieVoiture cat, categoriespage parent)
        {
            InitializeComponent();
            user = u;
            categorie = cat;
            parentPage = parent;

            catNom.Text = cat.Nom;
            catPrix.Text = $"Prix par jour : {cat.PrixParJour} MAD";
        }
        private void Retour_Click(object sender, RoutedEventArgs e)
        {
            if (this.NavigationService.CanGoBack)
                this.NavigationService.GoBack();
        }


        private void Louer_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(joursTextBox.Text, out int jours) || jours <= 0)
            {
                MessageBox.Show("Veuillez entrer un nombre de jours valide.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ServiceLocation.Louer(user, categorie, jours);
            joursLoues = jours;
            resultatText.Text = $"Vous avez loué {categorie.Nom} pour {jours} jours.";

            parentPage.RefreshDisponibilite();
        }

        private void Retourner_Click(object sender, RoutedEventArgs e)
        {
            if (joursLoues <= 0)
            {
                MessageBox.Show("Vous devez d'abord louer la voiture.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            decimal total = ServiceLocation.Retourner(categorie, joursLoues);
            resultatText.Text = $"Vous avez retourné {categorie.Nom}. Prix total : {total} MAD.";
            joursLoues = 0;

            parentPage.RefreshDisponibilite();
        }
    }
}
