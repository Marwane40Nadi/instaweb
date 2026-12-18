using InstaWEBAPI.Data;
using InstaWEBAPI.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InstaWEBAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProduitController : ControllerBase
    {
        //créér un objet de la classe MydbContext
        private readonly MydbContext _context;

        //Constructeur de la classe MydbContext. Ingestion de dépendance par constructeur
        public ProduitController(MydbContext context)
        {
            _context = context;
        }

        //GET api/produit : recuperé la listes des produits
        [HttpGet]
        public async Task<ActionResult<List<Produit>>> GetAll()
        {
            var produits = await _context.Produits.ToListAsync();
            return Ok(produits);
        }

        //POST api/produit : créé un nouveau produit
        [HttpPost]
        public async Task<ActionResult<Produit>> Create(Produit produit)
        {
            _context.Produits.Add(produit);
            await _context.SaveChangesAsync();
            return Ok(produit);
        }

        //DELETE api/produit : supprimer un produit
        [HttpDelete("id")]
        public async Task<IActionResult> Delete(int id)
        {
            var produit = await _context.Produits.FindAsync(id);
            if (produit is null)
            {
                return NotFound();

            }
            _context.Produits.Remove(produit);
            await _context.SaveChangesAsync();
            return NoContent();   // 204 }
        }

        //PUT api/produit : modifier un produit
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Produit produit)
        {
            if (id != produit.Id)
            {
                return BadRequest("L'identifiant de l'URL ne correspond pas à celui du produit.");

            }
            var existant = await _context.Produits.FindAsync(id);
            if (existant is null)
            {
                return NotFound();

            }
            // Copie des nouvelles valeurs vers l'entité suivie par EF Coreexistant.Designation = produit.Designation;
            existant.Prix = produit.Prix;
            existant.Stock = produit.Stock;
            await _context.SaveChangesAsync();
            return NoContent();   // 204 }
        }
    }
}
