using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Lab5.Models;
using Lab5.Data;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Azure.Storage.Blobs;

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
            if (prediction == null)
            {
                return NotFound();
            }

            // Delete the image from Azure Blob Storage
            if (!string.IsNullOrEmpty(prediction.Url))
            {
                var blobServiceClient = HttpContext.RequestServices.GetService(typeof(BlobServiceClient)) as BlobServiceClient;
                string containerName = "computerimages"; 
                BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(containerName);
                BlobClient blobClient = containerClient.GetBlobClient(prediction.Url);
                await blobClient.DeleteIfExistsAsync();
            }

            _context.Predictions.Remove(prediction);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
