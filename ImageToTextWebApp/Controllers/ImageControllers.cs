using Microsoft.AspNetCore.Mvc;
using ImageToTextWebApp.Models;
using ImageToTextWebApp.Services;

namespace ImageToTextWebApp.Controllers
{
    public class ImageController : Controller
    {
        private readonly ImageService _imageService;

        public ImageController(ImageService imageService)
        {
            _imageService = imageService;
        }

        public IActionResult Index()
        {
            return View(new ImageModel());
        }

        [HttpPost]
        public IActionResult Capture()
        {
            try
            {
                var imagePath = _imageService.CaptureImage();
                var model = new ImageModel { ImagePath = imagePath };
                return View("Index", model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("Index", new ImageModel());
            }
        }

        [HttpPost]
        public IActionResult Extract(string imagePath)
        {
            try
            {
                var extractedText = _imageService.ExtractTextFromImage(imagePath);
                var model = new ImageModel { ImagePath = imagePath, ExtractedText = extractedText };
                return View("Index", model);
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("Index", new ImageModel());
            }
        }
    }
}
