using System.Linq;
using ClinicApp.Models;

namespace ClinicApp.Managers
{
    public class AnalyticsManager
    {
        private readonly AppointmentManager _appointments;
        private readonly DoctorManager _doctors;
        private readonly PatientManager _patients;

        public AnalyticsManager(AppointmentManager appointments, DoctorManager doctors, PatientManager patients)
        {
            _appointments = appointments;
            _doctors = doctors;
            _patients = patients;
        }

        public IEnumerable<DoctorStats> ComputeDoctorStats()
        {
            Doctor[] doctors = _doctors.GetAll();
            Appointment[] appointments = _appointments.GetAll();

            return doctors.Select(doc =>
            {
                var docAppointments = appointments.Where(app => app.DoctorId == doc.Id);
                int count = docAppointments.Count();
                decimal revenue = docAppointments.Sum(app => app.GetCost());
                DateTime lastDate = docAppointments.Any()
                    ? docAppointments.Max(app => app.ScheduledAt)
                    : DateTime.MinValue;

                return new DoctorStats(doc.Id, doc.FullName, count, revenue, lastDate);
            });
        }

        public IEnumerable<PatientStats> ComputePatientStats()
        {
            Patient[] patients = _patients.GetAll();
            Appointment[] appointments = _appointments.GetAll();

            return patients.Select(pat =>
            {
                var patAppointments = appointments.Where(app => app.PatientId == pat.Id);
                int count = patAppointments.Count();
                decimal spent = patAppointments.Sum(app => app.GetCost());
                DateTime lastDate = patAppointments.Any()
                    ? patAppointments.Max(app => app.ScheduledAt)
                    : DateTime.MinValue;

                return new PatientStats(pat.Id, pat.FullName, count, spent, lastDate);
            });
        }
    }
}