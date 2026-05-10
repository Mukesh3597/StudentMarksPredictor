using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Predict(float cgpa, int internships)
        {
            ProcessStartInfo start = new ProcessStartInfo();

            start.FileName = "python";

            start.Arguments = $"Python/predict.py {cgpa} {internships}";

            start.UseShellExecute = false;
            start.RedirectStandardOutput = true;

            Process process = Process.Start(start);

            string result = process.StandardOutput.ReadToEnd();

            ViewBag.Result = result;

            return View("Index");
        }
    }
}