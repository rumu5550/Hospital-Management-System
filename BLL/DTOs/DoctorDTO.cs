using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTOs
{
    public class DoctorDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Specialization { get; set; } = null!;
        public double ConsultationFee { get; set; }
        public int MaxDailyAppointments { get; set; }
        public int CurrentAppointmentCount { get; set; }
        public string DutyStatus { get; set; } = "Available";
        public int? DeptId { get; set; }
    }
}
