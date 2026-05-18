using System;
using System.Collections.Generic;

namespace DAL.EF.Tables;

public partial class Doctor
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Specialization { get; set; } = null!;

    public double ConsultationFee { get; set; }

    public int MaxDailyAppointments { get; set; }

    public int CurrentAppointmentCount { get; set; }

    public string DutyStatus { get; set; } = null!;

    public int? DeptId { get; set; }

    public virtual Department? Dept { get; set; }
}
