using System;
using Tesseract;
using OpenCvSharp;

namespace ImageToTextWebApp.Services
{
    public class ImageService : IDisposable
    {
        private TesseractEngine? tesseractEngine;
        private readonly string imagePath = "wwwroot/images/captured.jpg"; // Ensure this path is correct

        public ImageService()
        {
            try
            {
                // Initialize Tesseract engine
                tesseractEngine = new TesseractEngine(@"C:\Program Files\Tesseract-OCR\tessdata-main", "eng", EngineMode.LstmOnly);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing Tesseract: {ex.Message}");
            }
        }

        public string CaptureImage()
        {
            using (var camera = new VideoCapture(0))
            {
                if (!camera.IsOpened())
                {
                    throw new Exception("Unable to access camera");
                }

                using (var frame = new Mat())
                {
                    camera.Read(frame);
                    if (!frame.Empty())
                    {
                        frame.SaveImage(imagePath);
                        return "/images/captured.jpg";  // Return a relative path for use in the view
                    }
                    else
                    {
                        throw new Exception("Unable to capture image from camera");
                    }
                }
            }
        }

        public string ExtractTextFromImage(string imagePath)
        {
            try
            {
                using (var img = Pix.LoadFromFile("wwwroot" + imagePath))  // Ensure the path is correct
                {
                    var page = tesseractEngine!.Process(img);
                    return page.GetText();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error extracting text from image: {ex.Message}");
                return string.Empty; // Handle the error as needed
            }
        }

        public void Dispose()
        {
            tesseractEngine?.Dispose();
        }
    }
}
