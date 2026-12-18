namespace InstaWEBAPI.Model
{
    public class Produit
    {
        public int Id { get; set; }
        public string Designation { get; set; } = string.Empty;
        public decimal Prix { get; set; }
        public int Stock { get; set; }

        //Construcreur sans parametres
        public Produit() { }
        //Constructeur avec paramètres
        public Produit(string nom, decimal prix, int stock) {
            Designation = nom;
            Prix = prix;
            Stock = stock;
        }
    }
}
