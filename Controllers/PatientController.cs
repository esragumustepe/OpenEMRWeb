using Microsoft.AspNetCore.Mvc;
using OpenEMRWeb.Models;
using OpenEMRWeb.Services;

namespace OpenEMRWeb.Controllers
{
    public class PatientController : Controller
    {
        // Az önce oluşturduğumuz servisi çağırıyoruz
        private readonly PatientService _service = new PatientService();

        // Sayfa ilk açıldığında (GET) çalışır ve hastaları listeler
        [HttpGet]
        public IActionResult Index()
        {
            var patients = _service.GetAllPatients();
            return View(patients);
        }

        // Formdaki "Kaydet" butonuna basıldığında (POST) çalışır
        [HttpPost]
        public IActionResult Create(Patient patient)
        {
            try
            {
                // WinForms'ta yaptığımız gibi servise gönderiyoruz
                _service.AddPatient(patient);
                return RedirectToAction("Index"); // Başarılıysa sayfayı yenile
            }
            catch (Exception ex)
            {
                // Hatayı ve varsa iç hatayı (InnerException) mesaj olarak gönderir
                var detailedError = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                ViewBag.Error = detailedError;
                var patients = _service.GetAllPatients();
                return View("Index", patients);
            }
        }
    }
}