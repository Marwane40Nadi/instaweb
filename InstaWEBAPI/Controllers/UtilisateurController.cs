using InstaWEBAPI.Data;
using InstaWEBAPI.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InstaWEBAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UtilisateurController : ControllerBase
    {
        private readonly MydbContext _context;

        //Constructeur de la classe MydbContext. Ingestion de dépendance par constructeur
        public UtilisateurController(MydbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<ActionResult<Utilisateur>> Create(Utilisateur utilisateur)
        {
            _context.Utilisateur.Add(utilisateur);
            await _context.SaveChangesAsync();
            return Ok(utilisateur);
        }

        //GET api/utilisateur : recuperé la listes des utilisateur
        [HttpGet]
        public async Task<ActionResult<List<Utilisateur>>> GetAll()
        {
            var utilisateur = await _context.Utilisateur.ToListAsync();
            return Ok(utilisateur);
        }

        //DELETE api/utilisateur : supprimer un utilisateur
        [HttpDelete("id")]
        public async Task<IActionResult> Delete(int id)
        {
            var utilisateur = await _context.Utilisateur.FindAsync(id);
            if (utilisateur is null)
            {
                return NotFound();

            }
            _context.Utilisateur.Remove(utilisateur);
            await _context.SaveChangesAsync();
            return NoContent();   // 204 }
        }

        //PUT  api/utilisateur : modifier un utilisateur
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Utilisateur utilisateur)
        {
            if (id != utilisateur.Id)
            {
                return BadRequest("L'identifiant de l'URL ne correspond pas à celui du utilisateur.");

            }
            var existant = await _context.Utilisateur.FindAsync(id);
            if (existant is null)
            {
                return NotFound();

            }
            // Copie des nouvelles valeurs vers l'entité suivie par EF Coreexistant.Designation = produit.Designation;
            existant.Nom = utilisateur.Nom;
            existant.Prenom = utilisateur.Prenom;
            existant.Tel = utilisateur.Tel;
            existant.Email = utilisateur.Email;
            existant.PasswordHash = utilisateur.Email;
            await _context.SaveChangesAsync();

            return NoContent();   // 204 }
        }
    }
}
