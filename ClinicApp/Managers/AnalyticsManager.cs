using System;
using System.Collections.Generic;
using System.Linq;
using ClinicApp.Models;

namespace ClinicApp.Managers;

public class AnalyticsManager
{
    private AppointmentManager _appointments;
    private DoctorManager _doctors;
    private PatientManager _patients;

    public AnalyticsManager(
        AppointmentManager appointments,
        DoctorManager doctors,
        PatientManager patients)
    {
        _appointments = appointments;
        _doctors = doctors;
        _patients = patients;
    }

    public IEnumerable<DoctorStats> ComputeDoctorStats()
    {
        Doctor[] doctors = _doctors.GetAll();
        Appointment[] appointments = _appointments.GetAll();

        return doctors.Select(d =>
        {
            var doctorApps = appointments.Where(a => a.DoctorId == d.Id);
            int count = doctorApps.Count();
            decimal revenue = doctorApps.Sum(a => a.GetCost());
            DateTime lastDate = doctorApps.Any()
                ? doctorApps.Max(a => a.ScheduledAt)
                : DateTime.MinValue;

            return new DoctorStats(d.Id, d.FullName, count, revenue, lastDate);
        });
    }

    public IEnumerable<PatientStats> ComputePatientStats()
    {
        Patient[] patients = _patients.GetAll();
        Appointment[] appointments = _appointments.GetAll();

        return patients.Select(p =>
        {
            var patientApps = appointments.Where(a => a.PatientId == p.Id);
            int count = patientApps.Count();
            decimal spent = patientApps.Sum(a => a.GetCost());
            DateTime lastDate = patientApps.Any()
                ? patientApps.Max(a => a.ScheduledAt)
                : DateTime.MinValue;

            return new PatientStats(p.Id, p.FullName, count, spent, lastDate);
        });
    }
}