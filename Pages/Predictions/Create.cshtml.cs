using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Lab5.Models;
using Lab5.Data;
using System;
using System.IO;
using System.Threading.Tasks;
using Azure.Storage.Blobs;

namespace Lab5.Pages.Predictions
{
    public class CreateModel : PageModel
    {
        private readonly PredictionDataContext _context;
        private readonly BlobServiceClient _blobServiceClient;

        public CreateModel(PredictionDataContext context, BlobServiceClient blobServiceClient)
        {
            _context = context;
            _blobServiceClient = blobServiceClient;
        }

        [BindProperty]
        public Prediction Prediction { get; set; }

        public IActionResult OnGet()
        {
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(IFormFile imageFile)
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Handle image upload
            if (imageFile != null && imageFile.Length > 0)
            {
                // Get the Azure Blob Storage container name directly
                string containerName = "computerimages"; 

               
                string uniqueFileName = Guid.NewGuid().ToString() + "_" + imageFile.FileName;

                try
                {
                    // Upload the file to Azure Blob Storage
                    BlobContainerClient containerClient = _blobServiceClient.GetBlobContainerClient(containerName);
                    BlobClient blobClient = containerClient.GetBlobClient(uniqueFileName);
                    await blobClient.UploadAsync(imageFile.OpenReadStream(), true);

                    // Update the Prediction URL to the Azure Blob Storage URL
                    Prediction.Url = blobClient.Uri.ToString();
                }
                catch (Exception ex)
                {
              

                    // Return an error message to the user or redirect to an error page
                    ModelState.AddModelError(string.Empty, "An error occurred while uploading the image.");
                    return Page();
                }
            }

            try
            {
                // Save the Prediction to the database
                _context.Predictions.Add(Prediction);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                // Return an error message to the user or redirect to an error page
                ModelState.AddModelError(string.Empty, "An error occurred while saving the prediction.");
                return Page();
            }

            return RedirectToPage("./Index");
        }
    }
}
