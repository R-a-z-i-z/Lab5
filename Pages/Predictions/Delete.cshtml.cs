using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Lab5.Models;
using Lab5.Data;
using System.Threading.Tasks;
using Azure.Storage.Blobs;

namespace Lab5.Pages.Predictions
{
    public class DeleteModel : PageModel
    {
        private readonly PredictionDataContext _context;
        private readonly BlobServiceClient _blobServiceClient;

        public DeleteModel(PredictionDataContext context, BlobServiceClient blobServiceClient)
        {
            _context = context;
            _blobServiceClient = blobServiceClient;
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
                string containerName = "computerimages"; 
                BlobContainerClient containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
                BlobClient blobClient = containerClient.GetBlobClient(prediction.Url);
                await blobClient.DeleteIfExistsAsync();
            }

            _context.Predictions.Remove(prediction);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
