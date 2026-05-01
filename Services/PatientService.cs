using OpenEMRWeb.Data;
using OpenEMRWeb.Models;

namespace OpenEMRWeb.Services
{
    public class PatientService
    {
        private readonly ApplicationDbContext _context = new ApplicationDbContext();

        public List<Patient> GetAllPatients()
        {
            return _context.Patients.ToList();
        }

        public void AddPatient(Patient patient)
        {
            if (_context.Patients.Any(p => p.IdentityNumber == patient.IdentityNumber))
                throw new Exception("Bu TC Kimlik numarası zaten kayıtlı!");

            _context.Patients.Add(patient);
            _context.SaveChanges();
        }
    }
}
