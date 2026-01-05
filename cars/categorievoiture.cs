namespace cars
{
    public class CategorieVoiture
    {
        public string Nom { get; set; }
        public int PrixParJour { get; set; }
        public int Disponible { get; set; }

        public CategorieVoiture(string nom, int prix, int dispo)
        {
            Nom = nom;
            PrixParJour = prix;
            Disponible = dispo;
        }
    }
}
