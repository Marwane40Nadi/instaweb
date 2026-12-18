using InstaWEBAPI.Model;
using Microsoft.AspNetCore.Mvc;

namespace InstaWEBAPI.Services
{
    public interface IProduitService
    {
        Task<ActionResult<List<Produit>>> GetAllProduit();
        Task<ActionResult<Produit>> CreateProduit(Produit produit);
        Task<bool> DeleteProduit(int id);
        Task<bool> UpdateProduit(int id, Produit produit);
    }
}
