using InstaWEBAPI.Model;
using Microsoft.EntityFrameworkCore;

namespace InstaWEBAPI.Data
{
    public class MydbContext : DbContext
    {

    //constructeur
    public MydbContext(DbContextOptions<MydbContext> options) : base(options)

    {



    }


    // repository
        public DbSet<Produit> Produits { get; set; }
        public DbSet<Utilisateur> Utilisateur { get; set; }
        public DbSet<Categorie> Categorie { get; set; }




}
}
