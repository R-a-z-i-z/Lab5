using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Lab5.Data;
using Lab5.Models;

namespace Lab5.Pages.Predictions
{
    public class IndexModel : PageModel
    {
        private readonly PredictionDataContext _context;

        public IndexModel(PredictionDataContext context)
        {
            _context = context;
        }

        public IList<Prediction> Predictions { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            Predictions = await _context.Predictions.ToListAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var prediction = await _context.Predictions.FindAsync(id);

            if (prediction != null)
            {
                _context.Predictions.Remove(prediction);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}
