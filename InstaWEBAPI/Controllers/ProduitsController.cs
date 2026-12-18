using InstaWEBAPI.Data;
using InstaWEBAPI.Model;
using InstaWEBAPI.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InstaWEBAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProduitsController : ControllerBase
    {
        private readonly IProduitService _produitService;

        public ProduitsController(IProduitService produitService)
        {
            _produitService = produitService;

        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produit>>> GetAll()
        {
            var produits = await _produitService.GetAllProduit();
            return Ok(produits);


        }

        //POST api/produit : créé un nouveau produit
        [HttpPost]
        public async Task<ActionResult<Produit>> Create(Produit produit)
        {
           var produits = await _produitService.CreateProduit(produit);
            return Ok(produits);
        }

        //DELETE api/produit : supprimer un produit
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var produit = await _produitService.DeleteProduit(id);
            if (!produit)
                 {
                    return NotFound();
                }
            return NoContent();   
        }

        //PUT api/produit : modifier un produit
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Produit produit)
        {
            var produits = await _produitService.UpdateProduit(id, produit);
            if (!produits)
            {
                return NotFound();
            }
            return NoContent();
        }

    }
}
