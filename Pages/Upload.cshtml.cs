using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using ImageLibrary.Models;

namespace ImageLibrary.Pages
{
    public class UploadModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;

        public UploadModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty]
        [Required(ErrorMessage = "Please enter an image title.")]
        public string Title { get; set; } = string.Empty;

        [BindProperty]
        [Required(ErrorMessage = "Please select an image.")]
        public IFormFile? ImageFile { get; set; }

        public string Message { get; set; } = string.Empty;

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                ModelState.AddModelError("Title", "Please enter an image title.");
            }

            if (ImageFile == null || ImageFile.Length == 0)
            {
                ModelState.AddModelError("ImageFile", "Please select an image.");
            }
            else
            {
                if (ImageFile.Length >= 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("ImageFile", "Image must be smaller than 2 MB.");
                }

                string extension = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();

                if (extension != ".jpg" && extension != ".png")
                {
                    ModelState.AddModelError("ImageFile", "Only JPG and PNG files are allowed.");
                }
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            string uploadsFolder = Path.Combine(
                _environment.WebRootPath, "uploads");

            Directory.CreateDirectory(uploadsFolder);

            // Generate a safe, unique filename instead of using the uploaded filename.
            string extensionToSave =
                Path.GetExtension(ImageFile!.FileName).ToLowerInvariant();

            string safeFileName = Guid.NewGuid().ToString("N") + extensionToSave;

            string filePath = Path.Combine(uploadsFolder, safeFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await ImageFile.CopyToAsync(stream);
            }

            string dataFolder = Path.Combine(_environment.ContentRootPath, "data");
            Directory.CreateDirectory(dataFolder);

            string jsonPath = Path.Combine(dataFolder, "images.json");

            List<ImageRecord> images = new List<ImageRecord>();

            if (System.IO.File.Exists(jsonPath))
            {
                string existingJson = await System.IO.File.ReadAllTextAsync(jsonPath);

                if (!string.IsNullOrWhiteSpace(existingJson))
                {
                    images = JsonSerializer.Deserialize<List<ImageRecord>>(existingJson)
                             ?? new List<ImageRecord>();
                }
            }

            images.Add(new ImageRecord
            {
                FileName = safeFileName,
                Title = Title.Trim()
            });

            string updatedJson = JsonSerializer.Serialize(
                images,
                new JsonSerializerOptions { WriteIndented = true });

            await System.IO.File.WriteAllTextAsync(jsonPath, updatedJson);

            Message = "Image uploaded successfully!";

            ModelState.Clear();
            Title = string.Empty;
            ImageFile = null;

            return Page();
        }
    }
}
