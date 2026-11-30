using ClinicApp.Enums;
using ClinicApp.Managers;
using ClinicApp.Models;
using ClinicApp.Utils;

namespace ClinicApp
{
    public class Clinic
    {
        public string Name { get; set; }
        public PatientManager Patients { get; }
        public DoctorManager Doctors { get; }
        public AppointmentManager Appointments { get; }
        public BillingManager Billing { get; }
        public WaitingQueue<Patient> WaitingRoom { get; }
        public AnalyticsManager Analytics { get; }
        public ReportManager Reports { get; }
        public AppointmentPipeline Pipeline { get; }
        public TreatmentPlanManager TreatmentPlans { get; }
        public ClinicLogger Logger { get; }
        public ClinicExporter Exporter { get; }
        public SessionManager Session { get; }
        public PatientPassportWriter Passport { get; }
        public SessionEventTracker Tracker { get; }

        public Clinic(string name)
        {
            Name = name;
            Patients = new PatientManager();
            Doctors = new DoctorManager();
            Appointments = new AppointmentManager(Patients, Doctors);
            Billing = new BillingManager(Appointments);
            WaitingRoom = new WaitingQueue<Patient>();
            Analytics = new AnalyticsManager(Appointments, Doctors, Patients);
            Reports = new ReportManager(Appointments, Doctors, Patients);
            Pipeline = new AppointmentPipeline();
            TreatmentPlans = new TreatmentPlanManager();
            Logger = new ClinicLogger();
            Exporter = new ClinicExporter(this);
            Session = new SessionManager();
            Passport = new PatientPassportWriter(this);
            Tracker = new SessionEventTracker(this);

            SubscribeEvents();
        }

        private void SubscribeEvents()
        {
            Patients.PatientAdded += Logger.OnPatientAdded;
            Patients.PatientAdded += Passport.OnPatientAdded;
            Patients.PatientAdded += Tracker.OnPatientAdded;

            Appointments.AppointmentBooked += Logger.OnAppointmentBooked;
            Appointments.AppointmentBooked += Tracker.OnAppointmentBooked;

            Appointments.UrgentAppointmentBooked += Logger.OnUrgentAppointmentBooked;
            Appointments.UrgentAppointmentBooked += Tracker.OnUrgentAppointmentBooked;

            Appointments.AppointmentCancelled += Logger.OnAppointmentCancelled;
            Appointments.AppointmentCancelled += Tracker.OnAppointmentCancelled;

            Appointments.AppointmentCompleted += Logger.OnAppointmentCompleted;
            Appointments.AppointmentCompleted += Passport.OnAppointmentCompleted;
            Appointments.AppointmentCompleted += Tracker.OnAppointmentCompleted;

            Billing.PaymentReceived += Logger.OnPaymentReceived;
            Billing.PaymentReceived += Tracker.OnPaymentReceived;

            TreatmentPlans.PlanCompleted += Logger.OnPlanCompleted;
            TreatmentPlans.PlanCompleted += Passport.OnPlanCompleted;
            TreatmentPlans.PlanCompleted += Tracker.OnPlanCompleted;
        }

        public void DisplaySchedule(DateTime date)
        {
            Console.WriteLine($"=== Schedule for {date:dd.MM.yyyy} ===");
            Appointment[] dailyApps = Appointments.GetByDate(date);
            Appointments.DisplayList(dailyApps);
        }

        public void GenerateReport()
        {
            Appointment[] upcomingApps = Appointments.GetUpcoming();
            Doctor[] allDoctors = Doctors.GetAll();

            Console.WriteLine("ã==============================================¬");
            Console.WriteLine($"¦  Report — {Name,-34} ¦");
            Console.WriteLine("¦==============================================¦");
            Console.WriteLine($"¦  Patients:              {Patients.Count,-20} ¦");
            Console.WriteLine($"¦  Doctors:               {Doctors.Count,-20} ¦");
            Console.WriteLine($"¦  Upcoming appointments: {upcomingApps.Length,-20} ¦");
            Console.WriteLine($"¦  Waiting in queue:      {WaitingRoom.Count,-20} ¦");
            Console.WriteLine("¦==============================================¦");
            Console.WriteLine("¦  Doctors load (upcoming appointments):       ¦");

            for (int i = 0; i < allDoctors.Length; i++)
            {
                int doctorLoad = 0;
                for (int j = 0; j < upcomingApps.Length; j++)
                {
                    if (upcomingApps[j].DoctorId == allDoctors[i].Id)
                    {
                        doctorLoad++;
                    }
                }

                string doctorInfo = $"{allDoctors[i].FullName} ({allDoctors[i].Speciality}): {doctorLoad} apps";
                Console.WriteLine($"¦    {doctorInfo,-41} ¦");
            }

            Console.WriteLine("L==============================================-");
        }
    }
}