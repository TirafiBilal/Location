using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;

namespace cars
{
    public static class ServiceLocation
    {
        public static List<CategorieVoiture> Categories = new List<CategorieVoiture>
        {
            new CategorieVoiture("Économique", 200, 5),
            new CategorieVoiture("Classique", 400, 3),
            new CategorieVoiture("Premium", 800, 2)
        };

        private static string dossier = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..\\..\\..\\cars\\Data");
        private static string fichierStock = Path.Combine(dossier, "stock.txt");

        public static void Charger()
        {
            if (!Directory.Exists(dossier))
                Directory.CreateDirectory(dossier);

            if (!File.Exists(fichierStock))
            {
                Sauvegarder();
                return;
            }

            try
            {
                string[] lignes = File.ReadAllLines(fichierStock);
                foreach (string ligne in lignes)
                {
                    string[] parts = ligne.Split(';');
                    if (parts.Length == 2)
                    {
                        string nom = parts[0];
                        if (int.TryParse(parts[1], out int dispo))
                        {
                            var cat = Categories.Find(c => c.Nom == nom);
                            if (cat != null)
                                cat.Disponible = dispo;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des disponibilités : " + ex.Message);
            }
        }

        public static void Louer(Utilisateur user, CategorieVoiture cat, int jours)
        {
            if (cat.Disponible > 0)
            {
                cat.Disponible--;

                if (!Directory.Exists(dossier))
                    Directory.CreateDirectory(dossier);

                string fichierHistorique = Path.Combine(dossier, "historique.txt");
                string ligne = $"{DateTime.Now} : {user.Nom} {user.Prenom} ({user.Telephone}) a loué {cat.Nom} pour {jours} jours.";
                File.AppendAllText(fichierHistorique, ligne + Environment.NewLine);

                Sauvegarder();
            }
            else
            {
                MessageBox.Show(cat.Nom + " n'est pas disponible.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        public static decimal Retourner(CategorieVoiture cat, int jours)
        {
            cat.Disponible++;
            Sauvegarder();
            return cat.PrixParJour * jours;
        }

        public static void Sauvegarder()
        {
            if (!Directory.Exists(dossier))
                Directory.CreateDirectory(dossier);

            using (StreamWriter sw = new StreamWriter(fichierStock))
            {
                foreach (CategorieVoiture c in Categories)
                    sw.WriteLine(c.Nom + ";" + c.Disponible);
            }
        }
    }
}
