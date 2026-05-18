using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTOs
{
    public class BillingCalculationDTO
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = null!;
        public double BaseFee { get; set; }
        public string InsuranceTier { get; set; } = "None";
        public double ServiceTax { get; set; }
        public double InsuranceDiscount { get; set; }
        public double NetPayableAmount { get; set; }
    }
}
