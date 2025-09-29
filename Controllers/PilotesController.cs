using GestionVol.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using GestionVol.Data;

namespace GestionVol.Controllers
{
    public class PilotesController : Controller
    {
        private readonly AppDbContext _context;

        public PilotesController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> NomCommenceParM()
        {
            var pilotes = await _context.Pilotes
                .Where(p => p.Nom.StartsWith("M"))
                .ToListAsync();

            return View(pilotes);
        }

        public async Task<IActionResult> Supprimer(int id)
        {
            var pilote = await _context.Pilotes.FindAsync(id);
            if (pilote == null)
                return NotFound();

            _context.Pilotes.Remove(pilote);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Pilotes");
        }
    }
}
