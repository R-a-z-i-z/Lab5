using System.Threading.Tasks;
using Lab5.Data;
using Lab5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Lab5.Pages.Predictions
{
    public class DeleteModel : PageModel
    {
        private readonly PredictionDataContext _context;

        public DeleteModel(PredictionDataContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Prediction Prediction { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Prediction = await _context.Predictions.FindAsync(id);

            if (Prediction == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var prediction = await _context.Predictions.FindAsync(id);

            if (prediction == null)
            {
                return NotFound();
            }

            _context.Predictions.Remove(prediction);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
