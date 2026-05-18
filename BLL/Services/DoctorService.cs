using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class DoctorService
    {
        private readonly DoctorRepo repo;
        private readonly Mapper mapper;

        public DoctorService(DoctorRepo repo)
        {
            this.repo = repo;
            this.mapper = MapperConfig.GetMapper();
        }

        public List<DoctorDTO> Get() => mapper.Map<List<DoctorDTO>>(repo.Get());

        public DoctorDTO Get(int id) => mapper.Map<DoctorDTO>(repo.Get(id));

        public bool Create(DoctorDTO dto) => repo.Create(mapper.Map<Doctor>(dto));

        public bool Update(DoctorDTO dto) => repo.Update(mapper.Map<Doctor>(dto));

        public bool Delete(int id) => repo.Delete(id);

        // =========================
        // ADVANCED FUNCTIONALITIES 
        // =========================

        // FUNCTIONALITY 1: Advanced Business Rule Searching & Filtering Engine
        public List<DoctorDTO> AdvancedFilter(string? specialty, string? status, double? maxFee)
        {
            var allDoctors = repo.Get();
            var filtered = allDoctors.AsQueryable();

            if (!string.IsNullOrEmpty(specialty))
                filtered = filtered.Where(d => d.Specialization.Contains(specialty, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrEmpty(status))
                filtered = filtered.Where(d => d.DutyStatus.Equals(status, StringComparison.OrdinalIgnoreCase));

            if (maxFee.HasValue)
                filtered = filtered.Where(d => d.ConsultationFee <= maxFee.Value);

            return mapper.Map<List<DoctorDTO>>(filtered.ToList());
        }

        // FUNCTIONALITY 2: Workflow Automation via Status Mutations Based on Limits
        public bool IncrementAppointmentWorkflow(int doctorId)
        {
            var doctor = repo.Get(doctorId);
            if (doctor == null || doctor.DutyStatus == "RestrictingAdmission") return false;

            doctor.CurrentAppointmentCount++;

            // Automated trigger logic
            if (doctor.CurrentAppointmentCount >= doctor.MaxDailyAppointments)
            {
                doctor.DutyStatus = "RestrictingAdmission";
            }

            return repo.Update(doctor);
        }

        // FUNCTIONALITY 3: Billing Logic Calculator
        public BillingCalculationDTO CalculatePatientBill(int doctorId, string insuranceTier)
        {
            var doc = repo.Get(doctorId);
            if (doc == null) return new BillingCalculationDTO();

            double baseFee = doc.ConsultationFee;
            double tax = baseFee * 0.05; // 5% Flat Gov Medical Service Tax
            double discount = 0;

            if (insuranceTier == "Gold") discount = baseFee * 0.20;       // 20% Discount
            else if (insuranceTier == "Silver") discount = baseFee * 0.10; // 10% Discount

            return new BillingCalculationDTO
            {
                DoctorId = doc.Id,
                DoctorName = doc.Name,
                BaseFee = baseFee,
                InsuranceTier = insuranceTier,
                ServiceTax = tax,
                InsuranceDiscount = discount,
                NetPayableAmount = (baseFee + tax) - discount
            };
        }

        // FUNCTIONALITY 4: Live Core Administrative Summary Report System
        public Dictionary<string, dynamic> GetHospitalDashboardAnalytics()
        {
            var docs = repo.Get();
            double totalPotentialRevenue = docs.Sum(d => d.CurrentAppointmentCount * d.ConsultationFee);

            return new Dictionary<string, dynamic>
            {
                { "TotalActiveStaff", docs.Count },
                { "AggregatedPatientLoad", docs.Sum(d => d.CurrentAppointmentCount) },
                { "FullyBookedClinicians", docs.Count(d => d.DutyStatus == "RestrictingAdmission") },
                { "ProjectedRevenue", totalPotentialRevenue }
            };
        }
    }
}
