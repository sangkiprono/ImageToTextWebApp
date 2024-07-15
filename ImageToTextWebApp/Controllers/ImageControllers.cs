using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ImageToTextWebApp.Services;
using ImageToTextWebApp.Models;
using System;
using System.IO;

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
                string imagePath = _imageService.CaptureImage();
                return View("Index", new ImageModel { ImagePath = imagePath });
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
                string extractedText = _imageService.ExtractTextFromImage(imagePath);
                return View("Index", new ImageModel { ImagePath = imagePath, ExtractedText = extractedText });
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("Index", new ImageModel());
            }
        }

        [HttpPost]
        public IActionResult Upload(IFormFile file)
        {
            if (file != null && file.Length > 0)
            {
                try
                {
                    string filePath = Path.Combine("wwwroot/images", file.FileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        file.CopyTo(stream);
                    }

                    string relativePath = $"/images/{file.FileName}";

                    return View("Index", new ImageModel { ImagePath = relativePath });
                }
                catch (Exception ex)
                {
                    ViewBag.Error = ex.Message;
                    return View("Index", new ImageModel());
                }
            }
            ViewBag.Error = "Please select a file to upload.";
            return View("Index", new ImageModel());
        }

        [HttpPost]
        public IActionResult ExtractTextFromCapturedImage(string imageData)
        {
            try
            {
                // Save the Base64 image data to a file
                string base64Data = imageData.Split(",")[1];
                byte[] imageBytes = Convert.FromBase64String(base64Data);
                string filePath = Path.Combine("wwwroot/images", "capturedImage.png");

                System.IO.File.WriteAllBytes(filePath, imageBytes);

                // Extract text from the saved image
                string extractedText = _imageService.ExtractTextFromImage(filePath);

                return View("Index", new ImageModel { ImagePath = "/images/capturedImage.png", ExtractedText = extractedText });
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View("Index", new ImageModel());
            }
        }
    }
}
