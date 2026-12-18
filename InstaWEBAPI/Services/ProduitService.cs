using InstaWEBAPI.Data;
using InstaWEBAPI.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InstaWEBAPI.Services
{
    public class ProduitService :IProduitService 
    {
        private readonly MydbContext _context;

        //Constructeur de la classe MydbContext. Ingestion de dépendance par constructeur
        public ProduitService(MydbContext context)
        {
            _context = context;
        }

        //GET api/produit : recuperé la listes des produits
        public async Task<ActionResult<List<Produit>>> GetAllProduit()
        {
            return await _context.Produits.ToListAsync();
        }

        //POST api/produit : créé un nouveau produit
        public async Task<ActionResult<Produit>> CreateProduit(Produit produit)
        {
            _context.Produits.Add(produit);
           await _context.SaveChangesAsync();
            return produit;
             
        }

        //DELETE api/produit : supprimer un produit
         public async Task<bool> DeleteProduit(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit is null)
            {
                return false;
            }
            _context.Produits.Remove(produit);
            await _context.SaveChangesAsync();
            return true;
        }

        //PUT api/produit : modifier un produit
        public async Task<bool> UpdateProduit(int id, Produit produit)
        {
            var existant = await _context.Produits.FindAsync(id);
            if (existant is null)
            {
                return false;

            }
            // Copie des nouvelles valeurs vers l'entité suivie par EF Core
            existant.Designation = produit.Designation;
            existant.Prix = produit.Prix;
            existant.Stock = produit.Stock;
            await _context.SaveChangesAsync();
            return true;   // 204 }
        }

    }
}
